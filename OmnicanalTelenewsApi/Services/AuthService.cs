using Microsoft.Data.SqlClient;
using Omnicanal.Server.Models;
using System.Data;
using System.Security.Cryptography;
using System.Text;

public class AuthService
{
    private readonly string _connectionString;

    public AuthService(string connectionString)
    {
        _connectionString = connectionString;
    }

    public UsuarioLogin Login(string nombre, string clave)
    {
        UsuarioLogin usuario = null;

        using SqlConnection conn = new SqlConnection(_connectionString);
        using SqlCommand cmd = new SqlCommand("SP_SEC_SIS_USUARIOS", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.AddWithValue("@opcion", "LOGIN POR USUARIO");
        cmd.Parameters.AddWithValue("@nombre", nombre);
        cmd.Parameters.AddWithValue("@clave", EncodePassword(clave));

        conn.Open();

        using SqlDataReader dr = cmd.ExecuteReader();
        if (dr.Read())
        {
            usuario = new UsuarioLogin
            {
                Id = dr.IsDBNull(dr.GetOrdinal("ID")) ? 0 : Convert.ToInt64(dr["ID"]),
                PerfilId = dr.IsDBNull(dr.GetOrdinal("PERFIL_ID")) ? (byte)0 : Convert.ToByte(dr["PERFIL_ID"]),
                Perfil = dr.IsDBNull(dr.GetOrdinal("PERFIL")) ? "" : dr["PERFIL"].ToString(),
                //RolId = dr.IsDBNull(dr.GetOrdinal("ROL_ID")) ? 0 : Convert.ToInt32(dr["ROL_ID"]),
                //Rol = dr.IsDBNull(dr.GetOrdinal("ROL")) ? "" : dr["ROL"].ToString(),
                //ContratistaId = dr.IsDBNull(dr.GetOrdinal("CONTRATISTA_ID")) ? 0 : Convert.ToInt32(dr["CONTRATISTA_ID"]),
                //Contratista = dr.IsDBNull(dr.GetOrdinal("CONTRATISTA")) ? "" : dr["CONTRATISTA"].ToString(),
                Identificacion = dr.IsDBNull(dr.GetOrdinal("IDENTIFICACION")) ? "" : dr["IDENTIFICACION"].ToString(),
                Nombre = dr.IsDBNull(dr.GetOrdinal("NOMBRE")) ? "" : dr["NOMBRE"].ToString(),
                Nombres = dr.IsDBNull(dr.GetOrdinal("NOMBRES")) ? "" : dr["NOMBRES"].ToString(),
                Password = dr.IsDBNull(dr.GetOrdinal("CLAVE")) ? "" : dr["CLAVE"].ToString(),
                Extension = dr.IsDBNull(dr.GetOrdinal("EXTENSION")) ? "" : dr["EXTENSION"].ToString(),
                Cargo = dr.IsDBNull(dr.GetOrdinal("CARGO")) ? "" : dr["CARGO"].ToString(),
                CuidadId = dr.IsDBNull(dr.GetOrdinal("CIUDAD_ID")) ? 0 : Convert.ToInt32(dr["CIUDAD_ID"]),
                Ciudad = dr.IsDBNull(dr.GetOrdinal("CIUDAD")) ? "" : dr["CIUDAD"].ToString(),
                AgenciaId = dr.IsDBNull(dr.GetOrdinal("AGENCIA_ID")) ? 0 : Convert.ToInt32(dr["AGENCIA_ID"]),
                AgenciaNombre = dr.IsDBNull(dr.GetOrdinal("AGENCIA")) ? "" : dr["AGENCIA"].ToString(),
                Modulos = dr.IsDBNull(dr.GetOrdinal("MODULOS")) ? "" : dr["MODULOS"].ToString()
            };
        }

        return usuario;
    }

    private static string EncodePassword(string originalPassword)
    {
        using SHA1 sha1 = new SHA1CryptoServiceProvider();
        byte[] inputBytes = Encoding.Unicode.GetBytes(originalPassword);
        byte[] hash = sha1.ComputeHash(inputBytes);
        return Convert.ToBase64String(hash);
    }
}
