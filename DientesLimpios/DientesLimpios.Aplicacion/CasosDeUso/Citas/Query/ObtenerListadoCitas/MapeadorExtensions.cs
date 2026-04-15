using DientesLimpios.Aplicacion.CasosDeUso.Citas.Query.CasoDeUsoObtenerDetalleCitas;
using DientesLimpios.Dominio.Entitades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Aplicacion.CasosDeUso.Citas.Query.ObtenerListadoCitas
{
    public static class MapeadorExtensions
    {
        public static CitaListadoDTO ADto(this Cita cita)
        {
            var dto = new CitaListadoDTO
            {
                Id = cita.Id,
                Consultorio = cita.Consultorio!.Name,
                Paciente = cita.Paciente!.Name,
                Dentista = cita.Dentista!.Name,
                FechaInicio = cita.IntervaloDeTiempo.Inicio,
                FechaFin = cita.IntervaloDeTiempo.Fin,
                EstadoCita = cita.Estado.ToString()
            };
            return dto;
        }
    }
}
