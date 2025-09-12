using DientesLimpios.Core.Aplicacion.Contratos.Repositorios;
using DientesLimpios.Core.Aplicacion.Utilidades.Comunes;
using DientesLimpios.Core.Aplicacion.Utilidades.Mediador;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Core.Aplicacion.CasosDeUso.Paciente.Consultas.ObtenerListadoPaciente
{
    public class CasoDeUsoObtenerListadoPacientes : IRequestHandler<ConsultaObtenerListadoPacientes, PaginadoDTO<PacienteListadoDTO>>
    {
        private readonly IRepositorioPacientes oRepositorioPacientes;

        public CasoDeUsoObtenerListadoPacientes(IRepositorioPacientes oRepositorioPacientes)
        {
            this.oRepositorioPacientes = oRepositorioPacientes;
        }
        public async Task<PaginadoDTO<PacienteListadoDTO>> Handle(ConsultaObtenerListadoPacientes request)
        {
            var pacientes = await oRepositorioPacientes.ObtenerFiltrado(request);
            var totalPacientes = await oRepositorioPacientes.ObtenerCantidadTotalRegistros();
            var pacientesDTO = pacientes.Select(paciente => paciente.ADto()).ToList();

            var paginadoDTO = new PaginadoDTO<PacienteListadoDTO>
            {
                Elementos = pacientesDTO,
                Total = totalPacientes,
            };

            return paginadoDTO;
        }
    }
}
