using Application.Models.SSH;
using Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SshController : ControllerBase
    {
        private readonly ISshService _sshService;

        public SshController(ISshService sshService)
        {
            _sshService = sshService;
        }

        [HttpPost("execute")]
        [EnableRateLimiting("Strict")]
        public async Task<IActionResult> ExecuteCommand([FromBody] SshCommandRequest request)
        {
            var result = await _sshService.ExecuteCommandAsync(request);
            return Ok(result);
        }
    }
}
