namespace MiniSiges.Tareas;

/// <summary>
/// T20 · Top N clientes (tanda A).
/// Reglas:
    /// - Suma el monto (Precio × Cantidad, sin IGV) por cliente y devuelve los n primeros, de mayor a menor.
    /// - Se excluyen las ventas Anuladas. Agrupar por Cliente.Id; mostrar Cliente.Nombre.
    /// - Empate en monto → ordenar por Nombre ascendente. Si hay menos de n clientes, devuelve los que haya.
    /// - n ≤ 0 → ArgumentOutOfRangeException. ventas null → ArgumentNullException.
/// </summary>
public static class RankingClientes
{
    public static List<(string Nombre, decimal Monto)> Top(IEnumerable<Venta> ventas, int n)
    {
        throw new NotImplementedException("T20 pendiente");
    }
}
