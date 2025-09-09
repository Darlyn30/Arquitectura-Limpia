using DientesLimpios.Core.Dominio.Excepciones;
using DientesLimpios.Core.Dominio.ObjetosDeValor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Pruebas.ObjetoDeValor
{
    [TestClass]
    public class EmailTests
    {
        [TestMethod]
        [ExpectedException(typeof(ExcepcionDeReglaDeNegocio))]
        public void Constructor_EmailNulo_LanzaExcepcion()
        {
            //aunque tenemos la regla de negocio, aqui probamos que en caso de que se envie un null content se lance la excepcion
            new Email(null!);
        }

        [TestMethod]
        [ExpectedException(typeof(ExcepcionDeReglaDeNegocio))]
        public void Constructor_EmailNoValido_LanzaExcepcion()
        {
            //y si enviamos un formato no valido
            new Email("emailInvalido");
        }
    }
}
