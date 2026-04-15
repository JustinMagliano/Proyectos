using DientesLimpios.Aplicacion.Contratos.Repository;
using DientesLimpios.Aplicacion.Utilidades.Comunes;
using DientesLimpios.Aplicacion.Utilidades.Mediador;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Aplicacion.CasosDeUso.Pacientes.Query.ObtenerListadoPacientes
{
    public class CasoDeUsoObtenerListadoPaciente : IRequestHandler<ConsultaObtenerListadoPaciente
        , PaginadoDTO<PacienteListadoDTO>>
    {
        private readonly IRepositorioPacientes repositorio;

        public CasoDeUsoObtenerListadoPaciente(IRepositorioPacientes repositorio)
        {
            this.repositorio = repositorio;
        }
        public async Task<PaginadoDTO<PacienteListadoDTO>> Handle(ConsultaObtenerListadoPaciente request)
        {
            var pacientes = await repositorio.ObtenerFiltrado(request);
            var totalPacientes = await repositorio.ObtenerCantidadTotalRegistros();
            var pacientesDTO = pacientes.Select(pacientes => pacientes.ADto()).ToList();

            var paginadoDTO = new PaginadoDTO<PacienteListadoDTO> { Elementos = pacientesDTO, Total = totalPacientes };

            return paginadoDTO;
        }
    }
}
