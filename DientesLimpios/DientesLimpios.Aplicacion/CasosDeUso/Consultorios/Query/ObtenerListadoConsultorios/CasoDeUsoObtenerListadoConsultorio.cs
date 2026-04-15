using DientesLimpios.Aplicacion.Contratos.Repository;
using DientesLimpios.Aplicacion.Excepciones;
using DientesLimpios.Aplicacion.Utilidades.Mediador;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Aplicacion.CasosDeUso.Consultorios.Query.ObtenerListadoConsultorios
{
    public class CasoDeUsoObtenerListadoConsultorio: IRequestHandler<ConsultaObetenerListadoConsultorio,
        List<ConsultorioListadoDTO>>
    {
        private readonly IRepositorioConsultorios repositorio;

        public CasoDeUsoObtenerListadoConsultorio(IRepositorioConsultorios repositorio)
        {
            this.repositorio = repositorio;
        }
        public async Task<List<ConsultorioListadoDTO>> Handle(ConsultaObetenerListadoConsultorio request)
        {
            var consultorios = await repositorio.ObtenerTodo();
            var consultoriosDto = consultorios.Select(consultorios => consultorios.ADto()).ToList();
            return consultoriosDto;
        }
    }
}
