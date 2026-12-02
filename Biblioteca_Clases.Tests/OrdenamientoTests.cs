using System;
using System.Collections.Generic;
using System.IO;
using Biblioteca_Clases;
using Biblioteca_Clases.Ordenamiento;
using Xunit;

namespace Biblioteca_Clases.Tests
{
    public class OrdenamientoTests : IDisposable
    {
        private readonly string _archivoTemporal;
        private readonly GestorSolicitudes _gestor;

        public OrdenamientoTests()
        {
            _archivoTemporal = Path.Combine(Path.GetTempPath(), $"solicitudes_test_{Guid.NewGuid():N}.txt");
            _gestor = new GestorSolicitudes(_archivoTemporal);
        }

        public void Dispose()
        {
            if (File.Exists(_archivoTemporal)) File.Delete(_archivoTemporal);
        }

        private void SembrarDatos()
        {
            _gestor.Registrar("11111111", "Zeta", "A");
            _gestor.Registrar("22222222", "Alpha", "B");
            _gestor.Registrar("33333333", "Beta", "C");
            _gestor.Registrar("44444444", "Gamma", "D");
        }

        #region OrdenadorBurbuja

        [Fact]
        public void OrdenadorBurbuja_PorNombre_OrdenaCorrectamente()
        {
            // Arrange
            SembrarDatos();
            var ordenador = new OrdenadorBurbuja("nombre");
            var datos = _gestor.ObtenerComoArreglo();

            // Act
            var resultado = ordenador.Ordenar(datos);

            // Assert
            Assert.Equal("Alpha", resultado[0].NombreCompleto);
            Assert.Equal("Beta", resultado[1].NombreCompleto);
            Assert.Equal("Gamma", resultado[2].NombreCompleto);
            Assert.Equal("Zeta", resultado[3].NombreCompleto);
            Assert.Equal("O(n²)", ordenador.ComplejidadPromedio);
        }

        [Fact]
        public void OrdenadorBurbuja_PorId_OrdenaLexicograficamente()
        {
            // Arrange
            SembrarDatos();
            var ordenador = new OrdenadorBurbuja("id");
            var datos = _gestor.ObtenerComoArreglo();

            // Act
            var resultado = ordenador.Ordenar(datos);

            // Assert
            for (int i = 0; i < resultado.Length - 1; i++)
            {
                Assert.True(string.Compare(resultado[i].Id, resultado[i + 1].Id, StringComparison.OrdinalIgnoreCase) <= 0);
            }
        }

        [Fact]
        public void OrdenadorBurbuja_Estable_MantieneOrdenRelativoIguales()
        {
            // Arrange: dos "Ana" insertadas en orden
            _gestor.Registrar("11111111", "Ana", "Primera");
            _gestor.Registrar("22222222", "Ana", "Segunda");
            var ordenador = new OrdenadorBurbuja("nombre");
            var datos = _gestor.ObtenerComoArreglo();

            // Act
            var resultado = ordenador.Ordenar(datos);

            // Assert: estable = primera insertada queda antes
            Assert.Equal("Primera", resultado[0].Asunto);
            Assert.Equal("Segunda", resultado[1].Asunto);
        }

        #endregion

        #region OrdenadorNativo

        [Fact]
        public void OrdenadorNativo_PorNombre_OrdenaCorrectamente()
        {
            // Arrange
            SembrarDatos();
            var ordenador = new OrdenadorNativo("nombre");
            var datos = _gestor.ObtenerComoArreglo();

            // Act
            var resultado = ordenador.Ordenar(datos);

            // Assert
            Assert.Equal("Alpha", resultado[0].NombreCompleto);
            Assert.Equal("Beta", resultado[1].NombreCompleto);
            Assert.Equal("Gamma", resultado[2].NombreCompleto);
            Assert.Equal("Zeta", resultado[3].NombreCompleto);
            Assert.Equal("O(n log n)", ordenador.ComplejidadPromedio);
        }

