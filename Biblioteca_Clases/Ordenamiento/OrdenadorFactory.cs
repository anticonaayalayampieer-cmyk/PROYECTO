using System;

namespace Biblioteca_Clases.Ordenamiento
{
    /// <summary>
    /// Fábrica simple (Simple Factory) para obtener instancias de <see cref="IOrdenadorSolicitudes"/>.
    /// <para><strong>Principio:</strong> Encapsula la creación y permite agregar nuevos algoritmos sin cambiar clientes.</para>
    /// </summary>
    public static class OrdenadorFactory
    {
        /// <summary>
        /// Obtiene un ordenador por nombre de algoritmo y criterio.
        /// </summary>
        /// <param name="algoritmo">"burbuja" | "nativo" (case-insensitive). Default: "nativo".</param>
        /// <param name="criterio">"id" | "nombre" (case-insensitive). Default: "nombre".</param>
        /// <returns>Instancia lista para usar.</returns>
        /// <exception cref="ArgumentException">Si algoritmo no reconocido.</exception>
        public static IOrdenadorSolicitudes Crear(string algoritmo = "nativo", string criterio = "nombre")
        {
            string alg = (algoritmo ?? "nativo").Trim().ToLowerInvariant();
            string crit = (criterio ?? "nombre").Trim().ToLowerInvariant();

            return alg switch
            {
                "burbuja" => new OrdenadorBurbuja(crit),
                "nativo" => new OrdenadorNativo(crit),
                _ => throw new ArgumentException($"Algoritmo de ordenamiento no soportado: '{algoritmo}'. Use 'burbuja' o 'nativo'.")
            };
        }

        /// <summary>Lista de algoritmos disponibles para UI (ComboBox, menús, etc.).</summary>
        public static string[] AlgoritmosDisponibles => new[] { "burbuja", "nativo" };
    }
}