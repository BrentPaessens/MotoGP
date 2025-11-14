using Microsoft.EntityFrameworkCore;
using MotoGP.API.DBContexts;
using MotoGP.API.Entities;

namespace MotoGP.API.Services
{
    public class CountryRepository: ICountryRepository
    {
        private readonly MotoGPContext _context;

        public CountryRepository(MotoGPContext context)
        {
            _context = context;
        }

        public async Task<bool> CountryExistsAsync(int countryId)
        {
            return await _context.Countries.AnyAsync(c => c.Id == countryId);
        }

        public async Task<IEnumerable<Country>> GetCountriesAsync(bool onlyWithTickets = false)
        {
            var collection = _context.Countries.AsQueryable();
            if (onlyWithTickets)
            {
                collection = collection.Where(c => _context.Tickets.Any(t => t.CountryId == c.Id));
            }

            return await collection.OrderBy(c => c.Name).ToListAsync();
        }
    }
}
