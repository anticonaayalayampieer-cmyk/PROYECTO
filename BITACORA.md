# Bitácora de Aprendizaje — Mesa de Partes Digital

> Registro informal de decisiones, errores, descubrimientos y transferencia de conocimiento.
> Formato: fecha | qué hice | qué aprendí / qué costó / cómo lo resolví

---

## 2026-11-15 — Versión 0.1 (Monolito)

**Qué hice:**  
Todo en `PROYECTO/Program.cs`: `Main` de 500 líneas, `Solicitud` clase anidada, `static` everywhere, archivo hardcodeado `"solicitudes.txt"`.

**Qué aprendí:**  
- `File.AppendText` vs `new StreamWriter(ruta, false)` — uno appendea, el otro trunca.
- `Guid.NewGuid().ToString("N").Substring(0,4)` da 4 hex chars para sufijo único.
- `DateTime.Now.ToString("yyyyMMddHHmmss")` timestamp sortable lexicográficamente.
- Burbuja en `List<Solicitud>` con `lista[i]` y `lista[i+1]` — fácil pero O(n²).

**Qué costó:**  
- Probar requería compilar y correr consola cada cambio.
- No podía testear `EsDniValido` sin menú.
- Copiar-paste a GUI = duplicación de código.

---

## 2026-11-20 — Versión 1.0 (Capas: Biblioteca_Clases)

**Qué hice:**  
Creé proyecto `Biblioteca_Clases` (Class Library). Moví `Solicitud` + `GestorSolicitudes`.  
`Ejecucion/Program.cs` ahora solo hace `new GestorSolicitudes()` y llama métodos.  
`GUI/FormPrincipal` inyecta `GestorSolicitudes` en constructor.

**Qué aprendí:**  
- **Dependency Injection manual**: `readonly GestorSolicitudes _gestor = new(...);` en UI.
- `HashSet<string>` con `StringComparer.OrdinalIgnoreCase` para IDs únicos case-insensitive O(1).
- `ObtenerComoArreglo()` retorna **copia defensiva** (`Array.Copy`) — evita que UI mutice estado interno.
- `GuardarArreglo` centraliza escritura atómica (trunca + escribe todo).

**Qué costó:**  
- Entender `project reference` (`dotnet add reference ../Biblioteca_Clases`).
- `GUI` necesitaba `<UseWindowsForms>true</UseWindowsForms>` en csproj.
- `PSeInt` no tiene archivos ni clases → tuve que reescribir algos con arreglos paralelos.

---

## 2026-11-22 — PSeInt (Algoritmia pura)

**Qué hice:**  
`MesaDePartesDigital.psc` con 6 arreglos paralelos: `ids[101]`, `dnis[101]`, `nombres[101]`, `asuntos[101]`, `fechas[101]`, `estados[101]`.  
Subprocesos: `RegistrarSolicitud`, `ListarSolicitudes`, `BuscarPorDni`, `ActualizarEstado`, `EliminarSolicitud`, `OrdenarSolicitudes`, `VerResumen`.  
Funciones auxiliares: `EsDniValido`, `EsEstadoValido`, `FormatearCorrelativo`, `DebeIntercambiar`, `Pausa`.

**Qué aprendí:**  
- **Arreglos paralelos = dolor**: eliminar = shift manual de 6 arrays (`Para i <- pos Hasta total-1`). En C# `List.RemoveAt` o `List.Where`.
- **Índices 1-based vs 0-based**: PSeInt usa 1-based por defecto → `Dimension ids[101]` para que `ids[100]` exista.
- **Sin reloj del sistema**: `fechaSistema <- "30/11/2026"` hardcodeado.
- **Validación DNI idéntica**: recorrer chars `Para i <- 0 Hasta 8` y chequear `c < "0" O c > "9"`.

**Transferencia:**  
La lógica de `EsDniValido`, `FormatearNombre`, `DebeIntercambiar` (Burbuja) es **la misma** que en C#. Solo cambia sintaxis.

---

## 2026-11-25 — GUI WinForms (DataBinding)

**Qué hice:**  
`FormPrincipal.cs` todo código (sin Designer).  
`dgvTabla.DataSource = lista` — **DataBinding** automático muestra propiedades públicas de `Solicitud`.  
`CellClick` → llena `txtId`, `txtDni`, `txtNombre`, `txtAsunto`, `cmbEstado.SelectedItem`.

