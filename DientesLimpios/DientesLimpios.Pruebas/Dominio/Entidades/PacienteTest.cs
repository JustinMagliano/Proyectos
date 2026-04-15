using DientesLimpios.Dominio.Entitades;
using DientesLimpios.Dominio.Excepciones;
using DientesLimpios.Dominio.ObjetosDeValor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Pruebas.Dominio.Entidades
{
    [TestClass]
    public class PacienteTest
    {
        [TestMethod]
        public void Contructor_NombreVacio_LanzaExcepcion()
        {
            var email = new Email("felipe@ejemplo.com");
            Assert.ThrowsExactly<ExcepcionDeReglaDeNegocio>(() => new Paciente(null!, email));
        }
        [TestMethod]
        public void Contructor_EmailVacio_LanzaExcepcion()
        {
            Assert.ThrowsExactly<ExcepcionDeReglaDeNegocio>(() => new Paciente("Felipe", null!));
        }
        [TestMethod]
        public void Contructor_NombreCorrecto_NoLanzaExcepcion()
        {
            var email = new Email("felipe@ejemplo.com");
            new Paciente("Nombre", email);
        }
    }
}
