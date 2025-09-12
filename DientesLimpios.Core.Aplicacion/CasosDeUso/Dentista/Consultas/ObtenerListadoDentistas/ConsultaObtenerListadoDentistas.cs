using DientesLimpios.Core.Aplicacion.Utilidades.Comunes;
using DientesLimpios.Core.Aplicacion.Utilidades.Mediador;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Core.Aplicacion.CasosDeUso.Dentista.Consultas.ObtenerListadoDentistas
{
    public class ConsultaObtenerListadoDentistas : FiltroDentistaDTO, IRequest<PaginadoDTO<DentistaListadoDTO>>
    {
    }
}
