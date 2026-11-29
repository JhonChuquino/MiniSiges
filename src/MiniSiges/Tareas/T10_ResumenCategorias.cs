namespace MiniSiges.Tareas;

/// <summary>
/// T10 · Subtotal por categoría (tanda A).
/// Reglas:
    /// - Agrupa las líneas por Categoria del producto y suma Precio × Cantidad (sin IGV).
    /// - Las categorías se agrupan sin distinguir mayúsculas; la clave es la categoría tal como aparece la primera vez.
    /// - Venta sin líneas o Anulada → diccionario vacío.
    /// - venta null → ArgumentNullException.
/// </summary>
public static class ResumenCategorias
{
    public static Dictionary<string, decimal> SubtotalPorCategoria(Venta venta)
    {
        throw new NotImplementedException("T10 pendiente");
    }
}
