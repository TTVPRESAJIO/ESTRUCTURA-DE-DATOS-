using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Lista de asignaturas
        List<string> subjects = new List<string>()
        {
            "Matemáticas",
            "Física",
            "Química",
            "Historia",
            "Lengua"
        };

        // Lista para guardar las notas
        List<string> scores = new List<string>();

        // Pedir las notas
        foreach (string subject in subjects)
        {
            Console.Write("¿Qué nota has sacado en " + subject + "? ");
            string score = Console.ReadLine();
            scores.Add(score);
        }

        Console.WriteLine();

        // Mostrar resultados
        for (int i = 0; i < subjects.Count; i++)
        {
            Console.WriteLine("En " + subjects[i] + " has sacado " + scores[i]);
        }
    }
}
