using Microsoft.EntityFrameworkCore;
using MotoGP.API.DBContexts;
using MotoGP.API.Entities;

namespace MotoGP.API.Services
{
    public class TeamRepository : ITeamRepository
    {
        private readonly MotoGPContext _context;

        public TeamRepository(MotoGPContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Team>> GetTeamsAsync()
        {
            return await _context.Teams.Include(r => r.Riders).OrderBy(t => t.Name).ToListAsync();
        }

        public async Task<Team> GetTeamAsync(int teamId, TeamInclude include = TeamInclude.None)
        {
            IQueryable<Team> query = _context.Teams;

            if (include == TeamInclude.Riders)
            {
                query = query.Include(t => t.Riders);
            }
            else if (include == TeamInclude.Sponsors)
            {
                query = query.Include(t => t.Sponsors);
            }

            return await query.FirstOrDefaultAsync(t => t.Id == teamId);
        }
    }
}
