namespace MiniSiges.Tareas;

public static class TransicionPedido
{
    public static void Cambiar(Pedido pedido, EstadoPedido nuevo)
    {
        if (pedido is null) throw new ArgumentNullException(nameof(pedido));

        bool permitida = (pedido.Estado, nuevo) switch
        {
            (EstadoPedido.Registrado, EstadoPedido.EnPreparacion or EstadoPedido.Cancelado) => true,
            (EstadoPedido.EnPreparacion, EstadoPedido.Despachado or EstadoPedido.Cancelado) => true,
            (EstadoPedido.Despachado, EstadoPedido.Entregado) => true,
            _ => false
        };

        if (!permitida)
            throw new InvalidOperationException($"No se puede pasar de {pedido.Estado} a {nuevo}.");

        pedido.Estado = nuevo;
    }
}