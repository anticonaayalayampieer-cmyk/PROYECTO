using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Biblioteca_Clases
{
    /// <summary>
    /// Lógica de negocio, operaciones sobre arreglos, búsqueda, ordenamiento Burbuja
    /// y persistencia en archivo de texto.
    /// </summary>
    public class GestorSolicitudes
    {
        private readonly string _rutaArchivo;
        private readonly HashSet<string> _idsEnSesion;

        public GestorSolicitudes(string rutaArchivo = "solicitudes.txt")
        {
            _rutaArchivo = rutaArchivo;
            _idsEnSesion = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            CargarIdsExistentes();
        }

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

        public static bool EsDniValido(string dni)
        {
            if (string.IsNullOrWhiteSpace(dni) || dni.Length != 8) return false;

            for (int i = 0; i < dni.Length; i++)
            {
                if (!char.IsDigit(dni[i])) return false;
            }
            return true;
        }

        public static string FormatearNombre(string nombre)
        {
            string limpio = (nombre ?? string.Empty).Trim();
            while (limpio.Contains("  "))
            {
                limpio = limpio.Replace("  ", " ");
            }
            return limpio;
        }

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

        public Solicitud[] OrdenarBurbuja(string criterio)
        {
            Solicitud[] arr = ObtenerComoArreglo();
            int n = arr.Length;
            bool porId = string.Equals(criterio, "id", StringComparison.OrdinalIgnoreCase);

            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    int cmp;
                    if (porId)
                    {
                        cmp = string.Compare(arr[j].Id, arr[j + 1].Id, StringComparison.OrdinalIgnoreCase);
                    }
                    else
                    {
                        cmp = string.Compare(arr[j].NombreCompleto, arr[j + 1].NombreCompleto, StringComparison.OrdinalIgnoreCase);
                    }

                    if (cmp > 0)
                    {
                        Solicitud temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                    }
                }
            }

            return arr;
        }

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
    }
}