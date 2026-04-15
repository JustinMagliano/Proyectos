using DientesLimpios.Aplicacion.Utilidades.Mediador;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Aplicacion.CasosDeUso.Dentistas.Query.ConsultaObtenerdetalleDentistas
{
    public class ConsultaObtenerDetalleDentista: IRequest<DentistaDetalleDTO>
    {
        public Guid Id { get; set; }
    }
}