        [Fact]
        public void OrdenadorNativo_PorId_OrdenaLexicograficamente()
        {
            // Arrange
            SembrarDatos();
            var ordenador = new OrdenadorNativo("id");
            var datos = _gestor.ObtenerComoArreglo();

            // Act
            var resultado = ordenador.Ordenar(datos);

            // Assert
            for (int i = 0; i < resultado.Length - 1; i++)
            {
                Assert.True(string.Compare(resultado[i].Id, resultado[i + 1].Id, StringComparison.OrdinalIgnoreCase) <= 0);
            }
        }

        #endregion

        #region OrdenadorFactory

        [Fact]
        public void OrdenadorFactory_CrearBurbuja_RetornaInstancia()
        {
            var o = OrdenadorFactory.Crear("burbuja", "nombre");
            Assert.IsType<OrdenadorBurbuja>(o);
            Assert.Contains("Burbuja", o.Nombre);
        }

        [Fact]
        public void OrdenadorFactory_CrearNativo_RetornaInstancia()
        {
            var o = OrdenadorFactory.Crear("nativo", "id");
            Assert.IsType<OrdenadorNativo>(o);
            Assert.Contains("Nativo", o.Nombre);
        }

        [Fact]
        public void OrdenadorFactory_CaseInsensitive()
        {
            var o1 = OrdenadorFactory.Crear("BURBUJA", "NOMBRE");
            var o2 = OrdenadorFactory.Crear("NaTiVo", "ID");
            Assert.IsType<OrdenadorBurbuja>(o1);
            Assert.IsType<OrdenadorNativo>(o2);
        }

        [Fact]
        public void OrdenadorFactory_AlgoritmoInvalido_LanzaExcepcion()
        {
            Assert.Throws<ArgumentException>(() => OrdenadorFactory.Crear("quicksort", "nombre"));
        }

        [Fact]
        public void OrdenadorFactory_AlgoritmosDisponibles_NoVacio()
        {
            Assert.NotEmpty(OrdenadorFactory.AlgoritmosDisponibles);
            Assert.Contains("burbuja", OrdenadorFactory.AlgoritmosDisponibles);
            Assert.Contains("nativo", OrdenadorFactory.AlgoritmosDisponibles);
        }

        #endregion

        #region Integración GestorSolicitudes

        [Fact]
        public void GestorSolicitudes_OrdenarConStrategy_Burbuja()
        {
            // Arrange
            SembrarDatos();

            // Act
            var resultado = _gestor.Ordenar(OrdenadorFactory.Crear("burbuja", "nombre"));

            // Assert
            Assert.Equal("Alpha", resultado[0].NombreCompleto);
        }

        [Fact]
        public void GestorSolicitudes_OrdenarConStrategy_Nativo()
        {
            // Arrange
            SembrarDatos();

            // Act
            var resultado = _gestor.Ordenar(OrdenadorFactory.Crear("nativo", "nombre"));

            // Assert
            Assert.Equal("Alpha", resultado[0].NombreCompleto);
        }

        [Fact]
        public void GestorSolicitudes_OrdenarYGuardar_PersisteOrden()
        {
            // Arrange
            SembrarDatos();

            // Act
            _gestor.OrdenarYGuardar(OrdenadorFactory.Crear("nativo", "nombre"));
            var recargado = _gestor.ObtenerComoArreglo();

            // Assert
            Assert.Equal("Alpha", recargado[0].NombreCompleto);
            Assert.Equal("Beta", recargado[1].NombreCompleto);
        }

        [Fact]
        public void GestorSolicitudes_OrdenarBurbujaLegado_FuncionaYMarcaObsoleto()
        {
            // Arrange
            SembrarDatos();

            // Act
            var resultado = _gestor.OrdenarBurbuja("nombre");

            // Assert
            Assert.Equal("Alpha", resultado[0].NombreCompleto);
        }

        #endregion
    }
}