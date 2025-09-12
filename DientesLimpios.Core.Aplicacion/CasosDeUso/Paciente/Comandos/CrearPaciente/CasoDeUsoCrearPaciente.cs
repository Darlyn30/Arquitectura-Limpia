using DientesLimpios.Core.Aplicacion.Contratos.Persistencia;
using DientesLimpios.Core.Aplicacion.Contratos.Repositorios;
using DientesLimpios.Core.Aplicacion.Utilidades.Mediador;
using DientesLimpios.Core.Dominio.Entidades;
using DientesLimpios.Core.Dominio.ObjetosDeValor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Core.Aplicacion.CasosDeUso.Paciente.Comandos.CrearPaciente
{
    public class CasoDeUsoCrearPaciente : IRequestHandler<ComandoCrearPaciente, Guid>
    {
        private readonly IRepositorioPacientes oRepositorioPacientes;
        private readonly IUnidadDeTrabajo oUnidadDeTrabajo;

        public CasoDeUsoCrearPaciente(IRepositorioPacientes oRepositorioPacientes, IUnidadDeTrabajo oUnidadDeTrabajo)
        {
            this.oRepositorioPacientes = oRepositorioPacientes;
            this.oUnidadDeTrabajo = oUnidadDeTrabajo;
        }
        public async Task<Guid> Handle(ComandoCrearPaciente request)
        {
            var email = new Email(request.Email);
            var paciente = new Core.Dominio.Entidades.Paciente(request.Nombre, email);

            try
            {
                var respuesta = await oRepositorioPacientes.Crear(paciente);
                await oUnidadDeTrabajo.Persistir();
                return respuesta.Id;
            }
            catch (Exception)
            {
                await oUnidadDeTrabajo.DescartarCambios();
                throw;
            }
        }
    }
}
