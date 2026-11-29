namespace MiniSiges.Tareas;

/// <summary>
/// T09 · Total de una venta (tanda B).
/// Reglas:
    /// - Total = suma de subtotales de las líneas (Precio × Cantidad) + IGV 18 % sobre esa suma.
    /// - El IGV se redondea a 2 decimales (AwayFromZero) antes de sumarlo.
    /// - Venta sin líneas → 0. Venta en estado Anulada → 0.
    /// - venta null → ArgumentNullException.
/// </summary>
public static class TotalesVenta
{
    public static decimal Total(Venta venta)
    {
        throw new NotImplementedException("T09 pendiente");
    }
}
