using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplicacion.DTOs
{
    public record SlotDto(DateTime Fecha, TimeSpan Hora, int Capacidad, int Reservados);
}
