using log4net;
using Microsoft.IdentityModel.Tokens;
using RestApi.Controllers;
using RestApi.DTOs;
using RestApi.Extensions;
using RestApi.Interface;
using RestApi.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace RestApi.Manager
{
    public class AuthManager : IAuthManager
    {
        private readonly ILog _log = LogManager.GetLogger(typeof(AuthManager));
        private readonly IGenericRepository<User> _genericRepository;
        private readonly IConfiguration _configurations;
        public AuthManager(IGenericRepository<User> genericRepository, IConfiguration configurations )
        {
            _genericRepository = genericRepository;
            _configurations = configurations;
        }
        public async Task<string> Login(UserDTO userDTO)
        {
            try
            {
                ValidateUserModel(userDTO);
                var users = await _genericRepository.GetAllAsync(user => user.UserName.Equals(userDTO.UserName));
                if (!users.Any())
                    throw new ApplicationException("Invalid Username.");
                var user = users.First();
                if (!VerifyPasswordHash(userDTO.Password, user.PasswordHash, user.PasswordSalt))
                {
                    throw new ApplicationException("Invalid Password.");
                }
                var token = CreateToken(user, user.IsAdmin ? "Admin": "User");
                return token;
            }
            catch (Exception ex)
            {
                _log.Error($"Error in Login() : {ex.Message}", ex);
                throw;
            }
        }

        public async Task Register(UserDTO userDTO)
        {
            try
            {
                ValidateUserModel(userDTO);
                var users = await _genericRepository.GetAllAsync(user => user.UserName.Equals(userDTO.UserName));
                if (users.Any())
                    throw new ApplicationException("Username already taken.");
                CreatePasswordHash(userDTO.Password, out byte[] passwordHash, out byte[] passwordSalt);
                User newUser = new()
                {
                    UserName = userDTO.UserName,
                    PasswordHash = passwordHash,
                    PasswordSalt = passwordSalt
                };
                await _genericRepository.AddAsync(newUser);
            }
            catch (Exception ex)
            {
                _log.Error($"Error in Register() : {ex.Message}", ex);
                throw;
            }
        }

        private string CreateToken(User user, string role )
        {
            List<Claim> claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name,user.UserName),
                new Claim(ClaimTypes.Role,role)
            };
            var jwtSettings = _configurations.GetSection("JwtConfigurations");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]!));

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);
            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(double.Parse(jwtSettings["ExpirationDurationInMinutes"]!)),
                signingCredentials: credentials
                );

            var jwt = new JwtSecurityTokenHandler().WriteToken(token);

            return jwt;
        }

        private void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
        {
            using (var hmac = new HMACSHA512())
            {
                passwordSalt = hmac.Key;
                passwordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
            }
        }

        private void ValidateUserModel(UserDTO userDTO)
        {
            if (userDTO is null || !userDTO.UserName.HasContent() || !userDTO.Password.HasContent())
                throw new ApplicationException("Username and Password both are required.");

        }

        private bool VerifyPasswordHash(string password, byte[] passwordHash, byte[] passwordSalt)
        {
            using (var hmac = new HMACSHA512(passwordSalt))
            {
                var computeHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));
                return computeHash.SequenceEqual(passwordHash);
            }
        }
    }
}
