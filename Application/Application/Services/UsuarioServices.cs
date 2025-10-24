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
                PasswordHash = hash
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
                PasswordHash = hash
            };
            return await _repository.UpdateAsync(usuario);
        }

        public async Task<int> DeleteAsync(string username)
        {
            return await _repository.DeleteAsync(username);
        }

        private static string HashPassword(string password)
        {
            var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }
}
