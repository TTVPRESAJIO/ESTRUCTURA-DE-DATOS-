using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // Lista con números del 1 al 10
        List<int> numbers = new List<int>();

        for (int i = 1; i <= 10; i++)
        {
            numbers.Add(i);
        }

        // Mostrar en orden inverso separados por comas
        for (int i = numbers.Count - 1; i >= 0; i--)
        {
            Console.Write(numbers[i]);

            if (i != 0)
            {
                Console.Write(", ");
            }
        }
    }
}
