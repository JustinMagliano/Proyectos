using DientesLimpios.API.DTOs.Dentista;
using DientesLimpios.API.Utilidades;
using DientesLimpios.Aplicacion.CasosDeUso.Dentistas.Command.ActualizarDentista;
using DientesLimpios.Aplicacion.CasosDeUso.Dentistas.Command.BorrarDentista;
using DientesLimpios.Aplicacion.CasosDeUso.Dentistas.Command.CrearDentista;
using DientesLimpios.Aplicacion.CasosDeUso.Dentistas.Query.ConsultaObtenerdetalleDentistas;
using DientesLimpios.Aplicacion.CasosDeUso.Dentistas.Query.ConsultaObtenerListadoDentistas;
using DientesLimpios.Aplicacion.CasosDeUso.Pacientes.Query.ObtenerListadoPacientes;
using DientesLimpios.Aplicacion.Utilidades.Mediador;
using Microsoft.AspNetCore.Mvc;

namespace DientesLimpios.API.Controllers
{
    [ApiController]
    [Route("api/dentistas")]
    public class DentistaController: Controller
    {
        private readonly IMediator mediator;

        public DentistaController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<List<DentistaListadoDTO>>> Get(
            [FromQuery] ConsultaObtenerListadoDentista consulta)
        {
            var respuesta = await mediator.Send(consulta);
            HttpContext.InsertarPaginacionEnCabecera(respuesta.Total);
            return respuesta.Elementos;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DentistaDetalleDTO>> Get(Guid id)
        {
            var consulta= new ConsultaObtenerDetalleDentista { Id = id };
            var respuesta = await mediator.Send(consulta);
            return respuesta;
        }

        [HttpPost]
        public async Task<IActionResult> Post(CrearDentistaDTO crearDentistaDTO)
        {
            var comando = new ComandoCrearDentista { Nombre = crearDentistaDTO.Name, Email = crearDentistaDTO.Email };
            await mediator.Send(comando);
            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(Guid id,ActualizarDentistaDTO actualizarDentistaDTO)
        {
            var comando = new ComandoActualizarDentista {Id = id ,Email = actualizarDentistaDTO.Email, Name = actualizarDentistaDTO.Name };
            await mediator.Send(comando);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var comando = new ComandoBorrarDentista {Id = id};
            await mediator.Send(comando);
            return Ok();
        }


    }
}
