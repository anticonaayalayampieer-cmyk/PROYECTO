# Bitácora del Proyecto — Mesa de Partes Digital

> Documento de registro de decisiones, hallazgos de campo, diseño algorítmico, pruebas y aprendizaje.
> La información proviene del informe técnico del proyecto (Periodo 2026-2).

---

## 1. Datos generales

| Campo | Detalle |
|-------|---------|
| Proyecto | Sistema de Mesa de Partes Digital |
| Institución | I.E. Emblemática San Ramón de Cajamarca |
| Curso | Fundamentos de Programación (CIIN1205P) |
| Periodo | 2026-2 |
| Tipo de entrega | Informe técnico y evaluación final |

El objetivo del proyecto es reemplazar el registro y seguimiento manual de trámites por un prototipo estructurado que garantice persistencia, validación y trazabilidad de los expedientes.

---

## 2. Contexto y diagnóstico del problema

### 2.1 Proceso observado

Durante la visita de campo del 28/10/2026 se verificó que la recepción, registro y seguimiento documentario se realizan de forma manual mediante libros físicos, fichas de papel y archivadores. El flujo consta de seis pasos:

1. Redacción manual del trámite por el solicitante.
2. Reunión de anexos físicos.
3. Atención presencial en ventanilla.
4. Transcripción manual de los datos en el libro de registro.
5. Entrega de cargo sellado y firmado.
6. Archivo y derivación manual a las áreas correspondientes, sin registro digital centralizado.

### 2.2 Métricas obtenidas

| Indicador | Valor observado |
|-----------|-----------------|
| Tiempo promedio de búsqueda de expedientes | Más de 15 minutos |
| Reportes de extravío temporal | 70 % |
| Registro digital centralizado | Inexistente |
| Consulta inmediata de estado | Inexistente |

### 2.3 Análisis causa-efecto

Se aplicó un diagrama de Ishikawa organizando las causas en cinco familias: métodos y materiales, tecnología, mano de obra, medición y control, y entorno. La conclusión fue que la ineficiencia es sistémica: el flujo manual se combina con la ausencia de un sistema local, la sobrecarga del personal, la falta de códigos y estados, y la dependencia de una red inestable. La solución debía atacar varias causas a la vez.

---

## 3. Delimitación del sistema

### 3.1 Entradas

- DNI del solicitante (validado a 8 dígitos numéricos).
- Nombres y apellidos completos.
- Asunto o descripción del trámite.
- Criterio de búsqueda o filtro.
- Nuevo estado del expediente.

### 3.2 Procesos

- Validación de formato y obligatoriedad de campos.
- Generación automática de código único y fecha/hora de registro.
- Asignación inicial del estado `Pendiente`.
- Filtrado de la lista de pendientes.
- Búsqueda secuencial.
- Ordenamiento lógico.
- Lectura y escritura persistente en `solicitudes.txt`.

### 3.3 Salidas

- Confirmaciones de registro o mensajes de error.
- Vista de trámites pendientes.
- Reportes tabulados de solicitudes.
- Resultados de búsqueda por DNI.
- Actualización de estados.
- Archivo persistente actualizado.

---

## 4. Requerimientos del sistema

| Código | Requerimiento |
|--------|---------------|
| RF-01 | Registro validado: DNI de 8 dígitos, nombre y asunto no vacíos. |
| RF-02 | Identificador y fecha automáticos; estado inicial `Pendiente`. |
| RF-03 | Lista de pendientes filtrada por estado. |
| RF-04 | Listado general y búsqueda por DNI. |
| RF-05 | Actualización de estado, ordenamiento y eliminación con respaldo en archivo. |
| RNF-01 | Persistencia local sin motores externos ni internet. |
| RNF-02 | Resiliencia ante entradas inválidas y reutilización de la lógica en consola y GUI. |

La lista de pendientes técnicos quedó cerrada con la validación funcional del 30/11/2026, las evidencias fotográficas y la declaración de uso de IA.

---

## 5. Alternativas y solución seleccionada

### 5.1 Alternativas evaluadas

- **Alternativa 1 — Gestión en memoria volátil:** rápida, pero pierde todos los registros al cerrar la aplicación.
- **Alternativa 2 — Desarrollo propio con persistencia en archivo plano:** código propio en C# estructurado en clases y módulos, persistencia real en disco, bajo consumo y operación sin internet.
- **Alternativa 3 — Solución tercerizada (SaaS):** despliegue rápido, pero con costos elevados, dependencia de internet y pérdida de control algorítmico.

### 5.2 Comparación

