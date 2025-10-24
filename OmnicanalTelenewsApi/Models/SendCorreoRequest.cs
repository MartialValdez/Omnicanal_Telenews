namespace Omnicanal.Server.Models
{
    public class SendCorreoRequest
    {
        public string Destinatario { get; set; }
        public string Asunto { get; set; }
        public string Cuerpo { get; set; }
        public List<IFormFile>? Archivos { get; set; }

    }
}
