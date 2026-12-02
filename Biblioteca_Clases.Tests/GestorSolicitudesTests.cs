using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Biblioteca_Clases;
using Xunit;

namespace Biblioteca_Clases.Tests
{
    /// <summary>
    /// Tests unitarios para <see cref="GestorSolicitudes"/>.
    /// Cada test usa un archivo temporal aislado para no interferir con otros tests.
    /// </summary>
    public class GestorSolicitudesTests : IDisposable
    {
        private readonly string _archivoTemporal;
        private readonly GestorSolicitudes _gestor;

        public GestorSolicitudesTests()
        {
            _archivoTemporal = Path.Combine(Path.GetTempPath(), $"solicitudes_test_{Guid.NewGuid():N}.txt");
            _gestor = new GestorSolicitudes(_archivoTemporal);
        }

        public void Dispose()
        {
            if (File.Exists(_archivoTemporal))
            {
                File.Delete(_archivoTemporal);
            }
        }

        #region EsDniValido

        [Theory]
        [InlineData("12345678", true)]   // 8 dígitos válido
        [InlineData("00000000", true)]   // ceros válidos
        [InlineData("99999999", true)]   // nueves válidos
        [InlineData("1234567", false)]   // 7 dígitos
        [InlineData("123456789", false)] // 9 dígitos
        [InlineData("1234567a", false)]  // letra
        [InlineData("1234 678", false)]  // espacio
        [InlineData("", false)]          // vacío
        [InlineData(null, false)]        // null
        [InlineData(" 12345678", false)] // espacio inicial
        public void EsDniValido_VariosCasos_RetornaEsperado(string dni, bool esperado)
        {
            // Act
            bool resultado = GestorSolicitudes.EsDniValido(dni);

            // Assert
            Assert.Equal(esperado, resultado);
        }

        #endregion

        #region FormatearNombre

        [Theory]
        [InlineData("Juan Perez", "Juan Perez")]
        [InlineData("  Juan   Perez  ", "Juan Perez")]
        [InlineData("María  José   López", "María José López")]
        [InlineData("", "")]
        [InlineData(null, "")]
        [InlineData("   ", "")]
        public void FormatearNombre_VariosCasos_RetornaEsperado(string entrada, string esperado)
        {
            // Act
            string resultado = GestorSolicitudes.FormatearNombre(entrada);

            // Assert
            Assert.Equal(esperado, resultado);
        }

        #endregion

        #region GenerarIdUnico

        [Fact]
        public void GenerarIdUnico_FormatoCorrecto()
        {
            // Act
            string id = _gestor.GenerarIdUnico();

            // Assert
            Assert.StartsWith("SOL-", id);
            Assert.Matches(@"^SOL-\d{14}-[A-F0-9]{4}$", id); // SOL-YYYYMMDDHHMMSS-XXXX
        }

        [Fact]
        public void GenerarIdUnico_NoSeRepiteEnMismaSesion()
        {
            // Act
            var ids = new HashSet<string>();
            for (int i = 0; i < 100; i++)
            {
                ids.Add(_gestor.GenerarIdUnico());
            }

            // Assert
            Assert.Equal(100, ids.Count); // todos únicos
        }

        #endregion

        #region Registrar / ObtenerComoArreglo

        [Fact]
        public void Registrar_Y_ObtenerComoArreglo_RoundTrip()
        {
            // Arrange
            string dni = "12345678";
            string nombre = "Ana Torres";
            string asunto = "Constancia";

            // Act
            Solicitud registrada = _gestor.Registrar(dni, nombre, asunto);
            Solicitud[] todas = _gestor.ObtenerComoArreglo();

            // Assert
            Assert.Single(todas);
            Assert.Equal(registrada.Id, todas[0].Id);
            Assert.Equal(dni, todas[0].Dni);
            Assert.Equal(nombre, todas[0].NombreCompleto);
            Assert.Equal(asunto, todas[0].Asunto);
            Assert.Equal("Pendiente", todas[0].Estado);
            Assert.Matches(@"^\d{2}/\d{2}/\d{4} \d{2}:\d{2}:\d{2}$", todas[0].FechaRegistro);
        }

        [Fact]
        public void Registrar_Multiples_MantieneOrdenInsercion()
        {
            // Act
            _gestor.Registrar("11111111", "Uno", "A");
            _gestor.Registrar("22222222", "Dos", "B");
            _gestor.Registrar("33333333", "Tres", "C");

            // Assert
            var todas = _gestor.ObtenerComoArreglo();
            Assert.Equal(3, todas.Length);
            Assert.Equal("Uno", todas[0].NombreCompleto);
            Assert.Equal("Dos", todas[1].NombreCompleto);
            Assert.Equal("Tres", todas[2].NombreCompleto);
        }

        #endregion

        #region BuscarPorDni

