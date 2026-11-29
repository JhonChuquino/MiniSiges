namespace MiniSiges.Tareas;

public static class CalculadoraIgv
{
    public static decimal Calcular(decimal baseImponible)
    {
        if (baseImponible < 0) throw new ArgumentException("La base imponible no puede ser negativa.");
        return Math.Round(baseImponible * 0.18m, 2, MidpointRounding.AwayFromZero);
    }
}