| Criterio | Alternativa 1 | Alternativa 2 (seleccionada) | Alternativa 3 |
|----------|---------------|------------------------------|----------------|
| Persistencia | Inexistente | Permanente en disco local | En servidores del proveedor |
| Infraestructura | Mínima | Mínima, sin internet | Internet estable y hosting |
| Costo | S/ 0.00 (no viable) | Desarrollo propio (referencia S/ 1,800.00) | S/ 3,500.00 a S/ 6,000.00 o suscripción mensual |
| Control | Alto | Total | Bajo |

### 5.3 Justificación

Se seleccionó la Alternativa 2 porque conserva los expedientes en disco, funciona en equipos administrativos básicos sin internet, evita costos de licenciamiento y permite aplicar los fundamentos de programación modular.

---

## 6. Diseño algorítmico

### 6.1 Arquitectura modular

La lógica se dividió en tres responsabilidades:

1. Modelado de la entidad `Solicitud` y serialización en texto plano.
2. Operaciones de validación, registro, listado, búsqueda, actualización, eliminación y ordenamiento en `GestorSolicitudes`.
3. Capas de interacción con el usuario: consola e interfaz gráfica.

### 6.2 Algoritmos implementados

| Operación | Estrategia | Complejidad |
|-----------|------------|-------------|
| Registro | Validación con `Repetir-Hasta Que` y campos obligatorios | O(1) |
| Búsqueda por DNI | Búsqueda secuencial | O(n) |
| Ordenamiento | Método de la burbuja por nombre o ID | O(n²) |
| Actualización | Búsqueda por ID y validación de catálogo de estados | O(n) |
| Eliminación | Búsqueda y desplazamiento de elementos | O(n) |
| Resumen por estado | Conteo en un recorrido | O(n) |

### 6.3 Correspondencia con PSeInt

El archivo `MesaDePartesDigital.psc` mantiene correspondencia uno a uno con los módulos del proyecto en C#: registro, listado, búsqueda, actualización, eliminación, ordenamiento y resumen, además de las funciones auxiliares de validación y formateo.

---

## 7. Implementación y control de versiones

### 7.1 Repositorio

Se configuró un repositorio remoto en GitHub con Git, junto con archivos `.gitignore` y `.gitattributes` para Visual Studio. Esto permitió mantener trazabilidad de los cambios y trabajo colaborativo.

### 7.2 Organización de la solución en C#

| Proyecto | Contenido |
|----------|-----------|
| `Biblioteca_Clases` | `Solicitud.cs` y `GestorSolicitudes.cs`: modelo, validaciones, ordenamiento y persistencia. |
| `Ejecucion` | Interfaz de consola interactiva con menú cíclico y control de excepciones. |
| `GUI` | Interfaz de escritorio en Windows Forms con identidad institucional. |
| `PROYECTO` | Proyecto base de pruebas estructuradas y manejo de arreglos. |

La separación aplica el principio de responsabilidad única y permite que la misma lógica sea consumida por dos interfaces distintas.

### 7.3 Elementos clave del código

- Serialización con delimitador `|` y escape del carácter dentro de los campos.
- Validación de DNI y de campos obligatorios.
- Generación de identificador único `SOL-YYYYMMDDHHmmss`.
- Persistencia con `StreamWriter` y `File.ReadAllLines`.

---

## 8. Validación y pruebas

### 8.1 Prueba con usuario final

El 30/11/2026 se realizó una sesión práctica en la Secretaría de la institución. La secretaria encargada operó el sistema en un entorno de prueba aislado con registros simulados, sin alterar la documentación oficial. Se verificó la facilidad de uso, la claridad de los mensajes de validación y la rapidez de consulta frente al cuaderno físico.

### 8.2 Casos de prueba ejecutados

| ID | Caso | Resultado |
|----|------|-----------|
| CP-01 | Registro válido | Registrado y persistido correctamente. |
| CP-02 | DNI inválido | Rechaza el ingreso y solicita reintento. |
| CP-03 | Campo vacío | Bloquea el registro y exige texto válido. |
| CP-04 | Búsqueda por DNI | Localización en menos de un segundo o aviso de ausencia. |
| CP-05 | Prueba de usuario final | Operación intuitiva completada sin asistencia técnica. |
| CP-06 | Delimitador en el asunto | El carácter `|` se reemplaza y el registro se lee correctamente. |
| CP-07 | Texto en opción numérica | Muestra error y continúa sin cerrar el programa. |
| CP-08 | Archivo inexistente o vacío | Inicia con lista vacía y permite registrar. |
| CP-09 | Eliminación y ordenamiento | Elimina sin dejar huecos y ordena sin perder registros. |

### 8.3 Incidencias corregidas

