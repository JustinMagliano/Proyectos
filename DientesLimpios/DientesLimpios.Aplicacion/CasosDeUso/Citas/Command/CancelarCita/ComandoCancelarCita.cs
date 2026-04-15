using DientesLimpios.Aplicacion.Utilidades.Mediador;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Aplicacion.CasosDeUso.Citas.Command.CancelarCita
{
    public class ComandoCancelarCita: IRequest
    {
        public Guid Id { get; set; }
    }
}
