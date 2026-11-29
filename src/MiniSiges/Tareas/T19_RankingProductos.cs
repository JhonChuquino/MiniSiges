namespace MiniSiges.Tareas;

/// <summary>
/// T19 · Top N productos (tanda B).
/// Reglas:
    /// - Suma la cantidad vendida por código de producto y devuelve los n primeros, de mayor a menor.
    /// - Se excluyen las ventas Anuladas.
    /// - Empate en cantidad → ordenar por Codigo ascendente. Si hay menos de n productos, devuelve los que haya.
    /// - n ≤ 0 → ArgumentOutOfRangeException. ventas null → ArgumentNullException.
/// </summary>
public static class RankingProductos
{
    public static List<(string Codigo, int Cantidad)> Top(IEnumerable<Venta> ventas, int n)
    {
        throw new NotImplementedException("T19 pendiente");
    }
}
