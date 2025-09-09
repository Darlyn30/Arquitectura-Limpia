using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Core.Aplicacion.CasosDeUso.Consultorio.Consultas.ObtenerDetalleConsultorio.DTO
{
    public class ConsultorioDetalleDTO
    {
        public Guid Id { get; set; }
        public required string Nombre { get; set; }
    }
}
