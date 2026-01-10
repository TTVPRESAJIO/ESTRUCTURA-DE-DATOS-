using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<string> subjects = new List<string>()
        {
            "Matemáticas",
            "Física",
            "Química",
            "Historia",
            "Lengua"
        };

        foreach (string subject in subjects)
        {
            Console.WriteLine("Yo estudio " + subject);
        }
    }
}

