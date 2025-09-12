using DientesLimpios.Core.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Core.Aplicacion.CasosDeUso.Cita.Consultas.ObtenerDetalleCita
{
    public static class MapeadorExtensions
    {
        public static CitaDetalleDTO ADto(this Dominio.Entidades.Cita cita)
        {
            var dto = new CitaDetalleDTO
            {
                Id = cita.Id,
                ConsultorioId = cita.ConsultorioId,
                DentistaId = cita.DentistaId,
                PacienteId = cita.PacienteId,
                EstadoCita = cita.Estado.ToString(),
            };

            return dto;
        }
    }
}
