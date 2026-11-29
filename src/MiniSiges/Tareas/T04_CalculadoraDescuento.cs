namespace MiniSiges.Tareas;

public static class CalculadoraDescuento
{
    public static decimal Aplicar(decimal monto, decimal porcentaje)
    {
        if (porcentaje < 0 || porcentaje > 50) throw new ArgumentOutOfRangeException(nameof(porcentaje));
        if (monto < 0) throw new ArgumentException("El monto no puede ser negativo.");
        return Math.Round(monto * (1 - porcentaje / 100m), 2, MidpointRounding.AwayFromZero);
    }
}