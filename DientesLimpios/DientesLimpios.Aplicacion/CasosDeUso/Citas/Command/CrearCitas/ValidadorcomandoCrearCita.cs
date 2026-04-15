using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Aplicacion.CasosDeUso.Citas.Command.CasoDeUsoCrearCitas
{
    public class ValidadorcomandoCrearCita: AbstractValidator<ComandoCrearCita>
    {
        public ValidadorcomandoCrearCita()
        {
            RuleFor(x => x.FechaInicio)
                .GreaterThan(x => x.FechaFin).WithMessage("La fecha fin debe ser posterior a la fehca inicio.")
                .GreaterThan(DateTime.UtcNow).WithMessage("La fecha de inicio no puede ser anterior a la fecha actual.");
        }
    }
}
