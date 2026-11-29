namespace MiniSiges.Tareas;

public static class TotalesVenta
{
    public static decimal Total(Venta venta)
    {
        if (venta is null) throw new ArgumentNullException(nameof(venta));
        if (venta.Estado == EstadoVenta.Anulada || venta.Lineas.Count == 0) return 0;

        var subtotal = venta.Lineas.Sum(l => l.Producto.Precio * l.Cantidad);
        var igv = Math.Round(subtotal * 0.18m, 2, MidpointRounding.AwayFromZero);
        return subtotal + igv;
    }
}