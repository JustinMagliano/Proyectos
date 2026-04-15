using DientesLimpios.Aplicacion.CasosDeUso.Consultorios.Query.ObtenerDetalleConsultorios;
using DientesLimpios.Dominio.Entitades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Aplicacion.CasosDeUso.Consultorios.Query.ObtenerListadoConsultorios
{
    public static class MapeadorExtensions
    {
        public static ConsultorioListadoDTO ADto(this Consultorio consultorio)
        {
            var dto = new ConsultorioListadoDTO() { Id = consultorio.Id, Name = consultorio.Name };
            return dto;
        }
    }
}
