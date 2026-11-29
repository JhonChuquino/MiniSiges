namespace MiniSiges.Tareas;

public static class RankingProductos
{
    public static List<(string Codigo, int Cantidad)> Top(IEnumerable<Venta> ventas, int n)
    {
        if (ventas is null) throw new ArgumentNullException(nameof(ventas));
        if (n <= 0) throw new ArgumentOutOfRangeException(nameof(n));

        return ventas
            .Where(v => v.Estado != EstadoVenta.Anulada)
            .SelectMany(v => v.Lineas)
            .GroupBy(l => l.Producto.Codigo)
            .Select(g => (Codigo: g.Key, Cantidad: g.Sum(l => l.Cantidad)))
            .OrderByDescending(x => x.Cantidad)
            .ThenBy(x => x.Codigo, StringComparer.Ordinal)
            .Take(n)
            .ToList();
    }
}