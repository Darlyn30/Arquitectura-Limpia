using DientesLimpios.Core.Aplicacion.CasosDeUso.Consultorio.Comandos.BorrarConsultorio;
using DientesLimpios.Core.Aplicacion.Contratos.Persistencia;
using DientesLimpios.Core.Aplicacion.Contratos.Repositorios;
using DientesLimpios.Core.Aplicacion.Excepciones;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using NSubstitute.ReturnsExtensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Pruebas.Aplicacion.CasosDeUso.Consultorio
{
    [TestClass]
    public class CasoDeUsoBorrarConsultorioTests
    {
        private IRepositorioConsultorios oRepositorioConsultorios;
        private IUnidadDeTrabajo oUnidadDeTrabajo;
        private CasoDeUsoBorrarConsultorio casoDeUso;

        [TestInitialize]
        public void Setup()
        {
            oRepositorioConsultorios = Substitute.For<IRepositorioConsultorios>();
            oUnidadDeTrabajo = Substitute.For<IUnidadDeTrabajo>();
            casoDeUso = new CasoDeUsoBorrarConsultorio(oRepositorioConsultorios, oUnidadDeTrabajo);
        }

        [TestMethod]
        public async Task Handle_CuandoConsultorioExiste_BorraConsultorioYPersiste()
        {
            var consultorioId = Guid.NewGuid();
            var comando = new ComandoBorrarConsultorio { Id = consultorioId };
            var consultorio = new Core.Dominio.Entidades.Consultorio("Consultorio A");

            oRepositorioConsultorios.ObtenerPorId(comando.Id).Returns(consultorio);
            await casoDeUso.Handle(comando);

            await oRepositorioConsultorios.Received(1).Eliminar(consultorio);
            await oUnidadDeTrabajo.Received(1).Persistir();

        }

        [TestMethod]
        [ExpectedException(typeof(ExcepcionNoEncontrada))]
        public async Task Handle_CuandoConsultorioNoExiste_LanzaExcepcion()
        {
            var consultorioId = Guid.NewGuid();
            var comando = new ComandoBorrarConsultorio { Id = consultorioId };
            oRepositorioConsultorios.ObtenerPorId(comando.Id).ReturnsNull();

            await casoDeUso.Handle(comando);
        }

        [TestMethod]
        public async Task Handle_CuandoOcurrsaExcepcion_LlamaDescartarCambios()
        {
            var consultorioId = Guid.NewGuid();
            var comando = new ComandoBorrarConsultorio { Id = consultorioId };
            var consultorio = new Core.Dominio.Entidades.Consultorio("Consultorio A");

            oRepositorioConsultorios.ObtenerPorId(consultorioId).Returns(consultorio);

            oRepositorioConsultorios.Eliminar(consultorio).Throws(new InvalidOperationException("Error al eliminar"));

            await Assert.ThrowsExceptionAsync<InvalidOperationException>(async () => await casoDeUso.Handle(comando));
            await oUnidadDeTrabajo.Received(1).DescartarCambios();
        }
    }
}
