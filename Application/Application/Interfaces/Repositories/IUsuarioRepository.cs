using Core.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IUsuarioRepository
    {
        Task<IEnumerable<Usuario>> GetAllAsync();
        Task<int> InsertAsync(Usuario usuario);
        Task<int> UpdateAsync(Usuario usuario);
        Task<int> DeleteAsync(string username);
        Task<Usuario?> GetByUsernameAsync(string username);
        Task<Usuario?> GetByRefreshTokenAsync(string refreshToken);
        Task UpdateTokenAsync(string username, string accessToken, string refreshToken, DateTime refreshTokenExpiry);
    }
}
