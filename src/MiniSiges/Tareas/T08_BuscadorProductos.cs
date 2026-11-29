namespace MiniSiges.Tareas;

/// <summary>
/// T08 · Buscar productos por código (tanda B).
/// Reglas:
    /// - Devuelve los productos cuyo Codigo EMPIEZA con el prefijo.
    /// - Sin distinguir mayúsculas ("beb" encuentra "BEB-001").
    /// - Ignora espacios al inicio y al final del prefijo; prefijo null o vacío → lista vacía.
    /// - Resultado ordenado por Codigo ascendente. productos null → ArgumentNullException.
/// </summary>
public static class BuscadorProductos
{
    public static List<Producto> PorCodigo(IEnumerable<Producto> productos, string? prefijo)
    {
        throw new NotImplementedException("T08 pendiente");
    }
}
