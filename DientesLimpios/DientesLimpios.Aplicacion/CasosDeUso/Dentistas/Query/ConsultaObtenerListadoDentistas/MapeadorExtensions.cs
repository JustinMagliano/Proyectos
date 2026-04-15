using DientesLimpios.Aplicacion.CasosDeUso.Pacientes.Query.ObtenerListadoPacientes;
using DientesLimpios.Dominio.Entitades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Aplicacion.CasosDeUso.Dentistas.Query.ConsultaObtenerListadoDentistas
{
    public static class MapeadorExtensions
    {
        public static DentistaListadoDTO ADto(this Dentista dentista)
        {
            var dto = new DentistaListadoDTO() { Id = dentista.Id, Name = dentista.Name, Email = dentista.Email.Valor };
            return dto;
        }
    }
}
