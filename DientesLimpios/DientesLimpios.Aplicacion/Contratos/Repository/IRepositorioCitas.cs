using DientesLimpios.Aplicacion.CasosDeUso.Dentistas.Query.ConsultaObtenerListadoDentistas;
using DientesLimpios.Aplicacion.Contratos.Repository.Modelos;
using DientesLimpios.Dominio.Entitades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Aplicacion.Contratos.Repository
{
    public interface IRepositorioCitas: IRepositorio<Cita>
    {
        Task<bool> ExisteCitaSolapada(Guid dentistaId, DateTime inicio, DateTime fin);
        new Task<Cita?> ObtenerPorId(Guid id);
        Task<IEnumerable<Cita>> ObtenerFiltrado(FiltroCitaDTO filtro);
    }
}
