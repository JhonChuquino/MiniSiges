namespace MiniSiges.Tareas;

public static class ValidadorDni
{
    public static bool EsValido(string? dni)
    {
        if (dni is null) return false;
        var d = dni.Trim();
        return d.Length == 8 && d.All(char.IsAsciiDigit);
    }
}