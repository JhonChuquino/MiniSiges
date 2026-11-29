namespace MiniSiges.Tareas;

/// <summary>
/// T13 · Validar email (tanda A).
/// Reglas:
    /// - Debe tener exactamente un '@', con texto antes y después.
    /// - El dominio (después de '@') debe contener al menos un '.', y no puede empezar ni terminar con '.'.
    /// - No puede contener espacios (en ninguna posición).
    /// - null o vacío → false.
/// </summary>
public static class ValidadorEmail
{
    public static bool EsValido(string? email)
    {
        throw new NotImplementedException("T13 pendiente");
    }
}
