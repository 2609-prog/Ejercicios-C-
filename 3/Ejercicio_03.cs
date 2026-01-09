//Escribir un programa que almacene las asignaturas de un curso(Matemáticas, Física, Química, Historia, Lengua)
//en una lista, pregunte al usuario la nota que ha sacado en cada asignatura, y depues las muestre por la pantalla 
//con el mensaje En<asignatura> has sacdo <nota>donde <asignatura> es cada una de las asignaturas de la lista y
//<nota> cada una de las correspondientes notas introducidas por el usuario.


using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<string> asignaturas = new List<string>
        {
            "Matemáticas",
            "Física",
            "Química",
            "Historia",
            "Lengua"
        };

        List<double> notas = new List<double>();

        foreach (string asignatura in asignaturas)
        {
            Console.Write("Ingrese la nota de " + asignatura + ": ");
            double nota = Convert.ToDouble(Console.ReadLine());
            notas.Add(nota);
        }

        for (int i = 0; i < asignaturas.Count; i++)
        {
            Console.WriteLine("En " + asignaturas[i] + " has sacado " + notas[i]);
        }
    }
}
