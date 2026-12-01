# Bitácora de Aprendizaje — Mesa de Partes Digital

> Registro de decisiones, incidencias técnicas y transferencia de conocimiento del proyecto.
> Formato: fecha | actividad | resultado y aprendizajes.

---

## 2026-11-15 — Versión 0.1 (implementación monolítica)

**Actividad:**
Implementación completa en `PROYECTO/Program.cs`: método `Main` de aproximadamente 500 líneas, clase `Solicitud` anidada, miembros `static` y ruta de archivo `"solicitudes.txt"` fija.

**Aprendizajes:**
- `File.AppendText` agrega contenido al final; `new StreamWriter(ruta, false)` trunca el archivo.
- `Guid.NewGuid().ToString("N").Substring(0, 4)` produce un sufijo hexadecimal de cuatro caracteres.
- `DateTime.Now.ToString("yyyyMMddHHmmss")` genera una marca de tiempo ordenable lexicográficamente.
- El ordenamiento de burbuja sobre `List<Solicitud>` es simple de implementar, pero de complejidad O(n²).

**Dificultades:**
- Cada verificación requería compilar y ejecutar la consola.
- No era posible probar `EsDniValido` de forma aislada del menú.
- La reutilización en la GUI implicaba duplicar código.

---

## 2026-11-20 — Versión 1.0 (separación en capas)

**Actividad:**
Creación del proyecto `Biblioteca_Clases` (Class Library). Se trasladaron `Solicitud` y `GestorSolicitudes`.
`Ejecucion/Program.cs` instancia `GestorSolicitudes` y delega las operaciones.
`GUI/FormPrincipal` recibe la instancia por constructor.

**Aprendizajes:**
- Inyección de dependencias manual: `readonly GestorSolicitudes _gestor = new(...);` en la interfaz de usuario.
- `HashSet<string>` con `StringComparer.OrdinalIgnoreCase` para garantizar unicidad de IDs en O(1).
- `ObtenerComoArreglo()` retorna una copia defensiva mediante `Array.Copy`, evitando mutaciones externas del estado interno.
- `GuardarArreglo` centraliza la escritura atómica del archivo.

**Dificultades:**
- Configuración de referencias entre proyectos (`dotnet add reference`).
- La GUI requirió `<UseWindowsForms>true</UseWindowsForms>` en el archivo de proyecto.
- PSeInt no admite archivos ni clases; los algoritmos se reescribieron con arreglos paralelos.

---

## 2026-11-22 — Implementación en PSeInt

**Actividad:**
Archivo `MesaDePartesDigital.psc` con seis arreglos paralelos: `ids[101]`, `dnis[101]`, `nombres[101]`, `asuntos[101]`, `fechas[101]`, `estados[101]`.
Subprocesos: `RegistrarSolicitud`, `ListarSolicitudes`, `BuscarPorDni`, `ActualizarEstado`, `EliminarSolicitud`, `OrdenarSolicitudes`, `VerResumen`.
Funciones auxiliares: `EsDniValido`, `EsEstadoValido`, `FormatearCorrelativo`, `DebeIntercambiar`, `Pausa`.

**Aprendizajes:**
- Los arreglos paralelos incrementan la complejidad de mantenimiento: eliminar un registro exige desplazar manualmente seis arreglos.
- PSeInt utiliza índices basados en uno por defecto; por ello se dimensiona a `[101]` para que el índice 100 sea válido.
- Al no disponer de reloj del sistema, la fecha se define mediante la constante `fechaSistema`.
- La validación de DNI recorre los caracteres y verifica que cada uno esté en el rango `"0"` a `"9"`.

**Transferencia:**
La lógica de `EsDniValido`, `FormatearNombre` y `DebeIntercambiar` es equivalente a la implementación en C#; únicamente cambia la sintaxis.

---

## 2026-11-25 — Interfaz gráfica WinForms

