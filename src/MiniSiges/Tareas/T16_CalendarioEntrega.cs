namespace MiniSiges.Tareas;

/// <summary>
/// T16 · Fecha de entrega (tanda A).
/// Reglas:
    /// - Suma diasHabiles a la fecha del pedido (solo la fecha); son hábiles de lunes a sábado.
    /// - Los domingos no cuentan; el resultado nunca es domingo.
    /// - diasHabiles válido: ≥ 1; si no → ArgumentOutOfRangeException.
    /// - El resultado no tiene hora (00:00).
/// </summary>
public static class CalendarioEntrega
{
    public static DateTime FechaEntrega(DateTime pedido, int diasHabiles)
    {
        throw new NotImplementedException("T16 pendiente");
    }
}
