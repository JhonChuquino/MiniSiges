namespace MiniSiges.Tareas;

/// <summary>
/// T14 · Validar celular (tanda B).
/// Reglas:
    /// - Celular peruano: 9 dígitos que empiezan con 9.
    /// - Se acepta el prefijo opcional "+51" al inicio.
    /// - Se aceptan espacios entre grupos ("+51 987 654 321"); cualquier otro carácter → false.
    /// - null o vacío → false.
/// </summary>
public static class ValidadorTelefono
{
    public static bool EsValido(string? telefono)
    {
        throw new NotImplementedException("T14 pendiente");
    }
}
