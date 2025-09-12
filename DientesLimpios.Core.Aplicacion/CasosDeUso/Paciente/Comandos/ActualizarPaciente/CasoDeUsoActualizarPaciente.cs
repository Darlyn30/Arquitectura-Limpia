using DientesLimpios.Core.Aplicacion.Contratos.Persistencia;
using DientesLimpios.Core.Aplicacion.Contratos.Repositorios;
using DientesLimpios.Core.Aplicacion.Excepciones;
using DientesLimpios.Core.Aplicacion.Utilidades.Mediador;
using DientesLimpios.Core.Dominio.ObjetosDeValor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Core.Aplicacion.CasosDeUso.Paciente.Comandos.ActualizarPaciente
{
    public class CasoDeUsoActualizarPaciente : IRequestHandler<ComandoActualizarPaciente>
    {
        private readonly IRepositorioPacientes oRepositorioPacientes;
        private readonly IUnidadDeTrabajo oUnidadDeTrabajo;

        public CasoDeUsoActualizarPaciente(IRepositorioPacientes oRepositorioPacientes, IUnidadDeTrabajo oUnidadDeTrabajo)
        {
            this.oRepositorioPacientes = oRepositorioPacientes;
            this.oUnidadDeTrabajo = oUnidadDeTrabajo;
        }
        public async Task Handle(ComandoActualizarPaciente request)
        {
            var paciente = await oRepositorioPacientes.ObtenerPorId(request.Id);

            if (paciente is null)
                throw new ExcepcionNoEncontrada();

            paciente.ActualizarNombre(request.Nombre);
            var email = new Email(request.Email);
            paciente.ActualizarEmail(email);

            try
            {
                await oRepositorioPacientes.Editar(paciente);
                await oUnidadDeTrabajo.Persistir();
            }
            catch (Exception)
            {
                await oUnidadDeTrabajo.DescartarCambios();
                throw;
            }
        }
    }
}
