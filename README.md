# Mesa de Partes Digital - Colegio San Ramón

> Proyecto final de curso — **David** — 2026

---

## 🎯 De qué va esto

Sistema para registrar y hacer seguimiento de trámites/documentos en una mesa de partes.
Hecho en **C# (.NET 8)** con tres "caras":
- **Consola** (`Ejecucion/`) — menú en terminal, puro `System.Console`
- **GUI Windows Forms** (`GUI/`) — misma lógica, con DataGridView y botones bonitos
- **PSeInt** (`PSeInt/MesaDePartesDigital.psc`) — pseudocódigo para algoritmo (burbuja, búsqueda lineal, validaciones)

La idea era **separar la lógica de negocio** (`Biblioteca_Clases/`) de la presentación para reutilizarla en las tres versiones.

---

## 🏗️ Arquitectura (como la entiendo yo)

```
PROYECTO.sln
├── Biblioteca_Clases/          ← DLL: dominio + lógica + persistencia (multi-target net472 + net8.0)
│   ├── Solicitud.cs            ← Entidad (DTO con ToString/DesdeLinea)
│   ├── GestorSolicitudes.cs    ← CRUD, validaciones, algoritmos
│   └── Ordenamiento/           ← Strategy Pattern (Burbuja, Nativo .NET)
├── Ejecucion/                  ← Consola (Program.cs menú)
├── GUI/                        ← WinForms (FormPrincipal.cs)
├── PSeInt/                     ← Pseudocódigo + capturas ejecución
└── Biblioteca_Clases.Tests/    ← xUnit tests (CI ready)
```

**Principios que intenté aplicar:**
- **Single Responsibility**: `Solicitud` = datos, `GestorSolicitudes` = reglas + archivo
- **Open/Closed**: Ordenamiento vía `IOrdenadorSolicitudes` (agregar algoritmos sin tocar Gestor)
- **Dependency Inversion**: UI inyecta `GestorSolicitudes` (constructor), no lo crea estático
- **DRY**: Validaciones (`EsDniValido`, `FormatearNombre`) son `static` y reusables en todo lado

---

## 🧠 Complejidad algorítmica (Big-O)

| Operación | Estructura | Complejidad | Notas |
|-----------|------------|-------------|-------|
| Registrar | Append archivo | O(1) amortizado | ID único: timestamp + GUID (HashSet O(1) lookup) |
| Listar todo | Lectura completa | O(n) | n = líneas archivo |
| Buscar por DNI | Lineal | O(n) | Retorna `Solicitud[]` (puede haber varias por DNI) |
| Actualizar estado | Lectura + reescritura | O(n) | Atómico: lee todo → modifica → escribe todo |
| Eliminar | Lectura + reescritura | O(n) | Limpia `_idsEnSesion` también |
| Ordenar Burbuja | Arreglo in-place | O(n²) | Didáctico, estable, early-exit optimizado |
| Ordenar Nativo | `List.Sort` (Introsort) | O(n log n) | QuickSort + HeapSort + InsertionSort híbrido |
| Resumen por estado | Un pase + Dictionary | O(n) | 5 claves fijas + dinámicas |

> **Por qué Burbuja si es O(n²)?** Requisito didáctico del curso. En prod uso `OrdenadorNativo` (Strategy Pattern).

---

## 💾 Persistencia

Archivo plano `solicitudes.txt` (UTF-8 sin BOM), formato CSV con **pipe `|`** como delimitador:

```
SOL-20261101120000-A1B2|12345678|Juan Pérez|Constancia de matrícula|01/11/2026 12:00:00|Pendiente
```

- Pipes internos en datos se escapan a `/` (`LimpiarCampo`)
- Lectura: `File.ReadAllLines` → `Solicitud.DesdeLinea`
- Escritura atómica: `StreamWriter(append:false)` reescribe todo (actualizar/eliminar/ordenar)
- Append: `StreamWriter(append:true)` solo para registrar nuevo

---

## ✅ Validaciones de dominio

| Regla | Dónde | Qué pasa si falla |
|-------|-------|-------------------|
| DNI = 8 dígitos numéricos | `GestorSolicitudes.EsDniValido` | `false` / MessageBox en UI |
| Nombre/Asunto no vacío | `Registrar` + `FormatearNombre` | Trim + colapsa espacios dobles |
| Estados permitidos | ComboBox (GUI) / validación manual (Consola) | `Pendiente`, `En trámite`, `Observado`, `Aprobado`, `Rechazado` |
| ID único global | `GenerarIdUnico` + `HashSet` + check archivo | Bucle `do-while` hasta único |

