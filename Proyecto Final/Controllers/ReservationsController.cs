using Aplicacion.DTOs;
using Aplicacion.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Proyecto_Final.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReservationsController : ControllerBase
    {
        private readonly IReservationService _svc;

        public ReservationsController(IReservationService svc)
        {
            _svc = svc;
        }

        // ================================
        //Reservar una cita
        // ================================
        [HttpPost("{usuarioId:int}")]
        public async Task<IActionResult> Reservar(int usuarioId, [FromBody] ReservaRequestDto dto)
        {
            try
            {
                var cita = await _svc.ReservarAsync(usuarioId, dto);

                return Ok(new
                {
                    success = true,
                    message = "Cita reservada correctamente ✅",
                    cita
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    error = ex.Message
                });
            }
        }

        // ================================
        //Obtener reservas del usuario
        // ================================
        [HttpGet("mis-reservas/{usuarioId:int}")]
        public async Task<IActionResult> ObtenerMisReservas(int usuarioId)
        {
            try
            {
                var reservas = await _svc.ObtenerReservasUsuarioAsync(usuarioId);

                return Ok(new
                {
                    success = true,
                    count = reservas.Count(),
                    reservas
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    error = ex.Message
                });
            }
        }

        [HttpGet("todas")]
        public async Task<IActionResult> ObtenerTodas()
        {
            var reservas = await _svc.ObtenerTodasAsync();

            var resultado = reservas.Select(r => new
            {
                r.Id,
                UsuarioId = r.UsuarioId,
                NombreUsuario = r.Usuario?.Nombre,
                EmailUsuario = r.Usuario?.Email,
                Fecha = r.Fecha.ToString("yyyy-MM-dd"),
                Hora = r.Hora.ToString(@"hh\:mm"),
                r.Estado
            });

            return Ok(resultado);
        }

        //Reservas por fecha (Admin)
        [HttpGet("por-fecha/{fecha}")]
        public async Task<IActionResult> ObtenerPorFecha(DateTime fecha)
        {
            var reservas = await _svc.ObtenerReservasPorFechaAsync(fecha);

            var resultado = reservas.Select(r => new
            {
                r.Id,
                UsuarioId = r.UsuarioId,
                NombreUsuario = r.Usuario?.Nombre,
                EmailUsuario = r.Usuario?.Email,
                Fecha = r.Fecha.ToString("yyyy-MM-dd"),
                Hora = r.Hora.ToString(@"hh\:mm"),
                r.Estado
            });

            return Ok(resultado);
        }



        // ================================
        // Cancelar reserva (usuario o admin)
        // ================================
        [HttpPut("cancelar/{id:int}")]
        public async Task<IActionResult> CancelarReserva(int id, [FromQuery] int usuarioId, [FromQuery] bool esAdmin = false)
        {
            try
            {
                var result = await _svc.CancelarReservaAsync(id, usuarioId, esAdmin);

                if (!result)
                    return NotFound(new { success = false, message = "Reserva no encontrada o no tienes permiso ❌" });

                return Ok(new
                {
                    success = true,
                    message = "Reserva cancelada correctamente ✅"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    error = ex.Message
                });
            }
        }
    }
}
