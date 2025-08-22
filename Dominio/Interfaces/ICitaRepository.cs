using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dominio.Entidades;

namespace Dominio.Interfaces
{
    public interface ICitaRepository : IGenericRepository<Cita>
    {
        Task<bool> ExisteCitaActivaPorUsuarioYDiaAsync(int usuarioId, DateTime fecha);
        Task<int> ContarReservasAsync(DateTime fecha, TimeSpan hora);
        Task<IEnumerable<Cita>> GetByUsuarioAsync(int usuarioId);
        Task<IEnumerable<Cita>> GetByFechaAsync(DateTime fecha);
        Task<IEnumerable<Cita>> GetAllWithUsuarioAsync();

        // Métodos necesarios para cancelar
        Task<Cita> ObtenerPorIdAsync(int id);
        Task ActualizarAsync(Cita cita);
    }
}
