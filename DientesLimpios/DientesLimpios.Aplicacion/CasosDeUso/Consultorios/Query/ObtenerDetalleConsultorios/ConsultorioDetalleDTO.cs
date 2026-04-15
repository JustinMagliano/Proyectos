using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Aplicacion.CasosDeUso.Consultorios.Query.ObtenerDetalleConsultorios
{
    public class ConsultorioDetalleDTO
    {
        public Guid Id { get; set; }
        public required string Name { get; set; }
    }
}
