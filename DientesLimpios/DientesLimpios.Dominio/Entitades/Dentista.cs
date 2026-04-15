using DientesLimpios.Dominio.Comunes;
using DientesLimpios.Dominio.Excepciones;
using DientesLimpios.Dominio.ObjetosDeValor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Dominio.Entitades
{
    public class Dentista : EntidadAuditable
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; } = null!;
        public Email Email { get; private set; } = null!;
        private Dentista() {}

        public Dentista(string nombre, Email email)
        {
            AplicarlasReglasDeNegocioEmail(email);
            AplicarlasReglasDeNegocioNombre(nombre);
            
            Id = Guid.CreateVersion7();
            Name = nombre;
            Email = email;
        }
        public void ActualizarEmailDentista(Email email)
        {
            AplicarlasReglasDeNegocioEmail(email);
            Email = email;
        }
        public void ActualizarNameDentista(string name)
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
        private void AplicarlasReglasDeNegocioEmail(Email email)
        {
            if (email is null)
            {
                throw new ExcepcionDeReglaDeNegocio($"El {nameof(email)} es obligatorio");
            }
        }
    }
}
