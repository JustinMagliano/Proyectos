using DientesLimpios.Aplicacion.CasosDeUso.Citas.Query.CasoDeUsoObtenerDetalleCitas;
using DientesLimpios.Aplicacion.Contratos.Notificaciones;
using DientesLimpios.Dominio.Entitades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Aplicacion.CasosDeUso.Citas.Command.EnviarRecordatorioCitas
{
    public static class MapeadorExtensions
    {
        public static RecordatorioCitaDTO ADto(this Cita cita)
        {
            return new RecordatorioCitaDTO
            {
                Id = cita.Id,
                Fecha = cita.IntervaloDeTiempo.Inicio,
                Paciente = cita.Paciente!.Name,
                Paciente_Email = cita.Paciente!.Email.Valor,
                Consultorio = cita.Consultorio!.Name,
                Dentista = cita.Dentista!.Name,
                
            };
        }
    }
}
