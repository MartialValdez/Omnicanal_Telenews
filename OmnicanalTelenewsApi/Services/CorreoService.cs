using Microsoft.Exchange.WebServices.Data;
using Org.BouncyCastle.Utilities;
using System.Net;
using System.Text.RegularExpressions;

namespace Omnicanal.Server.Services
{
    public class CorreoService
    {
        private readonly string _usuario = "xtrim.omnicanal@telenews.com.ec";  // ejemplo: atatez@telenews.com.ec
        private readonly string _password = "Telenews2025.";                // la clave real


        public string LimpiarHtml(string html)
        {
            if (string.IsNullOrEmpty(html))
                return string.Empty;

            // Quitar todas las etiquetas HTML
            string textoPlano = Regex.Replace(html, "<.*?>", string.Empty);

            // Quitar saltos de línea extras y espacios innecesarios
            textoPlano = Regex.Replace(textoPlano, @"\s+", " ").Trim();

            return textoPlano;
        }

        public List<object> LeerCorreos(int top = 10)
        {
            ServicePointManager.ServerCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;

            ExchangeService service = new ExchangeService(ExchangeVersion.Exchange2013_SP1)
            {
                Credentials = new WebCredentials(_usuario, _password),
                Url = new Uri("https://srv-exchange.telenews.com.ec:444/EWS/Exchange.asmx")
            };

            var lista = new List<object>();
            ItemView view = new ItemView(top);

            FindItemsResults<Item> findResults = service.FindItems(WellKnownFolderName.Inbox, view);

            if (findResults != null && findResults.Items.Count > 0)
            {
                service.LoadPropertiesForItems(findResults, PropertySet.FirstClassProperties);

                foreach (var item in findResults)
                {
                    if (item is EmailMessage email)
                    {
                        var adjuntos = new List<object>();
                        foreach (var attach in email.Attachments)
                        {
                            if (attach is FileAttachment fileAttach)
                            {
                                fileAttach.Load();
                                adjuntos.Add(new
                                {
                                    Nombre = fileAttach.Name,
                                    ContenidoBase64 = Convert.ToBase64String(fileAttach.Content),
                                    Tipo = fileAttach.ContentType
                                });
                            }
                            else if (attach is ItemAttachment itemAttach)
                            {
                                itemAttach.Load();
                                adjuntos.Add(new
                                {
                                    Nombre = itemAttach.Name,
                                    Contenido = "(Adjunto de tipo Item, no soportado por Front)",
                                    Tipo = "item"
                                });
                            }
                        }

                        var cuerpo = email.Body?.Text ?? string.Empty;

                        lista.Add(new
                        {
                            Id = email.Id.UniqueId,
                            Asunto = email.Subject,
                            De = email.From?.Address,
                            Fecha = email.DateTimeReceived,
                            MensajeCorto = cuerpo.Length > 100 ? cuerpo.Substring(0, 100) : cuerpo,
                            Cuerpo = cuerpo,
                            Adjuntos = adjuntos
                        });
                    }
                }
            }

            return lista;
        }

        private ExchangeService GetExchangeService()
        {
            ServicePointManager.ServerCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;

            var service = new ExchangeService(ExchangeVersion.Exchange2013_SP1)
            {
                Credentials = new WebCredentials(_usuario, _password),
                Url = new Uri("https://srv-exchange.telenews.com.ec:444/EWS/Exchange.asmx")
            };
            return service;
        }

        public void EnviarCorreo(string destinatario, string asunto, string cuerpo, List<(string nombre, byte[] contenido)> adjuntos = null)
        {
            var service = GetExchangeService();

            EmailMessage email = new EmailMessage(service);
            email.ToRecipients.Add(destinatario);
            email.Subject = asunto;
            email.Body = new MessageBody(BodyType.HTML, cuerpo);

            if (adjuntos != null)
            {
                foreach (var adj in adjuntos)
                {
                    email.Attachments.AddFileAttachment(adj.nombre, adj.contenido);
                }
            }

            email.SendAndSaveCopy();
        }


        public void ResponderCorreo(string correoId, string respuesta, List<(string nombre, byte[] contenido)> adjuntos = null)
        {
            var service = GetExchangeService();

            // Cargar el correo original por ID
            EmailMessage emailOriginal = EmailMessage.Bind(service, new ItemId(correoId));

            if (emailOriginal == null)
                throw new Exception("No se encontró el correo para responder.");

            // Crear la respuesta
            ResponseMessage reply = emailOriginal.CreateReply(replyAll: false);

            // Agregar el cuerpo de la respuesta (en HTML)
            reply.BodyPrefix = new MessageBody(BodyType.HTML, respuesta);

            // Enviar y guardar la copia
            EmailMessage replyMessage = reply.Save();

            // Adjuntar archivos si existen
            if (adjuntos != null)
            {
                foreach (var adj in adjuntos)
                {
                    replyMessage.Attachments.AddFileAttachment(adj.nombre, adj.contenido);
                }
            }

            replyMessage.SendAndSaveCopy();
        }




    }
}
