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
    public class SlotRepository : GenericRepository<Slot>, ISlotRepository
    {
        public SlotRepository(AppDbContext ctx) : base(ctx) { }
        public Task<Slot?> GetByFechaHoraAsync(DateTime fecha, TimeSpan hora)
            => _set.FirstOrDefaultAsync(s => s.Fecha.Date == fecha.Date && s.Hora == hora);

        public async Task<IEnumerable<Slot>> GetByFechaAsync(DateTime fecha)
            => await _set.Where(s => s.Fecha.Date == fecha.Date).OrderBy(s => s.Hora).ToListAsync();
    }
}
