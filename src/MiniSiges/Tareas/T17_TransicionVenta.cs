namespace MiniSiges.Tareas;

/// <summary>
/// T17 · Cambiar estado de venta (tanda B).
/// Reglas:
    /// - Permitidas: Pendiente → Pagada o Anulada; Pagada → Entregada o Anulada.
    /// - Anulada y Entregada son finales: no cambian a ningún estado.
    /// - Transición no permitida (incluido el mismo estado) → InvalidOperationException y el estado NO cambia.
    /// - venta null → ArgumentNullException.
/// </summary>
public static class TransicionVenta
{
    public static void Cambiar(Venta venta, EstadoVenta nuevo)
    {
        throw new NotImplementedException("T17 pendiente");
    }
}
