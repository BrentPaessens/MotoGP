using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MotoGP.API.DBContexts;
using MotoGP.API.Seeders;

namespace MotoGP.API.Controllers
{
    [Route("api/seed")]
    [ApiController]
    public class SeedController : ControllerBase
    {

        private readonly MotoGPContext _context;
        private readonly IWebHostEnvironment _env;

        public SeedController(
            MotoGPContext context
            , IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        [HttpPost("tickets")]
        public async Task<IActionResult> SeedTickets()
        {
            // Check if the environment is not Development
            if (!_env.IsDevelopment())
            {
                return Forbid();
            }
            var seeder = new TicketSeeder(_context);
            var tickets = await seeder.GenerateTicketsAsync(1000);

            _context.Tickets.AddRange(tickets);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Tickets seeded successfully!", count = tickets.Count });
        }
    }
}
