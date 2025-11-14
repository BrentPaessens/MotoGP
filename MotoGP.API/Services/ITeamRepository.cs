using MotoGP.API.Entities;

namespace MotoGP.API.Services
{
    public enum TeamInclude
    {
        None,
        Riders,
        Sponsors
    }

    public interface ITeamRepository
    {
        Task<IEnumerable<Team>> GetTeamsAsync();

        Task<Team?> GetTeamAsync(int teamId, TeamInclude include = TeamInclude.None);
    }
}
