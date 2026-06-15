using System;

namespace GimnasioMembresias
{
    class Program
    {
        const int MAX_MIEMBROS = 100;

        // Vectores de miembros
        static int[] ids = new int[MAX_MIEMBROS];
        static string[] nombres = new string[MAX_MIEMBROS];
        static string[] apellidos = new string[MAX_MIEMBROS];
        static int[] edades = new int[MAX_MIEMBROS];
        static bool[] activo = new bool[MAX_MIEMBROS];
        static int totalMiembros = 0;
        static int siguienteId = 1;

        // VECTOR PRINCIPAL: catálogo base
        // Indice 0: 1 Mes | 1: 15 Dias | 2: 1 Semana | 3: 1 Dia | 4: Promocion
        static string[] tipos = { "1 Mes", "15 Dias", "1 Semana", "1 Dia", "Promocion" };
        static int[] precios = { 15000, 10000, 6000, 2000, 13000 };
        static int[] diasTipo = { 30, 15, 7, 1, 30 };

        // MATRIZ DE TRANSACCIONES: [miembro, nro_pago, columna]
        // Columna 0: indice del item   (qué tipo de membresia)
        // Columna 1: monto             (cuánto pago en colones)
        // Columna 2: estado            (0=cancelado, 1=activo, 2=finalizado)
        // Columna 3: año de inicio
        // Columna 4: mes de inicio
        // Columna 5: dia de inicio
        const int MAX_PAGOS = 50; // para cada miembro, se pueden registrar hasta 50 pagos
        static int[,,] pagos = new int[MAX_MIEMBROS, MAX_PAGOS, 6]; // para registrar hasta 50 pagos por miembro, con sus 6 columnas de info
        static int[] totalPagos = new int[MAX_MIEMBROS]; // para llevar la cuenta de cuántos pagos tiene cada miembro


        static void Main(string[] args) // PUNTO DE ENTRADA
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8; // para mostrar el símbolo de colones correctamente
              
            bool salir = false;
            while (!salir)
            {
                MostrarMenu();
                string opcion = Console.ReadLine();
                Console.WriteLine();

                switch (opcion)
                {
                    case "1": RegistrarMiembro(); break;
                    case "2": BuscarMiembro(); break;
                    case "3": ListarMiembros(); break;
                    case "4": RegistrarPago(); break;
                    case "5": VerHistorialPagos(); break;
                    case "6": ActivarDesactivar(); break;
                    case "7": ReporteMensual(); break;
                    case "8": Estadisticas(); break;
                    case "0": salir = true; break;
                    default:
                        Console.WriteLine("Opcion no valida.");
                        break;
                }

                if (!salir)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }

            Console.WriteLine("\nHasta luego!\n");
        }

        // MENU PRINCIPAL
        static void MostrarMenu() // Muestra las opciones disponibles al usuario
        {
            Console.WriteLine("=== GIMNASIO - MENU ===");
            Console.WriteLine("1. Registrar nuevo miembro");
            Console.WriteLine("2. Buscar miembro");
            Console.WriteLine("3. Listar todos los miembros");
            Console.WriteLine("4. Registrar pago");
            Console.WriteLine("5. Ver historial de pagos");
            Console.WriteLine("6. Activar/Desactivar miembro");
            Console.WriteLine("7. Reporte mensual");
            Console.WriteLine("8. Estadisticas generales");
            Console.WriteLine("0. Salir");
            Console.Write("\nOpcion: ");
        }

        // REGISTRAR MIEMBRO
        
