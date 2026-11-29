namespace MiniSiges.Tareas;

public static class ValidadorTelefono
{
    public static bool EsValido(string? telefono)
    {
        if (string.IsNullOrWhiteSpace(telefono)) return false;

        var t = telefono.Trim();
        if (t.StartsWith("+51")) t = t.Substring(3);
        if (t.Any(c => !char.IsAsciiDigit(c) && c != ' ')) return false;

        t = t.Replace(" ", "");
        return t.Length == 9 && t[0] == '9';
    }
}