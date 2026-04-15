using DientesLimpios.Dominio.Excepciones;
using DientesLimpios.Dominio.ObjetosDeValor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Pruebas.Dominio.ObjetoDeValor
{
    [TestClass]
    public class EmailTest
    {
        [TestMethod]
        public void Contructor_EmailNulo_LanzaExcepcion()
        {
            Assert.ThrowsExactly<ExcepcionDeReglaDeNegocio>(() => new Email(null!));
        }
        [TestMethod]
        public void Contructor_EmailSinArroba_LanzaExcepcion()
        {
            Assert.ThrowsExactly<ExcepcionDeReglaDeNegocio>(() => new Email("felipe.com"));
        }
        [TestMethod]
        public void Contructor_Email_NoLanzaExcepcion()
        {
             new Email("felipe123@ejemplo.com");
        }
    }
}