        static void RegistrarMiembro() // Permite ingresar los datos básicos del miembro y lo registra en los vectores correspondientes
        {
            Console.WriteLine("REGISTRAR NUEVO MIEMBRO\n");

            if (totalMiembros >= MAX_MIEMBROS)
            {
                Console.WriteLine("Error: capacidad maxima alcanzada.");
                return;
            }

            Console.Write("Nombre   : "); string nom = Console.ReadLine();
            Console.Write("Apellido : "); string ape = Console.ReadLine();
            Console.Write("Edad     : ");
            if (!int.TryParse(Console.ReadLine(), out int edad) || edad <= 0)
            {
                Console.WriteLine("Edad no valida."); return;
            }

            int idx = totalMiembros; // el nuevo miembro se registra en la posición del total actual
            ids[idx] = siguienteId++;// asignar ID único y autoincremental
            nombres[idx] = nom; // guardar el nombre en el vector de nombres
            apellidos[idx] = ape; // guardar el apellido en el vector de apellidos
            edades[idx] = edad; // guardar la edad en el vector de edades
            activo[idx] = true; // por defecto, el nuevo miembro se registra como activo
            totalMiembros++;

            Console.WriteLine($"\nMiembro registrado con ID: {ids[idx]}"); 
            Console.WriteLine("Use la opcion 4 para registrar su primer pago."); 
        }

        // BUSCAR MIEMBRO
    
        static void BuscarMiembro() // Permite buscar al miembro por ID o por nombre, y muestra su ficha con toda la información relevante, incluyendo su estado actual y detalles del último pago registrado
        {
            Console.WriteLine("BUSCAR MIEMBRO\n");
            Console.Write("Nombre o ID: ");
            string termino = Console.ReadLine().ToLower();

            bool encontrado = false;
            for (int i = 0; i < totalMiembros; i++) // buscar coincidencias en ID, nombre o apellido
            {
                if (ids[i].ToString() == termino ||
                    nombres[i].ToLower().Contains(termino) ||
                    apellidos[i].ToLower().Contains(termino))
                {
                    MostrarFicha(i);
                    encontrado = true;
                }
            }

            if (!encontrado)
                Console.WriteLine("No se encontraron resultados.");
        }

        // LISTAR MIEMBROS
    
        static void ListarMiembros() // Muestra una tabla con todos los miembros registrados, mostrando su ID, nombre completo, fecha de vencimiento de su membresía y su estado actual. Al final muestra el total de miembros registrados.
        {
            Console.WriteLine("LISTA DE MIEMBROS\n");

            if (totalMiembros == 0) { Console.WriteLine("No hay miembros registrados."); return; }

            Console.WriteLine($"{"ID",-5} {"Nombre",-22} {"Vencimiento",-14} {"Estado"}");
            Console.WriteLine(new string('-', 55));

            DateTime hoy = DateTime.Today;

            for (int i = 0; i < totalMiembros; i++) // recorrer cada miembro para mostrar su información en la tabla
            {
                string estado = activo[i] ? "Activo" : "Inactivo";
                string nombreCompleto = nombres[i] + " " + apellidos[i];
                string vencimiento = "Sin pago";

                if (totalPagos[i] > 0)  // si el miembro tiene pagos registrados, calcular su fecha de vencimiento a partir del ultimo pago registrado y mostrarla en la tabla
                { 
                    DateTime fechaVence = ObtenerVencimiento(i);
                    vencimiento = fechaVence.ToString("dd/MM/yy");
                    if (fechaVence < hoy) vencimiento += " (vencido)";
                }

                Console.WriteLine($"{ids[i],-5} {nombreCompleto,-22} {vencimiento,-18} {estado}");
            }

            Console.WriteLine($"\nTotal: {totalMiembros} miembro(s).");
        }
         

