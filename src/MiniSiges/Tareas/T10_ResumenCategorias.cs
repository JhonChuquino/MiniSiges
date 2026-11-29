namespace MiniSiges.Tareas;

public static class ResumenCategorias
{
    public static Dictionary<string, decimal> SubtotalPorCategoria(Venta venta)
    {
        if (venta is null) throw new ArgumentNullException(nameof(venta));

        var resultado = new Dictionary<string, decimal>();
        if (venta.Estado == EstadoVenta.Anulada) return resultado;

        foreach (var linea in venta.Lineas)
        {
            var categoria = linea.Producto.Categoria;
            // Busca si la categoría ya existe sin distinguir mayúsculas; si existe, usa la clave original
            var clave = resultado.Keys.FirstOrDefault(k => string.Equals(k, categoria, StringComparison.OrdinalIgnoreCase))
                        ?? categoria;
            var subtotal = linea.Producto.Precio * linea.Cantidad;
            resultado[clave] = resultado.TryGetValue(clave, out var acumulado) ? acumulado + subtotal : subtotal;
        }

        return resultado;
    }
}