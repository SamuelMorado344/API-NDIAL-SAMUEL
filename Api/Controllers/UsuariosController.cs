using Application.Models.Usuario;
using Application.Services;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    /// <summary>
    /// Controlador que administra las operaciones CRUD de usuarios.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioService _service;

        public UsuarioController(IUsuarioService service)
        {
            _service = service;
        }

        /// <summary>
        /// Obtiene la lista completa de usuarios.
        /// </summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<UsuarioResponse>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var usuarios = await _service.GetAllAsync();
            return Ok(usuarios);
        }

        /// <summary>
        /// Obtiene un usuario por su nombre de usuario.
        /// </summary>
        /// <param name="username">Nombre de usuario.</param>
        [HttpGet("{username}")]
        [ProducesResponseType(typeof(UsuarioResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetByUsername(string username)
        {
            var usuario = await _service.GetByUsernameAsync(username);
            if (usuario == null) return NotFound();
            return Ok(usuario);
        }

        /// <summary>
        /// Inserta un nuevo usuario en la base de datos.
        /// </summary>
        /// <param name="dto">Datos del usuario a crear.</param>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Insert([FromBody] UsuarioRequest dto)
        {
            var result = await _service.InsertAsync(dto);
            return result > 0 ? Ok("Usuario insertado correctamente") : BadRequest("Error al insertar el usuario");
        }

        /// <summary>
        /// Actualiza la información de un usuario existente.
        /// </summary>
        /// <param name="dto">Datos del usuario a actualizar.</param>
        [HttpPut]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Update([FromBody] UsuarioRequest dto)
        {
            var result = await _service.UpdateAsync(dto);
            return result > 0 ? Ok("Usuario actualizado correctamente") : BadRequest("Error al actualizar el usuario");
        }

        /// <summary>
        /// Elimina un usuario del sistema.
        /// </summary>
        /// <param name="username">Nombre de usuario a eliminar.</param>
        [HttpDelete("{username}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Delete(string username)
        {
            var result = await _service.DeleteAsync(username);
            return result > 0 ? Ok("Usuario eliminado correctamente") : BadRequest("Error al eliminar el usuario");
        }
    }
}
