using System;
using System.Collections.Generic;
using System.Text;
using Biblioteca_Clases;
using Biblioteca_Clases.Ordenamiento;

namespace Ejecucion
{
    class Program
    {
        private static readonly GestorSolicitudes gestor = new GestorSolicitudes("solicitudes.txt");

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            int opcion = -1;

            do
            {
                Console.Clear();
                Console.WriteLine("==========================================================");
                Console.WriteLine("  MESA DE PARTES DIGITAL - CONSOLA (PROYECTO EJECUCIÓN) ");
                Console.WriteLine("==========================================================");
                Console.WriteLine("1. Registrar nueva solicitud");
                Console.WriteLine("2. Listar todas las solicitudes");
                Console.WriteLine("3. Buscar solicitud por DNI");
                Console.WriteLine("4. Actualizar estado de solicitud");
                Console.WriteLine("5. Eliminar solicitud");
                Console.WriteLine("6. Ordenar solicitudes (Burbuja: Nombre o ID)");
                Console.WriteLine("7. Ver resumen por estado");
                Console.WriteLine("0. Salir");
                Console.WriteLine("----------------------------------------------------------");
                Console.Write("Seleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Pausa("\n[ERROR] Ingrese un número válido.");
                    continue;
                }

                switch (opcion)
                {
                    case 1: VistaRegistrar(); break;
                    case 2: VistaListar(); break;
                    case 3: VistaBuscarPorDni(); break;
                    case 4: VistaActualizarEstado(); break;
                    case 5: VistaEliminar(); break;
                    case 6: VistaOrdenar(); break;
                    case 7: VistaResumen(); break;
                    case 0: Console.WriteLine("\n¡Hasta pronto!"); break;
                    default: Pausa("\n[ERROR] Opción no válida."); break;
                }
            } while (opcion != 0);
        }

        private static void VistaRegistrar()
        {
            Console.Clear();
            Console.WriteLine("--- REGISTRO DE SOLICITUD ---");

            string dni;
            do
            {
                Console.Write("Ingrese DNI (8 dígitos): ");
                dni = Console.ReadLine()?.Trim();
                if (!GestorSolicitudes.EsDniValido(dni))
                    Console.WriteLine("[ERROR] El DNI debe tener exactamente 8 dígitos.");
                else break;
            } while (true);

            string nombre;
            do
            {
                Console.Write("Ingrese Nombre Completo: ");
                nombre = Console.ReadLine()?.Trim();
                if (string.IsNullOrWhiteSpace(nombre))
                    Console.WriteLine("[ERROR] El nombre no puede estar vacío.");
                else break;
            } while (true);

            string asunto;
            do
            {
                Console.Write("Ingrese Asunto / Documento: ");
                asunto = Console.ReadLine()?.Trim();
                if (string.IsNullOrWhiteSpace(asunto))
                    Console.WriteLine("[ERROR] El asunto no puede estar vacío.");
                else break;
            } while (true);

            Solicitud registrada = gestor.Registrar(dni, nombre, asunto);
            Console.WriteLine($"\n[ÉXITO] Registrado con ID: {registrada.Id} ({registrada.FechaRegistro})");
            Pausa("\nPresione cualquier tecla...");
        }

        private static void VistaListar()
        {
            Console.Clear();
            Console.WriteLine("--- LISTADO DE SOLICITUDES ---");
            Solicitud[] datos = gestor.ObtenerComoArreglo();

            if (datos.Length == 0)
            {
                Console.WriteLine("No hay solicitudes registradas.");
            }
            else
            {
                MostrarSolicitudes(datos);
            }

            Pausa("\nPresione cualquier tecla...");
        }

        private static void VistaBuscarPorDni()
        {
            Console.Clear();
            Console.WriteLine("--- BUSCAR SOLICITUD POR DNI ---");
            Console.Write("Ingrese DNI a buscar: ");
            string dni = Console.ReadLine()?.Trim();

            Solicitud[] encontrados = gestor.BuscarPorDni(dni);
            if (encontrados.Length == 0)
            {
                Console.WriteLine("\nNo se encontraron solicitudes para ese DNI.");
            }
            else
            {
                Console.WriteLine($"\nSe encontraron {encontrados.Length} solicitud(es):");
                MostrarSolicitudes(encontrados);
            }

            Pausa("\nPresione cualquier tecla...");
        }

