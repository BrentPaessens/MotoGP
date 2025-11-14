using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;

using MotoGP.API.DBContexts;
using MotoGP.API.Models;
using MotoGP.API.Services;
using MotoGP.API.Strategies;

namespace MotoGP.API.Controllers
{
    [Route("api/races")]
    [ApiController]
    public class RacesController : ControllerBase
    {
        private readonly IMapper _mapper;
        private IRaceDurationCalculator _calculator;
        private IRaceRepository _repository;

        public RacesController(IMapper mapper, IRaceDurationCalculator calculator, IRaceRepository raceRepository)
        {
            _mapper = mapper;
            _calculator = calculator;
            _repository = raceRepository;
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<RaceListDto>>> GetRaces()
        {
            //all races sorted by date
            var races = await _repository.GetRacesAsync();

            if (races == null)
            {
                return NotFound();
            }
            return Ok(_mapper.Map<IEnumerable<RaceListDto>>(races));
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<IEnumerable<RaceDetailsDto>>> GetRace(int id)
        {
            //specific race 
            var race = await _repository.GetRaceAsync(id);

            if (race == null)
            {
                return NotFound();
            }

            var raceDto = _mapper.Map<RaceDetailsDto>(race);
            raceDto.Duration = _calculator.CalculateDuration(race);

            return Ok(raceDto);
        }

    }
}
