using Microsoft.AspNetCore.Mvc;
using Microsoft.Exchange.WebServices.Data;
using OmnicanalTelenewsApi.Server.Models;
using OmnicanalTelenewsApi.Server.Services;

namespace Omnicanal.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CorreoController : ControllerBase
    {
        private readonly CorreoService _correoService;

        public CorreoController()
        {
            _correoService = new CorreoService();
        }

        [HttpGet("GetCorreos")]
        public IActionResult GetCorreos()
        {
            var correos = _correoService.LeerCorreos(10);
            return Ok(correos);
        }
        [HttpGet("GetAttachment/{fileName}")]
        public IActionResult GetAttachment(string fileName)
        {
            var correos = _correoService.LeerCorreos(50); // ✅ Usando el servicio


            foreach (var correo in correos)
            {
                var adjuntos = ((List<object>)correo.GetType().GetProperty("Adjuntos").GetValue(correo));
                var adj = adjuntos.FirstOrDefault(a => ((dynamic)a).Nombre == fileName);

                if (adj != null)
                {
                    var contentBase64 = ((dynamic)adj).ContenidoBase64;
                    var tipo = ((dynamic)adj).Tipo;
                    var bytes = Convert.FromBase64String(contentBase64);
                    return File(bytes, tipo, fileName);
                }
            }

            return NotFound();
        }


        [HttpPost("SendCorreo")]
        public IActionResult SendCorreo([FromForm] SendCorreoRequest request)
        {
            try
            {
                List<(string nombre, byte[] contenido)> adjuntos = new List<(string nombre, byte[] contenido)>();
                if (request.Archivos != null)
                {
                    foreach (var file in request.Archivos)
                    {
                        using var ms = new MemoryStream();
                        file.CopyTo(ms);
                        adjuntos.Add((file.FileName, ms.ToArray()));
                    }
                }

                _correoService.EnviarCorreo(request.Destinatario, request.Asunto, request.Cuerpo, adjuntos);

                return Ok(new { mensaje = "Correo enviado correctamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = ex.Message });
            }
        }



        [HttpPost("ReplyCorreo")]
        public IActionResult ReplyCorreo([FromForm] ReplyCorreoRequest request)
        {
            try
            {
                List<(string nombre, byte[] contenido)> adjuntos = new List<(string nombre, byte[] contenido)>();
                if (request.Archivos != null)
                {
                    foreach (var file in request.Archivos)
                    {
                        using var ms = new MemoryStream();
                        file.CopyTo(ms);
                        adjuntos.Add((file.FileName, ms.ToArray()));
                    }
                }

                _correoService.ResponderCorreo(request.CorreoId, request.Respuesta, adjuntos);

                return Ok(new { mensaje = "Respuesta enviada correctamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = ex.Message });
            }
        }





    }


}
