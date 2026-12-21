using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using İnternetKafeOtomasyonu.Core.Models;
using İnternetKafeOtomasyonu.Data;

namespace Galaxy.API.Services
{
    /// <summary>Customer passwords and sign-in tokens for the website's account panel.</summary>
    public class CustomerAuth
    {
        private static readonly TimeSpan TokenLifetime = TimeSpan.FromDays(7);
        private readonly ITimeLimitedDataProtector _protector;
        private readonly PasswordHasher<Customer> _hasher = new();
        private readonly AppDbContext _db;

        public CustomerAuth(IDataProtectionProvider provider, AppDbContext db)
        {
            _protector = provider.CreateProtector("Galaxy.CustomerToken.v1").ToTimeLimitedDataProtector();
            _db = db;
        }

        public string HashPassword(Customer customer, string password) => _hasher.HashPassword(customer, password);

        public bool CheckPassword(Customer customer, string password)
        {
            if (string.IsNullOrEmpty(customer.Password)) return false;
            try
            {
                return _hasher.VerifyHashedPassword(customer, customer.Password, password) != PasswordVerificationResult.Failed;
            }
            catch (FormatException)
            {
                return false; // Not a hash written by this class
            }
        }

        public string CreateToken(Customer customer) => _protector.Protect(customer.Id.ToString(), TokenLifetime);

        /// <summary>The signed-in customer from the "Authorization: Bearer" header, or null.</summary>
        public async Task<Customer?> GetCustomerAsync(HttpRequest request)
        {
            var header = request.Headers.Authorization.ToString();
            if (!header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase)) return null;
            try
            {
                var id = int.Parse(_protector.Unprotect(header["Bearer ".Length..].Trim()));
                return await _db.Customers.FindAsync(id);
            }
            catch (Exception ex) when (ex is System.Security.Cryptography.CryptographicException or FormatException)
            {
                return null; // Expired or tampered token
            }
        }
    }
}
