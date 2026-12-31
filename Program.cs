// -------------------------------
// Alpine&Run
// -------------------------------

using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // catalogo en arrays paralelos
        // 0 a 2 Nike, 3 a 5 Adidas, 6 a 8 NewBalance
        string[] marcas = { "Nike", "Adidas", "NewBalance" };
        string[] nombres = { "Nike Vomero Plus", "Nike Maxfly 2", "Nike AirForce 1", "Adidas Adizero EVO SL", "Adidas Prime SP 4", "Adidas Campus", "NewBalance Fuelcell Rebel V5", "NewBalance FuelCell SuperComp PWR-X v3", "NewBalance 1906 utility" };
        double[] precios = { 180, 220, 120, 180, 220, 120, 120, 170, 120 };
        int[] stock = { 23, 12, 34, 15, 6, 44, 33, 3, 28 };

        // complementos y modalidades
        string[] complementos = { "Calcetines", "Plantillas", "Kit de limpieza" };
        double[] preciosComplementos = { 8, 15, 10 };
        string[] modalidades = { "Recogida en tienda", "Envio a domicilio" };
        double[] costesEnvio = { 0, 5 };

        // historiales
        List<string> historialClientes = new List<string>();
        List<int> historialPares = new List<int>();
        List<double> historialTotales = new List<double>();

        // ticket por numero de venta
        Dictionary<int, string> tickets = new Dictionary<int, string>();

        // ventas por marca y modalidad
        int[,] informe = new int[marcas.Length, modalidades.Length];

        double dineroGanado = 0;
        double dineroGastado = 0;

        int opcionPrincipal;

        // menu principal
        do
        {
            MostrarMenu();
            opcionPrincipal = LeerOpcion("Selecciona una opción: ", 0, 6);

            if (opcionPrincipal == 1)
            {
                // devuelve lo cobrado, o 0 si se cancela
                dineroGanado += NuevaCompra(marcas, nombres, precios, stock, complementos, preciosComplementos, modalidades, costesEnvio,
                                            historialClientes, historialPares, historialTotales, tickets, informe);
            }
            else if (opcionPrincipal == 3)
            {
                MostrarHistorial(historialClientes, historialTotales, tickets);
            }
            else if (opcionPrincipal == 2)
            {
                MostrarResumen(historialClientes, historialPares, historialTotales, dineroGastado);
            }
            else if (opcionPrincipal == 4)
            {
                MostrarInforme(marcas, modalidades, informe);
            }
            else if (opcionPrincipal == 5)
            {
                MostrarInventario(nombres, precios, stock);
            }
            else if (opcionPrincipal == 6)
            {
                // devuelve lo que ha costado la reponer
                dineroGastado += ReponerInventario(marcas, nombres, precios, stock);
            }
            else
            {
                Console.WriteLine();
                Console.WriteLine("Ventas de la sesion: " + historialTotales.Count);
                Console.WriteLine("Total acumulado: " + SumarTotales(historialTotales).ToString("F2") + "€");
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

    // pide un numero y lo repite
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

    // se elige la marca y luego el modelo, devuelve el indice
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

    // pide un texto y lo repite si esta vacio o solo tiene espacios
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

    static double NuevaCompra(string[] marcas, string[] nombres, double[] precios, int[] stock, string[] complementos, double[] preciosComplementos, string[] modalidades, double[] costesEnvio, List<string> historialClientes, List<int> historialPares, List<double> historialTotales, Dictionary<int, string> tickets, int[,] informe)
    {
        Console.WriteLine();
        Console.WriteLine("--- Cobrar Compra ---");

        string nombreCliente = LeerTextoObligatorio("Nombre del cliente: ");
        int indice = ElegirZapatilla(marcas, nombres, precios);

        // comprobar stock antes de continuar
        if (stock[indice] == 0)
        {
            Console.WriteLine("Lo sentimos, " + nombres[indice] + " no esta disponible.");
            return 0;
        }

        Console.WriteLine("Numero de pares disponibles: " + stock[indice]);
        int cantidad = LeerOpcion("Cuantos pares quiere: ", 1, stock[indice]);

        List<int> seleccion = ElegirComplementos(complementos, preciosComplementos, precios[indice], cantidad);

        int modalidad = ElegirModalidad(modalidades, costesEnvio);
        string direccion = "";

        // el 1 es para el envio, que necesita direccion
        if (modalidad == 1)
        {
            direccion = LeerTextoObligatorio("Direccion de entrega: ");
        }

        double total = CalcularTotal(precios[indice], cantidad, seleccion, preciosComplementos, costesEnvio[modalidad]);

        string desglose = PrepararDesglose(precios[indice], cantidad, seleccion, complementos, preciosComplementos, costesEnvio[modalidad], total);

        Console.WriteLine();
        Console.WriteLine("--- Resumen de la Compra ---");
        Console.WriteLine("Cliente: " + nombreCliente);
        Console.WriteLine("Producto: " + cantidad + " x " + nombres[indice]);
        Console.WriteLine("Modalidad: " + modalidades[modalidad]);
        Console.WriteLine(desglose);

        Console.WriteLine("1. Confirmar Compra");
        Console.WriteLine("2. Cancelar Compra");

        if (LeerOpcion("Seleccione una opción: ", 1, 2) == 2)
        {
            Console.WriteLine("Compra cancelada");
            return 0;
        }

        double entregado = CobrarImporte(total);
        double cambio = entregado - total;

        // aqui la venta ya esta confirmada
        int numero = historialTotales.Count + 1;

        string ticket = PrepararTicket(numero, nombreCliente, cantidad, nombres[indice], modalidades[modalidad], direccion, desglose, entregado, cambio);

        historialClientes.Add(nombreCliente);
        historialPares.Add(cantidad);
        historialTotales.Add(total);
        tickets.Add(numero, ticket);
        informe[indice / 3, modalidad]++;
        stock[indice] -= cantidad;

        Console.WriteLine(ticket);

        if (stock[indice] <= 3)
        {
            Console.WriteLine("AVISO: Stock Bajo de: " + nombres[indice]);
        }

        return total;
    }

    static string PrepararDesglose(double precio, int cantidad, List<int> seleccion, string[] complementos, double[] preciosComplementos, double envio, double total)
    {
        double subtotal = precio * cantidad;
        double descuento = CalcularDescuento(cantidad);

        string texto = "Zapatillas: " + cantidad + " x " + precio.ToString("F2") + "€ = " + subtotal.ToString("F2") + "€\n";
        texto += "Descuento: " + (descuento * 100).ToString("F0") + "% = -" + (subtotal * descuento).ToString("F2") + "€\n";

        if (seleccion.Count == 0)
        {
            texto += "Complementos: ninguno\n";
        }

        foreach (int i in seleccion)
        {
            texto += complementos[i] + ": " + preciosComplementos[i].ToString("F2") + "€\n";
        }

        texto += "Envio: " + envio.ToString("F2") + "€\n";
        texto += "TOTAL: " + total.ToString("F2") + "€";

        return texto;
    }

    // repite el pago hasta que el importe sea suficiente
    static double CobrarImporte(double total)
    {
        double entregado;

        do
        {
            entregado = LeerImporte("Importe entregado por el cliente: ");

            if (entregado < total)
            {
                Console.WriteLine("Importe insuficiente, el total es " + total.ToString("F2") + "€");
            }
        } while (entregado < total);

        return entregado;
    }

    static double LeerImporte(string mensaje)
    {
        Console.Write(mensaje);
        return double.Parse(Console.ReadLine()!);
    }

    static string PrepararTicket(int numero, string nombreCliente, int cantidad, string producto, string modalidad, string direccion, string desglose, double entregado, double cambio)
    {
        string texto = "\n-----------------------------------------\n";
        texto += "            Ticket Alpine&Run\n";
        texto += "-----------------------------------------\n";
        texto += "Numero ticket: " + numero + "\n";
        texto += "Cliente: " + nombreCliente + "\n";
        texto += "Producto comprado: " + cantidad + " x " + producto + "\n";
        texto += "Modalidad: " + modalidad + "\n";

        if (direccion != "")
        {
            texto += "Direccion: " + direccion + "\n";
        }

        // Mikel si lees esto estoy cansado pero tengo que acabar porque fui un iresponsable y no toque nada :(

        texto += desglose + "\n";
        texto += "Entregado: " + entregado.ToString("F2") + "€\n";
        texto += "Cambio: " + cambio.ToString("F2") + "€\n";
        texto += "-----------------------------------------\n";
        texto += "          Gracias por su compra";

        return texto;
    }

    // te da las ventas en orden y permite ver un ticket
    static void MostrarHistorial(List<string> clientes, List<double> totales, Dictionary<int, string> tickets)
    {
        Console.WriteLine();
        Console.WriteLine("--- Historial ---");

        if (totales.Count == 0)
        {
            Console.WriteLine("Hoy no ha habido ventas por el momento");
            return;
        }

        for (int i = 0; i < totales.Count; i++)
        {
            Console.WriteLine((i + 1) + ". " + clientes[i] + " - " + totales[i].ToString("F2") + "€");
        }

        int numero = LeerOpcion("Numero de ticket (0 para volver): ", 0, 9999);

        if (numero != 0)
        {
            if (tickets.TryGetValue(numero, out string? ticket))
            {
                Console.WriteLine(ticket);
            }
            else
            {
                Console.WriteLine("No existe la venta numero " + numero);
            }
        }
    }

    // para añadir y quitar complementos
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

    // descuento segun los pares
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

    // el descuento solo se aplica a las zapatillas
    static double CalcularTotal(double precio, int cantidad, List<int> seleccion, double[] preciosComplementos, double envio)
    {
        double total = precio * cantidad * (1 - CalcularDescuento(cantidad));

        foreach (int i in seleccion)
        {
            total += preciosComplementos[i];
        }

        return Math.Round(total + envio, 2);
    }

    static double SumarTotales(List<double> totales)
    {
        double suma = 0;

        foreach (double total in totales)
        {
            suma += total;
        }

        return suma;
    }

    static void MostrarResumen(List<string> clientes, List<int> pares, List<double> totales, double dineroGastado)
    {
        Console.WriteLine();
        Console.WriteLine("--- Resumen de la sesion ---");

        if (totales.Count == 0)
        {
            Console.WriteLine("Hoy no ha habido ventas por el momento");
        }
        else
        {
            int paresVendidos = 0;
            int indiceMayor = 0;

            for (int i = 0; i < totales.Count; i++)
            {
                paresVendidos += pares[i];

                if (totales[i] > totales[indiceMayor])
                {
                    indiceMayor = i;
                }
            }

            double suma = SumarTotales(totales);

            Console.WriteLine("Ventas: " + totales.Count);
            Console.WriteLine("Pares vendidos: " + paresVendidos);
            Console.WriteLine("Dinero Ganado: " + suma.ToString("F2") + "€");
            Console.WriteLine("Media por venta: " + (suma / totales.Count).ToString("F2") + "€");
            Console.WriteLine("Mayor venta: " + totales[indiceMayor].ToString("F2") + "€ de " + clientes[indiceMayor]);
        }

        Console.WriteLine("Dinero Gastado: " + dineroGastado.ToString("F2") + "€");
    }

    static void MostrarInforme(string[] marcas, string[] modalidades, int[,] informe)
    {
        Console.WriteLine();
        Console.WriteLine("--- Informe de actividad ---");

        int totalGeneral = 0;

        for (int f = 0; f < informe.GetLength(0); f++)
        {
            int totalFila = 0;

            Console.WriteLine(marcas[f]);

            for (int c = 0; c < informe.GetLength(1); c++)
            {
                Console.WriteLine("  " + modalidades[c] + ": " + informe[f, c]);
                totalFila += informe[f, c];
            }

            Console.WriteLine("  Total " + marcas[f] + ": " + totalFila);
            totalGeneral += totalFila;
        }

        Console.WriteLine();
        Console.WriteLine("--- Totales por modalidad ---");

        for (int c = 0; c < informe.GetLength(1); c++)
        {
            int totalColumna = 0;

            for (int f = 0; f < informe.GetLength(0); f++)
            {
                totalColumna += informe[f, c];
            }

            Console.WriteLine(modalidades[c] + ": " + totalColumna);
        }

        Console.WriteLine("Total de ventas: " + totalGeneral);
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

    // suma pares al stock y devuelve el coste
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