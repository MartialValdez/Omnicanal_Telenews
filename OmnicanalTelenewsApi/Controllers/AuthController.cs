using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Dapper;
using OmnicanalTelenewsApi.Models;
using OmnicanalTelenewsApi.Services;
using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Data;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly TokenService _tokenService;
    private readonly AuthService _authService;

    public AuthController(TokenService tokenService, IConfiguration configuration)
    {
        _tokenService = tokenService;
        _authService = new AuthService(configuration.GetConnectionString("TvcCrm"));
    }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        if (string.IsNullOrEmpty(request.Correo) || string.IsNullOrEmpty(request.Password))
            return BadRequest(new { message = "Correo y contraseña son requeridos" });

        var usuario = _authService.Login(request.Correo, request.Password);

        if (usuario == null)
            return Unauthorized(new { message = "Credenciales inválidas" });

        var token = _tokenService.CreateToken(usuario.Id.ToString(), usuario.Nombre);
        return Ok(new { token, usuario });
    }




}