---

## 🧪 Tests (xUnit)

```
Biblioteca_Clases.Tests/
├── GestorSolicitudesTests.cs   ← CRUD, validaciones, burbuja legacy, resumen
└── OrdenamientoTests.cs        ← Strategy: Burbuja vs Nativo, Factory, estabilidad
```

Correr:
```bash
dotnet test Biblioteca_Clases.Tests/Biblioteca_Clases.Tests.csproj
```

Cobertura mental (no tool):
- `EsDniValido`: 9 casos (válidos, inválidos, bordes, null)
- `FormatearNombre`: 6 casos (espacios, null, vacío)
- `GenerarIdUnico`: formato regex + 100 únicos seguidos
- CRUD round-trip: registrar → leer → actualizar → eliminar
- Burbuja: criterio nombre/id, estabilidad, vacío, 1 elemento
- Nativo: mismo contrato, O(n log n)
- Factory: strings case-insensitive, error algoritmo inválido
- Integración: `GestorSolicitudes.Ordenar(IOrdenador)` + `OrdenarYGuardar`

---

## 📚 Lo que aprendí (bitácora personal)

| Fecha | Qué hice | Qué me costó / Qué descubrí |
|-------|----------|----------------------------|
| 2026-11-15 | Versión monolítica en `PROYECTO/Program.cs` | Todo en `Main`, `static`, archivo hardcodeado, Burbuja con `List<Solicitud>` |
| 2026-11-20 | Separé `Biblioteca_Clases` | Entendí **por qué** capas: testear sin UI, reusar en Consola + GUI + PSeInt |
| 2026-11-22 | Porté a PSeInt | Arreglos paralelos (`ids[101]`, `nombres[101]`...) — dolor de cabeza mantener 6 arrays sincronizados; en C# `Solicitud[]` resuelve todo |
| 2026-11-25 | HashSet para IDs únicos | Antes usaba `List.Contains` O(n); ahora O(1). Aprendí `StringComparer.OrdinalIgnoreCase` |
| 2026-11-28 | Strategy Pattern ordenamiento | Vi `OrdenarBurbuja` hardcodeado y pensé "¿y si quiero QuickSort?". Creé `IOrdenadorSolicitudes`, `OrdenadorBurbuja`, `OrdenadorNativo`, `OrdenadorFactory`. **Open/Closed real**. |
| 2026-11-30 | Tests xUnit | Primera vez con xUnit. `Theory` + `InlineData` para validaciones parametrizadas. `IDisposable` para limpiar archivo temporal por test. |
| 2026-12-01 | Documentación + README | Escribir esto me obligó a ordenar ideas y ver huecos (falta paginación GUI, exportar CSV, logs) |

---

## 🚀 Cómo correr

### Requisitos
- .NET 8 SDK
- Windows (para GUI WinForms) — Consola y Tests corren en Linux/Mac también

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
> Necesita `san_ramon.png` en `bin/Debug/net8.0-windows/` (ya está en repo).

### Tests
```bash
dotnet test Biblioteca_Clases.Tests/Biblioteca_Clases.Tests.csproj
```

### PSeInt
Abrir `PSeInt/MesaDePartesDigital.psc` en PSeInt → F9 (ejecutar).

---

## 📂 Estructura de carpetas reales

```
PROYECTO/
├── PROYECTO.sln
├── README.md                    ← ESTE ARCHIVO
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
    ├── imagenes diagrama de frujo/   ← diagramas de flujo (draw.io / screenshots)
    └── Capturas de Pseudocodigo ejecutandose/  ← evidencias corrida
```

---

## 🔮 Próximos pasos (si tuviera más tiempo)

1. **Paginación en GUI** — `DataGridView` virtual mode para 10k+ registros
2. **Exportar CSV/Excel** — `EPPlus` o `CsvHelper`
3. **Filtros por fecha/estado** — `DateTimePicker` + ComboBox en toolbar
4. **Logging** — `Serilog` a archivo + consola
5. **CI/CD** — GitHub Actions: `dotnet build` + `dotnet test` en push
6. **Migración a SQLite** — `Microsoft.Data.Sqlite` para consultas SQL reales
7. **API REST** — `ASP.NET Core Minimal API` + Swagger

---

## 📄 Licencia / Uso

Proyecto académico — uso libre para aprendizaje.  
Si te sirve algo, ¡genial! Si encuentras bugs, avísame.

---

*Hecho con ❤️, café y muchas horas de debug — David, 2026*