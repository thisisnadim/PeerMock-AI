using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using PeerMock.BLL.DTOs.Auth;
using PeerMock.BLL.Interfaces;
using PeerMock.DAL.Interfaces;
using PeerMock.DAL.Models;

namespace PeerMock.BLL.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _repo;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;
        private readonly IPasswordHasher<User> _passwordHasher;

        public AuthService(IUserRepository repo,
            IMapper mapper,
            IConfiguration configuration,
            IPasswordHasher<User> passwordHasher)
        {
            _repo = repo;
            _mapper = mapper;
            _configuration = configuration;
            _passwordHasher = passwordHasher;
        }

        public async Task<RegisterResponseDto> RegisterAsync(
            RegisterDto dto, CancellationToken ct)
        {
            string email = dto.Email.Trim().ToLowerInvariant();

            bool exists = await _repo.EmailExistsAsync(email, ct);

            if (exists)
            {
                throw new DuplicateEmailException();
            }

            var user = new User
            {
                Email = email,
                Role = "Candidate",
                CompanyId = null
            };

            user.PasswordHash = _passwordHasher.HashPassword(
                user, dto.Password);

            var profile = new UserProfile
            {
                UserId = user.Id,
                DisplayName = dto.DisplayName.Trim()
            };

            var wallet = new Wallet
            {
                UserId = user.Id
            };

            await _repo.CreateUserAsync(user, profile, wallet, ct);

            return _mapper.Map<RegisterResponseDto>(user);
        }

        public async Task<LoginResponseDto> LoginAsync(
            LoginDto dto, CancellationToken ct)
        {
            string email = dto.Email.Trim().ToLowerInvariant();

            var user = await _repo.GetUserByEmailAsync(email, ct);

            if (user == null)
            {
                throw new UnauthorizedAccessException(
                    "Invalid email or password");
            }

            var result = _passwordHasher.VerifyHashedPassword(
                user, user.PasswordHash, dto.Password);

            if (result == PasswordVerificationResult.Failed)
            {
                throw new UnauthorizedAccessException(
                    "Invalid email or password");
            }

            ct.ThrowIfCancellationRequested();

            return GenerateToken(user);
        }

        private LoginResponseDto GenerateToken(User user)
        {
            var key = _configuration["Jwt:Key"];
            var issuer = _configuration["Jwt:Issuer"];
            var audience = _configuration["Jwt:Audience"];

            if (string.IsNullOrWhiteSpace(key) ||
                Encoding.UTF8.GetByteCount(key) < 32)
            {
                throw new InvalidOperationException(
                    "A valid JWT signing key is required.");
            }

            if (string.IsNullOrWhiteSpace(issuer) ||
                string.IsNullOrWhiteSpace(audience))
            {
                throw new InvalidOperationException(
                    "JWT issuer and audience are required.");
            }

            if (!int.TryParse(
                _configuration["Jwt:ExpirationMinutes"],
                out int expirationMinutes) || expirationMinutes <= 0)
            {
                throw new InvalidOperationException(
                    "Invalid JWT expiration time.");
            }

            var securityKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(key));

            var credentials = new SigningCredentials(
                securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub,
                    user.Id.ToString()),

                new Claim("role", user.Role)
            };

            var expiresAtUtc = DateTimeOffset.FromUnixTimeSeconds(
                DateTimeOffset.UtcNow.AddMinutes(expirationMinutes)
                    .ToUnixTimeSeconds());

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: expiresAtUtc.UtcDateTime,
                signingCredentials: credentials
            );

            var tokenHandler = new JwtSecurityTokenHandler();

            return new LoginResponseDto
            {
                AccessToken = tokenHandler.WriteToken(token),
                ExpiresAtUtc = expiresAtUtc
            };
        }
    }

    public class DuplicateEmailException : Exception
    {
        public DuplicateEmailException()
            : base("Email already exists")
        {
        }
    }
}
