namespace MiniSiges.Tareas;

public static class RankingClientes
{
    public static List<(string Nombre, decimal Monto)> Top(IEnumerable<Venta> ventas, int n)
    {
        if (ventas is null) throw new ArgumentNullException(nameof(ventas));
        if (n <= 0) throw new ArgumentOutOfRangeException(nameof(n));

        return ventas
            .Where(v => v.Estado != EstadoVenta.Anulada)
            .GroupBy(v => v.Cliente.Id)
            .Select(g => (Nombre: g.First().Cliente.Nombre,
                          Monto: g.Sum(v => v.Lineas.Sum(l => l.Producto.Precio * l.Cantidad))))
            .OrderByDescending(x => x.Monto)
            .ThenBy(x => x.Nombre, StringComparer.Ordinal)
            .Take(n)
            .ToList();
    }
}