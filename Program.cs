// -------------------------------
// Alpine&Run
// -------------------------------

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Catalogo en arrays paralelos: el mismo indice es la misma zapatilla
        // 0 a 2 Nike, 3 a 5 Adidas, 6 a 8 NewBalance
        string[] marcas = { "Nike", "Adidas", "NewBalance" };
        string[] nombres = { "Nike Vomero Plus", "Nike Maxfly 2", "Nike AirForce 1",
                             "Adidas Adizero EVO SL", "Adidas Prime SP 4", "Adidas Campus",
                             "NewBalance Fuelcell Rebel V5", "NewBalance FuelCell SuperComp PWR-X v3", "NewBalance 1906 utility" };
        double[] precios = { 180, 220, 120, 180, 220, 120, 120, 170, 120 };
        int[] stock = { 23, 12, 34, 15, 6, 44, 33, 3, 28 };

        // Complementos y modalidades, tambien en arrays paralelos
        string[] complementos = { "Calcetines", "Plantillas", "Kit de limpieza" };
        double[] preciosComplementos = { 8, 15, 10 };
        string[] modalidades = { "Recogida en tienda", "Envio a domicilio" };
        double[] costesEnvio = { 0, 5 };

        double dineroGanado = 0;
        double dineroGastado = 0;

        int opcionPrincipal;

        // Menu principal
        do
        {
            MostrarMenu();
            opcionPrincipal = LeerOpcion("Selecciona una opción: ", 0, 6);

            if (opcionPrincipal == 1)
            {
                NuevaCompra(marcas, nombres, precios, stock, complementos, preciosComplementos, modalidades, costesEnvio);
            }
            else if (opcionPrincipal >= 2 && opcionPrincipal <= 4)
            {
                Console.WriteLine("Opcion en construccion");
            }
            else if (opcionPrincipal == 5)
            {
                MostrarInventario(nombres, precios, stock);
            }
            else if (opcionPrincipal == 6)
            {
                // el metodo devuelve lo que ha costado la reposicion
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

    // Pide un numero y lo repite hasta que este entre el minimo y el maximo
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

    // Se elige primero la marca y luego el modelo, devuelve el indice del catalogo
    static int ElegirZapatilla(string[] marcas, string[] nombres, double[] precios)
    {
        Console.WriteLine();
        Console.WriteLine("--- Elija la Marca de las Zapatillas ---");

        for (int i = 0; i < marcas.Length; i++)
        {
            Console.WriteLine((i + 1) + ". " + marcas[i]);
        }

        int opcionMarca = LeerOpcion("Seleccione una marca: ", 1, marcas.Length);

        // cada marca tiene 3 modelos seguidos en el array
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

    // Pide un texto y lo repite si esta vacio o solo tiene espacios
    static string LeerTextoObligatorio(string mensaje)
    {
        string texto;

        do
        {
            Console.Write(mensaje);
            texto = (Console.ReadLine() ?? "").Trim();

            if (texto == "")
            {
                Console.WriteLine("Rellenar el dato porfavor");
            }
        } while (texto == "");

        return texto;
    }

    static void NuevaCompra(string[] marcas, string[] nombres, double[] precios, int[] stock,
                            string[] complementos, double[] preciosComplementos,
                            string[] modalidades, double[] costesEnvio)
    {
        Console.WriteLine();
        Console.WriteLine("--- Cobrar Compra ---");

        string nombreCliente = LeerTextoObligatorio("Nombre del cliente: ");
        int indice = ElegirZapatilla(marcas, nombres, precios);

        // comprobar stock antes de continuar
        if (stock[indice] == 0)
        {
            Console.WriteLine("Lo sentimos, " + nombres[indice] + " no esta disponible.");
            return;
        }

        Console.WriteLine("Numero de pares disponibles: " + stock[indice]);
        int cantidad = LeerOpcion("Cuantos pares quiere: ", 1, stock[indice]);

        List<int> seleccion = ElegirComplementos(complementos, preciosComplementos, precios[indice], cantidad);

        int modalidad = ElegirModalidad(modalidades, costesEnvio);
        string direccion = "";

        // la posicion 1 es el envio, que necesita direccion
        if (modalidad == 1)
        {
            direccion = LeerTextoObligatorio("Direccion de entrega: ");
        }

        double total = CalcularTotal(precios[indice], cantidad, seleccion, preciosComplementos, costesEnvio[modalidad]);

        Console.WriteLine();
        Console.WriteLine("--- Resumen de la Compra ---");
        Console.WriteLine("Cliente: " + nombreCliente);
        Console.WriteLine("Producto: " + cantidad + " x " + nombres[indice]);

        foreach (int i in seleccion)
        {
            Console.WriteLine("Complemento: " + complementos[i] + " (" + preciosComplementos[i].ToString("F2") + "€)");
        }

        Console.WriteLine("Modalidad: " + modalidades[modalidad]);

        if (direccion != "")
        {
            Console.WriteLine("Direccion: " + direccion);
        }

        Console.WriteLine("Total: " + total.ToString("F2") + "€");
        Console.WriteLine("(El pago y la confirmacion llegan en la parte 3)");
    }

    // Permite añadir y quitar complementos sin duplicados, devuelve los indices elegidos
    static List<int> ElegirComplementos(string[] complementos, double[] preciosComplementos, double precio, int cantidad)
    {
        List<int> seleccion = new List<int>();
        int opcion;

        do
        {
            double provisional = CalcularTotal(precio, cantidad, seleccion, preciosComplementos, 0);

            Console.WriteLine();
            Console.WriteLine("Complementos elegidos: " + seleccion.Count + " | Total provisional: " + provisional.ToString("F2") + "€");
            Console.WriteLine("1. Añadir complemento");
            Console.WriteLine("2. Quitar complemento");
            Console.WriteLine("0. Continuar");
            opcion = LeerOpcion("Selecciona una opción: ", 0, 2);

            if (opcion != 0)
            {
                for (int i = 0; i < complementos.Length; i++)
                {
                    Console.WriteLine((i + 1) + ". " + complementos[i] + " (" + preciosComplementos[i] + "€)");
                }

                int elegido = LeerOpcion("Seleccione un complemento: ", 1, complementos.Length) - 1;

                if (opcion == 1)
                {
                    if (seleccion.Contains(elegido))
                    {
                        Console.WriteLine("Ese complemento ya esta añadido");
                    }
                    else
                    {
                        seleccion.Add(elegido);
                    }
                }
                else if (!seleccion.Remove(elegido))
                {
                    Console.WriteLine("Ese complemento no estaba añadido");
                }
            }
        } while (opcion != 0);

        return seleccion;
    }

    static int ElegirModalidad(string[] modalidades, double[] costesEnvio)
    {
        Console.WriteLine();
        Console.WriteLine("--- Modalidad de entrega ---");

        for (int i = 0; i < modalidades.Length; i++)
        {
            Console.WriteLine((i + 1) + ". " + modalidades[i] + " (+" + costesEnvio[i] + "€)");
        }

        return LeerOpcion("Seleccione una modalidad: ", 1, modalidades.Length) - 1;
    }

    // Descuento segun los pares comprados
    static double CalcularDescuento(int cantidad)
    {
        if (cantidad >= 3)
        {
            return 0.20;
        }
        else if (cantidad == 2)
        {
            return 0.10;
        }

        return 0;
    }

    // El descuento solo se aplica a las zapatillas
    static double CalcularTotal(double precio, int cantidad, List<int> seleccion, double[] preciosComplementos, double envio)
    {
        double total = precio * cantidad * (1 - CalcularDescuento(cantidad));

        foreach (int i in seleccion)
        {
            total += preciosComplementos[i];
        }

        return total + envio;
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

    // Suma pares al stock y devuelve el coste (cada par cuesta el 80% del precio de venta)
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