namespace MiniSiges.Tareas;

public static class FormatoFactura
{
    public static string Formatear(int serie, int numero)
    {
        if (serie < 1 || serie > 999) throw new ArgumentOutOfRangeException(nameof(serie));
        if (numero < 1 || numero > 99_999_999) throw new ArgumentOutOfRangeException(nameof(numero));

        return $"F{serie:D3}-{numero:D8}";
    }
}