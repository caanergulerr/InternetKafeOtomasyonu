using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using İnternetKafeOtomasyonu.Data;
using İnternetKafeOtomasyonu.Core.Models;

namespace Galaxy.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ComputersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ComputersController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetComputers()
        {
            // Auto-Cancel Logic: Cancel reservations that are active but 5 minutes past start time
            // This assumes that if a customer arrived, 'IsActive' would have been set to false by the 'Start Reservation' action in Desktop App.
            var now = DateTime.UtcNow;
            var abandonedReservations = await _context.Reservations
                .Where(r => r.IsActive && r.StartTime < now.AddMinutes(-30))
                .ToListAsync();

            if (abandonedReservations.Any())
            {
                foreach (var res in abandonedReservations)
                {
                    res.IsActive = false;
                }
                await _context.SaveChangesAsync();
            }

            var computers = await _context.Computers
                .Include(c => c.Reservations)
                .Include(c => c.ComputerGames)
                .ThenInclude(cg => cg.Game)
                .ToListAsync();

            var activeSessions = await _context.Sessions
                .Where(s => s.IsActive)
                .ToListAsync();



            var result = computers.Select(c => {
                var activeSession = activeSessions.FirstOrDefault(s => s.ComputerId == c.Id);
                var activeReservation = c.Reservations.FirstOrDefault(r => r.IsActive && now >= r.StartTime && now < r.EndTime);

                string status = "Available";
                DateTime? busyUntil = null;

                if (c.Status == ComputerStatus.Maintenance || c.Status == ComputerStatus.Off)
                {
                    status = c.Status.ToString();
                }
                else if (activeSession != null)
                {
                    status = "Occupied";
                    busyUntil = activeSession.EndTime;
                }
                else if (activeReservation != null)
                {
                    status = "Reserved";
                    busyUntil = activeReservation.EndTime;
                }

                return new
                {
                    c.Id,
                    c.Name,
                    Status = status,
                    BusyUntil = busyUntil,
                    Specs = new { c.Cpu, c.Gpu, c.Ram, c.Monitor, c.MouseKeyboard },
                    Games = c.ComputerGames.Select(cg => cg.Game.Name).ToList(),
                    Reservations = c.Reservations
                        .Where(r => r.IsActive && r.EndTime > now)
                        .Select(r => new { r.Id, r.ComputerId, r.CustomerName, r.StartTime, r.EndTime })
                        .ToList()
                };
            });

            return Ok(result);
        }
    }
}
