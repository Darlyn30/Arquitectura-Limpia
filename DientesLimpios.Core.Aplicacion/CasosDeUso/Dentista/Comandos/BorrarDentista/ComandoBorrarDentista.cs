using DientesLimpios.Core.Aplicacion.Utilidades.Mediador;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Core.Aplicacion.CasosDeUso.Dentista.Comandos.BorrarDentista
{
    public class ComandoBorrarDentista : IRequest
    {
        public required Guid Id { get; set; }
    }
}
