using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aplicacion.DTOs;
using Aplicacion.Interfaces;
using Dominio.Entidades;
using Dominio.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Aplicacion.Servicios
{
    public class ReservationService : IReservationService
    {
        private readonly ICitaRepository _citaRepo;
        private readonly ISlotRepository _slotRepo;
        private readonly IAppLogger _logger;

        public ReservationService(ICitaRepository citaRepo, ISlotRepository slotRepo, IAppLogger logger)
        {
            _citaRepo = citaRepo;
            _slotRepo = slotRepo;
            _logger = logger;
        }

        public async Task<Cita> ReservarAsync(int usuarioId, ReservaRequestDto dto)
        {
            var fecha = dto.Fecha.Date;

            // regla: una cita activa por día
            if (await _citaRepo.ExisteCitaActivaPorUsuarioYDiaAsync(usuarioId, fecha))
                throw new InvalidOperationException("Ya tienes una cita activa para ese día.");

            var slot = await _slotRepo.GetByFechaHoraAsync(fecha, dto.Hora);
            if (slot == null) throw new InvalidOperationException("Horario no disponible.");

            // Control de concurrencia optimista con reintentos
            for (int intento = 0; intento < 3; intento++)
            {
                if (slot.Reservados >= slot.Capacidad)
                    throw new InvalidOperationException("Horario lleno.");

                slot.Reservados += 1;
                try
                {
                    _slotRepo.Update(slot);
                    await _slotRepo.SaveChangesAsync();

                    var cita = new Cita
                    {
                        UsuarioId = usuarioId,
                        Fecha = fecha,
                        Hora = dto.Hora,
                        Estado = "Confirmada"
                    };
                    await _citaRepo.AddAsync(cita);
                    await _citaRepo.SaveChangesAsync();

                    _logger.Info($"Usuario {usuarioId} reservó cita para {cita.Fecha:yyyy-MM-dd} {cita.Hora}");

                    return cita;
                }
                catch (DbUpdateConcurrencyException)
                {
                    // recargar y reintentar
                    var fresh = await _slotRepo.GetByFechaHoraAsync(fecha, dto.Hora);
                    if (fresh == null) throw new InvalidOperationException("Horario no disponible.");
                    slot = fresh;
                }
            }
            throw new InvalidOperationException("No se pudo reservar por concurrencia. Intente de nuevo.");
        }

        public async Task<IEnumerable<SlotDto>> ObtenerSlotsDisponiblesAsync(DateTime fecha)
        {
            var slots = await _slotRepo.GetByFechaAsync(fecha.Date);
            return slots.Select(s => new SlotDto(s.Fecha, s.Hora, s.Capacidad, s.Reservados));
        }

        //Implementación real
        public async Task<IEnumerable<Cita>> ObtenerReservasUsuarioAsync(int usuarioId)
        {
            return await _citaRepo.GetByUsuarioAsync(usuarioId);
        }

        public async Task<IEnumerable<Cita>> ObtenerReservasPorFechaAsync(DateTime fecha)
        {
            return await _citaRepo.GetByFechaAsync(fecha);
        }

        public async Task<IEnumerable<Cita>> ObtenerTodasAsync()
        {
            return await _citaRepo.GetAllWithUsuarioAsync();
        }
    
    public async Task<bool> CancelarReservaAsync(int reservaId, int usuarioId, bool esAdmin)
        {
            var reserva = await _citaRepo.ObtenerPorIdAsync(reservaId);
            if (reserva == null) return false;

            // Validación: solo admin o dueño puede cancelar
            if (!esAdmin && reserva.UsuarioId != usuarioId)
                return false;

            reserva.Estado = "Cancelada";
            await _citaRepo.ActualizarAsync(reserva);

            // Liberar el slot correspondiente
            var slot = await _slotRepo.GetByFechaHoraAsync(reserva.Fecha, reserva.Hora);
            if (slot != null && slot.Reservados > 0)
            {
                slot.Reservados -= 1;
                _slotRepo.Update(slot);
                await _slotRepo.SaveChangesAsync();
            }

            return true;
        }
    }
}

