using Azure.Core;
using DientesLimpios.API.DTOs.Consultorios;
using DientesLimpios.API.DTOs.Pacientes;
using DientesLimpios.API.Utilidades;
using DientesLimpios.Aplicacion.CasosDeUso.Consultorios.Command.ActualizarConsultorio;
using DientesLimpios.Aplicacion.CasosDeUso.Consultorios.Command.BorrarConsultorio;
using DientesLimpios.Aplicacion.CasosDeUso.Consultorios.Query.ObtenerDetalleConsultorios;
using DientesLimpios.Aplicacion.CasosDeUso.Pacientes.Command.ActualizarPaciente;
using DientesLimpios.Aplicacion.CasosDeUso.Pacientes.Command.BorrarPaciente;
using DientesLimpios.Aplicacion.CasosDeUso.Pacientes.Command.CrearPaciente;
using DientesLimpios.Aplicacion.CasosDeUso.Pacientes.Query.ObtenerDetallePacientes;
using DientesLimpios.Aplicacion.CasosDeUso.Pacientes.Query.ObtenerListadoPacientes;
using DientesLimpios.Aplicacion.Utilidades.Mediador;
using Microsoft.AspNetCore.Mvc;

namespace DientesLimpios.API.Controllers
{
    [ApiController]
    [Route("api/pacientes")]
    public class PacientesController: ControllerBase
    {
        private readonly IMediator mediator;

        public PacientesController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<List<PacienteListadoDTO>>> Get(
            [FromQuery] ConsultaObtenerListadoPaciente consulta)
        {
            var respuesta = await mediator.Send(consulta);
            HttpContext.InsertarPaginacionEnCabecera(respuesta.Total);
            return respuesta.Elementos;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PacienteDetalleDTO>> Get(Guid id)
        {
            var consulta = new ConsultaObtenerDetallePaciente { Id = id };
            var respuesta = await mediator.Send(consulta);
            return respuesta;
        }

        [HttpPost]
        public async Task<IActionResult> Post(CrearPacienteDTO crearPacienteDTO)
        {
            var comando = new ComandoCrearPaciente { Nombre = crearPacienteDTO.Name, Email = crearPacienteDTO.Email, };
            await mediator.Send(comando);
            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(Guid id, ActualizarPacienteDTO actualizarPacienteDTO)
        {
            var comando = new ComandoActualizarPaciente { Id = id, Name = actualizarPacienteDTO.Name, Email = actualizarPacienteDTO.Email };
            await mediator.Send(comando);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var comando = new ComandoBorrarPaciente { Id = id };
            await mediator.Send(comando);
            return Ok();
        }
    }
}
