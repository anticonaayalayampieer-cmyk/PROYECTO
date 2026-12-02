using System;
using System.Collections.Generic;

namespace Biblioteca_Clases.Ordenamiento
{
    /// <summary>
    /// Contrato (Strategy Pattern) para algoritmos de ordenamiento de solicitudes.
    /// <para><strong>Principio aplicado:</strong> Open/Closed Principle — agregar nuevos algoritmos
    /// sin modificar <see cref="GestorSolicitudes"/>.</para>
    /// <para><strong>Transferencia de conocimiento:</strong> Refactorización de Burbuja hardcodeada
    /// a familia de algoritmos intercambiables (Burbuja, QuickSort nativo, MergeSort, etc.).</para>
    /// </summary>
    public interface IOrdenadorSolicitudes
    {
        /// <summary>
        /// Ordena el arreglo in-place y lo retorna para fluidez.
        /// </summary>
        /// <param name="solicitudes">Arreglo a ordenar (se modifica).</param>
        /// <returns>Mismo arreglo ordenado.</returns>
        Solicitud[] Ordenar(Solicitud[] solicitudes);

        /// <summary>Nombre legible del algoritmo (para UI/logs).</summary>
        string Nombre { get; }

        /// <summary>Complejidad teórica promedio (ej. "O(n²)", "O(n log n)").</summary>
        string ComplejidadPromedio { get; }
    }
}