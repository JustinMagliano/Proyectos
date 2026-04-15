using DientesLimpios.Aplicacion.CasosDeUso.Consultorios.Query.ObtenerDetalleConsultorios;
using DientesLimpios.Aplicacion.Contratos.Repository;
using DientesLimpios.Aplicacion.Excepciones;
using DientesLimpios.Dominio.Entitades;
using NSubstitute;
using NSubstitute.ReturnsExtensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Pruebas.Aplicacion.CasosDeUso.Consultorios
{
    [TestClass]
    public class CasoDeUsoObtenerDetalleConsultorioTest
    {
        private IRepositorioConsultorios repositorio;
        private CasoDeUsoObtenerDetalleConsultorio casoDeUso;

        [TestInitialize]
        public void Setup()
        {
            repositorio = Substitute.For<IRepositorioConsultorios>();
            casoDeUso= new CasoDeUsoObtenerDetalleConsultorio(repositorio);
        }

        [TestMethod]
        public async Task Handle_ConsultorioExiste_RetornaDto()
        {
            var consultorio = new Consultorio("Jus");
            var id = consultorio.Id;
            var consulta = new ConsultaObtenerDetalleConsultorio { Id = id };

            repositorio.ObtenerPorId(id).Returns(consultorio);

            var resultado = await casoDeUso.Handle(consulta);

            Assert.IsNotNull(resultado);
            Assert.AreEqual(id, resultado.Id);
            Assert.AreEqual("Jus", resultado.Name);
        }

        [TestMethod]
        public async Task Handle_ConsultorioNoExiste_LanzaExcepcion()
        {
            var id = Guid.NewGuid();
            var consulta = new ConsultaObtenerDetalleConsultorio{Id = id};

            repositorio.ObtenerPorId(id).ReturnsNull();

            await Assert.ThrowsExactlyAsync<ExcepcionNoEncontrado>(async () => await casoDeUso.Handle(consulta));
        }
    }
}
