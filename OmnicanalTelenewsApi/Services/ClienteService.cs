using Microsoft.Data.SqlClient;
using Omnicanal.Server.Models;
using System.Data;

namespace Omnicanal.Server.Services
{
    public class ClienteService : IClienteService
    {

        private readonly string _connectionString;

        public ClienteService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("TvcCrm");
        }

        public async Task<DatosClienteResponse?> BuscarPorCorreoAsync(string correo)
        {
            DatosClienteResponse? cliente = null;

            using SqlConnection conn = new SqlConnection(_connectionString);

            using SqlCommand cmd = new SqlCommand("SP_CONSULTAR_CLIENTE_POR_CORREO", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@opcion", "BUSCAR");

            cmd.Parameters.AddWithValue("@correo", correo);

            await conn.OpenAsync();

            using SqlDataReader dr = await cmd.ExecuteReaderAsync();
            if (await dr.ReadAsync())
            {
                cliente = new DatosClienteResponse
                {
                    Id = dr.IsDBNull(dr.GetOrdinal("ID")) ? 0 : Convert.ToInt64(dr["ID"]),
                    Nombre = dr.IsDBNull(dr.GetOrdinal("NOMBRES")) ? "" : dr["NOMBRES"].ToString()!,
                    Cuenta = dr.IsDBNull(dr.GetOrdinal("CUENTA")) ? "" : dr["CUENTA"].ToString()!,
                    Telefono = dr.IsDBNull(dr.GetOrdinal("TELEFONO")) ? "" : dr["TELEFONO"].ToString()!,
                    Contrato = dr.IsDBNull(dr.GetOrdinal("CONTRATO")) ? "" : dr["CONTRATO"].ToString()!,
                    Ciudad = dr.IsDBNull(dr.GetOrdinal("CIUDAD")) ? "" : dr["CIUDAD"].ToString()!,
                    Cedula = dr.IsDBNull(dr.GetOrdinal("IDENTIFICACION")) ? "" : dr["IDENTIFICACION"].ToString()!
                };
            }

            return cliente;
        }
    }
}
