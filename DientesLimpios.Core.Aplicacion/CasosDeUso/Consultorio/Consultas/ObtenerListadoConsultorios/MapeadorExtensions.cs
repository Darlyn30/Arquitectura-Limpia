using DientesLimpios.Core.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Core.Aplicacion.CasosDeUso.Consultorio.Consultas.ObtenerListadoConsultorios
{
    public static class MapeadorExtensions
    {
        public static ConsultorioListadoDTO ADto(this Dominio.Entidades.Consultorio consultorio)
        {
            var dto = new ConsultorioListadoDTO
            {
                Id = consultorio.Id,
                Nombre = consultorio.Nombre
            };

            return dto;
        }
    }
}
