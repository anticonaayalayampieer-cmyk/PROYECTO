// Mesa de Partes Digital - Colegio San Ramón
// Pseudocódigo para PSeInt (versión consola).
//
// Correspondencia con el proyecto C#:
//   Biblioteca_Clases/Solicitud.cs         -> arreglos paralelos
//   Biblioteca_Clases/GestorSolicitudes.cs -> subprocesos
//   Ejecucion/Program.cs                   -> menú principal
//
// PSeInt no admite archivos ni clases: los datos permanecen en memoria
// durante la ejecución del algoritmo.

Algoritmo MesaDePartesDigital

    // Cada posición representa una solicitud completa:
    // ids[i], dnis[i], nombres[i], asuntos[i], fechas[i], estados[i].
    // Se dimensiona a 101 para que el índice 100 sea válido tanto en
    // perfiles con índice inicial 0 como con índice inicial 1.
    Definir ids, dnis, nombres, asuntos, fechas, estados Como Caracter;
    Dimension ids[101], dnis[101], nombres[101], asuntos[101], fechas[101], estados[101];

    // Estado del programa.
    Definir total, contadorId Como Entero;
    Definir opcion Como Caracter;
    Definir fechaSistema Como Caracter;

    total <- 0;                     // solicitudes registradas
    contadorId <- 0;                // último correlativo utilizado
    fechaSistema <- "30/11/2026";   // PSeInt no dispone de reloj del sistema

    // Datos de ejemplo. Eliminar esta llamada para iniciar sin registros.
    CargarDatosEjemplo(ids, dnis, nombres, asuntos, fechas, estados, total, contadorId);

    Repetir
        Borrar Pantalla;
        Escribir "==========================================================";
        Escribir "  MESA DE PARTES DIGITAL - COLEGIO SAN RAMÓN";
        Escribir "==========================================================";
        Escribir "1. Registrar nueva solicitud";
        Escribir "2. Listar todas las solicitudes";
        Escribir "3. Buscar solicitud por DNI";
        Escribir "4. Actualizar estado de solicitud";
        Escribir "5. Eliminar solicitud";
        Escribir "6. Ordenar solicitudes (Burbuja: Nombre o ID)";
        Escribir "7. Ver resumen por estado";
        Escribir "0. Salir";
        Escribir "----------------------------------------------------------";
        Escribir "Seleccione una opción: " Sin Saltar;
        Leer opcion;
        Escribir "";

        Segun opcion Hacer
            "1":
                RegistrarSolicitud(ids, dnis, nombres, asuntos, fechas, estados, total, contadorId, fechaSistema);
            "2":
                ListarSolicitudes(ids, dnis, nombres, asuntos, fechas, estados, total);
            "3":
                BuscarPorDni(ids, dnis, nombres, asuntos, fechas, estados, total);
            "4":
                ActualizarEstado(ids, dnis, nombres, asuntos, fechas, estados, total);
            "5":
                EliminarSolicitud(ids, dnis, nombres, asuntos, fechas, estados, total);
            "6":
                OrdenarSolicitudes(ids, dnis, nombres, asuntos, fechas, estados, total);
            "7":
                VerResumen(estados, total);
            "0":
                Escribir "Gracias por utilizar la Mesa de Partes Digital.";
            De Otro Modo:
                Escribir "[ERROR] Opción no válida.";
                Pausa;
        FinSegun
    Hasta Que opcion = "0"

FinAlgoritmo


// Carga tres registros de ejemplo para probar las opciones del menú.
SubProceso CargarDatosEjemplo(ids, dnis, nombres, asuntos, fechas, estados, total Por Referencia, contadorId Por Referencia)

    ids[1] <- "SOL-0001";
    dnis[1] <- "45871236";
    nombres[1] <- "Ana Torres Quispe";
    asuntos[1] <- "Constancia de matrícula";
    fechas[1] <- "28/11/2026";
    estados[1] <- "Pendiente";

    ids[2] <- "SOL-0002";
    dnis[2] <- "70124589";
    nombres[2] <- "Luis Ramos Ccahuana";
    asuntos[2] <- "Rectificación de notas";
    fechas[2] <- "29/11/2026";
    estados[2] <- "En trámite";

    ids[3] <- "SOL-0003";
    dnis[3] <- "12345678";
    nombres[3] <- "María Flores Huamán";
    asuntos[3] <- "Solicitud de certificado de estudios";
    fechas[3] <- "30/11/2026";
    estados[3] <- "Aprobado";

    total <- 3;
    contadorId <- 3;

