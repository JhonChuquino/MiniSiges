namespace MiniSiges.Tareas;

public static class ValidadorRuc
{
    public static bool EsValido(string? ruc)
    {
        if (ruc is null) return false;
        var r = ruc.Trim();
        if (r.Length != 11 || !r.All(char.IsAsciiDigit)) return false;
        return r.StartsWith("10") || r.StartsWith("15") || r.StartsWith("17") || r.StartsWith("20");
    }
}