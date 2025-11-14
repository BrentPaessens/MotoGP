using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MotoGP.API.DBContexts;
using MotoGP.API.Models;
using MotoGP.API.Services;

namespace MotoGP.API.Controllers
{
    [Route("api/riders")]
    [ApiController]
    public class RidersController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IRiderRepository _riderRepository;

        public RidersController(IMapper mapper, IRiderRepository riderRepository)
        {
            _mapper = mapper;
            _riderRepository = riderRepository; 
        }

        // all riders
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RiderListDto>>> GetRiders()
        {
            var riders = await _riderRepository.GetRidersAsync();

            if (riders == null)
            {
                return NotFound();            
            }
            return Ok(_mapper.Map<IEnumerable<RiderListDto>>(riders));
        }

    }
}
