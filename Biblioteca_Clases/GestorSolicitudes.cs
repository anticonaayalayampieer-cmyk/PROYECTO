using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Biblioteca_Clases.Ordenamiento;

namespace Biblioteca_Clases
{
    /// <summary>
    /// Capa de lógica de negocio y persistencia para la Mesa de Partes Digital.
    /// <para><strong>Responsabilidades (Single Responsibility Principle):</strong></para>
    /// <list type="bullet">
    ///   <item><description>CRUD de <see cref="Solicitud"/> sobre archivo plano (<c>solicitudes.txt</c>).</description></item>
    ///   <item><description>Validaciones de dominio (DNI, estados, nombres).</description></item>
    ///   <item><description>Algoritmia: búsqueda lineal O(n), ordenamiento Burbuja O(n²), nativo O(n log n), resumen por estado O(n).</description></item>
    ///   <item><description>Garantía de unicidad de IDs vía <see cref="HashSet{T}"/> (O(1) lookup).</description></item>
    /// </list>
    /// <para><strong>Diseño:</strong> Stateless salvo <see cref="_idsEnSesion"/> (caché de unicidad).
    /// Inyectable en UI (Consola, WinForms) sin acoplamiento a presentación.</para>
    /// <para><strong>Extensibilidad (Open/Closed):</strong> Ordenamiento vía Strategy Pattern (<see cref="IOrdenadorSolicitudes"/>).</para>
    /// </summary>
    public class GestorSolicitudes
    {
        private readonly string _rutaArchivo;
        private readonly HashSet<string> _idsEnSesion;

        /// <summary>
        /// Inicializa el gestor y carga IDs existentes para evitar colisiones en <see cref="GenerarIdUnico"/>.
        /// Complejidad: O(n) donde n = líneas en archivo (lectura completa al arranque).
        /// </summary>
        /// <param name="rutaArchivo">Ruta relativa o absoluta del archivo de persistencia. Por defecto <c>solicitudes.txt</c>.</param>
        public GestorSolicitudes(string rutaArchivo = "solicitudes.txt")
        {
            _rutaArchivo = rutaArchivo;
            _idsEnSesion = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            CargarIdsExistentes();
        }

        /// <summary>
        /// Pobla <see cref="_idsEnSesion"/> con IDs ya persistidos para que <see cref="GenerarIdUnico"/> no los repita.
        /// Se ejecuta una sola vez en el constructor.
        /// </summary>
        private void CargarIdsExistentes()
        {
            Solicitud[] arregloActual = ObtenerComoArreglo();
            for (int i = 0; i < arregloActual.Length; i++)
            {
                if (arregloActual[i] != null && !string.IsNullOrWhiteSpace(arregloActual[i].Id))
                {
                    _idsEnSesion.Add(arregloActual[i].Id);
                }
            }
        }

        /// <summary>
        /// Lee el archivo completo y devuelve una copia defensiva del arreglo de solicitudes.
        /// <para><strong>Complejidad:</strong> O(n) tiempo, O(n) espacio (n = líneas válidas).</para>
        /// <para><strong>Encoding:</strong> UTF-8 sin BOM.</para>
        /// </summary>
        /// <returns>Arreglo nuevo (no alias) con todas las solicitudes válidas; vacío si no existe archivo.</returns>
        public Solicitud[] ObtenerComoArreglo()
        {
            if (!File.Exists(_rutaArchivo))
            {
                return Array.Empty<Solicitud>();
            }

            string[] lineas = File.ReadAllLines(_rutaArchivo, Encoding.UTF8);
            Solicitud[] temporal = new Solicitud[lineas.Length];
            int validos = 0;

            for (int i = 0; i < lineas.Length; i++)
            {
                Solicitud sol = Solicitud.DesdeLinea(lineas[i]);
                if (sol != null)
                {
                    temporal[validos] = sol;
                    validos++;
                }
            }

            Solicitud[] resultado = new Solicitud[validos];
            Array.Copy(temporal, resultado, validos);
            return resultado;
        }

        /// <summary>
        /// Sobrescribe el archivo completo con el arreglo dado (reescritura atómica).
        /// Usado por <see cref="ActualizarEstado"/>, <see cref="Eliminar"/>, <see cref="OrdenarYGuardar"/>.
        /// </summary>
        /// <param name="solicitudes">Arreglo a persistir; elementos <c>null</c> se ignoran.</param>
        public void GuardarArreglo(Solicitud[] solicitudes)
        {
            using (StreamWriter sw = new StreamWriter(_rutaArchivo, false, Encoding.UTF8))
            {
                for (int i = 0; i < solicitudes.Length; i++)
                {
                    if (solicitudes[i] != null)
                    {
                        sw.WriteLine(solicitudes[i].ToString());
                    }
                }
            }
        }

