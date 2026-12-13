using System.Globalization;
using System.Text;

namespace Api.Data;

public static class Texto
{
    // Minúsculas e sem acentos, para busca e ordenação
    public static string Normalizar(string texto) => string.Concat(texto.Normalize(NormalizationForm.FormD)
        .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)).ToLowerInvariant();
}
