using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Aplicacion.CasosDeUso.Dentistas.Query.ConsultaObtenerListadoDentistas
{
    public class FiltroDentistaDTO
    {
        public int Pagina { get; set; } = 1;
        public int RegistroPorPagina { get; set; } = 10;
        public string? Name { get; set; }
        public string? Email { get; set; }
    }
}
