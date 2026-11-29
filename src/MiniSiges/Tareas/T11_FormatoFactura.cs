namespace MiniSiges.Tareas;

/// <summary>
/// T11 · Número de factura (tanda A).
/// Reglas:
    /// - Devuelve "F" + serie con 3 dígitos + "-" + número con 8 dígitos. Ej.: (1, 123) → "F001-00000123".
    /// - serie válida: 1 a 999; fuera de rango → ArgumentOutOfRangeException.
    /// - numero válido: 1 a 99 999 999; fuera de rango → ArgumentOutOfRangeException.
    /// - Sin espacios en el resultado.
/// </summary>
public static class FormatoFactura
{
    public static string Formatear(int serie, int numero)
    {
        throw new NotImplementedException("T11 pendiente");
    }
}
