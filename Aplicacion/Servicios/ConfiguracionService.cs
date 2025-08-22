using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Aplicacion.DTOs;
using Aplicacion.Interfaces;
using Dominio.Entidades;
using Dominio.Interfaces;

namespace Aplicacion.Servicios
{
    public class ConfiguracionService : IConfiguracionService
    {
        private readonly IConfiguracionRepository _configRepo;
        private readonly ISlotRepository _slotRepo;
        private readonly IAppLogger _logger;

        public ConfiguracionService(IConfiguracionRepository configRepo, ISlotRepository slotRepo, IAppLogger logger)
        {
            _configRepo = configRepo;
            _slotRepo = slotRepo;
            _logger = logger;
        }

        public async Task<Configuracion> CrearActualizarAsync(ConfigDto dto)
        {
            var config = new Configuracion
            {
                Fecha = dto.Fecha.Date,
                Turno = dto.Turno,
                HoraInicio = dto.HoraInicio,
                HoraFin = dto.HoraFin,
                DuracionMinutos = dto.DuracionMinutos,
                Estaciones = dto.Estaciones
            };
            await _configRepo.AddAsync(config);
            await _configRepo.SaveChangesAsync();
            _logger.Info($"Configuración creada para {config.Fecha:yyyy-MM-dd} turno {config.Turno}");
            return config;
        }

        public async Task<IEnumerable<Configuracion>> ObtenerPorFechaAsync(DateTime fecha)
            => await _configRepo.GetByFechaAsync(fecha.Date);

        public async Task GenerarSlotsParaFechaAsync(DateTime fecha)
        {
            var configs = await _configRepo.GetByFechaAsync(fecha.Date);
            foreach (var cfg in configs)
            {
                var t = cfg.HoraInicio;
                while (t < cfg.HoraFin)
                {
                    var existente = await _slotRepo.GetByFechaHoraAsync(cfg.Fecha.Date, t);
                    if (existente == null)
                    {
                        await _slotRepo.AddAsync(new Slot
                        {
                            Fecha = cfg.Fecha.Date,
                            Hora = t,
                            Capacidad = cfg.Estaciones,
                            Reservados = 0
                        });
                    }
                    t = t.Add(TimeSpan.FromMinutes(cfg.DuracionMinutos));
                }
            }
            await _slotRepo.SaveChangesAsync();
            _logger.Info($"Slots generados para {fecha:yyyy-MM-dd}");
        }

        public async Task<IEnumerable<Configuracion>> ObtenerTodasAsync()
        {
            return await _configRepo.GetAllAsync();
        }
    }
}