        private static void VistaActualizarEstado()
        {
            Console.Clear();
            Console.WriteLine("--- ACTUALIZAR ESTADO DE SOLICITUD ---");
            Console.Write("Ingrese ID de la solicitud: ");
            string id = Console.ReadLine()?.Trim();

            Console.WriteLine("Estados disponibles: Pendiente | En trámite | Observado | Aprobado | Rechazado");
            Console.Write("Ingrese nuevo estado: ");
            string estado = Console.ReadLine()?.Trim();

            if (gestor.ActualizarEstado(id, estado))
            {
                Console.WriteLine("\n[ÉXITO] Estado actualizado correctamente.");
            }
            else
            {
                Console.WriteLine("\n[ERROR] No se pudo actualizar. Verifique el ID o el estado.");
            }

            Pausa("\nPresione cualquier tecla...");
        }

        private static void VistaEliminar()
        {
            Console.Clear();
            Console.WriteLine("--- ELIMINAR SOLICITUD ---");
            Console.Write("Ingrese ID de la solicitud a eliminar: ");
            string id = Console.ReadLine()?.Trim();

            if (gestor.Eliminar(id))
            {
                Console.WriteLine("\n[ÉXITO] Solicitud eliminada.");
            }
            else
            {
                Console.WriteLine("\n[ERROR] No se encontró una solicitud con ese ID.");
            }

            Pausa("\nPresione cualquier tecla...");
        }

        private static void VistaOrdenar()
        {
            Console.Clear();
            Console.WriteLine("--- ORDENAR SOLICITUDES ---");
            Console.WriteLine("Criterio:");
            Console.WriteLine("1. Por Nombre Completo");
            Console.WriteLine("2. Por ID");
            Console.Write("Seleccione criterio: ");
            string op = Console.ReadLine()?.Trim();

            Console.WriteLine("Algoritmo:");
            Console.WriteLine("1. Burbuja   (O(n^2), didactico)");
            Console.WriteLine("2. Nativo    (O(n log n), recomendado)");
            Console.Write("Seleccione algoritmo: ");
            string alg = Console.ReadLine()?.Trim();

            string criterio = (op == "2") ? "id" : "nombre";
            string algoritmo = (alg == "1") ? "burbuja" : "nativo";

            // Strategy Pattern: elegimos el algoritmo en tiempo de ejecucion sin cambiar la logica del gestor.
            Solicitud[] ordenados = gestor.Ordenar(OrdenadorFactory.Crear(algoritmo, criterio));

            Console.WriteLine($"\nSolicitudes ordenadas por {criterio.ToUpper()} usando {algoritmo}:");
            MostrarSolicitudes(ordenados);
            Pausa("\nPresione cualquier tecla...");
        }

        private static void VistaResumen()
        {
            Console.Clear();
            Console.WriteLine("--- RESUMEN POR ESTADO ---");
            Dictionary<string, int> resumen = gestor.ObtenerResumenPorEstado();

            foreach (KeyValuePair<string, int> item in resumen)
            {
                Console.WriteLine($"- {item.Key}: {item.Value}");
            }

            Pausa("\nPresione cualquier tecla...");
        }

        private static void MostrarSolicitudes(Solicitud[] lista)
        {
            Console.WriteLine("------------------------------------------------------------------------------------------");
            for (int i = 0; i < lista.Length; i++)
            {
                Solicitud s = lista[i];
                Console.WriteLine($"[{i + 1}] ID: {s.Id} | DNI: {s.Dni} | Nombre: {s.NombreCompleto}");
                Console.WriteLine($"    Asunto: {s.Asunto} | Fecha: {s.FechaRegistro} | Estado: {s.Estado}");
                Console.WriteLine("------------------------------------------------------------------------------------------");
            }
        }

        private static void Pausa(string mensaje)
        {
            Console.WriteLine(mensaje);
            Console.ReadKey(true);
        }
    }
}