FinSubProceso


// Opción 1: registra una solicitud con validación de datos.
SubProceso RegistrarSolicitud(ids, dnis, nombres, asuntos, fechas, estados, total Por Referencia, contadorId Por Referencia, fechaSistema)

    Definir dni, nombre, asunto Como Caracter;

    Borrar Pantalla;
    Escribir "--- REGISTRO DE NUEVA SOLICITUD ---";
    Escribir "";

    Si total >= 100 Entonces
        Escribir "[ERROR] Se alcanzó la capacidad máxima (100 solicitudes).";
    SiNo

        // Lectura del DNI hasta obtener un valor válido.
        Repetir
            Escribir "Ingrese DNI (8 dígitos): " Sin Saltar;
            Leer dni;
            Si NO (EsDniValido(dni)) Entonces
                Escribir "[ERROR] El DNI debe contener exactamente 8 números.";
            FinSi
        Hasta Que EsDniValido(dni)

        // Lectura del nombre.
        Repetir
            Escribir "Ingrese Nombre Completo: " Sin Saltar;
            Leer nombre;
            Si Longitud(nombre) = 0 Entonces
                Escribir "[ERROR] El nombre no puede estar vacío.";
            FinSi
        Hasta Que Longitud(nombre) > 0

        // Lectura del asunto.
        Repetir
            Escribir "Ingrese Asunto / Documento: " Sin Saltar;
            Leer asunto;
            Si Longitud(asunto) = 0 Entonces
                Escribir "[ERROR] El asunto no puede estar vacío.";
            FinSi
        Hasta Que Longitud(asunto) > 0

        // Alta del registro.
        contadorId <- contadorId + 1;
        total <- total + 1;

        ids[total] <- Concatenar("SOL-", FormatearCorrelativo(contadorId));
        dnis[total] <- dni;
        nombres[total] <- nombre;
        asuntos[total] <- asunto;
        fechas[total] <- fechaSistema;
        estados[total] <- "Pendiente";

        Escribir "";
        Escribir "----------------------------------------";
        Escribir "[ÉXITO] Solicitud registrada correctamente.";
        Escribir "Código asignado: ", ids[total];
    FinSi

    Pausa;

FinSubProceso


// Opción 2: muestra todas las solicitudes registradas.
SubProceso ListarSolicitudes(ids, dnis, nombres, asuntos, fechas, estados, total)

    Definir i Como Entero;

    Borrar Pantalla;
    Escribir "--- LISTADO GENERAL DE SOLICITUDES ---";
    Escribir "";

    Si total = 0 Entonces
        Escribir "No hay solicitudes registradas aún.";
    SiNo
        Para i <- 1 Hasta total Hacer
            Escribir "----------------------------------------";
            Escribir "[", i, "] ID     : ", ids[i];
            Escribir "     DNI    : ", dnis[i];
            Escribir "     Nombre : ", nombres[i];
            Escribir "     Asunto : ", asuntos[i];
            Escribir "     Fecha  : ", fechas[i];
            Escribir "     Estado : ", estados[i];
        FinPara
        Escribir "----------------------------------------";
        Escribir "Total de solicitudes: ", total;
    FinSi

    Pausa;

FinSubProceso


