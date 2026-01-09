// Escribir un programa que almacene las asignaturas de un curso //
//(por ejemplo Matemáticas, Física, Química, Historia y Lengua) en una lista y la muestre por pantalla.//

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
        
      foreach (string asignatura in asignaturas)
      {

        Console.WriteLine(asignatura);

      }
  }
}
