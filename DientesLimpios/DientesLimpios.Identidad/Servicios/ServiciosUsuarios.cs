using DientesLimpios.Aplicacion.Contratos.Identidad;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Identidad.Servicios
{
    public class ServiciosUsuarios : IServicioUsuarios
    {
        private readonly IHttpContextAccessor httpContext;

        public ServiciosUsuarios(IHttpContextAccessor httpContext)
        {
            this.httpContext = httpContext;
        }
        public string ObtenerUsuarioId()
        {
            return httpContext.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier)!;
        }
    }
}
