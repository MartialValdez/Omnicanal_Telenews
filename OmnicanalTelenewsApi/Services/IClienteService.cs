using Omnicanal.Server.Models;

namespace Omnicanal.Server.Services
{
    public interface IClienteService
    {
        // 🔹 Este método debe ser público (por defecto en interfaz)
        Task<DatosClienteResponse> BuscarPorCorreoAsync(string correo);
    }
}
