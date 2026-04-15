using DientesLimpios.Aplicacion.Contratos.Repository;
using DientesLimpios.Dominio.Entitades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Persistencia.Repositorios
{
    public class RepositorioConsultorios: Repositorio<Consultorio>, IRepositorioConsultorios
    {
        public RepositorioConsultorios(DientesLimpiosDbContext context) 
            : base(context) { }
    }
}
