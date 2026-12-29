//Retroteca: alquiler de videojuegos retro (Proyecto UT3)

using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Fase 0: catálogos en arrays paralelos 
        string[] productos = { "Juego 8/16 bits", "Juego 32/64 bits", "Game Boy con juego" };
        double[] preciosProductos = { 3.5, 5, 7 };
        string[] extras = { "Limpieza del cartucho", "Mando adicional", "Manual y caja" };
        double[] preciosExtras = { 1.5, 2.5, 1 };
        string[] entregas = { "Recogida en tienda", "Entrega a domicilio" };
        double[] suplementos = { 0, 3 };

        List<string> nombres = new List<string>();
        List<double> totales = new List<double>();
        Dictionary<int, string> justificantes = new Dictionary<int, string>();
        int[,] informe = new int[productos.Length, entregas.Length];

        int opcion;
        do
        {
            MostrarMenu();                        
            opcion = LeerOpcion("Elige: ", 0, 4); 

            if (opcion == 1)
            {
                NuevoAlquiler(productos, preciosProductos, extras, preciosExtras,
                    entregas, suplementos, nombres, totales, justificantes, informe);
            }
            else if (opcion == 2)
            {
                MostrarCaja(nombres, totales);
            }
            else if (opcion == 3)
            {
                MostrarHistorial(nombres, totales, justificantes);
            }
            else if (opcion == 4)
            {
                MostrarInforme(informe, productos, entregas);
            }
        } while (opcion != 0);

        Despedida(totales);
    }

    // Muestra las opciones del menú principal
    static void MostrarMenu()
    {
        Console.WriteLine();
        Console.WriteLine("=== RETROTECA ===");
        Console.WriteLine("1. Nuevo alquiler");
        Console.WriteLine("2. Consultar caja");
        Console.WriteLine("3. Historial");
        Console.WriteLine("4. Informe de actividad");
        Console.WriteLine("0. Salir");
    }

    // Lectura reutilizable y validación de opciones
   static int LeerEntero(string mensaje)
    {
        int valor;
        bool valido;
        do
        {
            Console.Write(mensaje);
            valido = int.TryParse(Console.ReadLine(), out valor);
            if (!valido)
            {
                Console.WriteLine("Introduce un número entero válido.");
            }
        } while (!valido);
        return valor;
    }

    static double LeerImporte(string mensaje)
    {
        double valor;
        bool valido;
        do
        {
            Console.Write(mensaje);
            string entrada = (Console.ReadLine() ?? "").Trim().Replace('.', ',');
            valido = double.TryParse(entrada, out valor) && valor >= 0;
            if (!valido)
            {
                Console.WriteLine("Introduce un importe válido (0 o mayor).");
            }
        } while (!valido);
        return valor;
    }

    static int LeerOpcion(string mensaje, int minimo, int maximo)
    {
        int valor;
        do
        {
            valor = LeerEntero(mensaje);
            if (valor < minimo || valor > maximo)
            {
                Console.WriteLine("Opción no válida");
            }
        } while (valor < minimo || valor > maximo);
        return valor;
    }

    // Fase 1: texto obligatorio reutilizable
    static string LeerTextoObligatorio(string mensaje)
    {
        string texto;
        do
        {
            Console.Write(mensaje);
            texto = (Console.ReadLine() ?? "").Trim();
            if (texto == "")
            {
                Console.WriteLine("No puede estar vacío");
            }
        } while (texto == "");
        return texto;
    }

    // Fase 2: elegir del catálogo

    static int ElegirDelCatalogo(string[] nombres, double[] precios)
    {
        for (int i = 0; i < nombres.Length; i++)
        {
            Console.WriteLine($"{i + 1}. {nombres[i]} ({precios[i].ToString("F2")} €)");
        }
        return LeerOpcion("Elige: ", 1, nombres.Length) - 1;
    }

    // Flujo completo de un nuevo alquiler
    static void NuevoAlquiler(string[] productos, double[] preciosProductos,
        string[] extras, double[] preciosExtras, string[] entregas, double[] suplementos,
        List<string> nombres, List<double> totales,
        Dictionary<int, string> justificantes, int[,] informe)
    {
        // Fases 1 y 2
        string nombre = LeerTextoObligatorio("Nombre del cliente: ");
        int producto = ElegirDelCatalogo(productos, preciosProductos);

        // Fase 3
        List<int> elegidos = ElegirExtras(extras, preciosExtras, preciosProductos[producto]);

        // Fase 4: modalidad de entrega
        int entrega = ElegirDelCatalogo(entregas, suplementos);
        string direccion = "";
        if (entrega == 1)
        {
            direccion = LeerTextoObligatorio("Dirección de entrega: ");
        }

        // Fase 5: cálculo y desglose previo
        double subtotal = preciosProductos[producto] + SumarExtras(elegidos, preciosExtras);
        double descuento = CalcularDescuento(subtotal);
        double total = CalcularTotal(subtotal, suplementos[entrega]);

        Console.WriteLine();
        Console.WriteLine($"Cliente: {nombre} | Producto: {productos[producto]}");
        Console.WriteLine($"Entrega: {entregas[entrega]}");
        if (direccion != "")
        {
            Console.WriteLine($"Dirección: {direccion}");
        }
        Console.WriteLine($"Extras elegidos: {elegidos.Count}");
        Console.WriteLine("Subtotal: " + subtotal.ToString("F2") + " €");
        Console.WriteLine("Descuento: " + descuento.ToString("F2") + " €");
        Console.WriteLine("Suplemento: " + suplementos[entrega].ToString("F2") + " €");
        Console.WriteLine("Total: " + total.ToString("F2") + " €");

        // Fase 6: pago y cambio
        double dinero = Cobrar(total);

        // Fase 7: registro único una vez confirmado el cobro
        nombres.Add(nombre);
        totales.Add(total);

        // Fase 8: generar, guardar e imprimir el ticket
        int numero = totales.Count;
        string ticket = CrearTicket(numero, nombre, productos[producto],
            preciosProductos[producto], elegidos, extras, preciosExtras, entregas[entrega],
            direccion, suplementos[entrega], total, dinero);
        justificantes.Add(numero, ticket);
        informe[producto, entrega]++;
        Console.WriteLine(ticket);
    }

    // Fase 3: añadir y quitar extras sin repetir, con contador y total provisional
    static List<int> ElegirExtras(string[] extras, double[] precios, double precioProducto)
    {
        List<int> elegidos = new List<int>();
        int opcion;
        do
        {
            double subtotalProv = precioProducto + SumarExtras(elegidos, precios);
            double descuentoProv = CalcularDescuento(subtotalProv);
            double provisional = CalcularTotal(subtotalProv, 0);
            Console.WriteLine($"Extras: {elegidos.Count} | Total provisional (sin entrega): {provisional.ToString("F2")} €");
            if (descuentoProv > 0)
            {
                Console.WriteLine($"(Incluye 10 % de descuento: -{descuentoProv.ToString("F2")} €)");
            }

            Console.WriteLine("1. Añadir extra");
            Console.WriteLine("2. Quitar extra");
            Console.WriteLine("0. Terminar");
            opcion = LeerOpcion("Elige: ", 0, 2);

            if (opcion == 2 && elegidos.Count == 0)
            {
                Console.WriteLine("No hay extras añadidos para quitar");
            }
            else if (opcion != 0)
            {
                int extra = ElegirDelCatalogo(extras, precios);
                if (opcion == 1)
                {
                    if (elegidos.Contains(extra))
                    {
                        Console.WriteLine("Ese extra ya está añadido");
                    }
                    else
                    {
                        elegidos.Add(extra);
                    }
                }
                else
                {
                    if (elegidos.Contains(extra))
                    {
                        elegidos.Remove(extra);
                    }
                    else
                    {
                        Console.WriteLine("Ese extra no está añadido");
                    }
                }
            }
        } while (opcion != 0);
        return elegidos;
    }

    // Fase 5: cálculo de extras, descuento (10 % si subtotal >= 10) y total (>= 0)
    static double SumarExtras(List<int> elegidos, double[] precios)
    {
        double suma = 0;
        for (int i = 0; i < elegidos.Count; i++)
        {
            suma += precios[elegidos[i]];
        }
        return suma;
    }

    static double CalcularDescuento(double subtotal)
    {
        double descuento = 0;
        if (subtotal >= 10)
        {
            descuento = subtotal * 0.1;
        }
        return descuento;
    }

    static double CalcularTotal(double subtotal, double suplemento)
    {
        double total = subtotal - CalcularDescuento(subtotal) + suplemento;
        if (total < 0)
        {
            total = 0;
        }
        return total;
    }

    // Fase 6: validación del pago 
    static double Cobrar(double total)
    {
        double dinero = LeerImporte("Dinero entregado: ");
        while (dinero < total)
        {
            Console.WriteLine("Pago insuficiente. Faltan " + (total - dinero).ToString("F2") + " €");
            dinero = LeerImporte("Dinero entregado: ");
        }
        return dinero;
    }

    // Fase 8: genera el ticket original para mostrarlo y guardarlo en el diccionario
    static string CrearTicket(int numero, string nombre, string producto, double precio,
        List<int> elegidos, string[] extras, double[] preciosExtras, string entrega,
        string direccion, double suplemento, double total, double dinero)
    {
        double importeExtras = SumarExtras(elegidos, preciosExtras);
        double descuento = CalcularDescuento(precio + importeExtras);

        string ticket = "------------------------------\n";
        ticket += "TICKET Nº " + numero + "\n";
        ticket += "Cliente: " + nombre + "\n";
        ticket += "Producto: " + producto + "\n";
        if (elegidos.Count == 0)
        {
            ticket += "Extras: ninguno\n";
        }
        for (int i = 0; i < elegidos.Count; i++)
        {
            ticket += "Extra: " + extras[elegidos[i]] + "\n";
        }
        ticket += "Entrega: " + entrega + "\n";
        if (direccion != "")
        {
            ticket += "Dirección: " + direccion + "\n";
        }  
        ticket += "Precio principal: " + precio.ToString("F2") + " €\n";
        ticket += "Extras: " + importeExtras.ToString("F2") + " €\n";
        ticket += "Descuento: " + descuento.ToString("F2") + " €\n";
        ticket += "Suplemento: " + suplemento.ToString("F2") + " €\n";
        ticket += "Total: " + total.ToString("F2") + " €\n";
        ticket += "Entregado: " + dinero.ToString("F2") + " €\n";
        ticket += "Cambio: " + (dinero - total).ToString("F2") + " €\n";
        ticket += "------------------------------";
        return ticket;
    }
    
    // Fase 9: suma y estadísticas de la sesión
    static double SumarTotales(List<double> totales)
    {
        double suma = 0;
        for (int i = 0; i < totales.Count; i++)
        {
            suma += totales[i];
        }
        return suma;
    }

    static void MostrarCaja(List<string> nombres, List<double> totales)
    {
        if (totales.Count == 0)
        {
            Console.WriteLine("Todavía no hay alquileres cobrados.");
        }
        else
        {
            int maximo = 0;
            for (int i = 1; i < totales.Count; i++)
            {
                if (totales[i] > totales[maximo]) // Con > conserva el primero en caso de empate
                {
                    maximo = i;
                }
            }
            double suma = SumarTotales(totales);
            Console.WriteLine("Alquileres: " + totales.Count);
            Console.WriteLine("Recaudación: " + suma.ToString("F2") + " €");
            Console.WriteLine("Importe medio: " + (suma / totales.Count).ToString("F2") + " €");
            Console.WriteLine("Alquiler más caro: " + totales[maximo].ToString("F2") + " € (" + nombres[maximo] + ")");
        }
    }

    // Historial: listado por orden y recuperación del ticket por número
    static void MostrarHistorial(List<string> nombres, List<double> totales,
        Dictionary<int, string> justificantes)
    {
        if (totales.Count == 0)
        {
            Console.WriteLine("Todavía no hay alquileres cobrados.");
        }
        else
        {
            for (int i = 0; i < totales.Count; i++)
            {
                Console.WriteLine($"Nº {i + 1} | {nombres[i]} | {totales[i].ToString("F2")} €");
            }
            int numero;
            do
            {
                numero = LeerEntero("Número de ticket (0 para volver): ");
                if (justificantes.ContainsKey(numero))
                {
                    Console.WriteLine(justificantes[numero]);
                }
                else if (numero != 0)
                {
                    Console.WriteLine("No existe ese ticket");
                }
            } while (numero != 0);
        }
    }

    // Informe cruzado: producto x modalidad con totales por fila, columna y general
    static void MostrarInforme(int[,] informe, string[] productos, string[] entregas)
    {
        int general = 0;
        Console.WriteLine("--- Por producto ---");
        for (int f = 0; f < informe.GetLength(0); f++)
        {
            int totalFila = 0;
            Console.WriteLine(productos[f]);
            for (int c = 0; c < informe.GetLength(1); c++)
            {
                Console.WriteLine($"  {entregas[c]}: {informe[f, c]}");
                totalFila += informe[f, c];
            }
            Console.WriteLine($"  Total: {totalFila}");
            general += totalFila;
        }
        Console.WriteLine("--- Por modalidad ---");
        for (int c = 0; c < informe.GetLength(1); c++)
        {
            int totalColumna = 0;
            for (int f = 0; f < informe.GetLength(0); f++)
            {
                totalColumna += informe[f, c];
            }
            Console.WriteLine($"{entregas[c]}: {totalColumna}");
        }
        Console.WriteLine($"Total general: {general}");
    }

    // Fase 10: despedida y resumen de cierre
    static void Despedida(List<double> totales)
    {
        Console.WriteLine("¡Hasta pronto! Alquileres: " + totales.Count + " | Ingresos: " + SumarTotales(totales).ToString("F2") + " €");
    }
}
