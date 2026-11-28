using System;

namespace Biblioteca_Clases
{
    /// <summary>
    /// Entidad que representa un expediente o solicitud en la Mesa de Partes Digital.
    /// </summary>
    public class Solicitud
    {
        public string Id { get; set; }
        public string Dni { get; set; }
        public string NombreCompleto { get; set; }
        public string Asunto { get; set; }
        public string FechaRegistro { get; set; }
        public string Estado { get; set; }

        private static string LimpiarCampo(string texto)
        {
            return (texto ?? string.Empty).Replace("|", "/").Trim();
        }

        public override string ToString()
        {
            return $"{LimpiarCampo(Id)}|{LimpiarCampo(Dni)}|{LimpiarCampo(NombreCompleto)}|{LimpiarCampo(Asunto)}|{LimpiarCampo(FechaRegistro)}|{LimpiarCampo(Estado)}";
        }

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