namespace MiniSiges.Tareas;

public static class BuscadorProductos
{
    public static List<Producto> PorCodigo(IEnumerable<Producto> productos, string? prefijo)
    {
        if (productos is null) throw new ArgumentNullException(nameof(productos));
        if (string.IsNullOrWhiteSpace(prefijo)) return new List<Producto>();

        var p = prefijo.Trim();
        return productos
            .Where(x => x.Codigo.StartsWith(p, StringComparison.OrdinalIgnoreCase))
            .OrderBy(x => x.Codigo, StringComparer.Ordinal)
            .ToList();
    }
}