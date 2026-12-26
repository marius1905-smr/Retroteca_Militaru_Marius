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
                NuevoAlquiler(productos, preciosProductos);
            }   
            else if (opcion == 2)
            {
                Console.WriteLine("Pendiente: consultar caja");
            }
            else if (opcion == 3)
            {
                Console.WriteLine("Pendiente: historial");
            }
            else if (opcion == 4)
            {
                Console.WriteLine("Pendiente: informe de actividad");
            }
        } while (opcion != 0);

        Console.WriteLine("¡Hasta pronto!");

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

    //Lectura reutilizable y validación de opciones
    static int LeerEntero(string mensaje)
    {
        Console.Write(mensaje);
        return int.Parse(Console.ReadLine()!);
    }

    static double LeerImporte(string mensaje)
    {
        Console.Write(mensaje);
        return double.Parse(Console.ReadLine()!);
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

    // Versión temporal 
    static void NuevoAlquiler(string[] productos, double[] preciosProductos)
    {
        string nombre = LeerTextoObligatorio("Nombre del cliente: ");
        int producto = ElegirDelCatalogo(productos, preciosProductos);
        Console.WriteLine($"Cliente: {nombre} | Producto: {productos[producto]} ({preciosProductos[producto].ToString("F2")} €)");
    }
}