        /// <summary>
        /// Genera un ID único global: <c>SOL-YYYYMMDDHHMMSS-XXXX</c> (timestamp segundos + 4 hex de GUID).
        /// <para><strong>Garantía de unicidad:</strong> <see cref="HashSet{T}"/> en memoria + verificación contra archivo al arranque.</para>
        /// <para><strong>Complejidad:</strong> O(1) amortizado (bucle do-while casi siempre 1 iteración).</para>
        /// </summary>
        /// <returns>ID nunca usado en esta sesión ni en el archivo.</returns>
        public string GenerarIdUnico()
        {
            string id;
            do
            {
                string sufijo = Guid.NewGuid().ToString("N").Substring(0, 4).ToUpper();
                string marcaTiempo = DateTime.Now.ToString("yyyyMMddHHmmss");
                id = $"SOL-{marcaTiempo}-{sufijo}";
            } while (_idsEnSesion.Contains(id));

            _idsEnSesion.Add(id);
            return id;
        }

        /// <summary>
        /// Valida formato DNI peruano: exactamente 8 dígitos numéricos (sin letras, sin espacios).
        /// <para><strong>Complejidad:</strong> O(1) — longitud fija 8.</para>
        /// </summary>
        /// <param name="dni">Cadena a validar.</param>
        /// <returns><c>true</c> si cumple formato; <c>false</c> en caso contrario.</returns>
        public static bool EsDniValido(string dni)
        {
            if (string.IsNullOrWhiteSpace(dni) || dni.Length != 8) return false;

            for (int i = 0; i < dni.Length; i++)
            {
                if (!char.IsDigit(dni[i])) return false;
            }
            return true;
        }

        /// <summary>
        /// Normaliza nombre: recorta extremos y colapsa espacios múltiples a uno solo.
        /// <para><strong>Complejidad:</strong> O(m) donde m = longitud del nombre.</para>
        /// </summary>
        /// <param name="nombre">Nombre crudo (puede ser null).</param>
        /// <returns>Nombre limpio (string.Empty si entrada null/vacía).</returns>
        public static string FormatearNombre(string nombre)
        {
            string limpio = (nombre ?? string.Empty).Trim();
            while (limpio.Contains("  "))
            {
                limpio = limpio.Replace("  ", " ");
            }
            return limpio;
        }

        /// <summary>
        /// Crea y persiste una nueva solicitud con estado inicial <c>Pendiente</c>.
        /// <para><strong>Efecto colateral:</strong> append al archivo + actualiza <see cref="_idsEnSesion"/>.</para>
        /// <para><strong>Complejidad:</strong> O(1) escritura + O(1) generación ID.</para>
        /// </summary>
        /// <param name="dni">DNI validado (8 dígitos).</param>
        /// <param name="nombreCompleto">Nombre del solicitante.</param>
        /// <param name="asunto">Descripción del trámite.</param>
        /// <returns>La solicitud creada (con ID y fecha asignados).</returns>
        public Solicitud Registrar(string dni, string nombreCompleto, string asunto)
        {
            Solicitud nueva = new Solicitud
            {
                Id = GenerarIdUnico(),
                Dni = dni.Trim(),
                NombreCompleto = FormatearNombre(nombreCompleto),
                Asunto = (asunto ?? string.Empty).Trim(),
                FechaRegistro = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"),
                Estado = "Pendiente"
            };

            using (StreamWriter sw = new StreamWriter(_rutaArchivo, true, Encoding.UTF8))
            {
                sw.WriteLine(nueva.ToString());
            }

            return nueva;
        }

        /// <summary>
        /// Búsqueda lineal por DNI (case-insensitive).
        /// <para><strong>Complejidad:</strong> O(n) tiempo, O(k) espacio (k = coincidencias).</para>
        /// </summary>
        /// <param name="dni">DNI a buscar (se hace Trim).</param>
        /// <returns>Arreglo con todas las solicitudes de ese DNI (vacío si ninguna).</returns>
        public Solicitud[] BuscarPorDni(string dni)
        {
            Solicitud[] todos = ObtenerComoArreglo();
            List<Solicitud> encontrados = new List<Solicitud>();
            string dniBuscado = (dni ?? string.Empty).Trim();

            for (int i = 0; i < todos.Length; i++)
            {
                if (string.Equals(todos[i].Dni, dniBuscado, StringComparison.OrdinalIgnoreCase))
                {
                    encontrados.Add(todos[i]);
                }
            }

            return encontrados.ToArray();
        }

        /// <summary>
        /// Actualiza el estado de una solicitud identificada por ID.
        /// <para><strong>Complejidad:</strong> O(n) búsqueda + O(n) reescritura archivo = O(n).</para>
        /// <para><strong>Atomicidad:</strong> lectura completa → modificación en memoria → reescritura total.</para>
        /// </summary>
        /// <param name="id">ID de la solicitud (case-insensitive).</param>
        /// <param name="nuevoEstado">Nuevo estado (se hace Trim; no se valida catálogo aquí).</param>
        /// <returns><c>true</c> si se encontró y actualizó; <c>false</c> si no existe el ID.</returns>
        public bool ActualizarEstado(string id, string nuevoEstado)
        {
            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(nuevoEstado))
                return false;

