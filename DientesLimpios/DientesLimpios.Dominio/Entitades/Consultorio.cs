using DientesLimpios.Dominio.Comunes;
using DientesLimpios.Dominio.Excepciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Dominio.Entitades
{
    public class Consultorio : EntidadAuditable
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; } = null!;

        private Consultorio() {}

        public Consultorio(string name)
        {
            ActualizarNombreConsultorio(name);
            Name = name;
            Id = Guid.CreateVersion7();
        }

        public void ActualizarNombreConsultorio(string name)
        {
            AplicarlasReglasDeNegocioNombre(name);
            Name = name;
        }

        private void AplicarlasReglasDeNegocioNombre(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ExcepcionDeReglaDeNegocio($"El {nameof(name)} es obligatorio");
            }
        }
    }
}

