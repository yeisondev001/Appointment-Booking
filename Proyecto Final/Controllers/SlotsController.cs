using Aplicacion.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Proyecto_Final.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SlotsController : ControllerBase
    {
        private readonly IReservationService _svc;

        public SlotsController(IReservationService svc)
        {
            _svc = svc;
        }

        //Consultar horarios disponibles por fecha
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Get(DateTime fecha)
            => Ok(await _svc.ObtenerSlotsDisponiblesAsync(fecha.Date));
    }
}
