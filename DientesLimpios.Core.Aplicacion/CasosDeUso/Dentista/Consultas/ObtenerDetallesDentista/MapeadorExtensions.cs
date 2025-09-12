using DientesLimpios.Core.Aplicacion.CasosDeUso.Paciente.Consultas.ObtenerDetallePaciente;
using DientesLimpios.Core.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Core.Aplicacion.CasosDeUso.Dentista.Consultas.ObtenerDetallesDentista
{
    public static class MapeadorExtensions
    {
        public static DentistaDetalleDTO ADto (this Dominio.Entidades.Dentista dentista)
        {
            var dto = new DentistaDetalleDTO
            {
                Id = dentista.Id,
                Nombre = dentista.Nombre,
                Email = dentista.Email.Valor
            };

            return dto;
        }
    }
}
