using DientesLimpios.Core.Aplicacion.Contratos.Persistencia;
using DientesLimpios.Core.Aplicacion.Contratos.Repositorios;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DientesLimpios.Core.Aplicacion.CasosDeUso.Paciente.Comandos.CrearPaciente;
using DientesLimpios.Core.Dominio.ObjetosDeValor;
using DientesLimpios.Core.Dominio.Entidades;
using NSubstitute.ExceptionExtensions;

namespace DientesLimpios.Pruebas.Aplicacion.CasosDeUso.Paciente
{
    [TestClass]
    public class CasoDeUsoCrearPacienteTests
    {
        private IRepositorioPacientes oRepositorioPacientes;
        private IUnidadDeTrabajo oUnidadDeTrabajo;
        private CasoDeUsoCrearPaciente casoDeUso;

        [TestInitialize]
        public void Setup()
        {
            oRepositorioPacientes = Substitute.For<IRepositorioPacientes>();
            oUnidadDeTrabajo = Substitute.For<IUnidadDeTrabajo>();
            casoDeUso = new CasoDeUsoCrearPaciente(oRepositorioPacientes, oUnidadDeTrabajo);
        }

        [TestMethod]

        public async Task Handle_CuandoDatosValidos_CrearPacienteYRetornaId()
        {
            var comando = new ComandoCrearPaciente { Nombre = "Darlyn", Email = "darlyn@ejemplo.com" };
            var pacienteCreado = new Core.Dominio.Entidades.Paciente(comando.Nombre, new Email(comando.Email));
            var id = pacienteCreado.Id;

            oRepositorioPacientes.Crear(Arg.Any<Core.Dominio.Entidades.Paciente>()).Returns(pacienteCreado);
            var idResultado = await casoDeUso.Handle(comando);

            Assert.AreEqual(id, idResultado);
            await oRepositorioPacientes.Received(1).Crear(Arg.Any<Core.Dominio.Entidades.Paciente>());
            await oUnidadDeTrabajo.Received(1).Persistir();
        }

        [TestMethod]
        
        public async Task Handle_CuandoOcurreExcepcion_ReversaYLanzaExcepcion()
        {
            var comando = new ComandoCrearPaciente { Nombre = "Darlyn", Email = "darlyn@ejemplo.com" };
            oRepositorioPacientes.Crear(Arg.Any<Core.Dominio.Entidades.Paciente>())
                .Throws(new InvalidOperationException("Error al insertar"));

            await Assert.ThrowsExceptionAsync<InvalidOperationException>(() => casoDeUso.Handle(comando));

            await oUnidadDeTrabajo.Received(1).DescartarCambios();
            await oUnidadDeTrabajo.DidNotReceive().Persistir();
        }
    }
}
