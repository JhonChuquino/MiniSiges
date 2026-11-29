namespace MiniSiges;

// Modelos del dominio. NO modificar durante el experimento.

public record Cliente(int Id, string Nombre, string Documento, string Email);

public class Producto
{
    public Producto(int id, string codigo, string nombre, string categoria, decimal precio, int stock)
    {
        Id = id; Codigo = codigo; Nombre = nombre; Categoria = categoria; Precio = precio; Stock = stock;
    }

    public int Id { get; }
    public string Codigo { get; }
    public string Nombre { get; }
    public string Categoria { get; }
    public decimal Precio { get; }
    public int Stock { get; set; }
}

public record LineaVenta(Producto Producto, int Cantidad);

public enum EstadoVenta { Pendiente, Pagada, Entregada, Anulada }

public class Venta
{
    public Venta(int id, Cliente cliente, DateTime fecha, EstadoVenta estado = EstadoVenta.Pendiente)
    {
        Id = id; Cliente = cliente; Fecha = fecha; Estado = estado;
    }

    public int Id { get; }
    public Cliente Cliente { get; }
    public DateTime Fecha { get; }
    public EstadoVenta Estado { get; set; }
    public List<LineaVenta> Lineas { get; } = new();
}

public enum EstadoPedido { Registrado, EnPreparacion, Despachado, Entregado, Cancelado }

public class Pedido
{
    public Pedido(int id, EstadoPedido estado = EstadoPedido.Registrado) { Id = id; Estado = estado; }
    public int Id { get; }
    public EstadoPedido Estado { get; set; }
}
