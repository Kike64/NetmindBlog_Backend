using Microsoft.IdentityModel.Tokens;
using NetmindBlog.Application.DTOs;
using NetmindBlog.Application.Interfaces.Repositories;
using NetmindBlog.Application.Interfaces.Services;
using NetmindBlog.Domain.Entities;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace NetmindBlog.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _config;

        public UserService(IUserRepository userRepository, IConfiguration config)
        {
            _userRepository = userRepository;
            _config = config;
        }

        public async Task<User> RegisterAsync(UserRegisterDto dto)
        {
            // usuario ya existe
            var existing = await _userRepository.GetByUsernameAsync(dto.UserName);
            if (existing != null)
                throw new Exception("El usuario ya existe.");

            // generar salt
            var salt = GenerateSalt();
            var hash = HashPassword(dto.Password, salt);

            var user = new User
            {
                Name = dto.Name,
                LastName = dto.LastName,
                UserName = dto.UserName,
                Hash = hash,
                Salt = salt
            };

            await _userRepository.CreateAsync(user);
            return user;
        }

        public async Task<string?> LoginAsync(UserLoginDto dto)
        {
            var user = await _userRepository.GetByUsernameAsync(dto.UserName);
            if (user == null)
                throw new Exception("El usuario no existe.");

            var hash = HashPassword(dto.Password, user.Salt);
            if (!hash.SequenceEqual(user.Hash))
                throw new Exception("Contraseña incorrecta.");

            return GenerateJwt(user);
        }

        // -----------------------
        // Helpers
        // -----------------------

        private byte[] GenerateSalt()
        {
            var salt = new byte[16];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(salt);
            return salt;
        }

        private byte[] HashPassword(string password, byte[] salt)
        {
            using var sha = SHA256.Create();
            var passBytes = Encoding.UTF8.GetBytes(password);
            var combined = passBytes.Concat(salt).ToArray();
            return sha.ComputeHash(combined);
        }

        private string GenerateJwt(User user)
        {
            var key = Encoding.UTF8.GetBytes(_config["Jwt:Key"]);
            var creds = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.IdUser.ToString()),
                new Claim("username", user.UserName),
                new Claim("name", user.Name),
                new Claim("lastname", user.LastName)
            };

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(4),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
