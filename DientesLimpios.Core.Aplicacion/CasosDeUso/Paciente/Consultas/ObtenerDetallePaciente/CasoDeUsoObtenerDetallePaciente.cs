using DientesLimpios.Core.Aplicacion.CasosDeUso.Paciente.Consultas.ObtenerListadoPaciente;
using DientesLimpios.Core.Aplicacion.Contratos.Repositorios;
using DientesLimpios.Core.Aplicacion.Excepciones;
using DientesLimpios.Core.Aplicacion.Utilidades.Mediador;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Core.Aplicacion.CasosDeUso.Paciente.Consultas.ObtenerDetallePaciente
{
    public class CasoDeUsoObtenerDetallePaciente : IRequestHandler<ConsultaObtenerDetallePaciente, PacienteDetalleDTO>
    {
        private readonly IRepositorioPacientes oRepositorioPacientes;

        public CasoDeUsoObtenerDetallePaciente(IRepositorioPacientes oRepositorioPacientes)
        {
            this.oRepositorioPacientes = oRepositorioPacientes;
        }

        public async Task<PacienteDetalleDTO> Handle(ConsultaObtenerDetallePaciente request)
        {
            var paciente = await oRepositorioPacientes.ObtenerPorId(request.Id);

            if (paciente is null)
                throw new ExcepcionNoEncontrada();

            return paciente.ADto();
        }
    }
}
