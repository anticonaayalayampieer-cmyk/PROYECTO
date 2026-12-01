using System;

namespace Biblioteca_Clases
{
    /// <summary>
    /// Entidad de dominio que representa una solicitud registrada en la Mesa de Partes Digital.
    /// Inmutable por convención: sus propiedades se establecen al crear y no deberían mutarse
    /// salvo por <see cref="GestorSolicitudes.ActualizarEstado"/> o serialización.
    /// </summary>
    /// <remarks>
    /// <para><strong>Principio de ingeniería aplicado:</strong> Entidad anémica (DTO) con comportamiento
    /// de serialización encapsulado. Separación de datos (esta clase) y lógica de negocio (<see cref="GestorSolicitudes"/>).</para>
    /// <para><strong>Formato de persistencia:</strong> CSV con delimitador '|' (pipe). Los pipes internos
    /// se escapan a '/' en <see cref="LimpiarCampo(string)"/> para evitar corrupción de campos.</para>
    /// </remarks>
    public class Solicitud
    {
        /// <summary>Identificador único generado como <c>SOL-YYYYMMDDHHMMSS-XXXX</c> (timestamp + GUID truncado).</summary>
        public string Id { get; set; }

        /// <summary>DNI del solicitante: exactamente 8 dígitos numéricos (validado en <see cref="GestorSolicitudes.EsDniValido"/>).</summary>
        public string Dni { get; set; }

        /// <summary>Nombre completo formateado (sin espacios dobles, sin pipes) vía <see cref="GestorSolicitudes.FormatearNombre"/>.</summary>
        public string NombreCompleto { get; set; }

        /// <summary>Asunto o tipo de documento solicitado (texto libre, sanitizado al serializar).</summary>
        public string Asunto { get; set; }

        /// <summary>Fecha y hora de registro en formato <c>dd/MM/yyyy HH:mm:ss</c> (cultura invariante).</summary>
        public string FechaRegistro { get; set; }

        /// <summary>Estado actual: <c>Pendiente</c> | <c>En trámite</c> | <c>Observado</c> | <c>Aprobado</c> | <c>Rechazado</c>.</summary>
        public string Estado { get; set; }

        /// <summary>
        /// Sanitiza un campo para serialización: reemplaza '|' por '/' y recorta espacios.
        /// <strong>Invariante:</strong> el resultado nunca contiene el delimitador de serialización.
        /// </summary>
        /// <param name="texto">Valor crudo (puede ser null).</param>
        /// <returns>Cadena segura para concatenar con '|'.</returns>
        private static string LimpiarCampo(string texto)
        {
            return (texto ?? string.Empty).Replace("|", "/").Trim();
        }

        /// <summary>
        /// Serializa la solicitud a una línea CSV con delimitador '|'.
        /// Complejidad: O(1) — longitud acotada por campos fijos.
        /// </summary>
        /// <returns>Línea lista para escribir en <c>solicitudes.txt</c>.</returns>
        public override string ToString()
        {
            return $"{LimpiarCampo(Id)}|{LimpiarCampo(Dni)}|{LimpiarCampo(NombreCompleto)}|{LimpiarCampo(Asunto)}|{LimpiarCampo(FechaRegistro)}|{LimpiarCampo(Estado)}";
        }

        /// <summary>
        /// Deserializa una línea CSV (formato <see cref="ToString"/>) a una instancia <see cref="Solicitud"/>.
        /// Complejidad: O(1) — <c>Split</c> sobre 6 campos fijos.
        /// </summary>
        /// <param name="linea">Línea leída del archivo de persistencia.</param>
        /// <returns>Instancia hidratada o <c>null</c> si la línea es inválida/vacía.</returns>
        public static Solicitud DesdeLinea(string linea)
        {
            if (string.IsNullOrWhiteSpace(linea)) return null;

            string[] partes = linea.Split('|');
            if (partes.Length < 6) return null;

            return new Solicitud
            {
                Id = partes[0].Trim(),
                Dni = partes[1].Trim(),
                NombreCompleto = partes[2].Trim(),
                Asunto = partes[3].Trim(),
                FechaRegistro = partes[4].Trim(),
                Estado = partes[5].Trim()
            };
        }
    }
}