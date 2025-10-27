using Application.Interfaces.Repositories;
using Application.Models.Auth;
using Core.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;


namespace Application.Services
{
    public interface ITokenService
    {
        Task<AuthResponse> GenerateTokensAsync(AuthRequest authRequest);
        Task<AuthResponse> RefreshTokensAsync(string refreshToken);
    }


    public class TokenService : ITokenService
    {
        private readonly IConfiguration _config;
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IUsuarioRepository _repository;
        private const int SaltSize = 16; // 128 bits
        private const int KeySize = 32; // 256 bits
        private const int Iterations = 100000;

        public TokenService(
            IConfiguration config,
            IUsuarioRepository usuarioRepository)
        {
            _config = config;
            _usuarioRepository = usuarioRepository;
        }

        public async Task<AuthResponse> GenerateTokensAsync(AuthRequest authRequest)
        {
            var user = await _usuarioRepository.GetByUsernameAsync(authRequest.Username);
            if (user == null)
                throw new UnauthorizedAccessException("Usuario no encontrado.");

            var isPasswordValid = VerifyPassword(authRequest.Password, user.Password_Hash);

            if (!isPasswordValid)
                throw new UnauthorizedAccessException("Credenciales inválidas.");

            var accessToken = GenerateAccessToken(user);
            var refreshToken = GenerateRefreshToken();
            var expiration = DateTime.UtcNow.AddMinutes(15);
            await SaveTokensAsync(user.Username, accessToken, refreshToken, expiration);

            return new AuthResponse
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                Expiration = DateTime.UtcNow.AddMinutes(15)
            };
        }



        public async Task<AuthResponse> RefreshTokensAsync(string refreshToken)
        {
            var user = await _usuarioRepository.GetByRefreshTokenAsync(refreshToken);
            if (user == null || user.RefreshTokenExpiry < DateTime.UtcNow)
                throw new UnauthorizedAccessException("Refresh token inválido o expirado.");

            var newAccessToken = GenerateAccessToken(user);
            var newRefreshToken = GenerateRefreshToken();
            var expiration = DateTime.UtcNow.AddMinutes(15);

            await SaveTokensAsync(user.Username, newAccessToken, newRefreshToken, expiration);

            return new AuthResponse { AccessToken = newAccessToken, RefreshToken = newRefreshToken, Expiration = expiration };
        }


        private async Task SaveTokensAsync(string username, string accessToken, string refreshToken, DateTime expere)
        {

            await _usuarioRepository.UpdateTokenAsync(username, accessToken, refreshToken, expere);

        }

        private string GenerateAccessToken(Usuario usuario)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, usuario.Username),
                new Claim(ClaimTypes.Role, usuario.Rol ?? "User"),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(15),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private static string GenerateRefreshToken()
        {
            var randomBytes = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomBytes);
            return Convert.ToBase64String(randomBytes);
        }


        public static bool VerifyPassword(string password, string storedHash)
        {
            ArgumentNullException.ThrowIfNull(password);
            if (string.IsNullOrWhiteSpace(storedHash)) return false;

            // Expected format: iterations.salt.key
            var parts = storedHash.Split('.', 3);
            if (parts.Length != 3) return false;

            if (!int.TryParse(parts[0], out var iterations) || iterations <= 0) return false;

            byte[] salt, key;
            try
            {
                salt = Convert.FromBase64String(parts[1]);
                key = Convert.FromBase64String(parts[2]);
            }
            catch (FormatException)
            {
                return false; // base64 decode fail
            }
            catch (ArgumentNullException)
            {
                return false; // null argument to Convert.FromBase64String
            }

            // Recompute the key with the same parameters
            using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256);
            var keyToCheck = pbkdf2.GetBytes(key.Length); // use stored key length

            // Use constant-time comparison to avoid timing attacks
            return CryptographicOperations.FixedTimeEquals(keyToCheck, key);
        }
    }
}
