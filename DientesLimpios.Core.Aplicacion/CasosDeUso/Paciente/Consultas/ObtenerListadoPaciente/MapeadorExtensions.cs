using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Core.Aplicacion.CasosDeUso.Paciente.Consultas.ObtenerListadoPaciente
{
    public static class MapeadorExtensions
    {
        public static PacienteListadoDTO ADto(this Dominio.Entidades.Paciente paciente)
        {
            var dto = new PacienteListadoDTO { Id = paciente.Id, Nombre = paciente.Nombre, Email = paciente.Email.Valor! };
            return dto;
        }
    }
}