        [Fact]
        public void BuscarPorDni_EncuentraCoincidencias()
        {
            // Arrange
            _gestor.Registrar("11111111", "Uno", "A");
            _gestor.Registrar("22222222", "Dos", "B");
            _gestor.Registrar("11111111", "Uno Otra", "C"); // mismo DNI

            // Act
            var resultados = _gestor.BuscarPorDni("11111111");

            // Assert
            Assert.Equal(2, resultados.Length);
            Assert.All(resultados, r => Assert.Equal("11111111", r.Dni));
        }

        [Fact]
        public void BuscarPorDni_SinResultados_RetornaVacio()
        {
            // Arrange
            _gestor.Registrar("11111111", "Uno", "A");

            // Act
            var resultados = _gestor.BuscarPorDni("99999999");

            // Assert
            Assert.Empty(resultados);
        }

        [Fact]
        public void BuscarPorDni_CaseInsensitive()
        {
            // Arrange
            _gestor.Registrar("12345678", "Test", "A");

            // Act
            var r1 = _gestor.BuscarPorDni("12345678");
            var r2 = _gestor.BuscarPorDni(" 12345678 ");

            // Assert
            Assert.Single(r1);
            Assert.Single(r2);
        }

        #endregion

        #region ActualizarEstado

        [Fact]
        public void ActualizarEstado_Existente_RetornaTrueYPersiste()
        {
            // Arrange
            var s = _gestor.Registrar("11111111", "Uno", "A");

            // Act
            bool ok = _gestor.ActualizarEstado(s.Id, "Aprobado");
            var actualizada = _gestor.ObtenerComoArreglo()[0];

            // Assert
            Assert.True(ok);
            Assert.Equal("Aprobado", actualizada.Estado);
        }

        [Fact]
        public void ActualizarEstado_Inexistente_RetornaFalse()
        {
            // Act
            bool ok = _gestor.ActualizarEstado("SOL-INEXISTENTE", "Aprobado");

            // Assert
            Assert.False(ok);
        }

        [Fact]
        public void ActualizarEstado_CaseInsensitiveId()
        {
            // Arrange
            var s = _gestor.Registrar("11111111", "Uno", "A");

            // Act
            bool ok = _gestor.ActualizarEstado(s.Id.ToLower(), "En trámite");

            // Assert
            Assert.True(ok);
            Assert.Equal("En trámite", _gestor.ObtenerComoArreglo()[0].Estado);
        }

        #endregion

        #region Eliminar

        [Fact]
        public void Eliminar_Existente_RetornaTrueYQuitaDelArchivo()
        {
            // Arrange
            var s = _gestor.Registrar("11111111", "Uno", "A");

            // Act
            bool ok = _gestor.Eliminar(s.Id);
            var restantes = _gestor.ObtenerComoArreglo();

            // Assert
            Assert.True(ok);
            Assert.Empty(restantes);
        }

        [Fact]
        public void Eliminar_Inexistente_RetornaFalse()
        {
            // Act
            bool ok = _gestor.Eliminar("SOL-NO-EXISTE");

            // Assert
            Assert.False(ok);
        }

        [Fact]
        public void Eliminar_QuitaIdDeCacheSesion()
        {
            // Arrange
            var s = _gestor.Registrar("11111111", "Uno", "A");
            _gestor.Eliminar(s.Id);

            // Act: registrar otra con mismo DNI no debe fallar por ID duplicado
            // (el ID único incluye timestamp+GUID, pero la caché de sesión no debe tener el ID borrado)
            var s2 = _gestor.Registrar("11111111", "Dos", "B");

            // Assert
            Assert.NotEqual(s.Id, s2.Id);
            Assert.Single(_gestor.ObtenerComoArreglo());
        }

        #endregion

        #region OrdenarBurbuja

        [Fact]
        public void OrdenarBurbuja_PorNombre_OrdenaAlfabeticamente()
        {
            // Arrange
            _gestor.Registrar("11111111", "Zeta", "A");
            _gestor.Registrar("22222222", "Alpha", "B");
            _gestor.Registrar("33333333", "Beta", "C");

            // Act
            var ordenados = _gestor.OrdenarBurbuja("nombre");

            // Assert
            Assert.Equal(3, ordenados.Length);
            Assert.Equal("Alpha", ordenados[0].NombreCompleto);
            Assert.Equal("Beta", ordenados[1].NombreCompleto);
            Assert.Equal("Zeta", ordenados[2].NombreCompleto);
        }

        [Fact]
        public void OrdenarBurbuja_PorId_OrdenaLexicograficamente()
        {
            // Arrange - IDs con timestamps diferentes para forzar orden
            _gestor.Registrar("11111111", "Uno", "A"); // ID1
            _gestor.Registrar("22222222", "Dos", "B"); // ID2 > ID1 lexicográficamente

            // Act
            var ordenados = _gestor.OrdenarBurbuja("id");

            // Assert
            Assert.Equal(2, ordenados.Length);
            Assert.True(string.Compare(ordenados[0].Id, ordenados[1].Id, StringComparison.OrdinalIgnoreCase) <= 0);
        }

