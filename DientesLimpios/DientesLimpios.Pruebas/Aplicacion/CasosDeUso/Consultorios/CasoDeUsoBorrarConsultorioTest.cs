using DientesLimpios.Aplicacion.CasosDeUso.Consultorios.Command.ActualizarConsultorio;
using DientesLimpios.Aplicacion.CasosDeUso.Consultorios.Command.BorrarConsultorio;
using DientesLimpios.Aplicacion.Contratos.Persistencia;
using DientesLimpios.Aplicacion.Contratos.Repository;
using DientesLimpios.Aplicacion.Excepciones;
using DientesLimpios.Dominio.Entitades;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using NSubstitute.ReturnsExtensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Pruebas.Aplicacion.CasosDeUso.Consultorios
{
    [TestClass]
    public class CasoDeUsoBorrarConsultorioTest
    {
        private IRepositorioConsultorios repositorio;
        private IUnidadDeTrabajo unidadDeTrabajo;
        private CasoDeUsoBorrarConsultorio casoDeUso;

        [TestInitialize]
        public void Setup()
        {
            repositorio = Substitute.For<IRepositorioConsultorios>();
            unidadDeTrabajo = Substitute.For<IUnidadDeTrabajo>();
            casoDeUso = new CasoDeUsoBorrarConsultorio(repositorio, unidadDeTrabajo);
        }

        [TestMethod]
        public async Task Handle_ExisteElConsultorio_SeBorraConsultorio()
        {
            var consultorio = new Consultorio ("Consultorio A");
            var id = consultorio.Id;
            var comando = new ComandoBorrarConsultorio { Id = id };

            repositorio.ObtenerPorId(id).Returns(consultorio);

            await casoDeUso.Handle(comando);

            await repositorio.Received(1).Borrar(consultorio);
            await unidadDeTrabajo.Received(1).Persistir();
        }

        [TestMethod]
        public async Task Handle_NoExisteconsultorio_LanzaExcepcion()
        {
            var comando = new ComandoBorrarConsultorio { Id = Guid.NewGuid() };

            repositorio.ObtenerPorId(comando.Id).ReturnsNull();

            await Assert.ThrowsExactlyAsync<ExcepcionNoEncontrado>(async () => await casoDeUso.Handle(comando));
        }

        [TestMethod]
        public async Task Handle_ExcepcionAlBorrar_LanzaExcepcionYReversar()
        {
            var consultorio = new Consultorio("Consultorio A");
            var id = consultorio.Id;
            var comando = new ComandoBorrarConsultorio { Id = id };

            repositorio.ObtenerPorId(id).Returns(consultorio);

            repositorio.Borrar(consultorio).Throws(new InvalidOperationException("Error al borrar"));

            await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => casoDeUso.Handle(comando));
            await unidadDeTrabajo.Received(1).Reversar();
        }
    }
}
