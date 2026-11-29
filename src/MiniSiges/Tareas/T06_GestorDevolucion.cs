namespace MiniSiges.Tareas;

/// <summary>
/// T06 · Registrar devolución (tanda A).
/// Reglas:
    /// - Suma la cantidad devuelta al stock del producto.
    /// - cantidad ≤ 0 → ArgumentException.
    /// - Si la cantidad supera la cantidad vendida → InvalidOperationException y el stock NO cambia.
    /// - Se puede devolver exactamente lo vendido.
/// </summary>
public static class GestorDevolucion
{
    public static void Devolver(Producto producto, int cantidad, int cantidadVendida)
    {
        throw new NotImplementedException("T06 pendiente");
    }
}
