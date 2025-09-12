using DientesLimpios.Core.Aplicacion.CasosDeUso.Consultorio.Comandos.ActualizarConsultorio;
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
    public class CasoDeUsoActualizarConsultorioTests
    {
        private IRepositorioConsultorios oRepositorioConsultorios;
        private IUnidadDeTrabajo oUnidadDeTrabajo;
        private CasoDeUsoActualizarConsultorio casoDeUso;


        [TestInitialize]
        public void Setup()
        {
            oRepositorioConsultorios = Substitute.For<IRepositorioConsultorios>();
            oUnidadDeTrabajo = Substitute.For<IUnidadDeTrabajo>();
            casoDeUso = new CasoDeUsoActualizarConsultorio(oRepositorioConsultorios, oUnidadDeTrabajo);
        }

        [TestMethod]
        public async Task Handle_CuandoCOnsultorioExiste_ActualizarNombreYPersiste()
        {
            var consultorio = new Core.Dominio.Entidades.Consultorio("Consultorio A");
            var id = consultorio.Id;
            var comando = new ComandoActualizarConsultorio
            {
                Id = id,
                Nombre = "Consultorio A - Actualizado"
            };

            oRepositorioConsultorios.ObtenerPorId(id).Returns(consultorio);
            await casoDeUso.Handle(comando);

            await oRepositorioConsultorios.Received(1).Editar(consultorio);
            await oUnidadDeTrabajo.Received(1).Persistir();
        }

        [TestMethod]
        [ExpectedException(typeof(ExcepcionNoEncontrada))]
        public Task Handle_CuandoConsultorioNoExiste_LanzaExcepcion()
        {
            var comando = new ComandoActualizarConsultorio
            {
                Id = Guid.NewGuid(),
                Nombre = "Consultorio A - Actualizado"
            };
            oRepositorioConsultorios.ObtenerPorId(comando.Id).ReturnsNull();
            return casoDeUso.Handle(comando);
        }

        [TestMethod]
        public async Task Handle_CuandoOcurreExcepcionAlActualizar_LlamaReversarYLanzaExcepcion()
        {
            var consultorio = new Core.Dominio.Entidades.Consultorio("Consultorio A");
            var id = consultorio.Id;
            var comando = new ComandoActualizarConsultorio
            {
                Id = id,
                Nombre = "Consultorio A - Actualizado"
            };

            oRepositorioConsultorios.ObtenerPorId(id).Returns(consultorio);
            oRepositorioConsultorios.Editar(consultorio).Throws(new InvalidOperationException("Error al actualizar"));

            await Assert.ThrowsExceptionAsync<InvalidOperationException>(() => casoDeUso.Handle(comando));
            await oUnidadDeTrabajo.Received(1).DescartarCambios();
        }
    }
}
