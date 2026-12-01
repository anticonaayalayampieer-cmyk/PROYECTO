# Mesa de Partes Digital - Colegio San Ramón

> Proyecto final de curso — 2026-2

---

## Descripción

Sistema para registrar y realizar seguimiento de trámites y documentos en una mesa de partes.
Implementado en **C# (.NET)** con tres interfaces:

- **Consola** (`Ejecucion/`) — menú en terminal usando `System.Console`.
- **GUI Windows Forms** (`GUI/`) — interfaz gráfica con `DataGridView`.
- **PSeInt** (`PSeInt/MesaDePartesDigital.psc`) — pseudocódigo del algoritmo (ordenamiento, búsqueda lineal y validaciones).

La lógica de negocio está separada de la presentación en `Biblioteca_Clases/`, de modo que se reutiliza en las tres versiones.

---

## Arquitectura

```
PROYECTO.sln
├── Biblioteca_Clases/          ← DLL: dominio + lógica + persistencia (multi-target net472 + net8.0)
│   ├── Solicitud.cs            ← Entidad (DTO con ToString/DesdeLinea)
│   ├── GestorSolicitudes.cs    ← CRUD, validaciones, algoritmos
│   └── Ordenamiento/           ← Strategy Pattern (Burbuja, Nativo .NET)
├── Ejecucion/                  ← Consola (Program.cs menú)
├── GUI/                        ← WinForms (FormPrincipal.cs)
├── PSeInt/                     ← Pseudocódigo + capturas de ejecución
└── Biblioteca_Clases.Tests/    ← Pruebas xUnit
```

**Principios aplicados:**

- **Single Responsibility**: `Solicitud` contiene datos; `GestorSolicitudes` concentra reglas de negocio y acceso a archivo.
- **Open/Closed**: el ordenamiento se resuelve mediante `IOrdenadorSolicitudes`, permitiendo agregar algoritmos sin modificar el gestor.
- **Dependency Inversion**: la interfaz de usuario recibe `GestorSolicitudes` por constructor.
- **DRY**: las validaciones (`EsDniValido`, `FormatearNombre`) son `static` y reutilizables.

---

## Complejidad algorítmica (Big-O)

| Operación | Estructura | Complejidad | Notas |
|-----------|------------|-------------|-------|
| Registrar | Append archivo | O(1) amortizado | ID único: timestamp + GUID (HashSet O(1) lookup) |
| Listar todo | Lectura completa | O(n) | n = líneas archivo |
| Buscar por DNI | Lineal | O(n) | Retorna `Solicitud[]` (puede haber varias por DNI) |
| Actualizar estado | Lectura + reescritura | O(n) | Atómico: lee todo → modifica → escribe todo |
| Eliminar | Lectura + reescritura | O(n) | Limpia `_idsEnSesion` también |
| Ordenar Burbuja | Arreglo in-place | O(n²) | Estable, con salida temprana optimizada |
| Ordenar Nativo | `List.Sort` (Introsort) | O(n log n) | QuickSort + HeapSort + InsertionSort híbrido |
| Resumen por estado | Un pase + Dictionary | O(n) | 5 claves fijas + dinámicas |

> El algoritmo Burbuja se mantiene por requisito académico. Para uso productivo se dispone de `OrdenadorNativo` mediante Strategy Pattern.

---

## Persistencia

Archivo plano `solicitudes.txt` (UTF-8 sin BOM), formato CSV con **pipe `|`** como delimitador:

```
SOL-20261101120000-A1B2|12345678|Juan Pérez|Constancia de matrícula|01/11/2026 12:00:00|Pendiente
```

- Los pipes internos se escapan a `/` (`LimpiarCampo`).
- Lectura: `File.ReadAllLines` → `Solicitud.DesdeLinea`.
- Escritura atómica: `StreamWriter(append:false)` reescribe todo (actualizar/eliminar/ordenar).
- Append: `StreamWriter(append:true)` solo para registrar un nuevo registro.

---

## Validaciones de dominio

| Regla | Ubicación | Comportamiento si falla |
|-------|-----------|-------------------------|
| DNI = 8 dígitos numéricos | `GestorSolicitudes.EsDniValido` | `false` / MessageBox en UI |
| Nombre/Asunto no vacío | `Registrar` + `FormatearNombre` | Trim + colapsa espacios dobles |
| Estados permitidos | ComboBox (GUI) / validación manual (Consola) | `Pendiente`, `En trámite`, `Observado`, `Aprobado`, `Rechazado` |
| ID único global | `GenerarIdUnico` + `HashSet` + verificación en archivo | Bucle `do-while` hasta obtener uno único |

---

## Pruebas (xUnit)

```
Biblioteca_Clases.Tests/
├── GestorSolicitudesTests.cs   ← CRUD, validaciones, ordenamiento legado, resumen
└── OrdenamientoTests.cs        ← Strategy: Burbuja vs Nativo, Factory, estabilidad
```

