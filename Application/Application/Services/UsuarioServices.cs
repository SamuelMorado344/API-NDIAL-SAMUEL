using Application.Interfaces.Repositories;
using Application.Models.Usuario;
using Core.Entities;
using System.Security.Cryptography;
using System.Text;

namespace Application.Services
{
    public interface IUsuarioService
    {
        Task<IEnumerable<UsuarioResponse>> GetAllAsync();
        Task<UsuarioResponse?> GetByUsernameAsync(string username);
        Task<int> InsertAsync(UsuarioRequest dto);
        Task<int> UpdateAsync(UsuarioRequest dto);
        Task<int> DeleteAsync(string username);
    }

    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _repository;
        private const int SaltSize = 16; // 128 bits
        private const int KeySize = 32; // 256 bits
        private const int Iterations = 100000;

        public UsuarioService(IUsuarioRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<UsuarioResponse>> GetAllAsync()
        {
            var usuarios = await _repository.GetAllAsync();

            return usuarios.Select(u => new UsuarioResponse
            {
                Username = u.Username,
                Nombres = u.Nombres,
                Direccion = u.Direccion,
                Email = u.Email,
                Rol = u.Rol
            });
        }

        public async Task<UsuarioResponse?> GetByUsernameAsync(string username)
        {
            var usuario = (await GetAllAsync()).FirstOrDefault(u => u.Username == username);

            return usuario;
        }


        public async Task<int> InsertAsync(UsuarioRequest dto)
        {
            var hash = HashPassword(dto.Password);
            var usuario = new Usuario
            {
                Username = dto.Username,
                Nombres = dto.Nombres,
                Direccion = dto.Direccion,
                Email = dto.Email,
                Rol = dto.Rol,
                Password_Hash = hash
            };
            return await _repository.InsertAsync(usuario);
        }

        public async Task<int> UpdateAsync(UsuarioRequest dto)
        {
            var hash = HashPassword(dto.Password);
            var usuario = new Usuario
            {
                Username = dto.Username,
                Nombres = dto.Nombres,
                Direccion = dto.Direccion,
                Email = dto.Email,
                Rol = dto.Rol,
                Password_Hash = hash
            };
            return await _repository.UpdateAsync(usuario);
        }

        public async Task<int> DeleteAsync(string username)
        {
            return await _repository.DeleteAsync(username);
        }

        private static string HashPassword(string password)
        {
            ArgumentNullException.ThrowIfNull(password);

            using var rng = RandomNumberGenerator.Create();
            var salt = new byte[SaltSize];
            rng.GetBytes(salt);

            using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256);
            var key = pbkdf2.GetBytes(KeySize);

            var saltB64 = Convert.ToBase64String(salt);
            var keyB64 = Convert.ToBase64String(key);

            return $"{Iterations}.{saltB64}.{keyB64}";
        }

    }
}
