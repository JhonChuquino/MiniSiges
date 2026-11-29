namespace MiniSiges.Tareas;

/// <summary>
/// T18 · Cambiar estado de pedido (tanda A).
/// Reglas:
    /// - Permitidas: Registrado → EnPreparacion o Cancelado; EnPreparacion → Despachado o Cancelado; Despachado → Entregado.
    /// - Entregado y Cancelado son finales: no cambian a ningún estado.
    /// - Transición no permitida (incluido el mismo estado) → InvalidOperationException y el estado NO cambia.
    /// - pedido null → ArgumentNullException.
/// </summary>
public static class TransicionPedido
{
    public static void Cambiar(Pedido pedido, EstadoPedido nuevo)
    {
        throw new NotImplementedException("T18 pendiente");
    }
}
