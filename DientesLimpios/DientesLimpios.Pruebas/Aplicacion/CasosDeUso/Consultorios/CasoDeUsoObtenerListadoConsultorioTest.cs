using DientesLimpios.Aplicacion.CasosDeUso.Consultorios.Query.ObtenerDetalleConsultorios;
using DientesLimpios.Aplicacion.CasosDeUso.Consultorios.Query.ObtenerListadoConsultorios;
using DientesLimpios.Aplicacion.Contratos.Repository;
using DientesLimpios.Dominio.Entitades;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Pruebas.Aplicacion.CasosDeUso.Consultorios
{
    [TestClass]
    public class CasoDeUsoObtenerListadoConsultorioTest
    {
        private IRepositorioConsultorios repositorio;
        private CasoDeUsoObtenerListadoConsultorio casoDeUso;

        [TestInitialize]
        public void Setup()
        {
            repositorio = Substitute.For<IRepositorioConsultorios>();
            casoDeUso = new CasoDeUsoObtenerListadoConsultorio(repositorio);
        }

        [TestMethod]
        public async Task Handle_CuandoHayConsultorios_RetornaConsultorioListadoDTO()
        {
            var consultorios = new List<Consultorio>
            {
                new Consultorio ("Consultorio A"),
                new Consultorio ("Consultorio B"),
            };

            repositorio.ObtenerTodo().Returns(consultorios);

            var esperado = consultorios.Select( c => 
            new ConsultorioListadoDTO { Id = c.Id, Name = c.Name }).ToList();

            var resultado = await casoDeUso.Handle(new ConsultaObetenerListadoConsultorio());

            Assert.AreEqual(esperado.Count, resultado.Count);

            for (int i = 0; i < esperado.Count; i++)
            {
                Assert.AreEqual(esperado[i].Id, resultado[i].Id);
                Assert.AreEqual(esperado[i].Name, resultado[i].Name);
            }
        }

        [TestMethod]
        public async Task Handle_CuandoHayConsultorios_RetornaConsultorioListadoDTOVacio()
        {
            repositorio.ObtenerTodo().Returns(new List<Consultorio>());

            var resultado = await casoDeUso.Handle(new ConsultaObetenerListadoConsultorio());

            Assert.IsNotNull(resultado);
            Assert.AreEqual(0, resultado.Count);

        }
    }
}
