using DientesLimpios.Aplicacion.Utilidades.Comunes;
using DientesLimpios.Aplicacion.Utilidades.Mediador;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Aplicacion.CasosDeUso.Dentistas.Query.ConsultaObtenerListadoDentistas
{
    public class ConsultaObtenerListadoDentista: FiltroDentistaDTO, IRequest<PaginadoDTO<DentistaListadoDTO>>
    {
    }
}