**Actividad:**
Implementación de `FormPrincipal.cs` sin diseñador visual.
`dgvTabla.DataSource = lista` aplica DataBinding sobre las propiedades públicas de `Solicitud`.
El evento `CellClick` completa los controles `txtId`, `txtDni`, `txtNombre`, `txtAsunto` y `cmbEstado`.

**Aprendizajes:**
- `DataGridView.AutoSizeColumnsMode = Fill` distribuye el ancho de las columnas.
- `SelectionMode = FullRowSelect` y `ReadOnly = true` evitan ediciones accidentales.
- `ComboBox.DropDownStyle = DropDownList` restringe la selección al catálogo de estados.
- `PictureBox.SizeMode = Zoom` mantiene la proporción del escudo institucional.
- `Application.EnableVisualStyles()` en `Program.cs` habilita el estilo visual del sistema.

**Dificultades:**
- `san_ramon.png` no se copiaba al directorio de salida; se configuró `Copy if newer` en el proyecto.
- Se optó por heredar directamente de `Form` en lugar de `UserControl`.

---

## 2026-11-28 — Patrón Strategy para ordenamiento

**Actividad:**
Se identificó que `OrdenarBurbuja(string criterio)` estaba acoplado a un único algoritmo.
Se creó la carpeta `Ordenamiento/` con:
- `IOrdenadorSolicitudes` (interfaz).
- `OrdenadorBurbuja` (O(n²), estable).
- `OrdenadorNativo` (usa `List.Sort`, Introsort O(n log n)).
- `OrdenadorFactory.Crear("burbuja"|"nativo", "id"|"nombre")`.

Se agregaron a `GestorSolicitudes`:
- `Ordenar(IOrdenadorSolicitudes)`, conforme al principio Open/Closed.
- `OrdenarYGuardar(IOrdenadorSolicitudes)`, para uso desde la interfaz de usuario.
- `OrdenarBurbuja(string)` marcado como `[Obsolete]`, delegando en `OrdenadorBurbuja`.

**Aprendizajes:**
- El patrón Strategy permite intercambiar el algoritmo en tiempo de ejecución sin condicionales en el cliente.
- `Array.Sort` y `List.Sort` implementan algoritmos no estables; para garantizar estabilidad se requeriría una implementación propia de MergeSort.
- `OrdenadorFactory` corresponde a una Simple Factory, suficiente para el alcance del proyecto.
- Agregar un nuevo algoritmo implica crear una clase, sin modificar `GestorSolicitudes`.

**Transferencia:**
Se aplicó un patrón GoF estudiado en teoría a una implementación concreta.

---

## 2026-11-30 — Pruebas unitarias con xUnit

**Actividad:**
Creación del proyecto `Biblioteca_Clases.Tests` con xUnit y `coverlet.collector`.
La clase `GestorSolicitudesTests` implementa `IDisposable`; cada prueba utiliza un archivo temporal único generado con `Guid.NewGuid()`.
Se agregó el método auxiliar `SembrarDatos()` para poblar cuatro registros.

Pruebas principales:
- `Theory` e `InlineData` para `EsDniValido` (9 casos) y `FormatearNombre` (6 casos).
- `GenerarIdUnico`: validación por expresión regular `^SOL-\d{14}-[A-F0-9]{4}$` y generación de 100 identificadores consecutivos.
- Operaciones CRUD completas.
- Comparación entre Burbuja y Nativo: mismo contrato, distinta complejidad.
- Estabilidad del ordenamiento Burbuja con nombres duplicados.
- Factory: manejo case-insensitive y error ante algoritmo inválido.

**Aprendizajes:**
- En xUnit, `Dispose()` se ejecuta al finalizar cada prueba, ya que se crea una instancia por prueba.
- `Path.GetTempPath()` junto con `Guid` garantiza aislamiento sin limpieza manual.
- `Theory`/`InlineData` evita duplicar pruebas para casos límite.
- `Assert.Matches` permite validar formatos mediante expresiones regulares.
- `coverlet` genera `coverage.json` para identificar líneas no cubiertas.

**Dificultades:**
- `dotnet test` no detectaba las pruebas; faltaba `<IsTestProject>true</IsTestProject>` en el proyecto.
- Omisión de `using System.IO;` en `OrdenamientoTests.cs`.

