using DientesLimpios.Aplicacion.Contratos.Persistencia;
using DientesLimpios.Aplicacion.Contratos.Repository;
using DientesLimpios.Aplicacion.Utilidades.Mediador;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Aplicacion.CasosDeUso.Citas.Query.ObtenerListadoCitas
{
    public class CasoDeUsoObtenerListadoCita : IRequestHandler<ConsultaObtenerListadoCita, List<CitaListadoDTO>>
    {
        private readonly IRepositorioCitas repositorio;

        public CasoDeUsoObtenerListadoCita(IRepositorioCitas repositorio, IUnidadDeTrabajo unidadDeTrabajo)
        {
            this.repositorio = repositorio;
        }
        public async Task<List<CitaListadoDTO>> Handle(ConsultaObtenerListadoCita request)
        {
            var citas = await repositorio.ObtenerFiltrado(request);
            var citasDto = citas.Select(citas => citas.ADto()).ToList();
            return citasDto;
        }
    }
}
