namespace MiniSiges.Tareas;

public static class ValidadorEmail
{
    public static bool EsValido(string? email)
    {
        if (string.IsNullOrEmpty(email) || email.Contains(' ')) return false;

        var partes = email.Split('@');
        if (partes.Length != 2) return false;                  // exactamente un '@'
        if (partes[0].Length == 0 || partes[1].Length == 0) return false;

        var dominio = partes[1];
        return dominio.Contains('.') && !dominio.StartsWith('.') && !dominio.EndsWith('.');
    }
}