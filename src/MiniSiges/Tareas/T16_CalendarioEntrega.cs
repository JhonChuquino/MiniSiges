namespace MiniSiges.Tareas;

public static class CalendarioEntrega
{
    public static DateTime FechaEntrega(DateTime pedido, int diasHabiles)
    {
        if (diasHabiles < 1) throw new ArgumentOutOfRangeException(nameof(diasHabiles));

        var fecha = pedido.Date;
        var restantes = diasHabiles;
        while (restantes > 0)
        {
            fecha = fecha.AddDays(1);
            if (fecha.DayOfWeek != DayOfWeek.Sunday) restantes--;   // el domingo no cuenta
        }
        return fecha;
    }
}