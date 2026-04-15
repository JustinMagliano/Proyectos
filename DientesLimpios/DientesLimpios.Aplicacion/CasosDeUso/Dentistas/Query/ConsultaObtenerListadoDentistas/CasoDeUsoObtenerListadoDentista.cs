using DientesLimpios.Aplicacion.CasosDeUso.Pacientes.Query.ObtenerListadoPacientes;
using DientesLimpios.Aplicacion.Contratos.Repository;
using DientesLimpios.Aplicacion.Utilidades.Comunes;
using DientesLimpios.Aplicacion.Utilidades.Mediador;
using DientesLimpios.Dominio.Entitades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Aplicacion.CasosDeUso.Dentistas.Query.ConsultaObtenerListadoDentistas
{
    public class CasoDeUsoObtenerListadoDentista : IRequestHandler<ConsultaObtenerListadoDentista,PaginadoDTO<DentistaListadoDTO>>
    {
        private readonly IRepositorioDentistas repositorio;

        public CasoDeUsoObtenerListadoDentista(IRepositorioDentistas repositorio)
        {
            this.repositorio = repositorio;
        }

        public async Task<PaginadoDTO<DentistaListadoDTO>> Handle(ConsultaObtenerListadoDentista request)
        {
            var dentista = await repositorio.ObtenerFiltrado(request);
            var totalDentista = await repositorio.ObtenerCantidadTotalRegistros();
            var dentistaDTO = dentista.Select(dentista => dentista.ADto()).ToList();

            var paginadoDTO = new PaginadoDTO<DentistaListadoDTO> { Elementos = dentistaDTO, Total = totalDentista };

            return paginadoDTO;
        }

    }
}
