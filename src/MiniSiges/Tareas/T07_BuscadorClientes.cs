namespace MiniSiges.Tareas;

/// <summary>
/// T07 · Buscar clientes por nombre (tanda A).
/// Reglas:
    /// - Devuelve los clientes cuyo Nombre CONTIENE el texto.
    /// - Sin distinguir mayúsculas ni tildes ("jose" encuentra a "José").
    /// - Ignora espacios al inicio y al final del texto; texto null o vacío → lista vacía.
    /// - Resultado ordenado por Nombre ascendente. clientes null → ArgumentNullException.
/// </summary>
public static class BuscadorClientes
{
    public static List<Cliente> PorNombre(IEnumerable<Cliente> clientes, string? texto)
    {
        throw new NotImplementedException("T07 pendiente");
    }
}
