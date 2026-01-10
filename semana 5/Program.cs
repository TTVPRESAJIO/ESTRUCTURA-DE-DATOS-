using System;

class Program
{
    static void Main()
    {
        string[] subjects = { "Matemáticas", "Física", "Química", "Historia", "Lengua" };

        Console.WriteLine("Asignaturas del curso:");
        foreach (string subject in subjects)
        {
            Console.WriteLine(subject);
        }
    }
}