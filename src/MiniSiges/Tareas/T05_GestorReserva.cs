namespace MiniSiges.Tareas;

/// <summary>
/// T05 · Reservar stock (tanda B).
/// Reglas:
    /// - Resta la cantidad del stock del producto.
    /// - cantidad ≤ 0 → ArgumentException.
    /// - Si la cantidad supera el stock → InvalidOperationException y el stock NO cambia.
    /// - Se puede reservar exactamente todo el stock (queda en 0).
/// </summary>
public static class GestorReserva
{
    public static void Reservar(Producto producto, int cantidad)
    {
        throw new NotImplementedException("T05 pendiente");
    }
}