// Opción 3: búsqueda lineal por DNI.
SubProceso BuscarPorDni(ids, dnis, nombres, asuntos, fechas, estados, total)

    Definir dniBuscado Como Caracter;
    Definir i, encontrados Como Entero;

    Borrar Pantalla;
    Escribir "--- BUSCAR SOLICITUD POR DNI ---";
    Escribir "Ingrese el DNI a buscar: " Sin Saltar;
    Leer dniBuscado;

    encontrados <- 0;

    Para i <- 1 Hasta total Hacer
        Si dnis[i] = dniBuscado Entonces
            encontrados <- encontrados + 1;
            Escribir "";
            Escribir "----------------------------------------";
            Escribir "Código ID   : ", ids[i];
            Escribir "DNI         : ", dnis[i];
            Escribir "Solicitante : ", nombres[i];
            Escribir "Asunto      : ", asuntos[i];
            Escribir "Fecha       : ", fechas[i];
            Escribir "Estado      : ", estados[i];
        FinSi
    FinPara

    Si encontrados = 0 Entonces
        Escribir "";
        Escribir "[INFO] No se encontraron solicitudes con el DNI: ", dniBuscado;
    SiNo
        Escribir "";
        Escribir "Se encontraron ", encontrados, " solicitud(es).";
    FinSi

    Pausa;

FinSubProceso


// Opción 4: actualiza el estado de una solicitud según su ID.
SubProceso ActualizarEstado(ids, dnis, nombres, asuntos, fechas, estados, total)

    Definir idBuscado, nuevoEstado Como Caracter;
    Definir i, posicion Como Entero;

    Borrar Pantalla;
    Escribir "--- ACTUALIZAR ESTADO DE SOLICITUD ---";
    Escribir "Ingrese el ID de la solicitud (Ej. SOL-0001): " Sin Saltar;
    Leer idBuscado;

    // Búsqueda del ID sin distinguir mayúsculas y minúsculas.
    posicion <- 0;
    Para i <- 1 Hasta total Hacer
        Si Mayusculas(ids[i]) = Mayusculas(idBuscado) Entonces
            posicion <- i;
        FinSi
    FinPara

    Si posicion = 0 Entonces
        Escribir "";
        Escribir "[ERROR] No se encontró ninguna solicitud con ese ID.";
    SiNo
        Escribir "";
        Escribir "Encontrado : ", nombres[posicion];
        Escribir "Estado actual: ", estados[posicion];
        Escribir "Estados válidos: Pendiente | En trámite | Observado | Aprobado | Rechazado";

        // Lectura del estado hasta obtener un valor del catálogo.
        Repetir
            Escribir "Ingrese el nuevo estado: " Sin Saltar;
            Leer nuevoEstado;
            Si NO (EsEstadoValido(nuevoEstado)) Entonces
                Escribir "[ERROR] Estado no válido. Intente nuevamente.";
            FinSi
        Hasta Que EsEstadoValido(nuevoEstado)

        estados[posicion] <- nuevoEstado;
        Escribir "";
        Escribir "[ÉXITO] Estado actualizado correctamente.";
    FinSi

    Pausa;

FinSubProceso


// Opción 5: elimina una solicitud y desplaza los elementos siguientes.
SubProceso EliminarSolicitud(ids, dnis, nombres, asuntos, fechas, estados, total Por Referencia)

    Definir idBuscado Como Caracter;
    Definir i, posicion Como Entero;

    Borrar Pantalla;
    Escribir "--- ELIMINAR SOLICITUD ---";
    Escribir "Ingrese el ID de la solicitud a eliminar: " Sin Saltar;
    Leer idBuscado;

    // Búsqueda del ID.
    posicion <- 0;
    Para i <- 1 Hasta total Hacer
        Si posicion = 0 Y Mayusculas(ids[i]) = Mayusculas(idBuscado) Entonces
            posicion <- i;
        FinSi
    FinPara

    Si posicion = 0 Entonces
        Escribir "";
        Escribir "[ERROR] No se encontró una solicitud con ese ID.";
    SiNo
        Escribir "";
        Escribir "Se eliminará la solicitud de: ", nombres[posicion];
        Escribir "Asunto: ", asuntos[posicion];

        // Desplazamiento de elementos hacia la izquierda.
        Para i <- posicion Hasta total - 1 Hacer
            ids[i] <- ids[i + 1];
            dnis[i] <- dnis[i + 1];
            nombres[i] <- nombres[i + 1];
            asuntos[i] <- asuntos[i + 1];
            fechas[i] <- fechas[i + 1];
            estados[i] <- estados[i + 1];
        FinPara

        // Limpieza de la última posición y actualización del total.
        ids[total] <- "";
        dnis[total] <- "";
        nombres[total] <- "";
        asuntos[total] <- "";
        fechas[total] <- "";
        estados[total] <- "";
        total <- total - 1;

        Escribir "";
        Escribir "[ÉXITO] Solicitud eliminada correctamente.";
    FinSi

    Pausa;

