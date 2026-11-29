namespace MiniSiges.Tareas;

/// <summary>
/// T15 · Vencimiento de crédito (tanda B).
/// Reglas:
    /// - Vencimiento = fecha de emisión (solo la fecha, sin hora) + dias calendario.
    /// - Si cae sábado o domingo, se mueve al lunes siguiente.
    /// - dias válido: 1 a 90; fuera de rango → ArgumentOutOfRangeException.
    /// - El resultado no tiene hora (00:00).
/// </summary>
public static class CalendarioCredito
{
    public static DateTime FechaVencimiento(DateTime emision, int dias)
    {
        throw new NotImplementedException("T15 pendiente");
    }
}
