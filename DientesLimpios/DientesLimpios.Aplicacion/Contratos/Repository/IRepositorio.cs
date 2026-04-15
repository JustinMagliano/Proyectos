using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Aplicacion.Contratos.Repository
{
    public interface IRepositorio<T> where T : class
    {
        Task<T> ObtenerPorId(Guid Id);
        Task<IEnumerable<T>> ObtenerTodo();
        Task<int> ObtenerCantidadTotalRegistros();
        Task<T> Agregar(T entidad);
        Task Actualizar(T entidad);
        Task Borrar(T entidad);
    }
}
