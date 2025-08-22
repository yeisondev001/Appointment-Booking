using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aplicacion.DTOs;
using Dominio.Entidades;

namespace Aplicacion.Interfaces
{
    public interface IConfiguracionService
    {
        Task<Configuracion> CrearActualizarAsync(ConfigDto dto);
        Task<IEnumerable<Configuracion>> ObtenerPorFechaAsync(DateTime fecha);
        Task<IEnumerable<Configuracion>> ObtenerTodasAsync();
        Task GenerarSlotsParaFechaAsync(DateTime fecha);
    }
}
