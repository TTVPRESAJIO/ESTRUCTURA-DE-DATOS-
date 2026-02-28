using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    // Diccionario Inglés → Español
    static Dictionary<string, string> inglesEspanol = new Dictionary<string, string>()
    {
        {"time","tiempo"},
        {"person","persona"},
        {"year","año"},
        {"way","camino"},
        {"day","día"},
        {"thing","cosa"},
        {"man","hombre"},
        {"world","mundo"},
        {"life","vida"},
        {"hand","mano"},
        {"part","parte"},
        {"child","niño"},
        {"eye","ojo"},
        {"woman","mujer"},
        {"place","lugar"},
        {"work","trabajo"},
        {"week","semana"},
        {"case","caso"},
        {"point","punto"},
        {"government","gobierno"},
        {"company","empresa"}
    };

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n==================== MENÚ ====================");
            Console.WriteLine("1. Traducir frase (Inglés → Español)");
            Console.WriteLine("2. Traducir frase (Español → Inglés)");
            Console.WriteLine("3. Agregar palabra al diccionario");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");

            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    Traducir(inglesEspanol);
                    break;
                case "2":
                    Traducir(InvertirDiccionario(inglesEspanol));
                    break;
                case "3":
                    AgregarPalabra();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Opción inválida.");
                    break;
            }
        }
    }

    static void Traducir(Dictionary<string, string> diccionario)
    {
        Console.Write("\nIngrese la frase: ");
        string frase = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(frase))
        {
            Console.WriteLine("La frase no puede estar vacía.");
            return;
        }

        var palabras = frase.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        List<string> resultado = new List<string>();

        foreach (var palabra in palabras)
        {
            string limpia = palabra.Trim(',', '.', ';', ':', '¡', '!', '?', '¿');
            string minuscula = limpia.ToLower();

            if (diccionario.ContainsKey(minuscula))
            {
                string traduccion = diccionario[minuscula];

                // Mantener mayúscula inicial si la palabra original la tenía
                if (char.IsUpper(limpia[0]))
                    traduccion = char.ToUpper(traduccion[0]) + traduccion.Substring(1);

                resultado.Add(traduccion);
            }
            else
            {
                resultado.Add(palabra);
            }
        }

        Console.WriteLine("\nTraducción:");
        Console.WriteLine(string.Join(" ", resultado));
    }

    static void AgregarPalabra()
    {
        Console.Write("\nPalabra en inglés: ");
        string ingles = Console.ReadLine()?.ToLower();

        Console.Write("Traducción en español: ");
        string espanol = Console.ReadLine()?.ToLower();

        if (string.IsNullOrWhiteSpace(ingles) || string.IsNullOrWhiteSpace(espanol))
        {
            Console.WriteLine("Las palabras no pueden estar vacías.");
            return;
        }

        if (!inglesEspanol.ContainsKey(ingles))
        {
            inglesEspanol.Add(ingles, espanol);
            Console.WriteLine("Palabra agregada correctamente.");
        }
        else
        {
            Console.WriteLine("Esa palabra ya existe en el diccionario.");
        }
    }

    static Dictionary<string, string> InvertirDiccionario(Dictionary<string, string> original)
    {
        return original.ToDictionary(x => x.Value, x => x.Key);
    }
}