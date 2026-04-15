using DientesLimpios.Aplicacion.CasosDeUso.Pacientes.Command.CrearPaciente;
using DientesLimpios.Aplicacion.CasosDeUso.Pacientes.Query.ObtenerListadoPacientes;
using DientesLimpios.Aplicacion.Contratos.Persistencia;
using DientesLimpios.Aplicacion.Contratos.Repository;
using DientesLimpios.Dominio.Entitades;
using DientesLimpios.Dominio.ObjetosDeValor;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DientesLimpios.Pruebas.Aplicacion.CasosDeUso.Pacientes
{
    [TestClass]
    public class CasoDeUsoObtenerListadoPacienteTest
    {
        private IRepositorioPacientes repositorio;
        private CasoDeUsoObtenerListadoPaciente casoDeUso;

        [TestInitialize]
        public void SetUp()
        {
            repositorio = Substitute.For<IRepositorioPacientes>();
            casoDeUso = new CasoDeUsoObtenerListadoPaciente(repositorio);
        }

        [TestMethod]
        public async Task Handle_HayPacientes_ReturnaPaginadoPacienteDTO()
        {
            var pagina = 1;
            var registroPorPagina = 2;

            var filtroPacienteDTO = new FiltroPacienteDTO { Pagina = pagina,RegistroPorPagina= registroPorPagina };

            var paciente1 = new Paciente("Loco1", new Email("Loco1@gmail.com"));
            var paciente2 = new Paciente("Loco2", new Email("Loco2@gmail.com"));

            IEnumerable<Paciente> pacientes = new List<Paciente> { paciente1,paciente2};

            repositorio.ObtenerFiltrado(Arg.Any<FiltroPacienteDTO>()).Returns(Task.FromResult(pacientes));

            repositorio.ObtenerCantidadTotalRegistros().Returns(Task.FromResult(10));

            var request = new ConsultaObtenerListadoPaciente
            {
                Pagina = pagina,
                RegistroPorPagina = registroPorPagina,
            };
            var resultado = await casoDeUso.Handle(request);

            Assert.AreEqual(10,resultado.Total);
            Assert.AreEqual(2,resultado.Elementos.Count);
            Assert.AreEqual("Loco1", resultado.Elementos[0].Name);
            Assert.AreEqual("Loco2", resultado.Elementos[1].Name);
        }

        [TestMethod]
        public async Task Handle_NoHayPacientes_RetornaListaVaciaYTotalCero()
        {
            var pagina = 1;
            var registroPorPagina = 2;

            var filtroPacienteDTO = new FiltroPacienteDTO { Pagina = pagina, RegistroPorPagina = registroPorPagina };

            IEnumerable<Paciente> pacientes = new List<Paciente>();

            repositorio.ObtenerFiltrado(Arg.Any<FiltroPacienteDTO>()).Returns(Task.FromResult(pacientes));

            repositorio.ObtenerCantidadTotalRegistros().Returns(Task.FromResult(0));

            var request = new ConsultaObtenerListadoPaciente
            {
                Pagina = pagina,
                RegistroPorPagina = registroPorPagina,
            };
            var resultado = await casoDeUso.Handle(request);

            Assert.AreEqual(0, resultado.Total);
            Assert.IsNotNull(resultado.Elementos);
            Assert.AreEqual(0, resultado.Elementos.Count);
        }
    }
}
