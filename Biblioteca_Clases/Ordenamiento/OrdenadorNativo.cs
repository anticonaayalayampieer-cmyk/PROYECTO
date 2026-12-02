using System;
using System.Collections.Generic;

namespace Biblioteca_Clases.Ordenamiento
{
    /// <summary>
    /// Ordenamiento usando <c>Array.Sort</c> / <c>List&lt;T&gt;.Sort</c> (Introsort: QuickSort + HeapSort + InsertionSort).
    /// <para><strong>Complejidad:</strong> O(n log n) promedio, O(n log n) peor caso (Introsort evita O(n²) de QuickSort puro).</para>
    /// <para><strong>Transferencia de conocimiento:</strong> Aplicación de algoritmo nativo optimizado del BCL
    /// en lugar de implementación manual, demostrando pragmatismo ingenieril.</para>
    /// </summary>
    public sealed class OrdenadorNativo : IOrdenadorSolicitudes
    {
        private readonly string _criterio;

        public OrdenadorNativo(string criterio = "nombre")
        {
            _criterio = criterio?.Trim().ToLowerInvariant() ?? "nombre";
        }

        public string Nombre => $"Nativo .NET ({(_criterio == "id" ? "ID" : "Nombre")})";

        public string ComplejidadPromedio => "O(n log n)";

        public Solicitud[] Ordenar(Solicitud[] solicitudes)
        {
            if (solicitudes == null || solicitudes.Length <= 1) return solicitudes;

            bool porId = _criterio == "id";

            // Array.Sort usa Introsort (híbrido QuickSort/HeapSort/InsertionSort) — estable para tipos primitivos,
            // pero para objetos usa QuickSort inestable. Usamos List.Sort con comparador personalizado.
            var lista = new List<Solicitud>(solicitudes);
            lista.Sort((a, b) => porId
                ? string.Compare(a.Id, b.Id, StringComparison.OrdinalIgnoreCase)
                : string.Compare(a.NombreCompleto, b.NombreCompleto, StringComparison.OrdinalIgnoreCase));

            // Copiar de vuelta al array original (in-place semantics)
            lista.CopyTo(solicitudes);
            return solicitudes;
        }
    }
}