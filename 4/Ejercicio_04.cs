//Escribir un programa que pregunte al usuario los números ganadores de la lotería primitiva,
//que los almacen en una lista y los muestre por la pantalla ordenados de menor a mayor.




using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<int> numeros = new List<int>();

        for (int i = 0; i < 6; i++)
        {
            Console.Write("Ingrese un número ganador: ");
            int numero = Convert.ToInt32(Console.ReadLine());
            numeros.Add(numero);
        }

        numeros.Sort();

        Console.WriteLine("Números ganadores ordenados:");
        foreach (int n in numeros)
        {
            Console.Write(n + " ");
        }
    }
}
