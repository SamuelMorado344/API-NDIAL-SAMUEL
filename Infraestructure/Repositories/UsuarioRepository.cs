using Application.Interfaces.Repositories;
using Core.Entities;
using Dapper;
using Infraestructure;

namespace Infrastructure.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly IConnectionFactory _connectionFactory;

        public UsuarioRepository(IConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<Usuario?> GetByUsernameAsync(string username)
        {
            using var conn = _connectionFactory.CreateConnection();
            var result = await conn.QueryFirstOrDefaultAsync<Usuario>(
                "SELECT * FROM usuario WHERE username = @username",
                new { username });
            return result;
        }

        public async Task<Usuario?> GetByRefreshTokenAsync(string refreshToken)
        {
            using var conn = _connectionFactory.CreateConnection();
            var result = await conn.QueryFirstOrDefaultAsync<Usuario>(
                "SELECT * FROM usuario WHERE refresh_token = @refreshToken",
                new { refreshToken });
            return result;
        }



        public async Task<IEnumerable<Usuario>> GetAllAsync()
        {
            using var connection = _connectionFactory.CreateConnection();
            return await connection.QueryAsync<Usuario>("sp_usuario_select", commandType: System.Data.CommandType.StoredProcedure);
        }


        public async Task<int> InsertAsync(Usuario usuario)
        {
            using var connection = _connectionFactory.CreateConnection();
            return await connection.ExecuteAsync(
                "sp_usuario_insert",
                new
                {
                    usuario.Username,
                    usuario.Nombres,
                    usuario.Direccion,
                    usuario.Email,
                    usuario.Rol,
                    usuario.Password_Hash
                },
                commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<int> UpdateAsync(Usuario usuario)
        {
            using var connection = _connectionFactory.CreateConnection();
            return await connection.ExecuteAsync(
                "sp_usuario_update",
                new
                {
                    usuario.Username,
                    usuario.Nombres,
                    usuario.Direccion,
                    usuario.Email,
                    usuario.Rol,
                    usuario.Password_Hash
                },
                commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<int> DeleteAsync(string username)
        {
            using var connection = _connectionFactory.CreateConnection();
            return await connection.ExecuteAsync(
                "sp_usuario_delete",
                new { username },
                commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task UpdateTokenAsync(string username, string accessToken, string refreshToken, DateTime refreshTokenExpiry)
        {
            using var conn = _connectionFactory.CreateConnection();

            await conn.ExecuteAsync(@"
                UPDATE usuario
                SET current_token = @accessToken,
                    refresh_token = @refreshToken,
                    refresh_token_expiry = @expiry
                WHERE username = @username",
                new
                {
                    username,
                    accessToken,
                    refreshToken,
                    expiry = DateTime.UtcNow.AddDays(7)
                });
        }
    
    }
}
