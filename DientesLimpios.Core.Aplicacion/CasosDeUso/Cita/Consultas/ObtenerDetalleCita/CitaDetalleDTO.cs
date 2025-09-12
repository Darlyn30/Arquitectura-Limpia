using DientesLimpios.Core.Dominio.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Core.Aplicacion.CasosDeUso.Cita.Consultas.ObtenerDetalleCita
{
    public class CitaDetalleDTO
    {
        public Guid Id { get; set; }
        public Guid DentistaId { get; set; }
        public Guid PacienteId { get; set; }
        public Guid ConsultorioId { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public required string EstadoCita { get; set; }
    }
}
