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
    public class RepositorioPacientes: Repositorio<Paciente>, IRepositorioPacientes
    {
        private readonly DientesLimpiosDbContext context;

        public RepositorioPacientes(DientesLimpiosDbContext context) 
        : base(context)
        {
            this.context = context;
        }

        public async Task<IEnumerable<Paciente>> ObtenerFiltrado(FiltroPacienteDTO filtro)
        {
            var queryable= context.Pacientes.AsQueryable();

            if (!string.IsNullOrEmpty(filtro.Name))
            {
                queryable = queryable.Where(x=>x.Name.Contains(filtro.Name));
            }
            if (!string.IsNullOrEmpty(filtro.Email))
            {
                queryable = queryable.Where(x => x.Email.Valor.Contains(filtro.Email));
            }

            return await queryable.OrderBy(x => x.Name)
                .Paginar(filtro.Pagina,filtro.RegistroPorPagina).ToListAsync();
        }
    }
}
