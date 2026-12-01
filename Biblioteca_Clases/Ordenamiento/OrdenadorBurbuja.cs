using System;
using System.Collections.Generic;

namespace Biblioteca_Clases.Ordenamiento
{
    /// <summary>
    /// Implementación clásica de Bubble Sort (Burbuja) para <see cref="Solicitud"/>.
    /// <para><strong>Uso didáctico:</strong> O(n²) — solo para datasets pequeños (menos de 1000).</para>
    /// <para><strong>Ventaja:</strong> Estable, in-place, sin recursión, fácil de auditar.</para>
    /// </summary>
    public sealed class OrdenadorBurbuja : IOrdenadorSolicitudes
    {
        private readonly string _criterio;

        /// <summary>
        /// Crea un ordenador Burbuja para el criterio dado.
        /// </summary>
        /// <param name="criterio">"id" o "nombre" (case-insensitive). Otro valor = "nombre".</param>
        public OrdenadorBurbuja(string criterio = "nombre")
        {
            _criterio = criterio?.Trim().ToLowerInvariant() ?? "nombre";
        }

        public string Nombre => $"Burbuja ({(_criterio == "id" ? "ID" : "Nombre")})";

        public string ComplejidadPromedio => "O(n²)";

        public Solicitud[] Ordenar(Solicitud[] solicitudes)
        {
            if (solicitudes == null || solicitudes.Length <= 1) return solicitudes;

            bool porId = _criterio == "id";
            int n = solicitudes.Length;

            // Bubble Sort clásico con bandera de optimización (early exit si no hay intercambios)
            for (int i = 0; i < n - 1; i++)
            {
                bool intercambiado = false;
                for (int j = 0; j < n - i - 1; j++)
                {
                    int cmp = porId
                        ? string.Compare(solicitudes[j].Id, solicitudes[j + 1].Id, StringComparison.OrdinalIgnoreCase)
                        : string.Compare(solicitudes[j].NombreCompleto, solicitudes[j + 1].NombreCompleto, StringComparison.OrdinalIgnoreCase);

                    if (cmp > 0)
                    {
                        var temp = solicitudes[j];
                        solicitudes[j] = solicitudes[j + 1];
                        solicitudes[j + 1] = temp;
                        intercambiado = true;
                    }
                }
                if (!intercambiado) break; // optimización: ya está ordenado
            }

            return solicitudes;
        }
    }
}