using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MotoGP.API.DBContexts;
using MotoGP.API.Models;
using MotoGP.API.Services;

namespace MotoGP.API.Controllers
{
    [Route("api/countries")]
    [ApiController]
    public class CountriesController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly ICountryRepository _countryRepository;

        public CountriesController(IMapper mapper, ICountryRepository countryRepository)
        {
            _mapper = mapper;
            _countryRepository = countryRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CountryListDto>>> GetCountries(
            [FromQuery] bool onlyWithTickets = false

            )
        {
            //all country sorted by date
            var country = await _countryRepository.GetCountriesAsync(onlyWithTickets);

            if (country == null)
            {
                return NotFound();
            }
            return Ok(_mapper.Map<IEnumerable<CountryListDto>>(country));
        }

    }
}
