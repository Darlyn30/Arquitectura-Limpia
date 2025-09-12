using DientesLimpios.Core.Aplicacion.Contratos.Persistencia;
using DientesLimpios.Core.Aplicacion.Contratos.Repositorios;
using DientesLimpios.Core.Aplicacion.Excepciones;
using DientesLimpios.Core.Aplicacion.Utilidades.Mediador;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Core.Aplicacion.CasosDeUso.Paciente.Comandos.BorrarPaciente
{
    public class CasoDeUsoBorrarPaciente : IRequestHandler<ComandoBorrarPaciente>
    {
        private readonly IRepositorioPacientes oRepositorioPacientes;
        private readonly IUnidadDeTrabajo oUnidadDeTrabajo;

        public CasoDeUsoBorrarPaciente(IRepositorioPacientes oRepositorioPacientes, IUnidadDeTrabajo oUnidadDeTrabajo)
        {
            this.oRepositorioPacientes = oRepositorioPacientes;
            this.oUnidadDeTrabajo = oUnidadDeTrabajo;
        }
        public async Task Handle(ComandoBorrarPaciente request)
        {
            var comando = await oRepositorioPacientes.ObtenerPorId(request.Id);

            if (comando is null)
                throw new ExcepcionNoEncontrada();

            try
            {
                await oRepositorioPacientes.Eliminar(comando);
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
