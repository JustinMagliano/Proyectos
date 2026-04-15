using DientesLimpios.API.DTOs.Citas;
using DientesLimpios.Aplicacion.CasosDeUso.Citas.Command.CancelarCita;
using DientesLimpios.Aplicacion.CasosDeUso.Citas.Command.CasoDeUsoCrearCitas;
using DientesLimpios.Aplicacion.CasosDeUso.Citas.Command.CompletarCita;
using DientesLimpios.Aplicacion.CasosDeUso.Citas.Query.CasoDeUsoObtenerDetalleCitas;
using DientesLimpios.Aplicacion.CasosDeUso.Citas.Query.ObtenerListadoCitas;
using DientesLimpios.Aplicacion.Utilidades.Mediador;
using Microsoft.AspNetCore.Mvc;

namespace DientesLimpios.API.Controllers
{
    [ApiController]
    [Route("api/citas")]
    public class CitasController : Controller
    {
        private readonly IMediator mediator;

        public CitasController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<List<CitaListadoDTO>>> Get(
            [FromQuery] ConsultaObtenerListadoCita consulta)
        {
            var resultado = await mediator.Send(consulta);
            return resultado;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CitaDetalleDTO>> Get(Guid id)
        {
            var consulta = new ConsultaObtenerDetalleCita { Id = id };
            var resultado = await mediator.Send(consulta);
            return resultado;
        }

        [HttpPost]
        public async Task<IActionResult> Post(CrearCitaDTO crearCitaDTO)
        {
            var comando = new ComandoCrearCita { ConsultorioId = crearCitaDTO.ConsultorioId, DentistaId = crearCitaDTO.DentistaId, PacienteId = crearCitaDTO.PacienteId, FechaInicio = crearCitaDTO.FechaInicio, FechaFin = crearCitaDTO.FechaFin };
            await mediator.Send(comando);
            return Ok();
        }

        [HttpPost("{id}/completar")]
        public async Task<IActionResult> Completar(Guid id)
        {
            var comando = new ComandoCompletarCita { Id = id };
            await mediator.Send(comando);
            return Ok();
        }

        [HttpPost("{id}/cancelar")]
        public async Task<IActionResult> Cancelar(Guid id)
        {
            var comando = new ComandoCancelarCita { Id = id };
            await mediator.Send(comando);
            return Ok();
        }
    }
}
