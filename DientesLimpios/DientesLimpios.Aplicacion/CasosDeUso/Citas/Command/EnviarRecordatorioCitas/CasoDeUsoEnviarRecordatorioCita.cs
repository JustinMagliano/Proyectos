using DientesLimpios.Aplicacion.Contratos.Notificaciones;
using DientesLimpios.Aplicacion.Contratos.Repository;
using DientesLimpios.Aplicacion.Contratos.Repository.Modelos;
using DientesLimpios.Aplicacion.Utilidades.Mediador;
using DientesLimpios.Dominio.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Aplicacion.CasosDeUso.Citas.Command.EnviarRecordatorioCitas
{
    public class CasoDeUsoEnviarRecordatorioCita : IRequestHandler<ComandoEnviarRecordatorioCita>
    {
        private readonly IRepositorioCitas repositorio;
        private readonly IServicioNotificaciones servicioNotificaciones;

        public CasoDeUsoEnviarRecordatorioCita(IRepositorioCitas repositorio ,IServicioNotificaciones servicioNotificaciones)
        {
            this.repositorio = repositorio;
            this.servicioNotificaciones = servicioNotificaciones;
        }
        public async Task Handle(ComandoEnviarRecordatorioCita request)
        {
            var mañana = DateTime.UtcNow.Date.AddDays(1);
            var fechaInicio = mañana;
            var fechaFin = mañana.AddDays(1);
            var filtro = new FiltroCitaDTO { FechaInicio=fechaInicio, FechaFin=fechaFin, EstadoCita = EstadoCita.Programada};

            var citas = await repositorio.ObtenerFiltrado(filtro);
            foreach (var cita in citas)
            {
                var citaDto = cita.ADto();
                await servicioNotificaciones.EnviarRecordatorioCita(citaDto);
            }
        }
    }
}
