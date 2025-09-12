using DientesLimpios.Core.Aplicacion.Contratos.Repositorios;
using DientesLimpios.Core.Aplicacion.CasosDeUso.Paciente.Consultas.ObtenerListadoPaciente;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NSubstitute;
using DientesLimpios.Core.Dominio.ObjetosDeValor;

namespace DientesLimpios.Pruebas.Aplicacion.CasosDeUso.Paciente
{
    [TestClass]
    public class CasoDeUsoObtenerListadoPacientesTests
    {
        private IRepositorioPacientes oRepositorioPacientes;
        private CasoDeUsoObtenerListadoPacientes casoDeUso;

        [TestInitialize]
        public void Setup()
        {
            oRepositorioPacientes = Substitute.For<IRepositorioPacientes>();
            casoDeUso = new CasoDeUsoObtenerListadoPacientes(oRepositorioPacientes);
        }

        [TestMethod]
        public async Task Handle_RetornaPacientesPaginadosCorrectamente()
        {
            var pagina = 1;
            var registrosPorPagina = 2;

            var filtroPacienteDTO = new FiltroPacienteDTO { Pagina = pagina, RegistrosPorPagina =  registrosPorPagina };

            var paciente1 = new Core.Dominio.Entidades.Paciente("Darlyn", new Email("darlyn@ejemplo.com"));
            var paciente2 = new Core.Dominio.Entidades.Paciente("Yudelis", new Email("yudelis@ejemplo.com"));

            IEnumerable<Core.Dominio.Entidades.Paciente> pacientes = new List<Core.Dominio.Entidades.Paciente> { paciente1, paciente2 };

            oRepositorioPacientes.ObtenerFiltrado(Arg.Any<FiltroPacienteDTO>()).Returns(Task.FromResult(pacientes));

            oRepositorioPacientes.ObtenerCantidadTotalRegistros().Returns(Task.FromResult(10));

            var request = new ConsultaObtenerListadoPacientes
            {
                Pagina = pagina,
                RegistrosPorPagina = registrosPorPagina
            };

            var resultado = await casoDeUso.Handle(request);

            Assert.AreEqual(10, resultado.Total);
            Assert.AreEqual(2, resultado.Elementos.Count);
            Assert.AreEqual("Darlyn", resultado.Elementos[0].Nombre);
            Assert.AreEqual("Yudelis", resultado.Elementos[1].Nombre);

        }

        [TestMethod]
        public async Task Handle_CuandoNoHayPacientes_RetornaListaVaciaYTotalCero()
        {
            var pagina = 1;
            var registrosPorPagina = 5;

            var filtroPacientesDTO = new FiltroPacienteDTO { Pagina = pagina, RegistrosPorPagina = registrosPorPagina };

            IEnumerable<Core.Dominio.Entidades.Paciente> pacientes = new List<Core.Dominio.Entidades.Paciente>();

            oRepositorioPacientes.ObtenerFiltrado(Arg.Any<FiltroPacienteDTO>()).Returns(Task.FromResult(pacientes));

            oRepositorioPacientes.ObtenerCantidadTotalRegistros()
                .Returns(Task.FromResult(0));

            var request = new ConsultaObtenerListadoPacientes
            {
                Pagina = pagina,
                RegistrosPorPagina = registrosPorPagina
            };

            var resultado = await casoDeUso.Handle(request);

            Assert.AreEqual(0, resultado.Total);
            Assert.IsNotNull(resultado.Elementos);
            Assert.AreEqual(0, resultado.Elementos.Count);
        }
    }
}
