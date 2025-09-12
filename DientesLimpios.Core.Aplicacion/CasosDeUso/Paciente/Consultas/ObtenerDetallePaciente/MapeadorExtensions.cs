using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Core.Aplicacion.CasosDeUso.Paciente.Consultas.ObtenerDetallePaciente
{
    public static class MapeadorExtensions
    {
        public static PacienteDetalleDTO ADto(this Dominio.Entidades.Paciente paciente)
        {
            var dto = new PacienteDetalleDTO
            {
                Id = paciente.Id,
                Nombre = paciente.Nombre,
                Email = paciente.Email.Valor
            };

            return dto;
        }
    }
}
