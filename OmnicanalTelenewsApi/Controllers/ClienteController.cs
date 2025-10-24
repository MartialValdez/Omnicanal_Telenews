using Microsoft.AspNetCore.Mvc;
using OmnicanalTelenewsApi.Models;
using OmnicanalTelenewsApi.Services;

namespace Omnicanal.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClienteController : ControllerBase
    {
        private readonly IClienteService _clienteService;

        public ClienteController(IClienteService clienteService)
        {
            _clienteService = clienteService;
        }

        [HttpPost("buscar")]
        public async Task<IActionResult> Buscar([FromBody] BuscarCorreoRequest request)
        {
            if (string.IsNullOrWhiteSpace(request?.Correo))
                return BadRequest(new { message = "El correo es requerido" });

            var datos = await _clienteService.BuscarPorCorreoAsync(request.Correo);

            if (datos == null)
                return NotFound(new { message = "No se encontraron registros para este correo" });

            return Ok(datos);
        }
    }
}
