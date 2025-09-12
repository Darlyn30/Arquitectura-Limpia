using DientesLimpios.Core.Aplicacion.Utilidades.Mediador;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Core.Aplicacion.CasosDeUso.Dentista.Consultas.ObtenerDetallesDentista
{
    public class ConsultaObtenerDetalleDentista : IRequest<DentistaDetalleDTO>
    {
        public Guid Id { get; set; }
    }
}
