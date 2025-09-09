using DientesLimpios.Core.Aplicacion.CasosDeUso.Consultorio.Consultas.ObtenerDetalleConsultorio;
using DientesLimpios.Core.Aplicacion.Contratos.Repositorios;
using DientesLimpios.Core.Aplicacion.Excepciones;
using DientesLimpios.Core.Dominio.Entidades;
using NSubstitute;
using NSubstitute.ReturnsExtensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Pruebas.Aplicacion.CasosDeUso.Consultorio
{
    [TestClass]
    public class ClasoDeUsoObtenerDetalleConsultorioTests
    {
        private IRepositorioConsultorios oRepositorioConsultorio;
        private CasoDeUsoObtenerDetalleConsultorio casoDeUso;

        [TestInitialize]
        public void Setup()
        {
            oRepositorioConsultorio = Substitute.For<IRepositorioConsultorios>();
            casoDeUso = new CasoDeUsoObtenerDetalleConsultorio(oRepositorioConsultorio);
        }

        [TestMethod]
        public async Task Handle_ConsultorioExiste_RetornaDTO()
        {
            var consultorio = new DientesLimpios.Core.Dominio.Entidades.Consultorio("Consultorio A");
            var id = consultorio.Id;
            var consulta = new ConsultaObtenerDetalleConsultorio { Id = id };

            oRepositorioConsultorio.ObtenerPorId(id).Returns(consultorio);

            //prueba
            var resultado = await casoDeUso.Handle(consulta);

            //verificacion

            Assert.IsNotNull(resultado);
            Assert.AreEqual(id, resultado.Id);
            Assert.AreEqual("Consultorio A", resultado.Nombre);
        }

        [TestMethod]
        [ExpectedException(typeof(ExcepcionNoEncontrada))]
        public async Task Handle_ConsultorioNoExiste_LanzaExcepcionNoEncontrada()
        {
            //preparacion
            var id = Guid.NewGuid();
            var consulta = new ConsultaObtenerDetalleConsultorio{Id = id};

            oRepositorioConsultorio.ObtenerPorId(id).ReturnsNull();

            //prueba
            await casoDeUso.Handle(consulta);
        }
    }
}