FinSubProceso


// Opción 6: ordenamiento burbuja por nombre o por ID.
SubProceso OrdenarSolicitudes(ids, dnis, nombres, asuntos, fechas, estados, total)

    Definir criterio Como Caracter;
    Definir i, j Como Entero;
    Definir auxId, auxDni, auxNombre, auxAsunto, auxFecha, auxEstado Como Caracter;

    Borrar Pantalla;
    Escribir "--- ORDENAR SOLICITUDES (MÉTODO BURBUJA) ---";
    Escribir "";

    Si total <= 1 Entonces
        Escribir "No hay suficientes registros para ordenar.";
    SiNo

        // Selección del criterio de orden.
        Repetir
            Escribir "1. Por Nombre Completo";
            Escribir "2. Por ID";
            Escribir "Seleccione criterio: " Sin Saltar;
            Leer criterio;
            Si criterio <> "1" Y criterio <> "2" Entonces
                Escribir "[ERROR] Opción no válida.";
            FinSi
        Hasta Que criterio = "1" O criterio = "2"

        // En cada intercambio se mueven los seis arreglos.
        Para i <- 1 Hasta total - 1 Hacer
            Para j <- 1 Hasta total - i Hacer

                Si DebeIntercambiar(nombres[j], nombres[j + 1], ids[j], ids[j + 1], criterio) Entonces

                    auxId <- ids[j];
                    auxDni <- dnis[j];
                    auxNombre <- nombres[j];
                    auxAsunto <- asuntos[j];
                    auxFecha <- fechas[j];
                    auxEstado <- estados[j];

                    ids[j] <- ids[j + 1];
                    dnis[j] <- dnis[j + 1];
                    nombres[j] <- nombres[j + 1];
                    asuntos[j] <- asuntos[j + 1];
                    fechas[j] <- fechas[j + 1];
                    estados[j] <- estados[j + 1];

                    ids[j + 1] <- auxId;
                    dnis[j + 1] <- auxDni;
                    nombres[j + 1] <- auxNombre;
                    asuntos[j + 1] <- auxAsunto;
                    fechas[j + 1] <- auxFecha;
                    estados[j + 1] <- auxEstado;

                FinSi

            FinPara
        FinPara

        // Salida del resultado.
        Escribir "";
        Escribir "[ÉXITO] Registros ordenados correctamente.";
        Si criterio = "1" Entonces
            Escribir "Orden actual: por NOMBRE (A-Z)";
        SiNo
            Escribir "Orden actual: por ID";
        FinSi
        Escribir "";

        Para i <- 1 Hasta total Hacer
            Escribir "----------------------------------------";
            Escribir "[", i, "] ", ids[i], " | ", nombres[i], " | ", estados[i];
        FinPara
        Escribir "----------------------------------------";

    FinSi

    Pausa;

FinSubProceso