        [Fact]
        public void OrdenarBurbuja_CriterioInvalido_DefaultPorNombre()
        {
            // Arrange
            _gestor.Registrar("11111111", "Zeta", "A");
            _gestor.Registrar("22222222", "Alpha", "B");

            // Act
            var ordenados = _gestor.OrdenarBurbuja("invalido");

            // Assert
            Assert.Equal("Alpha", ordenados[0].NombreCompleto);
        }

        [Fact]
        public void OrdenarBurbuja_Vacio_OUnElemento_RetornaIgual()
        {
            // Act
            var vacio = _gestor.OrdenarBurbuja("nombre");
            _gestor.Registrar("11111111", "Uno", "A");
            var uno = _gestor.OrdenarBurbuja("nombre");

            // Assert
            Assert.Empty(vacio);
            Assert.Single(uno);
        }

        [Fact]
        public void OrdenarBurbuja_EsEstable_NoIntercambiaIguales()
        {
            // Arrange: dos solicitudes con mismo nombre
            _gestor.Registrar("11111111", "Ana", "A");
            _gestor.Registrar("22222222", "Ana", "B");

            // Act
            var ordenados = _gestor.OrdenarBurbuja("nombre");

            // Assert: el orden relativo de iguales se mantiene (estable)
            Assert.Equal(2, ordenados.Length);
            Assert.Equal("A", ordenados[0].Asunto); // primera insertada queda primero
            Assert.Equal("B", ordenados[1].Asunto);
        }

        #endregion

        #region ObtenerResumenPorEstado

        [Fact]
        public void ObtenerResumenPorEstado_CuentaCorrectamente()
        {
            // Arrange
            _gestor.Registrar("11111111", "Uno", "A"); // Pendiente
            var s2 = _gestor.Registrar("22222222", "Dos", "B");
            _gestor.ActualizarEstado(s2.Id, "Aprobado");
            var s3 = _gestor.Registrar("33333333", "Tres", "C");
            _gestor.ActualizarEstado(s3.Id, "Aprobado");
            var s4 = _gestor.Registrar("44444444", "Cuatro", "D");
            _gestor.ActualizarEstado(s4.Id, "Rechazado");

            // Act
            var resumen = _gestor.ObtenerResumenPorEstado();

            // Assert
            Assert.Equal(1, resumen["Pendiente"]);
            Assert.Equal(2, resumen["Aprobado"]);
            Assert.Equal(1, resumen["Rechazado"]);
            Assert.Equal(0, resumen["En trámite"]);
            Assert.Equal(0, resumen["Observado"]);
        }

        [Fact]
        public void ObtenerResumenPorEstado_EstadoDesconocido_LoIncluye()
        {
            // Arrange
            var s = _gestor.Registrar("11111111", "Uno", "A");
            // Manipular directamente el archivo para simular estado legacy
            var todas = _gestor.ObtenerComoArreglo();
            todas[0].Estado = "LegacyEstado";
            _gestor.GuardarArreglo(todas);

            // Act
            var resumen = _gestor.ObtenerResumenPorEstado();

            // Assert
            Assert.Contains("LegacyEstado", resumen.Keys);
            Assert.Equal(1, resumen["LegacyEstado"]);
        }

        [Fact]
        public void ObtenerResumenPorEstado_Vacio_TodosCero()
        {
            // Act
            var resumen = _gestor.ObtenerResumenPorEstado();

            // Assert
            Assert.Equal(0, resumen["Pendiente"]);
            Assert.Equal(0, resumen["En trámite"]);
            Assert.Equal(0, resumen["Observado"]);
            Assert.Equal(0, resumen["Aprobado"]);
            Assert.Equal(0, resumen["Rechazado"]);
        }

        #endregion

        #region Solicitud Serialización

        [Fact]
        public void Solicitud_ToString_DesdeLinea_RoundTrip()
        {
            // Arrange
            var original = new Solicitud
            {
                Id = "SOL-20261101-1234",
                Dni = "12345678",
                NombreCompleto = "Juan Pérez",
                Asunto = "Trámite | con pipe", // contiene delimitador
                FechaRegistro = "01/11/2026 10:00:00",
                Estado = "Pendiente"
            };

            // Act
            string linea = original.ToString();
            var restaurada = Solicitud.DesdeLinea(linea);

            // Assert
            Assert.NotNull(restaurada);
            Assert.Equal(original.Id, restaurada.Id);
            Assert.Equal(original.Dni, restaurada.Dni);
            Assert.Equal(original.NombreCompleto, restaurada.NombreCompleto);
            Assert.Equal("Trámite / con pipe", restaurada.Asunto); // pipe escapado a /
            Assert.Equal(original.FechaRegistro, restaurada.FechaRegistro);
            Assert.Equal(original.Estado, restaurada.Estado);
        }

        [Fact]
        public void Solicitud_DesdeLinea_NuloOVacio_RetornaNull()
        {
            Assert.Null(Solicitud.DesdeLinea(null));
            Assert.Null(Solicitud.DesdeLinea(""));
            Assert.Null(Solicitud.DesdeLinea("   "));
            Assert.Null(Solicitud.DesdeLinea("solo|tres|campos"));
        }

        #endregion
    }
}