**Qué aprendí:**  
- `DataGridView.AutoSizeColumnsMode = Fill` reparte ancho.
- `SelectionMode = FullRowSelect` + `ReadOnly = true` evita edición accidental.
- `ComboBox.DropDownStyle = DropDownList` fuerza selección de catálogo.
- `PictureBox.SizeMode = Zoom` para escudo sin deformar.
- `Application.EnableVisualStyles()` en `Program.cs` para look moderno.

**Qué costó:**  
- `san_ramon.png` no copiaba a `bin/Debug` → `Copy to Output Directory: Copy if newer` en csproj.
- `FormPrincipal` heredando `Form` vs `UserControl` — decidí `Form` directo.

---

## 2026-11-28 — Strategy Pattern (Ordenamiento)

**Qué hice:**  
Vi `OrdenarBurbuja(string criterio)` hardcodeado en `GestorSolicitudes`.  
Pensé: "¿Y si mañana piden QuickSort? ¿O MergeSort? ¿O ordenar por fecha?"  
Creé carpeta `Ordenamiento/`:
- `IOrdenadorSolicitudes` (interfaz)
- `OrdenadorBurbuja` (legado, O(n²), estable)
- `OrdenadorNativo` (usa `List.Sort` → Introsort O(n log n))
- `OrdenadorFactory.Crear("burbuja"|"nativo", "id"|"nombre")`

Agregué a `GestorSolicitudes`:
- `Ordenar(IOrdenadorSolicitudes)` — nuevo, Open/Closed
- `OrdenarYGuardar(IOrdenadorSolicitudes)` — conveniencia UI
- `OrdenarBurbuja(string)` → `[Obsolete]` delega a `OrdenadorBurbuja`

**Qué aprendí:**  
- **Strategy Pattern real**: algoritmo intercambiable en runtime sin `if/else` en cliente.
- `Array.Sort` usa QuickSort inestable; `List.Sort` con delegado también. Para estabilidad haría MergeSort manual, pero para este caso no importa.
- `OrdenadorFactory` = Simple Factory (no Factory Method ni Abstract Factory) — suficiente aquí.
- **Open/Closed Principle**: agregar `OrdenadorMergeSort` = nueva clase, cero cambios en `GestorSolicitudes`.

**Transferencia:**  
Apliqué patrón GoF aprendido en teoría a código real. Antes solo sabía definición de libro.

---

## 2026-11-30 — Tests xUnit (Primera vez)

**Qué hice:**  
Proyecto `Biblioteca_Clases.Tests` con xUnit + `coverlet.collector`.  
Clase base `GestorSolicitudesTests` implementa `IDisposable` → cada test tiene archivo temporal único (`Guid.NewGuid()` en nombre).  
`SembrarDatos()` helper para poblar 4 registros.

Tests clave:
- `Theory` + `InlineData` para `EsDniValido` (9 casos) y `FormatearNombre` (6 casos).
- `GenerarIdUnico`: regex `^SOL-\d{14}-[A-F0-9]{4}$` + 100 únicos seguidos.
- CRUD round-trip: registrar → leer → actualizar → eliminar.
- Burbuja vs Nativo: mismo contrato, distinta complejidad.
- Estabilidad Burbuja: dos "Ana" mantienen orden inserción.
- Factory: case-insensitive, error algoritmo inválido.

**Qué aprendí:**  
- `IDisposable` en test class = `Dispose()` corre al final de **cada** test (xUnit crea instancia por test).
- `Path.GetTempPath()` + `Guid` = aislamiento total, sin limpieza manual.
- `Theory`/`InlineData` evita duplicar tests para casos borde.
- `Assert.Matches(regex, string)` para validar formato ID.
- `coverlet` genera `coverage.json` — puedo ver qué líneas faltan.

**Qué costó:**  
- `dotnet test` no encontraba tests al principio → faltaba `<IsTestProject>true</IsTestProject>` en csproj.
- `using System.IO;` olvidado en `OrdenamientoTests.cs`.

---

## 2026-12-01 — Documentación + README + Bitácora

