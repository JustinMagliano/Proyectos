using DientesLimpios.Dominio.Excepciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Dominio.ObjetosDeValor
{
    public record Email
    {
        public string Valor { get; }

        public Email(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
            {
                throw new ExcepcionDeReglaDeNegocio($"El {nameof(valor)} es obligatorio");
            }
            if (!valor.Contains("@"))
            {
                throw new ExcepcionDeReglaDeNegocio($"El {nameof(valor)} no es valido");
            }
            Valor = valor;
        }
    }
}
