namespace MiniSiges.Tareas;

/// <summary>
/// T12 · Número de boleta (tanda B).
/// Reglas:
    /// - Devuelve "B" + serie con 3 dígitos + "-" + número con 8 dígitos. Ej.: (2, 45) → "B002-00000045".
    /// - serie válida: 1 a 999; fuera de rango → ArgumentOutOfRangeException.
    /// - numero válido: 1 a 99 999 999; fuera de rango → ArgumentOutOfRangeException.
    /// - Sin espacios en el resultado.
/// </summary>
public static class FormatoBoleta
{
    public static string Formatear(int serie, int numero)
    {
        throw new NotImplementedException("T12 pendiente");
    }
}