**Qué hice:**  
Escribí `README.md` (arquitectura, Big-O, persistencia, validaciones, tests, bitácora, próximos pasos).  
Escribí este `BITACORA.md`.  
Agregué comentarios XML completos en `Solicitud.cs`, `GestorSolicitudes.cs`, `Ordenamiento/*.cs`.

**Qué aprendí:**  
- **Multi-targeting**: la librería apunta a `net472` (para Consola/GUI en .NET Framework) y `net8.0` (para tests xUnit). Un solo código, dos targets (`<TargetFrameworks>`).
- **Escribir obliga a entender**: al documentar Big-O de cada método, me di cuenta que `Eliminar` hace `GuardarArreglo` (O(n)) + `HashSet.Remove` (O(1)) = O(n) total.
- **Comentarios XML ≠ comentarios de código**: XML = contrato público (IntelliSense, docs); comentarios internos = "por qué" no "qué".
- **README "amateur" pero completo**: decidí tono personal, no corporativo. Incluye tabla de complejidad, bitácora, próximos pasos reales.

---

## 🎓 Resumen de transferencia de conocimiento (Criterio 6)

| Conocimiento origen | Aplicación en proyecto | Evidencia |
|---------------------|------------------------|-----------|
| Estructuras de datos (HashSet O(1)) | `_idsEnSesion` para unicidad IDs | `GestorSolicitudes.cs:15-21` |
| Algoritmia (Burbuja O(n²), Introsort O(n log n)) | `OrdenadorBurbuja` vs `OrdenadorNativo` | `Ordenamiento/*.cs` |
| Patrones GoF (Strategy, Simple Factory) | `IOrdenadorSolicitudes` + `OrdenadorFactory` | `Ordenamiento/*.cs` |
| Principios SOLID (SRP, OCP, DIP) | Capas, inyección, interfaz ordenamiento | Arquitectura completa |
| Testing (xUnit, Theory, AAA, Dispose pattern) | `Biblioteca_Clases.Tests` | `*.Tests.cs` |
| Pseudocódigo → Código real | PSeInt → C# (mismos algoritmos) | `MesaDePartesDigital.psc` vs `GestorSolicitudes.cs` |
| DataBinding WinForms | `dgvTabla.DataSource = lista` | `FormPrincipal.cs:233-239` |
| Serialización CSV custom | `ToString` / `DesdeLinea` con escape `|` | `Solicitud.cs:22-43` |

---

## 🔍 Oportunidades detectadas autónomamente (Criterio 4)

| Oportunidad | Estado | Por qué la detecté |
|-------------|--------|-------------------|
| Tests unitarios | ✅ Hecho | Sin tests no puedo refactorizar ordenamiento con confianza |
| Strategy Pattern ordenamiento | ✅ Hecho | `OrdenarBurbuja` hardcodeado viola Open/Closed |
| Documentación técnica | ✅ Hecho | Sin README/Bitácora no hay evidencia de decisiones |
| Separación capas real | ✅ Hecho | Monolito original no reutilizable en GUI/PSeInt |
| HashSet vs List para unicidad | ✅ Hecho | `List.Contains` O(n) innecesario |
| DataBinding vs manual grid fill | ✅ Hecho | `DataSource` ahorra 50 líneas de código repetitivo |
| Paginación GUI | ⏳ Pendiente | `DataGridView` carga todo en memoria — no escala |
| Exportar CSV/PDF | ⏳ Pendiente | Requisito real de mesa de partes |
| Logging estructurado | ⏳ Pendiente | `Console.WriteLine` no sirve en prod |
| CI/CD GitHub Actions | ⏳ Pendiente | Automatizar build + test en push |

---

## 📝 Conclusión personal

Empecé con **un archivo `.cs` de 500 líneas** y terminé con:
- 3 proyectos funcionales (Consola, GUI, Tests) + 1 librería compartida
- Pseudocódigo PSeInt equivalente
- Arquitectura en capas con principios SOLID aplicados
- Strategy Pattern para ordenamiento extensible
- Tests unitarios con cobertura de casos borde
- Documentación técnica honesta (README + Bitácora)

**Lo más valioso**: entender **por qué** separar responsabilidades, no solo **cómo**.  
Cada refactor (monolito → capas → Strategy → Tests) resolvió un dolor real que tenía.

---

*Bitácora viva — actualizar en cada iteración futura*  
*David — Diciembre 2026*