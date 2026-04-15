using DientesLimpios.Aplicacion.CasosDeUso.Consultorios.Query.ObtenerDetalleConsultorios;
using DientesLimpios.Dominio.Entitades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Aplicacion.CasosDeUso.Pacientes.Query.ObtenerDetallePacientes
{
    public static class MapeadroExtensions
    {
        public static PacienteDetalleDTO ADto(this Paciente paciente)
        {
            var dto = new PacienteDetalleDTO() { Id = paciente.Id, Name = paciente.Name, Email = paciente.Email.Valor };
            return dto;
        }
    }
}
