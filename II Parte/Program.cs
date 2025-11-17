using System;

class Program
{
    static void Main()
    {
        string[] catalogo = { "A", "B", "C", "D", "E" };  //La variable catalogo almacena productos en vector, faltaba parentesis
        double[] precios = { 10.0, 15.0, 20.0, 25.0, 30.0 };  //Se indica = en lugar del -
        int[,] registros = new int[50, 3];//Se indica con parentesis para guardar hasta 50  
        int contador = 0;
        int opcion = 0;

        do
        {
            Console.WriteLine("1. Registrar evento: ");
            Console.WriteLine("2. Mostrar registros: "); //Doble comilla
            Console.WriteLine("3. Calcular total: ");
            Console.WriteLine("4. Salir ");
            Console.Write("Seleccione una opción: ");
            opcion = Convert.ToInt32(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    RegistrarEvento(registros, catalogo, precios, ref contador);
                    break;
                case 2:
                    MostrarRegistros(registros, catalogo, contador);
                    break;
                case 3:
                    CalcularTotal(registros, precios, contador);
                    break;
                case 4:
                    Console.WriteLine("Saliendo..");
                    break;
                default:
                    Console.WriteLine("Opción Invalida");
                    break;
            }
        } while (opcion != 4); //mal escrito el while
    }
    static void RegistrarEvento(int[,] matriz, string[] catalogo, double[] precios, ref int contador)
    {
        Console.Write("Ingrese código (A, B, C...):  "); //lo correcto es Write y no Writef. Se usa (" ")
        string codigo = Console.ReadLine();
        int pos = -1;

        for (int i = 0; i < catalogo.Length; i++) // i <
        {
            if (catalogo[i] == codigo)
            {

                pos = i;
                break;
            }
        }
        if (pos == -1)
        {
            Console.WriteLine("Código no encontrado"); //Se corrige WriteLinef es sin f y falto "
            return;
        }

        Console.Write("Ingrese Cantidad: "); // Faltaba comillas y parentesis 

        int cantidad = Convert.ToInt32(Console.ReadLine()); //mal escrito ToDouble y ReadLine()
        matriz[contador, 0] = pos;//indice de producto
        matriz[contador, 1] = cantidad;
        matriz[contador, 2] = 1;//registro
        contador++;

        Console.WriteLine("Registro añadido");

    }
    static void MostrarRegistros(int[,] matriz, string[] catalogo, int contador)
    {
        Console.WriteLine("\nRegistros:");
        for (int i = 0; i < contador; i++)
        {
            int pos = matriz[i, 0];
            int cantidad = matriz[i, 1];

            Console.WriteLine($"Item: {catalogo[pos]}, Cantidad: {cantidad}"); //estaba mal escrito Corso e.WnteLine('rítem: " - catalogo[matriz[¡, □]]);
        }
    }

    static void CalcularTotal(int[,] matriz, double[] precios, int contador)
    {
        double total = 0;

        for (int i = 0; i < contador; i++)
        {
            if (matriz[i, 2] == 1) // solo eventos activos
            {
                int indiceProducto = matriz[i, 0];
                int cantidad = matriz[i, 1];
                double precio = precios[indiceProducto];
                total += cantidad * precio;
            }
        }

        Console.WriteLine($"\nTotal acumulado de eventos activos:   {total:F2}");
    }


}
