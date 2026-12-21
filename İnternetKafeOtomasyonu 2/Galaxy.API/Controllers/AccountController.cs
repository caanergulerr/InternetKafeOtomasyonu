using System.Text.RegularExpressions;
using Galaxy.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using İnternetKafeOtomasyonu.Core.Models;
using İnternetKafeOtomasyonu.Data;

namespace Galaxy.API.Controllers
{
    /// <summary>Customer account panel: sign-up, sign-in, profile, own reservations and past sessions.</summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly CustomerAuth _auth;

        public AccountController(AppDbContext db, CustomerAuth auth)
        {
            _db = db;
            _auth = auth;
        }

        [HttpPost("register")]
        [EnableRateLimiting("account")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            var name = request.Name?.Trim() ?? "";
            var username = request.Username?.Trim().ToLowerInvariant() ?? "";
            var password = request.Password ?? "";

            if (name.Length is < 2 or > 60) return BadRequest("Adını ve soyadını yaz.");
            if (!Regex.IsMatch(username, "^[a-z0-9_.]{3,20}$"))
                return BadRequest("Kullanıcı adı 3-20 karakter olmalı; yalnızca harf, rakam, nokta ve alt çizgi içerebilir.");
            if (password.Length is < 6 or > 100) return BadRequest("Şifre en az 6 karakter olmalı.");
            if (await _db.Customers.AnyAsync(c => c.Username == username)) return Conflict("Bu kullanıcı adı alınmış, başka bir tane dene.");

            var customer = new Customer { Name = name, Username = username, PhoneNumber = request.Phone?.Trim() };
            customer.Password = _auth.HashPassword(customer, password);
            _db.Customers.Add(customer);
            try
            {
                await _db.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return Conflict("Bu kullanıcı adı alınmış, başka bir tane dene.");
            }
            return Ok(new { Token = _auth.CreateToken(customer), customer.Name });
        }

        [HttpPost("login")]
        [EnableRateLimiting("account")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var username = request.Username?.Trim().ToLowerInvariant() ?? "";
            var customer = await _db.Customers.FirstOrDefaultAsync(c => c.Username == username);
            if (customer == null || !_auth.CheckPassword(customer, request.Password ?? ""))
                return Unauthorized("Kullanıcı adı veya şifre hatalı.");
            return Ok(new { Token = _auth.CreateToken(customer), customer.Name });
        }

        [HttpGet("me")]
        public async Task<IActionResult> Me()
        {
            var customer = await _auth.GetCustomerAsync(Request);
            if (customer == null) return Unauthorized("Oturumun sona erdi, yeniden giriş yap.");

            var now = DateTime.UtcNow;
            var reservations = await _db.Reservations.Include(r => r.Computer)
                .Where(r => r.CustomerId == customer.Id && r.IsActive && r.EndTime > now)
                .OrderBy(r => r.StartTime)
                .Select(r => new { r.Id, Computer = r.Computer.Name, r.StartTime, r.EndTime, CanCancel = r.StartTime > now })
                .ToListAsync();

            var sessions = await _db.Sessions.Include(s => s.Computer)
                .Where(s => s.CustomerId == customer.Id && !s.IsActive && s.EndTime != null)
                .OrderByDescending(s => s.StartTime)
                .Select(s => new { s.Id, Computer = s.Computer.Name, s.StartTime, EndTime = s.EndTime!.Value, s.TotalPrice })
                .ToListAsync();

            return Ok(new
            {
                customer.Name,
                customer.Username,
                Phone = customer.PhoneNumber,
                customer.Balance,
                SessionCount = sessions.Count,
                TotalSpent = sessions.Sum(s => s.TotalPrice),
                TotalHours = Math.Round(sessions.Sum(s => (s.EndTime - s.StartTime).TotalHours), 1),
                Reservations = reservations,
                // Session times are written by the desktop app in local time
                Sessions = sessions.Take(20),
            });
        }

        [HttpDelete("reservations/{id:int}")]
        public async Task<IActionResult> CancelReservation(int id)
        {
            var customer = await _auth.GetCustomerAsync(Request);
            if (customer == null) return Unauthorized("Oturumun sona erdi, yeniden giriş yap.");

            var reservation = await _db.Reservations.FirstOrDefaultAsync(r => r.Id == id && r.CustomerId == customer.Id && r.IsActive);
            if (reservation == null) return NotFound("Rezervasyon bulunamadı.");
            if (reservation.StartTime <= DateTime.UtcNow) return BadRequest("Başlamış bir rezervasyon iptal edilemez.");

            reservation.IsActive = false;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        public class RegisterRequest
        {
            public string? Name { get; set; }
            public string? Phone { get; set; }
            public string? Username { get; set; }
            public string? Password { get; set; }
        }

        public class LoginRequest
        {
            public string? Username { get; set; }
            public string? Password { get; set; }
        }
    }
}
