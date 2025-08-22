using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aplicacion.DTOs
{
    public record ConfigDto
    {
        public DateTime Fecha { get; init; }
        public string Turno { get; init; }
        public TimeSpan HoraInicio { get; init; }
        public TimeSpan HoraFin { get; init; }
        public int DuracionMinutos { get; init; }
        public int Estaciones { get; init; }
    }
}
