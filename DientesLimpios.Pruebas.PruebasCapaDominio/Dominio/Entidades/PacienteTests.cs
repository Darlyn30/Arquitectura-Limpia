using DientesLimpios.Core.Dominio.Entidades;
using DientesLimpios.Core.Dominio.Excepciones;
using DientesLimpios.Core.Dominio.ObjetosDeValor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Pruebas.Dominio.Entidades
{
    [TestClass]
    public class PacienteTests
    {
        [TestMethod]
        [ExpectedException(typeof(ExcepcionDeReglaDeNegocio))]
        public void Constructor_NombreNulo_LanzaExcepcion()
        {

            string nombreNulo = null!;
            var email = new Email("darlyn@gmail.com");
            new Paciente(nombreNulo, email);
        }

        [TestMethod]
        [ExpectedException(typeof(ExcepcionDeReglaDeNegocio))]
        public void Constructor_EmailNulo_LanzaExcepcion()
        {
            Email emailNulo = null!;
            new Paciente("Darlyn", emailNulo);
        }

        [TestMethod]
        public void Constructor_ParametrosCorrectos_NoLanzaExcepcion()
        {
            var email = new Email("darlyn@gmail.com");
            new Paciente("Darlyn", email);
        }
    }
}
