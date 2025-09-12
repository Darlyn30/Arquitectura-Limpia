using DientesLimpios.Core.Aplicacion.Utilidades.Mediador;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Core.Aplicacion.CasosDeUso.Cita.Comandos.CompletarCita
{
    public class ComandoCompletarCita : IRequest
    {
        public required Guid Id { get; set; }
    }
}
