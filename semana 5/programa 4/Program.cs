using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<int> awarded = new List<int>();

        for (int i = 0; i < 6; i++)
        {
            Console.Write("Introduce un número ganador: ");
            int numero = int.Parse(Console.ReadLine());
            awarded.Add(numero);
        }

        awarded.Sort();

        Console.WriteLine("Los números ganadores son [" + string.Join(", ", awarded) + "]");
    }
}

