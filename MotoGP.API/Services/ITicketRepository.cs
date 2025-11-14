using System.Net.Sockets;
using MotoGP.API.Entities;
using MotoGP.API.Services.MotoGP.API.Services;

namespace MotoGP.API.Services
{
    public interface ITicketRepository
    {
        Task<(IEnumerable<Ticket>, PaginationMetadata)> GetTicketsAsync(
            string? searchQuery,
            int? countryId,
            int? raceId,
            int pageNumber,
            int pageSize,
            bool open = false
            );

        Task<Ticket> GetTicketAsync(int ticketId);

        void AddTicket(Ticket ticket);

        Task<bool> SaveChangesAsync();

        Task LoadRaceForTicketAsync(Ticket ticket);
    }
}
