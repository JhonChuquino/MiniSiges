namespace MiniSiges.Tareas;

public static class GestorDevolucion
{
    public static void Devolver(Producto producto, int cantidad, int cantidadVendida)
    {
        if (cantidad <= 0) throw new ArgumentException("La cantidad debe ser mayor que 0.");
        if (cantidad > cantidadVendida) throw new InvalidOperationException("No se puede devolver más de lo vendido.");
        producto.Stock += cantidad;
    }
}