Ejecutar:

```bash
dotnet test Biblioteca_Clases.Tests/Biblioteca_Clases.Tests.csproj
```

Cobertura de pruebas:

- `EsDniValido`: 9 casos (válidos, inválidos, bordes, null).
- `FormatearNombre`: 6 casos (espacios, null, vacío).
- `GenerarIdUnico`: validación de formato por expresión regular + 100 identificadores consecutivos.
- CRUD completo: registrar → leer → actualizar → eliminar.
- Ordenamiento Burbuja: criterio nombre/id, estabilidad, arreglo vacío, un elemento.
- Ordenamiento Nativo: mismo contrato de ordenamiento, O(n log n).
- Factory: manejo case-insensitive y error ante algoritmo inválido.
- Integración: `GestorSolicitudes.Ordenar(IOrdenador)` + `OrdenarYGuardar`.

---

## Registro de aprendizaje

| Fecha | Actividad | Resultado |
|-------|-----------|-----------|
| 2026-11-15 | Versión monolítica en `PROYECTO/Program.cs` | Toda la lógica en `Main`, `static`, archivo hardcodeado y ordenamiento con `List<Solicitud>`. |
| 2026-11-20 | Separación de `Biblioteca_Clases` | Permite probar sin UI y reutilizar en Consola, GUI y PSeInt. |
| 2026-11-22 | Implementación en PSeInt | Arreglos paralelos; se identificó la dificultad de mantener seis arreglos sincronizados frente a `Solicitud[]` en C#. |
| 2026-11-25 | `HashSet` para IDs únicos | Se reemplazó `List.Contains` O(n) por búsqueda O(1) con `StringComparer.OrdinalIgnoreCase`. |
| 2026-11-28 | Strategy Pattern de ordenamiento | Se abstrajo `OrdenarBurbuja` en `IOrdenadorSolicitudes`, `OrdenadorBurbuja`, `OrdenadorNativo` y `OrdenadorFactory`. |
| 2026-11-30 | Pruebas con xUnit | Uso de `Theory`/`InlineData` para casos parametrizados e `IDisposable` para limpiar archivos temporales por prueba. |
| 2026-12-01 | Documentación y README | La documentación permitió identificar trabajo pendiente: paginación en GUI, exportación CSV y registro de logs. |

---

## Ejecución

### Requisitos

- .NET 8 SDK.
- Windows para la GUI WinForms; Consola y pruebas también se ejecutan en Linux/Mac.

### Consola

```bash
cd Ejecucion
dotnet run
```

### GUI

```bash
cd GUI
dotnet run
```

> Requiere `san_ramon.png` en `bin/Debug/net8.0-windows/` (incluido en el repositorio).

### Pruebas

```bash
dotnet test Biblioteca_Clases.Tests/Biblioteca_Clases.Tests.csproj
```

### PSeInt

Abrir `PSeInt/MesaDePartesDigital.psc` en PSeInt y ejecutar.

---

## Estructura de carpetas

```
PROYECTO/
├── PROYECTO.sln
├── README.md
├── BITACORA.md
├── Biblioteca_Clases/
│   ├── Biblioteca_Clases.csproj
│   ├── Solicitud.cs
│   ├── GestorSolicitudes.cs
│   └── Ordenamiento/
│       ├── IOrdenadorSolicitudes.cs
│       ├── OrdenadorBurbuja.cs
│       ├── OrdenadorNativo.cs
│       └── OrdenadorFactory.cs
├── Biblioteca_Clases.Tests/
│   ├── Biblioteca_Clases.Tests.csproj
│   ├── GestorSolicitudesTests.cs
│   └── OrdenamientoTests.cs
├── Ejecucion/
│   ├── Ejecucion.csproj
│   └── Program.cs
├── GUI/
│   ├── GUI.csproj
│   ├── FormPrincipal.cs
│   ├── FormPrincipal.resx
│   ├── Program.cs
│   └── san_ramon.png
└── PSeInt/
    ├── MesaDePartesDigital.psc
    ├── imagenes diagrama de frujo/
    └── Capturas de Pseudocodigo ejecutandose/
```

---

## Trabajo futuro

1. **Paginación en GUI** — `DataGridView` en modo virtual para grandes volúmenes de registros.
2. **Exportación CSV/Excel** — mediante `EPPlus` o `CsvHelper`.
3. **Filtros por fecha y estado** — `DateTimePicker` y ComboBox en la barra de herramientas.
4. **Registro de logs** — `Serilog` a archivo y consola.
5. **CI/CD** — GitHub Actions con `dotnet build` y `dotnet test` en cada push.
6. **Migración a SQLite** — `Microsoft.Data.Sqlite` para consultas SQL.
7. **API REST** — `ASP.NET Core Minimal API` con Swagger.

---

## Licencia y uso

Proyecto académico de uso libre para fines de aprendizaje.

---

*2026-2*