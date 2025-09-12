using DientesLimpios.Core.Aplicacion.Utilidades.Comunes;
using DientesLimpios.Core.Aplicacion.Utilidades.Mediador;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Core.Aplicacion.CasosDeUso.Paciente.Consultas.ObtenerListadoPaciente
{
    public class ConsultaObtenerListadoPacientes : FiltroPacienteDTO, IRequest<PaginadoDTO<PacienteListadoDTO>>
    {
    }
}
