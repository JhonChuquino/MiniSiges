namespace MiniSiges.Tareas;

public static class GestorReserva
{
    public static void Reservar(Producto producto, int cantidad)
    {
        if (cantidad <= 0) throw new ArgumentException("La cantidad debe ser mayor que 0.");
        if (cantidad > producto.Stock) throw new InvalidOperationException("Stock insuficiente.");
        producto.Stock -= cantidad;
    }
}