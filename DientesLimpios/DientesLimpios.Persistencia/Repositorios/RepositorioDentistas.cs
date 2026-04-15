using DientesLimpios.Aplicacion.CasosDeUso.Dentistas.Query.ConsultaObtenerListadoDentistas;
using DientesLimpios.Aplicacion.CasosDeUso.Pacientes.Query.ObtenerListadoPacientes;
using DientesLimpios.Aplicacion.Contratos.Repository;
using DientesLimpios.Dominio.Entitades;
using DientesLimpios.Persistencia.Utilidades;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Persistencia.Repositorios
{
    public class RepositorioDentistas: Repositorio<Dentista>, IRepositorioDentistas
    {
        private readonly DientesLimpiosDbContext context;

        public RepositorioDentistas(DientesLimpiosDbContext context): base(context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<Dentista>> ObtenerFiltrado(FiltroDentistaDTO filtro)
        {
            var queryable = context.Dentistas.AsQueryable();

            if (!string.IsNullOrEmpty(filtro.Name))
            {
                queryable = queryable.Where(x => x.Name.Contains(filtro.Name));
            }
            if (!string.IsNullOrEmpty(filtro.Email))
            {
                queryable = queryable.Where(x => x.Email.Valor.Contains(filtro.Email));
            }

            return await queryable.OrderBy(x => x.Name)
                .Paginar(filtro.Pagina, filtro.RegistroPorPagina).ToListAsync();
        }
    }
}
