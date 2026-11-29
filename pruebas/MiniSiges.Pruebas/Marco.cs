using System.Text.Json;

namespace MiniSiges.Pruebas;

// Mini marco de pruebas sin dependencias externas (no necesita NuGet).
public class FallaPrueba : Exception { public FallaPrueba(string m) : base(m) { } }

public static class Afirmar
{
    public static void Igual<T>(T esperado, T actual, string detalle = "")
    {
        if (!EqualityComparer<T>.Default.Equals(esperado, actual))
            throw new FallaPrueba($"Esperado: {esperado} · Obtenido: {actual} {detalle}".Trim());
    }

    public static void Verdadero(bool valor, string detalle = "") { if (!valor) throw new FallaPrueba($"Se esperaba true {detalle}".Trim()); }
    public static void Falso(bool valor, string detalle = "") { if (valor) throw new FallaPrueba($"Se esperaba false {detalle}".Trim()); }

    public static void Secuencia<T>(IEnumerable<T> esperado, IEnumerable<T> actual)
    {
        var e = esperado.ToList(); var a = actual.ToList();
        if (!e.SequenceEqual(a))
            throw new FallaPrueba($"Esperado: [{string.Join(", ", e)}] · Obtenido: [{string.Join(", ", a)}]");
    }

    public static void Lanza<TEx>(Action accion) where TEx : Exception
    {
        try { accion(); }
        catch (NotImplementedException) { throw; }
        catch (TEx) { return; }
        catch (Exception ex) { throw new FallaPrueba($"Se esperaba {typeof(TEx).Name} y se lanzó {ex.GetType().Name}"); }
        throw new FallaPrueba($"Se esperaba {typeof(TEx).Name} y no se lanzó ninguna excepción");
    }
}

public static class Marco
{
    private record CasoPrueba(string Tarea, string Nombre, Action Accion);
    private static readonly List<CasoPrueba> Casos = new();

    public static void Caso(string tarea, string nombre, Action accion) => Casos.Add(new CasoPrueba(tarea, nombre, accion));

    // Uso: dotnet run -- [T01 T05 ...] [--json archivo.json]
    public static int Ejecutar(string[] args)
    {
        string? json = null;
        var filtro = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        for (int i = 0; i < args.Length; i++)
        {
            if (args[i] == "--json" && i + 1 < args.Length) json = args[++i];
            else filtro.Add(args[i]);
        }

        var resultados = new List<Dictionary<string, string>>();
        foreach (var c in Casos.Where(c => filtro.Count == 0 || filtro.Contains(c.Tarea)))
        {
            string estado, msg = "";
            try { c.Accion(); estado = "OK"; }
            catch (NotImplementedException) { estado = "PENDIENTE"; }
            catch (FallaPrueba f) { estado = "FALLA"; msg = f.Message; }
            catch (Exception ex) { estado = "FALLA"; msg = $"Excepción no esperada: {ex.GetType().Name}: {ex.Message}"; }
            resultados.Add(new() { ["tarea"] = c.Tarea, ["caso"] = c.Nombre, ["estado"] = estado, ["mensaje"] = msg });
            var marca = estado switch { "OK" => "  OK  ", "PENDIENTE" => " PEND ", _ => "FALLA " };
            Console.WriteLine($"[{marca}] {c.Tarea} · {c.Nombre}{(msg != "" ? " → " + msg : "")}");
        }

        Console.WriteLine();
        foreach (var g in resultados.GroupBy(r => r["tarea"]).OrderBy(g => g.Key))
            Console.WriteLine($"{g.Key}: {g.Count(r => r["estado"] == "OK")}/{g.Count()} OK" +
                              (g.Any(r => r["estado"] == "PENDIENTE") ? " (pendiente)" : ""));

        if (json != null)
            File.WriteAllText(json, JsonSerializer.Serialize(resultados, new JsonSerializerOptions { WriteIndented = true }));
        return resultados.Any(r => r["estado"] == "FALLA") ? 1 : 0;
    }
}
