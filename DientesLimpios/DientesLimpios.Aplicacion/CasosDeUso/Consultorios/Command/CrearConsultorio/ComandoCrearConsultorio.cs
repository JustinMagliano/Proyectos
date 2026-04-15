using DientesLimpios.Aplicacion.Utilidades.Mediador;
using Microsoft.Testing.Platform.Requests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Aplicacion.CasosDeUso.Consultorios.Command.CrearConsultorio
{
    public class ComandoCrearConsultorio: IRequest<Guid>
    {
        public required string Nombre { get; set; }
    }
}
