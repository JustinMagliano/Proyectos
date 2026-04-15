using DientesLimpios.Aplicacion.CasosDeUso.Consultorios.Query.ObtenerListadoConsultorios;
using DientesLimpios.Dominio.Entitades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Aplicacion.CasosDeUso.Pacientes.Query.ObtenerListadoPacientes
{
    public static class MapeadorExtensions
    {
        public static PacienteListadoDTO ADto(this Paciente paciente)
        {
            var dto = new PacienteListadoDTO() { Id = paciente.Id, Name = paciente.Name, Email = paciente.Email.Valor };
            return dto;
        }
    }
}
