
using Microsoft.AspNetCore.Identity;
using OrderFlow.API.Interfaces;
using OrderFlow.API.Models;

namespace OrderFlow.API.Services
{
    public class PasswordService : IPasswordService
    {
        private readonly PasswordHasher<Usuario> _passwordHasher;

        public PasswordService()
        {
            _passwordHasher = new PasswordHasher<Usuario>();
        }

        public string HashPassword(string password)
        {
            return _passwordHasher.HashPassword(null!, password);
        }

        public bool VerifyPassword(string hashedPassword, string providedPassword)
        {
            var result = _passwordHasher.VerifyHashedPassword(
                null!,
                hashedPassword,
                providedPassword
            );

            return result != PasswordVerificationResult.Failed;
        }
    }
}
