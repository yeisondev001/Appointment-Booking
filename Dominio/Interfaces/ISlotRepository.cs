using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dominio.Entidades;

namespace Dominio.Interfaces
{
    public interface ISlotRepository : IGenericRepository<Slot>
    {
        Task<Slot?> GetByFechaHoraAsync(DateTime fecha, TimeSpan hora);
        Task<IEnumerable<Slot>> GetByFechaAsync(DateTime fecha);
    }
}
