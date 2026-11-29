namespace MiniSiges.Tareas;

public static class TransicionVenta
{
    public static void Cambiar(Venta venta, EstadoVenta nuevo)
    {
        if (venta is null) throw new ArgumentNullException(nameof(venta));

        bool permitida = (venta.Estado, nuevo) switch
        {
            (EstadoVenta.Pendiente, EstadoVenta.Pagada or EstadoVenta.Anulada) => true,
            (EstadoVenta.Pagada, EstadoVenta.Entregada or EstadoVenta.Anulada) => true,
            _ => false
        };

        if (!permitida)
            throw new InvalidOperationException($"No se puede pasar de {venta.Estado} a {nuevo}.");

        venta.Estado = nuevo;
    }
}