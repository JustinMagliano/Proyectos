using DientesLimpios.Aplicacion.Contratos.Repository.Modelos;
using DientesLimpios.Aplicacion.Utilidades.Mediador;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Aplicacion.CasosDeUso.Citas.Query.ObtenerListadoCitas
{
    public class ConsultaObtenerListadoCita: FiltroCitaDTO, IRequest<List<CitaListadoDTO>>
    {
    }
}
