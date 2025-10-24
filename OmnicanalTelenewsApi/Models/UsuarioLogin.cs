namespace Omnicanal.Server.Models
{
    public class UsuarioLogin
    {
        public long Id { get; set; }
        public byte PerfilId { get; set; }
        public string Perfil { get; set; }
        public int RolId { get; set; }
        public string Rol { get; set; }
        public int ContratistaId { get; set; }
        public string Contratista { get; set; }
        public string Identificacion { get; set; }
        public string Nombre { get; set; }
        public string Nombres { get; set; }
        public string Password { get; set; }
        public string Extension { get; set; }
        public string Cargo { get; set; }
        public long CuidadId { get; set; }
        public string Ciudad { get; set; }
        public long AgenciaId { get; set; }
        public string AgenciaNombre { get; set; }
        public string Modulos { get; set; }
    }
}
