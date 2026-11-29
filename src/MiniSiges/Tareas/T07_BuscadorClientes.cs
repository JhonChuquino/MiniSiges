using System.Globalization;
using System.Text;

namespace MiniSiges.Tareas;

public static class BuscadorClientes
{
    public static List<Cliente> PorNombre(IEnumerable<Cliente> clientes, string? texto)
    {
        if (clientes is null) throw new ArgumentNullException(nameof(clientes));
        if (string.IsNullOrWhiteSpace(texto)) return new List<Cliente>();

        var buscado = Normalizar(texto.Trim());
        return clientes
            .Where(c => Normalizar(c.Nombre).Contains(buscado))
            .OrderBy(c => c.Nombre, StringComparer.Ordinal)
            .ToList();
    }

    // Quita tildes y pasa a minúsculas: "José" → "jose"
    private static string Normalizar(string s)
    {
        var sinTildes = s.Normalize(NormalizationForm.FormD)
            .Where(ch => CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
            .ToArray();
        return new string(sinTildes).ToLowerInvariant();
    }
}