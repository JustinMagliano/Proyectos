using DientesLimpios.Aplicacion.Contratos.Repository;
using DientesLimpios.Aplicacion.Contratos.Repository.Modelos;
using DientesLimpios.Dominio.Entitades;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Persistencia.Repositorios
{
    public class RepositorioCitas : Repositorio<Cita>, IRepositorioCitas
    {
        private readonly DientesLimpiosDbContext context;

        public RepositorioCitas(DientesLimpiosDbContext context) : base(context)
        {
            this.context = context;
        }

        public async Task<bool> ExisteCitaSolapada(Guid dentistaId, DateTime inicio, DateTime fin)
        {
            return await context.Citas
                .Where(x => x.DentistaId == dentistaId && x.Estado == Dominio.Enums.EstadoCita.Programada &&
                inicio < x.IntervaloDeTiempo.Fin && fin > x.IntervaloDeTiempo.Inicio
                ).AnyAsync();
        }

        public async Task<IEnumerable<Cita>> ObtenerFiltrado(FiltroCitaDTO filtro)
        {
            var queryable = context.Citas
                .Include(x => x.Paciente)
                .Include(x => x.Dentista)
                .Include(x => x.Consultorio)
                .AsQueryable();

            if (filtro.ConsultorioId is not null)
            {
                queryable = queryable.Where(x => x.ConsultorioId == filtro.ConsultorioId);
            }
            if (filtro.PacienteId is not null)
            {
                queryable = queryable.Where(x => x.PacienteId == filtro.PacienteId);
            }
            if (filtro.DentistaId is not null)
            {
                queryable = queryable.Where(x => x.DentistaId == filtro.DentistaId);
            }
            if(filtro.EstadoCita is not null)
            {
                queryable = queryable.Where(x=>x.Estado == filtro.EstadoCita);
            }

            return await queryable.Where(x => x.IntervaloDeTiempo.Inicio >= filtro.FechaInicio
            && x.IntervaloDeTiempo.Fin < filtro.FechaFin)
                .OrderBy(x=>x.IntervaloDeTiempo.Inicio).ToListAsync();
        }

        new public async Task<Cita?> ObtenerPorId(Guid id)
        {
            return await context.Citas
                .Include(x => x.Paciente)
                .Include(x => x.Dentista)
                .Include(x=> x.Consultorio)
                .FirstOrDefaultAsync(x => x.Id == id);

        }
    }
}
