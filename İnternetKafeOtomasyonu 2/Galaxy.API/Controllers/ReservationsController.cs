using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using İnternetKafeOtomasyonu.Data;
using İnternetKafeOtomasyonu.Core.Models;
using Galaxy.API.Services;

namespace Galaxy.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReservationsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly CustomerAuth _auth;

        public ReservationsController(AppDbContext context, CustomerAuth auth)
        {
            _context = context;
            _auth = auth;
        }

        [HttpPost]
        public async Task<IActionResult> CreateReservation([FromBody] CreateReservationRequest request)
        {
            // Reservations are stored and compared in UTC
            request.StartTime = AsUtc(request.StartTime);
            request.EndTime = AsUtc(request.EndTime);

            // A signed-in customer's reservation is saved under their account and name
            var customer = await _auth.GetCustomerAsync(Request);
            var customerName = customer?.Name ?? request.CustomerName?.Trim();
            if (string.IsNullOrEmpty(customerName))
                return BadRequest("Rezervasyon için adını yaz.");

            if (request.StartTime >= request.EndTime)
                return BadRequest("Bitiş saati başlangıç saatinden sonra olmalıdır.");

            // Fix: Compare against UTC since Frontend sends UTC
            if (request.StartTime < DateTime.UtcNow.AddMinutes(-5))
                return BadRequest($"Geçmişe rezervasyon yapılamaz. (Server UTC: {DateTime.UtcNow:HH:mm}, İstek: {request.StartTime:HH:mm})");

            var computer = await _context.Computers
                .Include(c => c.Reservations)
                .FirstOrDefaultAsync(c => c.Id == request.ComputerId);

            if (computer == null)
                return NotFound("Bilgisayar bulunamadı.");

            // 1. Check Existing Reservations
            var reservationConflict = computer.Reservations
                .Any(r => r.IsActive && 
                          r.StartTime < request.EndTime && 
                          r.EndTime > request.StartTime);

            if (reservationConflict)
                return BadRequest("Seçilen saatlerde başka bir rezervasyon mevcut.");

            // 2. Check Active Sessions
            var activeSession = await _context.Sessions
                .FirstOrDefaultAsync(s => s.ComputerId == request.ComputerId && s.IsActive);

            if (activeSession != null)
            {
                if (activeSession.EndTime == null)
                {
                    // Open ended session - Block only immediate future (e.g., next 30 mins)
                    if (request.StartTime < DateTime.UtcNow.AddMinutes(30))
                         return BadRequest("Bilgisayarda süresiz oturum açık.");
                }
                else
                {
                    // Fixed time session. The desktop app stores session times in local time, so convert before comparing.
                    var sessionStartUtc = DateTime.SpecifyKind(activeSession.StartTime, DateTimeKind.Local).ToUniversalTime();
                    var sessionEndUtc = DateTime.SpecifyKind(activeSession.EndTime.Value, DateTimeKind.Local).ToUniversalTime();

                    if (sessionStartUtc < request.EndTime && sessionEndUtc > request.StartTime)
                         return BadRequest($"Bilgisayarda şu an aktif oturum var. (Bitiş: {activeSession.EndTime})");
                }
            }

            var reservation = new Reservation
            {
                ComputerId = request.ComputerId,
                CustomerName = customerName,
                CustomerId = customer?.Id,
                StartTime = request.StartTime,
                EndTime = request.EndTime,
                IsActive = true
            };

            _context.Reservations.Add(reservation);
            await _context.SaveChangesAsync();

            return Ok(new 
            {
                reservation.Id,
                reservation.ComputerId,
                reservation.CustomerName,
                reservation.StartTime,
                reservation.EndTime
            });
        }

        // Times sent with an offset arrive as Local; times without one are treated as UTC.
        private static DateTime AsUtc(DateTime value) =>
            value.Kind == DateTimeKind.Local ? value.ToUniversalTime() : DateTime.SpecifyKind(value, DateTimeKind.Utc);

        public class CreateReservationRequest
        {
            public int ComputerId { get; set; }
            public string? CustomerName { get; set; }
            public DateTime StartTime { get; set; }
            public DateTime EndTime { get; set; }
        }
    }
}
