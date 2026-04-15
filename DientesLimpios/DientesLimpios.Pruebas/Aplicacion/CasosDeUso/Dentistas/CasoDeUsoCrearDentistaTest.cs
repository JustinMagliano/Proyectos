using DientesLimpios.Aplicacion.CasosDeUso.Dentistas.Command.CrearDentista;
using DientesLimpios.Aplicacion.CasosDeUso.Pacientes.Command.CrearPaciente;
using DientesLimpios.Aplicacion.Contratos.Persistencia;
using DientesLimpios.Aplicacion.Contratos.Repository;
using DientesLimpios.Dominio.Entitades;
using DientesLimpios.Dominio.ObjetosDeValor;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Pruebas.Aplicacion.CasosDeUso.Dentistas
{
    [TestClass]
    public class CasoDeUsoCrearDentistaTest
    {
        private IRepositorioDentistas repositorio;
        private IUnidadDeTrabajo unidadDeTrabajo;
        private CasoDeUspCrearDentista casoDeUso;

        [TestInitialize]
        public void SetUp()
        {
            repositorio = Substitute.For<IRepositorioDentistas>();
            unidadDeTrabajo = Substitute.For<IUnidadDeTrabajo>();
            casoDeUso = new CasoDeUspCrearDentista(repositorio,unidadDeTrabajo);
        }

        [TestMethod]
        public async Task Handle_ComadnoValido_CreaDentista()
        {
            var comando = new ComandoCrearDentista { Nombre = "Felipe", Email = "nombre@ejemplo.com" };
            var dentistaCreado = new Dentista(comando.Nombre, new Email(comando.Email));
            var id = dentistaCreado.Id;

            repositorio.Agregar(Arg.Any<Dentista>()).Returns(dentistaCreado);

            var idresultado = await casoDeUso.Handle(comando);

            Assert.AreNotEqual(id, idresultado);
            await repositorio.Received(1).Agregar(Arg.Any<Dentista>());
            await unidadDeTrabajo.Received(1).Persistir();
        }

        [TestMethod]
        public async Task Handle_ComandoNoValido_RollBack()
        {
            var comando = new ComandoCrearDentista { Nombre = "Nombre", Email = "nombre@ejemplo.com" };
            repositorio.Agregar(Arg.Any<Dentista>()).Throws(new InvalidOperationException("Error al insertar"));

            await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => casoDeUso.Handle(comando));

            await unidadDeTrabajo.Received(1).Reversar();
            await unidadDeTrabajo.DidNotReceive().Persistir();
        }
    }
}
