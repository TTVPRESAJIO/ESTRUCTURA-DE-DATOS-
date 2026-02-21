using System;
using System.Collections.Generic;
using System.Linq;

class Ciudadano
{
    private static readonly string[] Nombres = { "Ana", "Luis", "María", "Carlos", "Sofía", "Pedro", "Laura", "Jorge", "Valentina", "Andrés" };
    private static readonly string[] Apellidos = { "García", "López", "Martínez", "Rodríguez", "Pérez", "Gómez", "Díaz", "Torres", "Ramírez", "Flores" };

    public int Id { get; }
    public string Nombre { get; }

    public Ciudadano(int id)
    {
        Id = id;
        var rng = new Random(id); // seed por ID para que el nombre sea siempre el mismo
        Nombre = $"{Nombres[rng.Next(Nombres.Length)]} {Apellidos[rng.Next(Apellidos.Length)]}";
    }

    public override bool Equals(object obj) => obj is Ciudadano c && c.Id == Id;
    public override int GetHashCode() => Id.GetHashCode();
    public override string ToString() => $"[{Id:D3}] {Nombre}";
}

class SistemaVacunacion
{
    public HashSet<Ciudadano> Ciudadanos { get; private set; }
    public HashSet<Ciudadano> Pfizer { get; private set; }
    public HashSet<Ciudadano> AstraZeneca { get; private set; }

    public SistemaVacunacion()
    {
        GenerarCiudadanos();
        GenerarVacunados();
    }

    private void GenerarCiudadanos()
    {
        Ciudadanos = new HashSet<Ciudadano>();
        for (int i = 1; i <= 500; i++)
            Ciudadanos.Add(new Ciudadano(i));
    }

    private void GenerarVacunados()
    {
        // Asignación aleatoria con seed fija para reproducibilidad
        var rng = new Random(42);
        var listaAleatoria = Ciudadanos.OrderBy(_ => rng.Next()).ToList();

        // 75 vacunados con Pfizer
        Pfizer = new HashSet<Ciudadano>(listaAleatoria.Take(75));

        // 75 vacunados con AstraZeneca (con solapamiento parcial intencional para tener "ambas dosis")
        AstraZeneca = new HashSet<Ciudadano>(listaAleatoria.Skip(50).Take(75));
    }

    // Ciudadanos que recibieron ambas vacunas (intersección)
    public HashSet<Ciudadano> ObtenerAmbasDosis()
    {
        var ambas = new HashSet<Ciudadano>(Pfizer);
        ambas.IntersectWith(AstraZeneca);
        return ambas;
    }

    // Ciudadanos que solo recibieron Pfizer (diferencia)
    public HashSet<Ciudadano> ObtenerSoloPfizer()
    {
        var solo = new HashSet<Ciudadano>(Pfizer);
        solo.ExceptWith(AstraZeneca);
        return solo;
    }

    // Ciudadanos que solo recibieron AstraZeneca (diferencia)
    public HashSet<Ciudadano> ObtenerSoloAstra()
    {
        var solo = new HashSet<Ciudadano>(AstraZeneca);
        solo.ExceptWith(Pfizer);
        return solo;
    }

    // Ciudadanos que no recibieron ninguna vacuna (complemento de la unión)
    public HashSet<Ciudadano> ObtenerNoVacunados()
    {
        var union = new HashSet<Ciudadano>(Pfizer);
        union.UnionWith(AstraZeneca);
        var noVac = new HashSet<Ciudadano>(Ciudadanos);
        noVac.ExceptWith(union);
        return noVac;
    }

    // Validación: todos los grupos deben sumar el total de ciudadanos
    public bool ValidarConsistencia(HashSet<Ciudadano> ambas, HashSet<Ciudadano> soloPfizer,
        HashSet<Ciudadano> soloAstra, HashSet<Ciudadano> noVacunados)
    {
        var verificacion = new HashSet<Ciudadano>(ambas);
        verificacion.UnionWith(soloPfizer);
        verificacion.UnionWith(soloAstra);
        verificacion.UnionWith(noVacunados);
        return verificacion.Count == Ciudadanos.Count;
    }
}

class Program
{
    static void ImprimirListado(string titulo, HashSet<Ciudadano> conjunto)
    {
        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"╔══════════════════════════════════════════════════╗");
        Console.WriteLine($"  {titulo} — Total: {conjunto.Count}");
        Console.WriteLine($"╚══════════════════════════════════════════════════╝");
        Console.ResetColor();

        foreach (var c in conjunto.OrderBy(x => x.Id))
            Console.WriteLine($"  {c}");
    }

    static void MostrarResumen(SistemaVacunacion s, HashSet<Ciudadano> ambas,
        HashSet<Ciudadano> soloPfizer, HashSet<Ciudadano> soloAstra, HashSet<Ciudadano> noVac)
    {
        int total = s.Ciudadanos.Count;

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n╔══════════════════════════════════════════════════╗");
        Console.WriteLine("           RESUMEN ESTADÍSTICO DE VACUNACIÓN        ");
        Console.WriteLine("╚══════════════════════════════════════════════════╝");
        Console.ResetColor();

        Console.WriteLine($"  Total de ciudadanos registrados : {total}");
        Console.WriteLine($"  Vacunados con Pfizer (total)    : {s.Pfizer.Count}");
        Console.WriteLine($"  Vacunados con AstraZeneca (tot.): {s.AstraZeneca.Count}");
        Console.WriteLine();
        Console.WriteLine($"  No vacunados    : {noVac.Count,4}  ({100.0 * noVac.Count / total,5:F1}%)");
        Console.WriteLine($"  Solo Pfizer     : {soloPfizer.Count,4}  ({100.0 * soloPfizer.Count / total,5:F1}%)");
        Console.WriteLine($"  Solo AstraZeneca: {soloAstra.Count,4}  ({100.0 * soloAstra.Count / total,5:F1}%)");
        Console.WriteLine($"  Ambas dosis     : {ambas.Count,4}  ({100.0 * ambas.Count / total,5:F1}%)");
    }

    static void Main()
    {
        var sistema = new SistemaVacunacion();

        var ambas       = sistema.ObtenerAmbasDosis();
        var soloPfizer  = sistema.ObtenerSoloPfizer();
        var soloAstra   = sistema.ObtenerSoloAstra();
        var noVacunados = sistema.ObtenerNoVacunados();

        // Resumen estadístico
        MostrarResumen(sistema, ambas, soloPfizer, soloAstra, noVacunados);

        // Validación de consistencia
        bool valido = sistema.ValidarConsistencia(ambas, soloPfizer, soloAstra, noVacunados);
        Console.ForegroundColor = valido ? ConsoleColor.Green : ConsoleColor.Red;
        Console.WriteLine($"\n  Validación de datos: {(valido ? "✔ Correcta — todos los grupos suman 500" : "✘ Error de consistencia")}");
        Console.ResetColor();

        // Listados detallados
        ImprimirListado("Ciudadanos NO vacunados", noVacunados);
        ImprimirListado("Ciudadanos con AMBAS dosis", ambas);
        ImprimirListado("Ciudadanos SOLO Pfizer", soloPfizer);
        ImprimirListado("Ciudadanos SOLO AstraZeneca", soloAstra);
    }
}
