using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dominio.Entidades;
using Dominio.Interfaces;
using Infraestructura.Persistencia.Contexto;
using Microsoft.EntityFrameworkCore;

namespace Infraestructura.Persistencia.Repositorios
{
    public class CitaRepository : GenericRepository<Cita>, ICitaRepository
    {
        public CitaRepository(AppDbContext ctx) : base(ctx) { }

        public Task<bool> ExisteCitaActivaPorUsuarioYDiaAsync(int usuarioId, DateTime fecha)
            => _set.AnyAsync(c => c.UsuarioId == usuarioId && c.Fecha.Date == fecha.Date && c.Estado == "Confirmada");

        public Task<int> ContarReservasAsync(DateTime fecha, TimeSpan hora)
            => _set.CountAsync(c => c.Fecha.Date == fecha.Date && c.Hora == hora && c.Estado == "Confirmada");

        public async Task<IEnumerable<Cita>> GetByUsuarioAsync(int usuarioId)
        {
            return await _set
                .Where(c => c.UsuarioId == usuarioId)
                //.Include(c => c.Usuario)
                .OrderByDescending(c => c.Fecha)
                .ToListAsync();
        }

        public async Task<IEnumerable<Cita>> GetByFechaAsync(DateTime fecha)
        {
            return await _set
                .Where(c => c.Fecha.Date == fecha.Date && c.Estado == "Confirmada")
                .Include(c => c.Usuario) //Solo si Cita tiene relación con Usuario
                .OrderBy(c => c.Hora)
                .ToListAsync();
        }

        public async Task<IEnumerable<Cita>> GetAllWithUsuarioAsync()
        {
            return await _set
                .Include(c => c.Usuario)   //incluimos los datos del usuario
                .OrderByDescending(c => c.Fecha)
                .ToListAsync();
        }

        public async Task<Cita> ObtenerPorIdAsync(int id)
        {
            return await _set.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task ActualizarAsync(Cita cita)
        {
            _set.Update(cita);
            await _ctx.SaveChangesAsync();
        }
    }
}
