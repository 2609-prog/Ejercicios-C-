//Escribir un programa que almacene en una lista de los números del 1 al 10 y los muestre
//por la pantalla en orden inverso separados por comas.



using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<int> numeros = new List<int>();

        for (int i = 1; i <= 10; i++)
        {
            numeros.Add(i);
        }

        numeros.Reverse();

        Console.WriteLine(string.Join(", ", numeros));
    }
}
