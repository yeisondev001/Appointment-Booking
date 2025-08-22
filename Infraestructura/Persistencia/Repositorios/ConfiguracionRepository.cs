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
    public class ConfiguracionRepository : GenericRepository<Configuracion>, IConfiguracionRepository
    {
        public ConfiguracionRepository(AppDbContext ctx) : base(ctx) { }
        public async Task<IEnumerable<Configuracion>> GetByFechaAsync(DateTime fecha)
            => await _set.Where(c => c.Fecha.Date == fecha.Date).ToListAsync();
    }
}
