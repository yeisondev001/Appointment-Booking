using Aplicacion.DTOs;
using Aplicacion.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Proyecto_Final.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConfigController : ControllerBase
    {
        private readonly IConfiguracionService _svc;

        public ConfigController(IConfiguracionService svc)
        {
            _svc = svc;
        }

        // Crear configuración de turnos
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ConfigDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var cfg = await _svc.CrearActualizarAsync(dto);
            return Ok(cfg);
        }

        // Generar slots automáticamente a partir de configuración
        [Authorize(Roles = "Admin")]
        [HttpPost("generar-slots")]
        public async Task<IActionResult> GenerarSlots(DateTime fecha)
        {
            await _svc.GenerarSlotsParaFechaAsync(fecha.Date);
            return Ok(new { ok = true, fecha = fecha.Date });
        }

        // Consultar configuraciones de un día
        [HttpGet]
        public async Task<IActionResult> Obtener(DateTime fecha)
            => Ok(await _svc.ObtenerPorFechaAsync(fecha.Date));

        [HttpGet("disponibles")]
        public async Task<IActionResult> ObtenerDisponibles()
        {
            var configs = await _svc.ObtenerTodasAsync();
            var result = configs.Select(c => new {
                fecha = c.Fecha.Date,
                turno = c.Turno
            });
            return Ok(result);
        }
    }
}
