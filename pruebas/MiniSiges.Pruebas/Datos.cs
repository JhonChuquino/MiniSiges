namespace MiniSiges.Pruebas;

// Datos de ejemplo compartidos por las pruebas.
public static class Datos
{
    public static Cliente Ana => new(1, "Ana Torres", "45678912", "ana@correo.pe");
    public static Cliente Jose => new(2, "José Ramírez", "41234567", "jose@correo.pe");
    public static Cliente Maria => new(3, "María López", "40011122", "maria@correo.pe");

    public static Producto Agua(int stock = 10) => new(1, "BEB-001", "Agua 625 ml", "Bebidas", 1.50m, stock);
    public static Producto Gaseosa(int stock = 10) => new(2, "BEB-002", "Gaseosa 500 ml", "Bebidas", 2.50m, stock);
    public static Producto Arroz(int stock = 10) => new(3, "ABA-001", "Arroz 1 kg", "Abarrotes", 4.20m, stock);
    public static Producto Cuaderno(int stock = 10) => new(4, "UTI-001", "Cuaderno A4", "Útiles", 6.90m, stock);

    public static Venta Venta(Cliente c, EstadoVenta estado, params (Producto p, int cant)[] lineas)
    {
        var v = new Venta(1, c, new DateTime(2026, 11, 30), estado);
        foreach (var (p, cant) in lineas) v.Lineas.Add(new LineaVenta(p, cant));
        return v;
    }
}
