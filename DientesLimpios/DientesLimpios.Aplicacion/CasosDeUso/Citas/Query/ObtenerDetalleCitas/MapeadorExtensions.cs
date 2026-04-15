using DientesLimpios.Dominio.Entitades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Aplicacion.CasosDeUso.Citas.Query.CasoDeUsoObtenerDetalleCitas
{
    public static class MapeadorExtensions
    {
        public static CitaDetalleDTO ADto(this Cita cita)
        {
            var dto = new CitaDetalleDTO
            {
                Id = cita.Id,
                Consultorio = cita.Consultorio!.Name,
                Paciente = cita.Paciente!.Name,
                Dentista = cita.Dentista!.Name,
                FechaInicio= cita.IntervaloDeTiempo.Inicio,
                FechaFin = cita.IntervaloDeTiempo.Fin,
                EstadoCita = cita.Estado.ToString()
            };
            return dto;
        }
    }
}
