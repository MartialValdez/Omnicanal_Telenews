namespace Omnicanal.Server.Models
{
    public class ReplyCorreoRequest
    {
        public string CorreoId { get; set; }   // ID del correo original
        public string Respuesta { get; set; }  // Texto de la respuesta
        public List<IFormFile>? Archivos { get; set; } // Adjuntos opcionales
    }
}
