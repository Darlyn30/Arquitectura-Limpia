using DientesLimpios.Core.Aplicacion.CasosDeUso.Consultorio.Consultas.ObtenerListadoConsultorios;
using DientesLimpios.Core.Aplicacion.Contratos.Repositorios;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Pruebas.Aplicacion.CasosDeUso.Consultorio
{
    [TestClass]
    public class CasoDeUsoObtenerListadoConsultoriosTests
    {
        private IRepositorioConsultorios repositorio;
        private CasoDeUsoObtenerListadoConsultorios casoDeUso;

        [TestInitialize]
        public void Setup()
        {
            repositorio = Substitute.For<IRepositorioConsultorios>();
            casoDeUso = new CasoDeUsoObtenerListadoConsultorios(repositorio);
        }

        [TestMethod]
        public async Task Handle_CuandoHayConsultoriosRetornaListaDeConsultorioListadoDTO()
        {
            // Arrange
            var consultorios = new List<DientesLimpios.Core.Dominio.Entidades.Consultorio>
            {
                new Core.Dominio.Entidades.Consultorio ("Consultorio A"),
                new Core.Dominio.Entidades.Consultorio ("Consultorio B")
            };

            repositorio.ObtenerTodos().Returns(consultorios);

            var esperado = consultorios.Select(c => new ConsultorioListadoDTO
            {
                Id = c.Id,
                Nombre = c.Nombre
            }).ToList();

            var resultado = await casoDeUso.Handle(new ConsultaObtenerListadoConsultorios());

            Assert.AreEqual(esperado.Count, resultado.Count);

            for (int i = 0; i < esperado.Count; i++)
            {
                Assert.AreEqual(esperado[i].Id, resultado[i].Id);
                Assert.AreEqual(esperado[i].Nombre, resultado[i].Nombre);
            }
        }

        [TestMethod]
        public async Task Handle_CuandoNoHayConsultorios_RetornaListaVacia()
        {
            //entendi que llega a tener esos errores de referencia, ya que hay muchos namespaces llamados Dominio por todo el proyecto
            repositorio.ObtenerTodos().Returns(new List<Core.Dominio.Entidades.Consultorio>());
            
            var resultado = await casoDeUso.Handle(new ConsultaObtenerListadoConsultorios());
            
            Assert.IsNotNull(resultado);
            Assert.AreEqual(0, resultado.Count);
        }
    }
}
