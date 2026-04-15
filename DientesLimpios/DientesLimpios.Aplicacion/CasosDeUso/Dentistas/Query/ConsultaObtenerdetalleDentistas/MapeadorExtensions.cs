using DientesLimpios.Aplicacion.CasosDeUso.Pacientes.Query.ObtenerDetallePacientes;
using DientesLimpios.Dominio.Entitades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Aplicacion.CasosDeUso.Dentistas.Query.ConsultaObtenerdetalleDentistas
{
    public static class MapeadorExtensions
    {
        public static DentistaDetalleDTO ADto(this Dentista dentista)
        {
            var dto = new DentistaDetalleDTO() { Id = dentista.Id, Name = dentista.Name, Email = dentista.Email.Valor };
            return dto;
        }
    }
}
