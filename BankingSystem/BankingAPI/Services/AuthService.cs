using BankingAPI.Data;
using BankingAPI.DTOs;
using BankingAPI.Helpers;
using BankingAPI.Models;

namespace BankingAPI.Services
{
    public class AuthService
    {
        private readonly BankingDbContext _db;
        private readonly JwtHelper _jwt;

        public AuthService(BankingDbContext db, JwtHelper jwt)
        {
            _db = db;
            _jwt = jwt;
        }

        // ── REGISTER ──
        public AuthResponseDto Register(RegisterDto dto)
        {
            // 1. Check if email already exists
            var exists = _db.Users
                .Any(u => u.Email == dto.Email);

            if (exists)
                return new AuthResponseDto
                {
                    Message = "Email already registered!"
                };

            // 2. Hash the password (never save plain text!)
            var hashedPassword = BCrypt.Net.BCrypt
                .HashPassword(dto.Password);

            // 3. Create new user
            var user = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                PasswordHash = hashedPassword,
                Role = "customer"
            };

            // 4. Save to MySQL
            _db.Users.Add(user);
            _db.SaveChanges();

            // 5. Generate JWT token
            var token = _jwt.GenerateToken(user);

            return new AuthResponseDto
            {
                Token = token,
                FullName = user.FullName,
                Role = user.Role,
                Message = "Registration successful!"
            };
        }

        // ── LOGIN ──
        public AuthResponseDto Login(LoginDto dto)
        {
            // 1. Find user by email
            var user = _db.Users
                .FirstOrDefault(u => u.Email == dto.Email);

            if (user == null)
                return new AuthResponseDto
                {
                    Message = "Email not found!"
                };

            // 2. Verify password with BCrypt
            var isValid = BCrypt.Net.BCrypt
                .Verify(dto.Password, user.PasswordHash);

            if (!isValid)
                return new AuthResponseDto
                {
                    Message = "Wrong password!"
                };

            // 3. Generate JWT token
            var token = _jwt.GenerateToken(user);

            return new AuthResponseDto
            {
                Token = token,
                FullName = user.FullName,
                Role = user.Role,
                Message = "Login successful!"
            };
        }
    }
}