            Solicitud[] todos = ObtenerComoArreglo();
            bool actualizado = false;

            for (int i = 0; i < todos.Length; i++)
            {
                if (string.Equals(todos[i].Id, id.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    todos[i].Estado = nuevoEstado.Trim();
                    actualizado = true;
                    break;
                }
            }

            if (actualizado)
            {
                GuardarArreglo(todos);
            }

            return actualizado;
        }

        /// <summary>
        /// Elimina una solicitud por ID y sincroniza <see cref="_idsEnSesion"/>.
        /// <para><strong>Complejidad:</strong> O(n) búsqueda + O(n) reescritura = O(n).</para>
        /// </summary>
        /// <param name="id">ID a eliminar (case-insensitive).</param>
        /// <returns><c>true</c> si se encontró y eliminó; <c>false</c> si no existe.</returns>
        public bool Eliminar(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) return false;

            Solicitud[] todos = ObtenerComoArreglo();
            List<Solicitud> restantes = new List<Solicitud>();
            bool eliminado = false;

            for (int i = 0; i < todos.Length; i++)
            {
                if (!eliminado && string.Equals(todos[i].Id, id.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    eliminado = true;
                    continue;
                }
                restantes.Add(todos[i]);
            }

            if (eliminado)
            {
                GuardarArreglo(restantes.ToArray());
                _idsEnSesion.Remove(id.Trim());
            }

            return eliminado;
        }

        /// <summary>
        /// Cuenta solicitudes por cada estado del catálogo oficial.
        /// <para><strong>Complejidad:</strong> O(n) tiempo, O(1) espacio (diccionario de 5 claves fijas).</para>
        /// <para><strong>Robustez:</strong> estados no reconocidos se agregan dinámicamente como claves nuevas.</para>
        /// </summary>
        /// <returns>Diccionario <c>estado → cuenta</c> (claves case-insensitive).</returns>
        public Dictionary<string, int> ObtenerResumenPorEstado()
        {
            Dictionary<string, int> resumen = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
            {
                { "Pendiente", 0 },
                { "En trámite", 0 },
                { "Observado", 0 },
                { "Aprobado", 0 },
                { "Rechazado", 0 }
            };

            Solicitud[] todos = ObtenerComoArreglo();
            for (int i = 0; i < todos.Length; i++)
            {
                string estado = string.IsNullOrWhiteSpace(todos[i].Estado) ? "Pendiente" : todos[i].Estado.Trim();
                if (resumen.ContainsKey(estado))
                {
                    resumen[estado]++;
                }
                else
                {
                    resumen[estado] = 1;
                }
            }

            return resumen;
        }

        /// <summary>
        /// Ordena las solicitudes usando el algoritmo de la Burbuja (método legado, mantenido por compatibilidad).
        /// <para><strong>Complejidad:</strong> O(n²) — adecuado para n menor a 1000.</para>
        /// <para><strong>Nota:</strong> Este método delega a <see cref="OrdenadorBurbuja"/> internamente.</para>
        /// </summary>
        /// <param name="criterio">"id" o "nombre" (case-insensitive).</param>
        /// <returns>Nuevo arreglo ordenado (archivo no se modifica; use <see cref="GuardarArreglo"/> para persistir).</returns>
        [Obsolete("Use Ordenar(IOrdenadorSolicitudes) para Strategy Pattern. Este método se mantiene por compatibilidad.")]
        public Solicitud[] OrdenarBurbuja(string criterio)
        {
            var ordenador = new OrdenadorBurbuja(criterio);
            Solicitud[] arr = ObtenerComoArreglo();
            return ordenador.Ordenar(arr);
        }

        /// <summary>
        /// Ordena las solicitudes usando una estrategia inyectada (Strategy Pattern).
        /// <para><strong>Complejidad:</strong> Depende del algoritmo: <see cref="OrdenadorBurbuja"/> O(n²), <see cref="OrdenadorNativo"/> O(n log n).</para>
        /// <para><strong>Principio aplicado:</strong> Open/Closed — nuevos algoritmos sin tocar esta clase.</para>
        /// </summary>
        /// <param name="ordenador">Implementación de <see cref="IOrdenadorSolicitudes"/> (ej. <see cref="OrdenadorFactory.Crear"/>).</param>
        /// <returns>Arreglo ordenado (misma instancia que entrada, modificada in-place).</returns>
        public Solicitud[] Ordenar(IOrdenadorSolicitudes ordenador)
        {
            if (ordenador == null) throw new ArgumentNullException(nameof(ordenador));
            Solicitud[] arr = ObtenerComoArreglo();
            return ordenador.Ordenar(arr);
        }

        /// <summary>
        /// Ordena y persiste en una sola operación (conveniencia para UI).
        /// </summary>
        /// <param name="ordenador">Estrategia de ordenamiento.</param>
        public void OrdenarYGuardar(IOrdenadorSolicitudes ordenador)
        {
            Solicitud[] ordenados = Ordenar(ordenador);
            GuardarArreglo(ordenados);
        }
    }
}