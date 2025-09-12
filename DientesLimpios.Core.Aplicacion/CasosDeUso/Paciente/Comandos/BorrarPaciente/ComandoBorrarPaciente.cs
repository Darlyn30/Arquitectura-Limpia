using DientesLimpios.Core.Aplicacion.Utilidades.Mediador;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Core.Aplicacion.CasosDeUso.Paciente.Comandos.BorrarPaciente
{
    public class ComandoBorrarPaciente : IRequest
    {
        public required Guid Id { get; set; }
    }
}
