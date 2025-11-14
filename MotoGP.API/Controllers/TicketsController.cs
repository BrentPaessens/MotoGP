using System.Text.Json;
using AutoMapper;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using MotoGP.API.Entities;
using MotoGP.API.Models;
using MotoGP.API.Services;
using Microsoft.AspNetCore.Authorization;
using MotoGP.API.Strategies;

namespace MotoGP.API.Controllers
{
    [Route("api/tickets")]
    [ApiController]
    public class TicketsController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly ITicketRepository _ticketRepository;
        private readonly IRaceRepository _raceRepository;
        private readonly ICountryRepository _countryRepository;

        private const int maxPageSize = 50;
        private readonly IEmailService _emailService;

        public TicketsController(
            IMapper mapper,
            ITicketRepository ticketRepository,
            IRaceRepository raceRepository,
            ICountryRepository countryRepository,
            IEmailService emailService
            )
        {
            _mapper = mapper;
            _ticketRepository = ticketRepository;
            _raceRepository = raceRepository;
            _countryRepository = countryRepository;
            _emailService = emailService;
        }


        [Authorize]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TicketListDto>>> GetTickets(
            [FromQuery] string? searchQuery,
            [FromQuery] int? countryId,
            [FromQuery] int? raceId,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] bool open = false
            )
        {
            if (pageSize > maxPageSize) pageSize = maxPageSize;

            //all country sorted by date
            var (tickets, paginationMetadata) = await _ticketRepository.GetTicketsAsync(
                searchQuery,
                countryId, raceId,
                pageNumber, pageSize,
                open
                );

            Response.Headers.Add("X-Pagination", JsonSerializer.Serialize(paginationMetadata));

            if (tickets == null)
            {
                return NotFound();
            }
            return Ok(_mapper.Map<IEnumerable<TicketListDto>>(tickets));
        }


   

        [HttpGet("{id}")]
        public async Task<ActionResult<IEnumerable<TicketDetailsDto>>> GetTicket(int id)
        {
            //specific race 
            var ticket = await _ticketRepository.GetTicketAsync(id);

            if (ticket == null)
            {
                return NotFound();
            }
            return Ok(_mapper.Map<TicketDetailsDto>(ticket));
        }


        [HttpPost] // CREATE
        public async Task<ActionResult<TicketDetailsDto>> CreateTicket(TicketForCreationDto ticket)
        {
            // badrequest race
            var raceExists = await _raceRepository.RaceExistsAsync(ticket.RaceId);
            //var raceExists = _context.Races.Any(r => r.Id == ticket.RaceId);
            if (!raceExists)
            {
                return BadRequest($"Race with Id {ticket.RaceId} does not exist.");
            }
            // badrequest country
            //var countryExists = _context.Races.Any(c => c.Id == ticket.CountryId);
            var countryExists = await _countryRepository.CountryExistsAsync(ticket.CountryId);
            if (!countryExists)
            {
                return BadRequest($"Race with Id {ticket.CountryId} does not exist.");
            }

            var ticketEntity = _mapper.Map<Ticket>(ticket);

            // Set OrderDate to the current date and Paid to false
            ticketEntity.OrderDate = DateTime.Now;
            ticketEntity.Paid = false;
            _ticketRepository.AddTicket(ticketEntity);
            _ticketRepository.SaveChangesAsync();

            //explicity load
            _ticketRepository.LoadRaceForTicketAsync(ticketEntity);

            var createdTicketToReturn = _mapper.Map<TicketDetailsDto>(ticketEntity);

            return CreatedAtAction(nameof(GetTicket), // geeft 201 - is toegevoegd
                new
                {
                    id = createdTicketToReturn.Id //autonummering the ID
                },
                createdTicketToReturn);
        }


        [HttpPut("{ticketId}")] // UPDATE 
        public ActionResult UpdateTicket(int ticketId,
            JsonPatchDocument<TicketForUpdateDto> patchDocument)
        { 
       
            var ticketEntity = _ticketRepository.GetTicketAsync(ticketId);
            if (ticketEntity == null)
            {
                return NotFound();
            }

            // Map entity to update DTO
            var ticketToPatch = _mapper.Map<TicketForUpdateDto>(ticketEntity);


            // Validation
            patchDocument.ApplyTo(ticketToPatch, ModelState);

            // Patch is done, check validity and correspond accordingly
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }


            if (!TryValidateModel(ticketToPatch))
            {
                return BadRequest(ModelState);
            }

            // Automapper will override values from source to destination
            // Values from incoming DTO are used to override the entity values
            _mapper.Map(ticketToPatch, ticketEntity);

            //CategoryEntity is tracked by DbContext : it knows there are changes!
            //Save those changes to database!
            _ticketRepository.SaveChangesAsync();

            return NoContent();
        }
    }
}
