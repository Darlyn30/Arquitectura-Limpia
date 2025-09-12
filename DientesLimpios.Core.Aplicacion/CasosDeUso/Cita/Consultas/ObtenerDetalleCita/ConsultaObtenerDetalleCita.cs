using DientesLimpios.Core.Aplicacion.Utilidades.Mediador;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Core.Aplicacion.CasosDeUso.Cita.Consultas.ObtenerDetalleCita
{
    public class ConsultaObtenerDetalleCita : IRequest<CitaDetalleDTO>
    {
        public required Guid Id { get; set; }
    }
}
