using DientesLimpios.Aplicacion.Contratos.Notificaciones;
using DientesLimpios.Dominio.Entitades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Aplicacion.CasosDeUso.Citas.Command.CrearCitas
{
    public static class MapeadorExtensions
    {
        public static ConfirmacionCitaCTO ADto(this Cita cita)
        {
            return new ConfirmacionCitaCTO
            {
                Id = cita.Id,
                Fecha = cita.IntervaloDeTiempo.Inicio,
                Paciente_Email = cita.Paciente!.Email.Valor,
                Paciente = cita.Paciente!.Name,
                Consultorio = cita.Consultorio!.Name,
                Dentista = cita.Dentista!.Name,
            };
        }
    }
}