        // REGISTRAR PAGO
        // Permite buscar al miembro por ID o por nombre, luego registra
        // el pago en la matriz de transacciones con sus 6 columnas.
        static void RegistrarPago()
        {
            Console.WriteLine("REGISTRAR PAGO\n");
            Console.WriteLine("Buscar miembro por:");
            Console.WriteLine("  1. ID");
            Console.WriteLine("  2. Nombre");
            Console.Write("\nOpcion: ");
            string opBusqueda = Console.ReadLine();

            int idx = -1; // índice del miembro encontrado, -1 si no se encuentra o si la búsqueda es inválida

            if (opBusqueda == "1") // búsqueda por ID
            {
                Console.Write("ID del miembro: ");
                if (!int.TryParse(Console.ReadLine(), out int id)) { Console.WriteLine("ID no valido."); return; }
                idx = BuscarIndicePorId(id);
            }
            else if (opBusqueda == "2") // búsqueda por nombre o apellido (puede haber varias coincidencias)
            {
                Console.Write("Nombre o apellido: ");
                string termino = Console.ReadLine().ToLower();
                int[] coincidencias = new int[MAX_MIEMBROS]; // para almacenar los índices de las coincidencias encontradas
                int totalCoinc = 0; // contador de coincidencias

                for (int i = 0; i < totalMiembros; i++) // buscar coincidencias en nombres y apellidos
                    if (nombres[i].ToLower().Contains(termino) || apellidos[i].ToLower().Contains(termino))
                        coincidencias[totalCoinc++] = i;

                if (totalCoinc == 0) { Console.WriteLine("No se encontraron resultados."); return; }

                if (totalCoinc > 1) // si hay varias coincidencias, mostrar una lista para que el usuario elija
                {
                    Console.WriteLine("\nSe encontraron varios miembros:");
                    for (int c = 0; c < totalCoinc; c++)
                    {
                        int i = coincidencias[c]; // índice del miembro en los vectores
                        Console.WriteLine($"  {ids[i],-5} {nombres[i]} {apellidos[i]}"); 
                    }
                    Console.Write("\nIngrese el ID del miembro deseado: "); 
                    if (!int.TryParse(Console.ReadLine(), out int idElegido)) { Console.WriteLine("ID no valido."); return; }
                    idx = BuscarIndicePorId(idElegido);
                }
                else
                {
                    idx = coincidencias[0]; // si solo hay una coincidencia, se selecciona automáticamente
                }
            }
            else
            {
                Console.WriteLine("Opcion no valida."); return;
            }

            if (idx == -1) { Console.WriteLine("Miembro no encontrado."); return; }
            if (!activo[idx]) { Console.WriteLine("El miembro esta inactivo."); return; }
            if (totalPagos[idx] >= MAX_PAGOS) { Console.WriteLine("Historial de pagos lleno."); return; }

            Console.WriteLine($"\nMiembro: {nombres[idx]} {apellidos[idx]}\n"); // Mostrar el nombre del miembro para confirmar que se ha encontrado correctamente antes de registrar el pago

            // Sugerir continuar desde el vencimiento si la membresía aún está vigente
            DateTime fechaInicio;
            if (totalPagos[idx] > 0) 
            {
                DateTime ultimoVence = ObtenerVencimiento(idx);
                DateTime hoy = DateTime.Today;
                Console.WriteLine($"Ultimo vencimiento: {ultimoVence:dd/MM/yyyy}");

                if (ultimoVence >= hoy)
                {
                    Console.WriteLine("La membresia aun esta vigente.");
                    Console.Write("Desea que el nuevo pago inicie al dia siguiente del vencimiento? (s/n): ");
                    fechaInicio = Console.ReadLine().ToLower() == "s" ? ultimoVence.AddDays(1) : PedirFecha();
                }
                else
                {
                    fechaInicio = PedirFecha();
                }
            }
            else
            {
                fechaInicio = PedirFecha();
            }

            if (fechaInicio == DateTime.MinValue) return;

            // Mostrar catálogo (vector principal)
            Console.WriteLine("\nTipo de membresia a pagar:");
            for (int i = 0; i < tipos.Length; i++)
                Console.WriteLine($"  {i + 1}. {tipos[i],-12} ({diasTipo[i]} dias)  ->  {precios[i]:N0} colones");

            Console.Write("\nSeleccione tipo (1-5): "); // Validar que la opción sea un número entre 1 y el número de tipos disponibles
            if (!int.TryParse(Console.ReadLine(), out int tipo) || tipo < 1 || tipo > tipos.Length)
            {
                Console.WriteLine("Tipo no valido."); return;
            }

            int tipoIdx = tipo - 1;  // ajustar para índice 0-based
            DateTime fechaVencimiento = fechaInicio.AddDays(diasTipo[tipoIdx] - 1);

            // Guardar en la matriz de transacciones (6 columnas)
            int p = totalPagos[idx];
            pagos[idx, p, 0] = tipoIdx;              // col 0: indice del tipo en el vector principal
            pagos[idx, p, 1] = precios[tipoIdx];     // col 1: monto en colones
            pagos[idx, p, 2] = 1;                    // col 2: estado activo
            pagos[idx, p, 3] = fechaInicio.Year;     // col 3: año
            pagos[idx, p, 4] = fechaInicio.Month;    // col 4: mes
            pagos[idx, p, 5] = fechaInicio.Day;      // col 5: día
            totalPagos[idx]++;

            Console.WriteLine($"\nPago registrado:");
            Console.WriteLine($"  Tipo       : {tipos[tipoIdx]}");
            Console.WriteLine($"  Monto      : {precios[tipoIdx]:N0} colones");
            Console.WriteLine($"  Estado     : Activo");
            Console.WriteLine($"  Inicio     : {fechaInicio:dd/MM/yyyy}");
            Console.WriteLine($"  Vencimiento: {fechaVencimiento:dd/MM/yyyy}");
        }

