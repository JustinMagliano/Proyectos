using DientesLimpios.Dominio.Entitades;
using DientesLimpios.Dominio.Excepciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Pruebas.Dominio.Entidades
{
    [TestClass]
    public class ConsultorioTest
    {
        [TestMethod]
        public void Contructor_NombreVacio_LanzaExcepcion()
        {
            Assert.ThrowsExactly<ExcepcionDeReglaDeNegocio>(() => new Consultorio(null!));
        }
        [TestMethod]
        public void Contructor_NombreCorrecto_NoLanzaExcepcion()
        {
            new Consultorio("DientesLimpios");
        }
    }
}
