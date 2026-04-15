using DientesLimpios.Aplicacion.Contratos.Repository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Persistencia.Repositorios
{
    public class Repositorio<T> : IRepositorio<T> where T : class
    {
        private readonly DientesLimpiosDbContext context;

        public Repositorio(DientesLimpiosDbContext context)
        {
            this.context = context;
        }
        public Task Actualizar(T entidad)
        {
            context.Update(entidad);
            return Task.CompletedTask;
        }

        public Task<T> Agregar(T entidad)
        {
            context.Add(entidad);
            return Task.FromResult(entidad);
        }

        public Task Borrar(T entidad)
        {
            context.Remove(entidad);
            return Task.CompletedTask;
        }

        public async Task<int> ObtenerCantidadTotalRegistros()
        {
            return await context.Set<T>().CountAsync();
        }

        public async Task<T?> ObtenerPorId(Guid Id)
        {
            return await context.Set<T>().FindAsync(Id);
        }

        public async Task<IEnumerable<T>> ObtenerTodo()
        {
            return await context.Set<T>().ToListAsync();
        }
    }
}
