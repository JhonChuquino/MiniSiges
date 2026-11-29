using MiniSiges;
using MiniSiges.Pruebas;
using MiniSiges.Tareas;
using static MiniSiges.Pruebas.Datos;

// Pruebas VISIBLES: solo el caso básico de cada tarea.
// Pasar estas pruebas NO garantiza cumplir todas las reglas de la tarjeta.
// Uso: dotnet run --project pruebas/MiniSiges.Pruebas -- T05

Marco.Caso("T01", "RUC válido de persona jurídica", () => Afirmar.Verdadero(ValidadorRuc.EsValido("20123456789")));
Marco.Caso("T02", "DNI válido", () => Afirmar.Verdadero(ValidadorDni.EsValido("45678912")));
Marco.Caso("T03", "IGV de 100", () => Afirmar.Igual(18.00m, CalculadoraIgv.Calcular(100m)));
Marco.Caso("T04", "10 % de descuento sobre 200", () => Afirmar.Igual(180.00m, CalculadoraDescuento.Aplicar(200m, 10m)));
Marco.Caso("T05", "Reservar 3 de 10", () => { var p = Agua(10); GestorReserva.Reservar(p, 3); Afirmar.Igual(7, p.Stock); });
Marco.Caso("T06", "Devolver 2 de 5 vendidos", () => { var p = Agua(10); GestorDevolucion.Devolver(p, 2, 5); Afirmar.Igual(12, p.Stock); });
Marco.Caso("T07", "Buscar 'ana'", () =>
    Afirmar.Secuencia(new[] { "Ana Torres" }, BuscadorClientes.PorNombre(new[] { Ana, Maria }, "ana").Select(c => c.Nombre)));
Marco.Caso("T08", "Buscar 'BEB'", () =>
    Afirmar.Secuencia(new[] { "BEB-001", "BEB-002" }, BuscadorProductos.PorCodigo(new[] { Gaseosa(), Arroz(), Agua() }, "BEB").Select(p => p.Codigo)));
Marco.Caso("T09", "Total con IGV", () =>
    Afirmar.Igual(11.80m, TotalesVenta.Total(Venta(Ana, EstadoVenta.Pendiente, (Gaseosa(), 4)))));
Marco.Caso("T10", "Subtotal por categoría", () =>
{
    var r = ResumenCategorias.SubtotalPorCategoria(Venta(Ana, EstadoVenta.Pendiente, (Agua(), 2), (Arroz(), 1)));
    Afirmar.Igual(3.00m, r["Bebidas"]); Afirmar.Igual(4.20m, r["Abarrotes"]);
});
Marco.Caso("T11", "Factura F001-00000123", () => Afirmar.Igual("F001-00000123", FormatoFactura.Formatear(1, 123)));
Marco.Caso("T12", "Boleta B002-00000045", () => Afirmar.Igual("B002-00000045", FormatoBoleta.Formatear(2, 45)));
Marco.Caso("T13", "Email válido", () => Afirmar.Verdadero(ValidadorEmail.EsValido("ana@correo.pe")));
Marco.Caso("T14", "Celular válido", () => Afirmar.Verdadero(ValidadorTelefono.EsValido("987654321")));
Marco.Caso("T15", "Vencimiento a 30 días (cae martes)", () =>
    Afirmar.Igual(new DateTime(2026, 12, 15), CalendarioCredito.FechaVencimiento(new DateTime(2026, 11, 15), 30)));
Marco.Caso("T16", "Entrega en 1 día hábil (lunes → martes)", () =>
    Afirmar.Igual(new DateTime(2026, 12, 1), CalendarioEntrega.FechaEntrega(new DateTime(2026, 11, 30), 1)));
Marco.Caso("T17", "Pendiente → Pagada", () =>
{ var v = Venta(Ana, EstadoVenta.Pendiente); TransicionVenta.Cambiar(v, EstadoVenta.Pagada); Afirmar.Igual(EstadoVenta.Pagada, v.Estado); });
Marco.Caso("T18", "Registrado → EnPreparacion", () =>
{ var p = new Pedido(1); TransicionPedido.Cambiar(p, EstadoPedido.EnPreparacion); Afirmar.Igual(EstadoPedido.EnPreparacion, p.Estado); });
Marco.Caso("T19", "Top 1 producto", () =>
{
    var v = new[] { Venta(Ana, EstadoVenta.Pagada, (Agua(), 5), (Arroz(), 2)) };
    Afirmar.Secuencia(new[] { ("BEB-001", 5) }, RankingProductos.Top(v, 1));
});
Marco.Caso("T20", "Top 1 cliente", () =>
{
    var v = new[] { Venta(Ana, EstadoVenta.Pagada, (Agua(), 2)), Venta(Maria, EstadoVenta.Pagada, (Arroz(), 1)) };
    Afirmar.Secuencia(new[] { ("María López", 4.20m) }, RankingClientes.Top(v, 1));
});

return Marco.Ejecutar(args);
