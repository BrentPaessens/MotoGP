using MotoGP.API.Entities;

namespace MotoGP.API.Services
{
    public interface ICountryRepository
    {
        Task<IEnumerable<Country>> GetCountriesAsync(bool onlyWithTickets = false);

        Task<bool> CountryExistsAsync(int countryId);
    }
}
