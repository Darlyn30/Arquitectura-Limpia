using DientesLimpios.Core.Aplicacion.CasosDeUso.Consultorio.Comandos.CrearConsultorio;
using DientesLimpios.Core.Aplicacion.Contratos.Persistencia;
using DientesLimpios.Core.Aplicacion.Contratos.Repositorios;
using DientesLimpios.Core.Aplicacion.Excepciones;
using DientesLimpios.Core.Dominio.Entidades;
using FluentValidation;
using FluentValidation.Results;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Pruebas.Aplicacion.CasosDeUso.Consultorio
{
    [TestClass]
    public class CasoDeUsoCrearConsultorioTest
    {
        private IRepositorioConsultorios oRepositorioConsultorio;
        private CasoDeUsoCrearConsultorio casoDeUsoCrearConsultorio;
        private IUnidadDeTrabajo oUnidadDeTrabajo;

        [TestInitialize]
        public void Setup()
        {
            //viene siendo un constructor, pero para las pruebas, para "inyectar dependecias"
            oRepositorioConsultorio = Substitute.For<IRepositorioConsultorios>();
            oUnidadDeTrabajo = Substitute.For<IUnidadDeTrabajo>();
            casoDeUsoCrearConsultorio = new CasoDeUsoCrearConsultorio(oRepositorioConsultorio, oUnidadDeTrabajo);
        }

        [TestMethod]
        public async Task Handle_ComandoValido_ObtenemosIdConsultorio()
        {
            //este metodo solo sigue el flujo del caso de uso
            var comando = new ComandoCrearConsultorio
            {
                Nombre = "Consultorio Central"
            };


            var consultorioCreado = new DientesLimpios.Core.Dominio.Entidades.Consultorio(comando.Nombre);
            oRepositorioConsultorio.Crear(Arg.Any<DientesLimpios.Core.Dominio.Entidades.Consultorio>())
                .Returns(consultorioCreado);

            var resultado = await casoDeUsoCrearConsultorio.Handle(comando);

            await oRepositorioConsultorio.Received(1).Crear(Arg.Any<DientesLimpios.Core.Dominio.Entidades.Consultorio>());
            await oUnidadDeTrabajo.Received(1).Persistir();
            Assert.AreNotEqual(Guid.Empty, resultado);
        }


        [TestMethod]
        public async Task Handle_CuandoHayError_HacemosRollBack()
        {
            var comando = new ComandoCrearConsultorio
            {
                Nombre = "Consultorio Central"
            };

            oRepositorioConsultorio.Crear(Arg.Any<DientesLimpios.Core.Dominio.Entidades.Consultorio>())
                .Throws(new Exception("Error al crear el consultorio"));
            await Assert.ThrowsExceptionAsync<Exception>(async () =>
            {
                var resultado = await casoDeUsoCrearConsultorio.Handle(comando);
            });

            await oUnidadDeTrabajo.Received(1).DescartarCambios();

        }
    }
}
