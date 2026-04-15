using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Aplicacion.CasosDeUso.Dentistas.Command.ActualizarDentista
{
    public class ValidadorComandoActualizarDentista: AbstractValidator<ComandoActualizarDentista>
    {
        public ValidadorComandoActualizarDentista()
        {
            RuleFor(p => p.Name)
               .NotEmpty().WithMessage("El campo {PropertyName} es requerido")
               .MaximumLength(150).WithMessage("La longitud del campo {PropertyName} debe ser menor o igual a {MaxLength}");
            RuleFor(p => p.Email)
                .NotEmpty().WithMessage("El campo {PropertyName} es requerido")
                .MaximumLength(254).WithMessage("La longitud del campo {PropertyName} debe ser menor o igual a {MaxLength}")
                .EmailAddress().WithMessage("El formato del email no es valido");
        }
    }
}
