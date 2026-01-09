using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using School.Application.Users.Dtos;
using School.Application.Users.Interfaces;
using School.Domain.Entities;
using Google.Apis.Auth;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using School.Application.Common.Interfaces;

namespace School.Infrastructure.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;
        private readonly IConfiguration _config;
        private readonly IEmailService _emailService;

        public UserService(IUserRepository repository, IConfiguration config, IEmailService emailService)
        {
            _repository = repository;
            _config = config;
            _emailService = emailService;
        }

        // --- CREATE USER ---
        public async Task<UserDto> CreateAsync(CreateUserDto dto)
        {
            var existingUser = await _repository.GetByEmailAsync(dto.Email);
            if (existingUser != null)
                throw new Exception("User with this email already exists");

            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                Password = HashPassword(dto.Password),
                Role = dto.Role,
                Provider = dto.Provider ?? "Local",
                ProviderId = dto.ProviderId
            };

            await _repository.AddAsync(user);

            return new UserDto
            {
                Username = user.Username,
                Email = user.Email,
                Role = user.Role,
                Provider = user.Provider
            };
        }

        // --- GET ALL USERS ---
        public async Task<List<UserDto>> GetAllAsync()
        {
            var users = await _repository.GetAllAsync();
            return users.Select(u => new UserDto
            {
                Username = u.Username,
                Email = u.Email,
                Role = u.Role,
                Provider = u.Provider,
                IsEmailVerified = u.IsEmailVerified
            }).ToList();
        }

        // --- GET BY ID ---
        public async Task<UserDto?> GetByIdAsync(int id)
        {
            var user = await _repository.GetByIdAsync(id);
            if (user == null) return null;

            return new UserDto
            {
                Username = user.Username,
                Email = user.Email,
                Role = user.Role,
                Provider = user.Provider,
                IsEmailVerified = user.IsEmailVerified
            };
        }

        // --- GET BY EMAIL ---
        public async Task<UserDto?> GetByEmailAsync(string email)
        {
            var user = await _repository.GetByEmailAsync(email);
            if (user == null) return null;

            return new UserDto
            {
                Username = user.Username,
                Email = user.Email,
                Role = user.Role,
                Provider = user.Provider,
                IsEmailVerified = user.IsEmailVerified
            };
        }

        // --- UPDATE USER ---
        public async Task<UserDto?> UpdateAsync(int id, UpdateUserDto dto)
        {
            var user = await _repository.GetByIdAsync(id);
            if (user == null) return null;

            if (!string.IsNullOrEmpty(dto.Username)) user.Username = dto.Username;
            if (!string.IsNullOrEmpty(dto.Email)) user.Email = dto.Email;
            if (!string.IsNullOrEmpty(dto.Password)) user.Password = HashPassword(dto.Password);
            if (!string.IsNullOrEmpty(dto.Role)) user.Role = dto.Role;
            if (!string.IsNullOrEmpty(dto.Provider)) user.Provider = dto.Provider;
            if (!string.IsNullOrEmpty(dto.ProviderId)) user.ProviderId = dto.ProviderId;
            if (dto.IsEmailVerified.HasValue) user.IsEmailVerified = dto.IsEmailVerified.Value;

            await _repository.UpdateAsync(user);

            return new UserDto
            {
                Username = user.Username,
                Email = user.Email,
                Role = user.Role,
                Provider = user.Provider,
                IsEmailVerified = user.IsEmailVerified
            };
        }

        // --- DELETE USER ---
        public async Task<bool> DeleteAsync(int id)
        {
            var user = await _repository.GetByIdAsync(id);
            if (user == null) return false;

            await _repository.DeleteAsync(id);
            return true;
        }

        // --- AUTHENTICATE USER (EMAIL/PASSWORD) ---
        public async Task<UserDto?> AuthenticateAsync(string email, string password)
        {
            var user = await _repository.GetByEmailAsync(email);
            if (user == null) return null;

            if (user.Password != HashPassword(password)) return null;

            return new UserDto
            {
                Username = user.Username,
                Email = user.Email,
                Role = user.Role,
                Provider = user.Provider,
                IsEmailVerified = user.IsEmailVerified
            };
        }

        // --- GOOGLE LOGIN ---
        public async Task<UserDto> AuthenticateWithGoogleAsync(string idToken)
        {
            var payload = await GoogleJsonWebSignature.ValidateAsync(idToken, new GoogleJsonWebSignature.ValidationSettings
            {
                Audience = new[] { _config["GoogleAuth:ClientId"] }
            });

            var user = await _repository.GetByEmailAsync(payload.Email);

            if (user == null)
            {
                // Create new user with Google info
                user = new User
                {
                    Username = payload.Name,
                    Email = payload.Email,
                    Role = "User",
                    Provider = "Google",
                    ProviderId = payload.Subject,
                    IsEmailVerified = true
                };
                await _repository.AddAsync(user);
            }

            return new UserDto
            {
                Username = user.Username,
                Email = user.Email,
                Role = user.Role,
                Provider = user.Provider,
                IsEmailVerified = user.IsEmailVerified
            };
        }

        // --- HASH PASSWORD ---
        private string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }
        public string GetGoogleClientId()
        {
            return _config["GoogleAuth:ClientId"] ?? "";
        }

        public async Task<string> GenerateOtpAsync(string email)
        {
            var user = await _repository.GetByEmailAsync(email);
            if (user == null)
                throw new Exception("User not found");

            // 1️⃣ Generate 6-digit OTP
            using var rng = RandomNumberGenerator.Create();
            var bytes = new byte[4];
            rng.GetBytes(bytes);
            var otp = (BitConverter.ToUInt32(bytes, 0) % 1000000).ToString("D6");

            // 2️⃣ Save OTP + expiry
            user.EmailOtp = otp;
            user.OtpExpiry = DateTime.UtcNow.AddMinutes(5);
            await _repository.UpdateAsync(user);

            // 3️⃣ SEND OTP EMAIL  ✅✅✅
            var body = $@"
        <h2>Email Verification</h2>
        <p>Your OTP code is:</p>
        <h1 style='letter-spacing:4px'>{otp}</h1>
        <p>This code will expire in 5 minutes.</p>";

            await _emailService.SendAsync(
                user.Email,
                "Your OTP Verification Code",
                body
            );

            return otp;
        }

        public async Task<bool> VerifyOtpAsync(string email, string otp)
        {
            var user = await _repository.GetByEmailAsync(email);
            if (user == null) return false;

            if (user.EmailOtp == otp && user.OtpExpiry.HasValue && user.OtpExpiry.Value > DateTime.UtcNow)
            {
                user.IsEmailVerified = true;   // Mark email verified after OTP
                user.EmailOtp = null;           // Clear OTP
                user.OtpExpiry = null;
                await _repository.UpdateAsync(user);
                return true;
            }

            return false;
        }

        
        
        
    }
}
