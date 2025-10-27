using Application.Interfaces;
using Application.Models.Auth;
using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    /// <summary>
    /// Controlador responsable de la autenticación de usuarios.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly ITokenService _tokenService;

        public AuthController(ITokenService tokenService)
        {
            _tokenService = tokenService;
        }

        /// <summary>
        /// Genera un nuevo par de tokens (access y refresh) a partir de credenciales de usuario.
        /// </summary>
        /// <param name="request">Credenciales del usuario.</param>
        /// <returns>Access Token y Refresh Token.</returns>
        /// <response code="200">Tokens generados correctamente.</response>
        /// <response code="401">Credenciales inválidas.</response>
        [HttpPost("login")]
        [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login([FromBody] AuthRequest request)
        {
            var tokens = await _tokenService.GenerateTokensAsync(request);
            return Ok(tokens);
        }

        /// <summary>
        /// Refresca un token JWT expirado utilizando el refresh token válido.
        /// </summary>
        /// <param name="refreshTokenRequest">Token de refresco emitido previamente.</param>
        /// <returns>Nuevo par de tokens (access y refresh).</returns>
        /// <response code="200">Tokens renovados correctamente.</response>
        /// <response code="401">Refresh token inválido o expirado.</response>
        [HttpPost("refresh")]
        [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Refresh([FromBody] AuthRefreshTokenRequest refreshTokenRequest)
        {
            var tokens = await _tokenService.RefreshTokensAsync(refreshTokenRequest.RefreshToken);
            return Ok(tokens);
        }
    }
}