// Opción 7: cuenta las solicitudes por estado.
SubProceso VerResumen(estados, total)

    Definir i Como Entero;
    Definir estadoActual Como Caracter;
    Definir cPendiente, cTramite, cObservado, cAprobado, cRechazado, cOtros Como Entero;

    Borrar Pantalla;
    Escribir "--- RESUMEN POR ESTADO ---";
    Escribir "";

    cPendiente <- 0;
    cTramite <- 0;
    cObservado <- 0;
    cAprobado <- 0;
    cRechazado <- 0;
    cOtros <- 0;

    Para i <- 1 Hasta total Hacer
        estadoActual <- Mayusculas(estados[i]);

        Si estadoActual = "PENDIENTE" Entonces
            cPendiente <- cPendiente + 1;
        SiNo
            Si estadoActual = "EN TRÁMITE" O estadoActual = "EN TRAMITE" Entonces
                cTramite <- cTramite + 1;
            SiNo
                Si estadoActual = "OBSERVADO" Entonces
                    cObservado <- cObservado + 1;
                SiNo
                    Si estadoActual = "APROBADO" Entonces
                        cAprobado <- cAprobado + 1;
                    SiNo
                        Si estadoActual = "RECHAZADO" Entonces
                            cRechazado <- cRechazado + 1;
                        SiNo
                            cOtros <- cOtros + 1;
                        FinSi
                    FinSi
                FinSi
            FinSi
        FinSi
    FinPara

    Escribir "Pendiente  : ", cPendiente;
    Escribir "En trámite : ", cTramite;
    Escribir "Observado  : ", cObservado;
    Escribir "Aprobado   : ", cAprobado;
    Escribir "Rechazado  : ", cRechazado;
    Si cOtros > 0 Entonces
        Escribir "Otros      : ", cOtros;
    FinSi
    Escribir "----------------------------------------";
    Escribir "TOTAL      : ", total;

    Pausa;

FinSubProceso


// Funciones auxiliares
// --------------------

// Valida que el DNI tenga exactamente 8 dígitos.
// El recorrido 0..8 cubre perfiles con índice inicial 0 y con índice
// inicial 1; las posiciones inexistentes devuelven "" y se ignoran.
Funcion valido <- EsDniValido(dni)

    Definir valido Como Logico;
    Definir i Como Entero;
    Definir c Como Caracter;

    valido <- Falso;

    Si Longitud(dni) = 8 Entonces
        valido <- Verdadero;
        Para i <- 0 Hasta 8 Hacer
            c <- Subcadena(dni, i, i);
            Si Longitud(c) = 1 Entonces
                Si c < "0" O c > "9" Entonces
                    valido <- Falso;
                FinSi
            FinSi
        FinPara
    FinSi

FinFuncion


// Valida que el estado pertenezca al catálogo del sistema.
Funcion valido <- EsEstadoValido(estado)

    Definir valido Como Logico;
    Definir e Como Caracter;

    e <- Mayusculas(estado);

    valido <- (e = "PENDIENTE") O (e = "EN TRÁMITE") O (e = "EN TRAMITE") O (e = "OBSERVADO") O (e = "APROBADO") O (e = "RECHAZADO");

FinFuncion


// Devuelve el correlativo con cuatro dígitos: 1 -> "0001".
Funcion texto <- FormatearCorrelativo(n)

    Definir texto Como Caracter;

    Si n < 10 Entonces
        texto <- Concatenar("000", ConvertirATexto(n));
    SiNo
        Si n < 100 Entonces
            texto <- Concatenar("00", ConvertirATexto(n));
        SiNo
            Si n < 1000 Entonces
                texto <- Concatenar("0", ConvertirATexto(n));
            SiNo
                texto <- ConvertirATexto(n);
            FinSi
        FinSi
    FinSi

FinFuncion


// Indica si el registro j debe intercambiarse con el registro j+1.
Funcion cambiar <- DebeIntercambiar(nombreA, nombreB, idA, idB, criterio)

    Definir cambiar Como Logico;

    Si criterio = "2" Entonces
        cambiar <- Mayusculas(idA) > Mayusculas(idB);
    SiNo
        cambiar <- Mayusculas(nombreA) > Mayusculas(nombreB);
    FinSi

FinFuncion


// Detiene la ejecución hasta que el usuario presione una tecla.
SubProceso Pausa

    Escribir "";
    Escribir "Presione una tecla para continuar...";
    Esperar Tecla;

FinSubProceso
