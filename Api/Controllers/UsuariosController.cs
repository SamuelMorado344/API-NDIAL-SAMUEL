using Application.Models.Usuario;
using Application.Services;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioService _service;
        private readonly IValidator<UsuarioRequest> _validator;

        public UsuarioController(IUsuarioService service, IValidator<UsuarioRequest> validator)
        {
            _service = service;
            _validator = validator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var usuarios = await _service.GetAllAsync();
            return Ok(usuarios);
        }

        [HttpGet("{username}")]
        public async Task<IActionResult> GetByUsername(string username)
        {
            var usuario = await _service.GetByUsernameAsync(username);
            if (usuario == null) return NotFound();
            return Ok(usuario);
        }

        [HttpPost]
        public async Task<IActionResult> Insert([FromBody] UsuarioRequest dto)
        {
            var validation = await _validator.ValidateAsync(dto);
            if (!validation.IsValid)
                return BadRequest(validation.Errors);

            var result = await _service.InsertAsync(dto);
            return result > 0 ? Ok("Usuario insertado correctamente") : BadRequest("Error al insertar el usuario");
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UsuarioRequest dto)
        {
            var validation = await _validator.ValidateAsync(dto);
            if (!validation.IsValid)
                return BadRequest(validation.Errors);

            var result = await _service.UpdateAsync(dto);
            return result > 0 ? Ok("Usuario actualizado correctamente") : BadRequest("Error al actualizar el usuario");
        }

        [HttpDelete("{username}")]
        public async Task<IActionResult> Delete(string username)
        {
            var result = await _service.DeleteAsync(username);
            return result > 0 ? Ok("Usuario eliminado correctamente") : BadRequest("Error al eliminar el usuario");
        }
    }
}
