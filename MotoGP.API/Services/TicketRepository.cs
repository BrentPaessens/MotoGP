using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MotoGP.API.DBContexts;
using MotoGP.API.Entities;
using MotoGP.API.Services.MotoGP.API.Services;

namespace MotoGP.API.Services
{
    public class TicketRepository : ITicketRepository
    {
        private readonly MotoGPContext _context;

        public TicketRepository(MotoGPContext context)
        {
            _context = context;
        }

        public void AddTicket(Ticket ticket)
        {
            _context.Tickets.Add(ticket);
        }

        public async Task<Ticket> GetTicketAsync(int ticketId)
        {
            return await _context.Tickets.Include(t => t.Country).Include(t => t.Race).FirstOrDefaultAsync(t => t.Id == ticketId);
        }

        public async Task<(IEnumerable<Ticket>, PaginationMetadata)> GetTicketsAsync(
            string? searchQuery,
            int? countryId,
            int? raceId,
            int pageNumber,
            int pageSize,
            bool open = false
            )
        {
            searchQuery = searchQuery?.Trim();

            var collection = _context.Tickets.Include(t => t.Country).Include(t => t.Race).AsQueryable();
            
            if (!string.IsNullOrEmpty(searchQuery))
            {
                collection = collection.Where(c => c.Name.Contains(searchQuery) 
                || c.Email.Contains(searchQuery));
            }
            if (countryId != null && countryId != 0)
            {
                collection = collection.Where(c => c.CountryId == countryId);
            }
            if (raceId != null && raceId != 0)
            {
                collection = collection.Where(c => c.RaceId == raceId);
            }
            if (open)
            {
                collection = collection.Where(c => !c.Paid);
            }

            // DB call to get total amount of items
            var totalItemCount = await collection.CountAsync();
            // Construct pagination metadata
            var paginationMetadata = new PaginationMetadata(totalItemCount, pageSize, pageNumber);

            // Async call to DB
            var collectionToReturn = await collection.OrderBy(c => c.OrderDate).Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();

            // Return with paginationMetadata
            return (collectionToReturn, paginationMetadata);
        }

        public async Task<bool> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync() >= 0;
        }

        public async Task LoadRaceForTicketAsync(Ticket ticket)
        {
            await _context.Entry(ticket).Reference(t => t.Race).LoadAsync();
        }
    }
}
