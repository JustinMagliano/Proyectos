using DientesLimpios.Aplicacion.Utilidades.Mediador;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Aplicacion.CasosDeUso.Pacientes.Query.ObtenerDetallePacientes
{
    public class ConsultaObtenerDetallePaciente: IRequest<PacienteDetalleDTO>
    {
        public Guid Id { get; set; }
    }
}
