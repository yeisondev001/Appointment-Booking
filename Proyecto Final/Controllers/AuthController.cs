using Aplicacion.DTOs;
using Aplicacion.Interfaces;
using Infraestructura.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace Proyecto_Final.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;
        private readonly TokenService _tokenService;

        public AuthController(IAuthService auth, TokenService tokenService)
        {
            _auth = auth;
            _tokenService = tokenService;
        }

        // =========================
        // Registro
        // =========================
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegistroDto dto)
        {
            var u = await _auth.RegistrarAsync(dto);

            if (u == null)
                return BadRequest("No se pudo registrar el usuario.");

            // Generar token con rol
            var token = _tokenService.GenerateToken(u);

            return Ok(new
            {
                u.Id,
                u.Email,
                u.Nombre,
                u.Rol,
                Token = token
            });
        }

        // =========================
        //Login
        // =========================
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var u = await _auth.LoginAsync(dto);

            if (u == null)
                return Unauthorized("Credenciales inválidas");

            // Generar token con rol
            var token = _tokenService.GenerateToken(u);

            return Ok(new
            {
                u.Id,
                u.Email,
                u.Nombre,
                u.Rol,
                Token = token
            });
        }
    }
}
