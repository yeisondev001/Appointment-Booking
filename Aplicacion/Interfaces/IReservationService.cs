using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aplicacion.DTOs;
using Dominio.Entidades;

namespace Aplicacion.Interfaces
{
    public interface IReservationService
    {
        Task<Cita> ReservarAsync(int usuarioId, ReservaRequestDto dto);
        Task<IEnumerable<SlotDto>> ObtenerSlotsDisponiblesAsync(DateTime fecha);
        Task<IEnumerable<Cita>> ObtenerReservasUsuarioAsync(int usuarioId);
        Task<IEnumerable<Cita>> ObtenerReservasPorFechaAsync(DateTime fecha);
        Task<IEnumerable<Cita>> ObtenerTodasAsync();

        Task<bool> CancelarReservaAsync(int reservaId, int usuarioId, bool esAdmin);

    }
}