1. El ingreso del carácter delimitador `|` en el asunto alteraba la lectura con `Split('|')`; se corrigió reemplazándolo por `-`.
2. El ingreso de texto en opciones numéricas generaba excepciones; se corrigió con `int.TryParse()` en los bucles de control.
3. Se verificó el arranque con archivo inexistente o vacío.
4. Se verificó la eliminación con desplazamiento y el ordenamiento posterior.

---

## 9. Aprendizaje autónomo y transferencia de conocimiento

### 9.1 Estrategia de aprendizaje

El equipo aplicó descomposición modular, experimentación controlada y revisión cruzada. El problema se dividió en cuatro responsabilidades (modelo, persistencia, consola y GUI), cada una resuelta por separado y luego integrada con datos simulados. Se consultó la documentación oficial de .NET y se usó la retroalimentación entre pares.

### 9.2 Oportunidad detectada de forma autónoma

Durante la prueba de usabilidad se identificó que la interfaz de consola obligaba al personal administrativo a recordar códigos y rutas. El equipo concluyó que la adopción dependía de una interfaz gráfica con etiquetas visibles, botones y mensajes claros. Esta decisión surgió del análisis de la prueba y no de una indicación del docente. En consecuencia, se separó la lógica en una biblioteca reutilizable, se construyó la GUI en Windows Forms y se mantuvo la consola como respaldo para pruebas.

### 9.3 Conocimientos incorporados

| Conocimiento | Aplicación |
|--------------|------------|
| Bibliotecas de clases (.dll) | Reutilización de `Solicitud` y `GestorSolicitudes` en consola y GUI. |
| Programación orientada a eventos y Windows Forms | Uso de `TextBox`, `DataGridView` y `MessageBox`. |
| Persistencia con `System.IO` | `StreamWriter`, `File.ReadAllLines` y serialización con delimitador. |
| Control de versiones con Git y GitHub | Trazabilidad de commits y trabajo colaborativo. |
| Traducción de pseudocódigo a C# | Arreglos paralelos y ordenamiento de burbuja. |

### 9.4 Marco normativo y ético

El proyecto se alinea con la Ley N.° 31170 (mesas de partes digitales) y el Decreto Legislativo N.° 1412 (Gobierno Digital). La validación con el personal administrativo se realizó en un entorno de prueba aislado con datos ficticios, respetando la Ley N.° 29733 de Protección de Datos Personales.

---

## 10. Principios de ingeniería aplicados

| Principio | Aplicación en el proyecto |
|-----------|---------------------------|
| Lógica proposicional y álgebra booleana | Validación de DNI y campos obligatorios. |
| Estructuras lineales y análisis algorítmico | Búsqueda secuencial O(n) y ordenamiento burbuja O(n²). |
| Ingeniería de software modular | Separación entre lógica de negocio y presentación. |
| Análisis causa-efecto | Diagrama de Ishikawa para priorizar causas raíz. |
| Teoría de colas | Modelado de la ventanilla única y los cuellos de botella. |
| Medición y control | Indicadores de línea base y comparación con el prototipo. |

---

## 11. Conclusiones

- El prototipo agiliza el registro y la consulta de expedientes, reduciendo los tiempos de búsqueda de más de 15 minutos a menos de un segundo.
- La arquitectura modular en C# con persistencia en archivo plano resuelve la pérdida de información sin requerir internet ni asumir costos de tercerización.
- El análisis causa-efecto permitió orientar la solución hacia la persistencia, la validación y la trazabilidad, y no solo hacia la digitalización del formulario.

---

## 12. Recomendaciones y trabajo futuro

1. Migrar el almacenamiento en archivo plano hacia un motor relacional local (SQLite o SQL Server) conforme aumente el volumen histórico.
2. Incorporar notificaciones electrónicas por correo ante cambios de estado, conforme a la Ley N.° 31170.
3. Añadir paginación en la interfaz gráfica y exportación de reportes.
4. Incorporar registro de logs y pruebas automatizadas en integración continua.

---

## 13. Cronología del proyecto

| Periodo | Actividad | Resultado |
|---------|-----------|-----------|
| Semana 10 | Levantamiento de información, delimitación y diseño preliminar en PSeInt | Repositorio configurado y rutinas iniciales de registro, listado y búsqueda. |
| Semanas 11-12 | Ordenamiento, actualización, eliminación y biblioteca de clases | `Biblioteca_Clases` operativa con persistencia en archivo plano. |
| Semanas 13-14 | Interfaz gráfica y prueba piloto con la secretaría | `FormPrincipal.cs` validado en entorno de prueba. |
| Semanas 15-16 | Consolidación del informe, anexos y presentación | Informe final, repositorio verificado y sustentación. |

---

*Bitácora sujeta a actualización en cada iteración del proyecto.*
*2026-2*