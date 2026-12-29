// -------------------------------
// Alpine&Run
// -------------------------------

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Catalogo en arrays paralelos
        // 0 a 2 Nike, 3 a 5 Adidas, 6 a 8 NewBalance
        string[] marcas = { "Nike", "Adidas", "NewBalance" };
        string[] nombres = { "Nike Vomero Plus", "Nike Maxfly 2", "Nike AirForce 1",
                            "Adidas Adizero EVO SL", "Adidas Prime SP 4", "Adidas Campus",
                            "NewBalance Fuelcell Rebel V5", "NewBalance FuelCell SuperComp PWR-X v3", "NewBalance 1906 utility" };
        double[] precios = { 180, 220, 120, 180, 220, 120, 120, 170, 120 };
        int[] stock = { 23, 12, 34, 15, 6, 44, 33, 3, 28 };

        double dineroGanado = 0;
        double dineroGastado = 0;

        int opcionPrincipal;

        // Menu principal
        do
        {
            MostrarMenu();
            opcionPrincipal = LeerOpcion("Selecciona una opción: ", 0, 6);

            if (opcionPrincipal >= 1 && opcionPrincipal <= 4)
            {
                Console.WriteLine("Opcion en construccion");
            }
            else if (opcionPrincipal == 5)
            {
                MostrarInventario(nombres, precios, stock);
            }
            else if (opcionPrincipal == 6)
            {
                // el metodo devuelve lo que ha costado reponer
                dineroGastado += ReponerInventario(marcas, nombres, precios, stock);
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Cerrando Alpine&Run. Balance a final de dia: " + (dineroGanado - dineroGastado).ToString("F2") + "€");
            }
        } while (opcionPrincipal != 0);
    }

    static void MostrarMenu()
    {
        Console.WriteLine();
        Console.WriteLine("------------------------------------");
        Console.WriteLine("              Alpine&Run");
        Console.WriteLine("------------------------------------");
        Console.WriteLine("1. Cobrar una compra");
        Console.WriteLine("2. Resumen de la sesion");
        Console.WriteLine("3. Historial");
        Console.WriteLine("4. Informe de actividad");
        Console.WriteLine("5. Consultar inventario");
        Console.WriteLine("6. Reponer inventario");
        Console.WriteLine("0. Salir");
    }

    // Pide un numero y lo repite hasta que entre el minimo y el maximo
    static int LeerOpcion(string mensaje, int minimo, int maximo)
    {
        int opcion;

        do
        {
            Console.Write(mensaje);
            opcion = int.Parse(Console.ReadLine()!);

            if (opcion < minimo || opcion > maximo)
            {
                Console.WriteLine("Elija un numero entre " + minimo + " y " + maximo);
            }
        } while (opcion < minimo || opcion > maximo);

        return opcion;
    }

    // elige primero la marca luego el modelo
    static int ElegirZapatilla(string[] marcas, string[] nombres, double[] precios)
    {
        Console.WriteLine();
        Console.WriteLine("--- Elija la Marca de las Zapatillas ---");

        for (int i = 0; i < marcas.Length; i++)
        {
            Console.WriteLine((i + 1) + ". " + marcas[i]);
        }

        int opcionMarca = LeerOpcion("Seleccione una marca: ", 1, marcas.Length);

        // cada marca tiene 3 modelos seguidos
        int inicio = (opcionMarca - 1) * 3;

        Console.WriteLine();
        Console.WriteLine("--- Elija el Modelo de las Zapatillas " + marcas[opcionMarca - 1] + " ---");

        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine((i + 1) + ". " + nombres[inicio + i] + " (" + precios[inicio + i] + "€)");
        }

        int opcionModelo = LeerOpcion("Seleccione un modelo: ", 1, 3);

        return inicio + opcionModelo - 1;
    }

    static void MostrarInventario(string[] nombres, double[] precios, int[] stock)
    {
        Console.WriteLine();
        Console.WriteLine("--- Inventario ---");

        int totalPares = 0;
        double valorTotal = 0;

        for (int i = 0; i < nombres.Length; i++)
        {
            Console.WriteLine(nombres[i] + ": " + stock[i] + " pares");

            totalPares += stock[i];
            valorTotal += stock[i] * precios[i];
        }

        Console.WriteLine();
        Console.WriteLine("Total de pares en stock: " + totalPares);
        Console.WriteLine("Valor total del stock: " + valorTotal.ToString("F2") + "€");
    }

    // Suma pares al stock y devuelve el coste
    static double ReponerInventario(string[] marcas, string[] nombres, double[] precios, int[] stock)
    {
        Console.WriteLine();
        Console.WriteLine("--- Reponer Inventario ---");

        int indice = ElegirZapatilla(marcas, nombres, precios);

        Console.WriteLine("Stock actual: " + stock[indice] + " pares");
        int cantidad = LeerOpcion("Pares a reponer (1 a 100): ", 1, 100);

        double coste = precios[indice] * 0.80 * cantidad;
        stock[indice] += cantidad;

        Console.WriteLine();
        Console.WriteLine("Reposicion: " + cantidad + " pares de " + nombres[indice]);
        Console.WriteLine("Coste: " + coste.ToString("F2") + "€");

        return coste;
    }
}