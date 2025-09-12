using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Core.Aplicacion.CasosDeUso.Consultorio.Comandos.BorrarConsultorio
{
    public class ValidadorComandoBorrarConsultorio : AbstractValidator<ComandoBorrarConsultorio>
    {
        public ValidadorComandoBorrarConsultorio()
        {
            RuleFor(x => x.Id)
                .NotEmpty()
                .WithMessage("El Id del consultorio no puede estar vacío.");
        }
    }
}
