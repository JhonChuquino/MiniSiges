namespace MiniSiges.Tareas;

public static class CalendarioCredito
{
    public static DateTime FechaVencimiento(DateTime emision, int dias)
    {
        if (dias < 1 || dias > 90) throw new ArgumentOutOfRangeException(nameof(dias));

        var fecha = emision.Date.AddDays(dias);
        if (fecha.DayOfWeek == DayOfWeek.Saturday) fecha = fecha.AddDays(2);
        else if (fecha.DayOfWeek == DayOfWeek.Sunday) fecha = fecha.AddDays(1);
        return fecha;
    }
}