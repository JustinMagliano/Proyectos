
using DientesLimpios.Aplicacion.CasosDeUso.Citas.Command.EnviarRecordatorioCitas;
using DientesLimpios.Aplicacion.Utilidades.Mediador;

namespace DientesLimpios.API.Jobs
{
    public class RecordatorioCitasJob : BackgroundService
    {
        private readonly IServiceScopeFactory service;
        private readonly TimeZoneInfo zonaHorarioaArg = TimeZoneInfo.FindSystemTimeZoneById("Argentina Standard Time");

        public RecordatorioCitasJob(IServiceScopeFactory service)
        {
            this.service = service;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (stoppingToken.IsCancellationRequested)
            {
                var ahora = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, zonaHorarioaArg);
                if (ahora.Hour == 8)
                {
                    using var scope = service.CreateScope();
                    var mediador = scope.ServiceProvider.GetRequiredService<IMediator>();
                    await mediador.Send(new ComandoEnviarRecordatorioCita());
                }
            }
            await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
        }
    }
}
