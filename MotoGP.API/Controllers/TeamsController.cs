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
    [Route("api/teams")]
    [ApiController]
    public class TeamsController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly ITeamRepository _teamRepository;

        public TeamsController(IMapper mapper, ITeamRepository teamRepository)
        {
            _mapper = mapper;
            _teamRepository = teamRepository;
        }

        // all teams with list of riders
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TeamListDto>>> GetTeams()
        {
            var teams = await _teamRepository.GetTeamsAsync();
            foreach (var team in teams)
            {
                team.Name = team.Name;
            }

            return Ok(_mapper.Map<IEnumerable<TeamListDto>>(teams));
        }


        // give corresponding team by id and return online the riders from that team.
        [HttpGet("{teamId}/riders")]
        public async Task<ActionResult<IEnumerable<RiderListDto>>> GetRidersForTeam(int teamId)
        {
            var team = await _teamRepository.GetTeamAsync(teamId, TeamInclude.Riders);

            if (team == null)
            {
                return NotFound();
            }
            return Ok(_mapper.Map<IEnumerable<RiderListDto>>(team.Riders));
        }


        //show the team by id with thelist of sponors for that team
        [HttpGet("{teamId}/sponors")]
        public async Task<ActionResult<IEnumerable<TeamSponsorDto>>> GetSponorssForTeam(int teamId)
        {

            var team = await _teamRepository.GetTeamAsync(teamId, TeamInclude.Sponsors);

            if (team == null)
            {
                return NotFound();
            }
            
            return Ok(_mapper.Map<TeamSponsorDto>(team));

        }
    }
}