---

## 2026-12-01 — Documentación técnica

**Actividad:**
Redacción de `README.md` (arquitectura, complejidad, persistencia, validaciones, pruebas y trabajo futuro).
Redacción de esta bitácora.
Incorporación de comentarios XML en `Solicitud.cs`, `GestorSolicitudes.cs` y `Ordenamiento/*.cs`.

**Aprendizajes:**
- Multi-targeting: la librería se compila para `net472` (Consola y GUI) y `net8.0` (pruebas), mediante `<TargetFrameworks>`.
- La documentación de la complejidad de cada método evidenció que `Eliminar` combina `GuardarArreglo` O(n) con `HashSet.Remove` O(1), resultando O(n).
- Se diferenció la documentación XML (contrato público) de los comentarios internos (justificación de decisiones).

---

## Resumen de transferencia de conocimiento

| Conocimiento de origen | Aplicación en el proyecto | Evidencia |
|------------------------|---------------------------|-----------|
| Estructuras de datos (HashSet O(1)) | `_idsEnSesion` para unicidad de IDs | `GestorSolicitudes.cs` |
| Algoritmia (Burbuja O(n²), Introsort O(n log n)) | `OrdenadorBurbuja` frente a `OrdenadorNativo` | `Ordenamiento/*.cs` |
| Patrones GoF (Strategy, Simple Factory) | `IOrdenadorSolicitudes` y `OrdenadorFactory` | `Ordenamiento/*.cs` |
| Principios SOLID (SRP, OCP, DIP) | Capas, inyección e interfaz de ordenamiento | Arquitectura general |
| Pruebas (xUnit, Theory, patrón Dispose) | `Biblioteca_Clases.Tests` | `*.Tests.cs` |
| Pseudocódigo a código | PSeInt a C# (algoritmos equivalentes) | `MesaDePartesDigital.psc` y `GestorSolicitudes.cs` |
| DataBinding WinForms | `dgvTabla.DataSource = lista` | `FormPrincipal.cs` |
| Serialización CSV propia | `ToString` y `DesdeLinea` con escape de `|` | `Solicitud.cs` |

---

## Oportunidades identificadas

| Oportunidad | Estado | Justificación |
|-------------|--------|---------------|
| Pruebas unitarias | Completado | Permiten refactorizar el ordenamiento con seguridad. |
| Patrón Strategy para ordenamiento | Completado | El algoritmo fijo incumplía el principio Open/Closed. |
| Documentación técnica | Completado | El README y la bitácora registran las decisiones de diseño. |
| Separación real en capas | Completado | La implementación monolítica no era reutilizable en GUI ni PSeInt. |
| HashSet frente a List para unicidad | Completado | `List.Contains` implicaba O(n) innecesario. |
| DataBinding frente a llenado manual | Completado | `DataSource` reduce código repetitivo. |
| Paginación en GUI | Pendiente | `DataGridView` carga todos los registros en memoria. |
| Exportación CSV/PDF | Pendiente | Requisito habitual de una mesa de partes. |
| Registro de logs estructurado | Pendiente | `Console.WriteLine` no es adecuado para producción. |
| Integración continua (GitHub Actions) | Pendiente | Automatizar compilación y pruebas en cada envío. |

---

## Conclusión

El proyecto evolucionó desde un único archivo de aproximadamente 500 líneas hasta una solución con:
- Tres aplicaciones (Consola, GUI y pruebas) y una librería compartida.
- Pseudocódigo equivalente en PSeInt.
- Arquitectura en capas con principios SOLID.
- Patrón Strategy para el ordenamiento.
- Pruebas unitarias con cobertura de casos límite.
- Documentación técnica (README y bitácora).

El principal resultado fue comprender la justificación de la separación de responsabilidades. Cada refactorización (monolítico a capas, Strategy y pruebas) atendió una necesidad concreta del proyecto.

---

*Bitácora sujeta a actualización en cada iteración.*
*2026-2*