        // HISTORIAL DE PAGOS
        static void VerHistorialPagos()
        {
            Console.WriteLine("HISTORIAL DE PAGOS\n");
            Console.Write("ID del miembro: ");
            if (!int.TryParse(Console.ReadLine(), out int id)) { Console.WriteLine("ID no valido."); return; }

            int idx = BuscarIndicePorId(id);
            if (idx == -1) { Console.WriteLine("Miembro no encontrado."); return; }

            Console.WriteLine($"\nMiembro : {nombres[idx]} {apellidos[idx]}");
            Console.WriteLine($"Estado  : {(activo[idx] ? "Activo" : "Inactivo")}\n");

            if (totalPagos[idx] == 0) { Console.WriteLine("Sin pagos registrados."); return; }

            Console.WriteLine($"{"#",-4} {"Tipo",-12} {"Monto",-12} {"Estado",-12} {"Inicio",-13} {"Vencimiento"}");
            Console.WriteLine(new string('-', 68));

            int totalPagado = 0;
            string[] estados = { "Cancelado", "Activo", "Finalizado" };

            for (int p = 0; p < totalPagos[idx]; p++) // recorrer los pagos registrados para este miembro
            {
                int tipoIdx = pagos[idx, p, 0];  // col 0
                int monto = pagos[idx, p, 1];  // col 1
                int estado = pagos[idx, p, 2];  // col 2
                DateTime inicio = new DateTime(pagos[idx, p, 3], pagos[idx, p, 4], pagos[idx, p, 5]); // col 3,4,5
                DateTime vence = inicio.AddDays(diasTipo[tipoIdx] - 1);

                Console.WriteLine($"{p + 1,-4} {tipos[tipoIdx],-12} {monto:N0,-12} {estados[estado],-12} {inicio:dd/MM/yyyy}    {vence:dd/MM/yyyy}");
                totalPagado += monto;
            }

            Console.WriteLine(new string('-', 68));
            Console.WriteLine($"Total pagado: {totalPagado:N0} colones");
        }

        // ACTIVAR / DESACTIVAR
        static void ActivarDesactivar()  // Permite cambiar el estado de un miembro entre activo e inactivo, buscando por ID. Muestra una confirmación antes de realizar el cambio.
        {
            Console.WriteLine("ACTIVAR / DESACTIVAR MIEMBRO\n");
            Console.Write("ID del miembro: ");
            if (!int.TryParse(Console.ReadLine(), out int id)) { Console.WriteLine("ID no valido."); return; }

            int idx = BuscarIndicePorId(id);
            if (idx == -1) { Console.WriteLine("Miembro no encontrado."); return; }

            Console.WriteLine($"\nMiembro: {nombres[idx]} {apellidos[idx]}");
            Console.WriteLine($"Estado actual: {(activo[idx] ? "Activo" : "Inactivo")}");
            Console.Write("Confirmar cambio (s/n): ");

            if (Console.ReadLine().ToLower() == "s")
            {
                activo[idx] = !activo[idx];
                Console.WriteLine($"\nEstado cambiado a: {(activo[idx] ? "Activo" : "Inactivo")}");
            }
            else
            {
                Console.WriteLine("Operacion cancelada.");
            }
        }

        // REPORTE MENSUAL
        static void ReporteMensual()  // Permite generar un reporte de todos los pagos registrados en un mes y año específicos, mostrando el ID del miembro, su nombre completo, el tipo de membresía pagada, el monto y la fecha de inicio del pago.
        {
            Console.WriteLine("REPORTE MENSUAL\n");
            Console.Write("Mes (1-12): ");
            if (!int.TryParse(Console.ReadLine(), out int mes) || mes < 1 || mes > 12)
            {
                Console.WriteLine("Mes no valido."); return;
            }
            Console.Write("Anio      : ");
            if (!int.TryParse(Console.ReadLine(), out int anio) || anio < 2000)
            {
                Console.WriteLine("Anio no valido."); return;
            }

            string[] nombresMeses = { "Enero","Febrero","Marzo","Abril","Mayo","Junio",
                                      "Julio","Agosto","Septiembre","Octubre","Noviembre","Diciembre" };

            Console.WriteLine($"\nReporte de {nombresMeses[mes - 1]} {anio}\n");
            Console.WriteLine($"{"ID",-5} {"Nombre",-22} {"Tipo",-12} {"Monto",-12} {"Inicio"}");
            Console.WriteLine(new string('-', 62));

            int totalRecaudado = 0; // para sumar el total recaudado en el periodo
            int countPagos = 0;  // para contar cuántos pagos se registraron en el periodo

            for (int i = 0; i < totalMiembros; i++)  // recorrer cada miembro para revisar sus pagos
            {
                for (int p = 0; p < totalPagos[i]; p++) // recorrer los pagos registrados para este miembro
                {
                    // Filtrar por mes y año (col 4 y col 3)
                    if (pagos[i, p, 4] == mes && pagos[i, p, 3] == anio)
                    {
                        int tipoIdx = pagos[i, p, 0];
                        int monto = pagos[i, p, 1];
                        DateTime inicio = new DateTime(pagos[i, p, 3], pagos[i, p, 4], pagos[i, p, 5]);
                        string nombre = nombres[i] + " " + apellidos[i];
                        Console.WriteLine($"{ids[i],-5} {nombre,-22} {tipos[tipoIdx],-12} {monto:N0,-12} {inicio:dd/MM/yyyy}");
                        totalRecaudado += monto;
                        countPagos++;
                    }
                }
            }

            if (countPagos == 0) // si no se encontraron pagos en el periodo, mostrar un mensaje indicando que no hay registros
                Console.WriteLine("Sin pagos registrados en este periodo.");

            Console.WriteLine(new string('-', 62));
            Console.WriteLine($"Pagos registrados : {countPagos}");
            Console.WriteLine($"Total recaudado   : {totalRecaudado:N0} colones");
        }

        // ESTADISTICAS
        static void Estadisticas()   // Permite mostrar estadísticas generales del gimnasio
        {
            Console.WriteLine("ESTADISTICAS GENERALES\n");

            int activos = 0, inactivos = 0, vigentes = 0;  // contadores para clasificar a los miembros según su estado actual y vigencia de membresía
            int[] cantTipo = new int[tipos.Length];  // para contar cuántos pagos se han registrado por cada tipo de membresía
            int totalRecaudado = 0;  // para sumar el total recaudado por todos los pagos registrados
            DateTime hoy = DateTime.Today;

            for (int i = 0; i < totalMiembros; i++)
            {
                if (activo[i])
                {
                    activos++;
                    if (totalPagos[i] > 0 && ObtenerVencimiento(i) >= hoy)
                        vigentes++;
                }
                else inactivos++;

                for (int p = 0; p < totalPagos[i]; p++)
                {
                    int t = pagos[i, p, 0];  // col 0: índice del tipo
                    totalRecaudado += pagos[i, p, 1]; // col 1: monto
                    cantTipo[t]++;
                }
            }

            Console.WriteLine($"Total miembros         : {totalMiembros}");
            Console.WriteLine($"Activos                : {activos}");
            Console.WriteLine($"  Con membresia vigente: {vigentes}");
            Console.WriteLine($"Inactivos              : {inactivos}");
            Console.WriteLine($"\nPagos realizados por tipo:");
            for (int i = 0; i < tipos.Length; i++)
                Console.WriteLine($"  {tipos[i],-12}: {cantTipo[i]}");
            Console.WriteLine($"\nRecaudacion total      : {totalRecaudado:N0} colones");
        }

        // HELPERS
        static int BuscarIndicePorId(int id)  // Busca el índice del miembro en los vectores a partir de su ID, devuelve -1 si no se encuentra
        {
            for (int i = 0; i < totalMiembros; i++)
                if (ids[i] == id) return i;
            return -1;
        }

        static DateTime ObtenerVencimiento(int idx)  // Calcula la fecha de vencimiento del último pago registrado para el miembro en el índice dado, sumando los días correspondientes al tipo de membresía al inicio del pago
        {
            int ultimo = totalPagos[idx] - 1; // índice del último pago registrado para este miembro
            int tipoIdx = pagos[idx, ultimo, 0]; // col 0
            DateTime ini = new DateTime(pagos[idx, ultimo, 3], pagos[idx, ultimo, 4], pagos[idx, ultimo, 5]); // col 3,4,5
            return ini.AddDays(diasTipo[tipoIdx] - 1);
        }

        static DateTime PedirFecha()  // Solicita al usuario ingresar una fecha de inicio para el pago, validando que los valores ingresados sean números y formen una fecha válida. Devuelve DateTime.MinValue si la fecha no es válida.
        {
            Console.WriteLine($"\nFecha de inicio del pago (hoy: {DateTime.Today:dd/MM/yyyy})");
            Console.Write("Dia   : ");
            if (!int.TryParse(Console.ReadLine(), out int dia)) { Console.WriteLine("Dia no valido."); return DateTime.MinValue; }
            Console.Write("Mes   : ");
            if (!int.TryParse(Console.ReadLine(), out int mes)) { Console.WriteLine("Mes no valido."); return DateTime.MinValue; }
            Console.Write("Anio  : ");
            if (!int.TryParse(Console.ReadLine(), out int anio)) { Console.WriteLine("Anio no valido."); return DateTime.MinValue; }

            try { return new DateTime(anio, mes, dia); }
            catch { Console.WriteLine("Fecha no valida."); return DateTime.MinValue; }
        }

        static void MostrarFicha(int idx)  // Muestra la ficha completa de un miembro, incluyendo su información personal, estado actual y detalles del último pago registrado (si tiene pagos). Indica si la membresía está vigente o vencida.
        {
            Console.WriteLine($"\nID       : {ids[idx]}");
            Console.WriteLine($"Nombre   : {nombres[idx]} {apellidos[idx]}");
            Console.WriteLine($"Edad     : {edades[idx]} anios");
            Console.WriteLine($"Estado   : {(activo[idx] ? "Activo" : "Inactivo")}");

            if (totalPagos[idx] == 0) 
            {
                Console.WriteLine("Membresia: Sin pago registrado");
            }
            else
            {
                int ultimo = totalPagos[idx] - 1; // índice del último pago registrado para este miembro
                int tIdx = pagos[idx, ultimo, 0]; // col 0: tipo
                int monto = pagos[idx, ultimo, 1]; // col 1: monto
                int estado = pagos[idx, ultimo, 2]; // col 2: estado
                DateTime inicio = new DateTime(pagos[idx, ultimo, 3], pagos[idx, ultimo, 4], pagos[idx, ultimo, 5]); // col 3,4,5: fecha de inicio
                DateTime vence = ObtenerVencimiento(idx); // calcular fecha de vencimiento a partir del último pago registrado
                bool vigente = vence >= DateTime.Today; // la membresía se considera vigente si la fecha de vencimiento es igual o posterior a hoy
                string[] estados = { "Cancelado", "Activo", "Finalizado" }; // para mostrar el estado del pago registrado en texto

                Console.WriteLine($"Membresia: {tipos[tIdx]}");
                Console.WriteLine($"Monto    : {monto:N0} colones");
                Console.WriteLine($"Estado   : {estados[estado]}");
                Console.WriteLine($"Inicio   : {inicio:dd/MM/yyyy}");
                Console.WriteLine($"Vence    : {vence:dd/MM/yyyy}  {(vigente ? "(vigente)" : "(vencida)")}");
                Console.WriteLine($"Pagos reg: {totalPagos[idx]}");
            }
        }
    }
}
