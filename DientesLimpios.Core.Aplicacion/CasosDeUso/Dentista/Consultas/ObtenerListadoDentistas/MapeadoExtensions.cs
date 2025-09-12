using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Core.Aplicacion.CasosDeUso.Dentista.Consultas.ObtenerListadoDentistas
{
    public static class MapeadoExtensions
    {
        public static DentistaListadoDTO ADto(this Dominio.Entidades.Dentista dentista)
        {
            var dto = new DentistaListadoDTO { Id = dentista.Id, Nombre = dentista.Nombre, Email = dentista.Email.Valor! };
            return dto;
        } 
    }
}
