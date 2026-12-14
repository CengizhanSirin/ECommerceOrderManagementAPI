using System.Text;

namespace ECommerceOrderManagement.AdminPanel.Services;

public static class SlugHelper
{
    private static readonly Dictionary<char, char> TurkishCharacters = new()
    {
        ['ç'] = 'c', ['ğ'] = 'g', ['ı'] = 'i', ['ö'] = 'o', ['ş'] = 's', ['ü'] = 'u',
        ['Ç'] = 'c', ['Ğ'] = 'g', ['İ'] = 'i', ['Ö'] = 'o', ['Ş'] = 's', ['Ü'] = 'u'
    };

    public static string Generate(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return string.Empty;
        }

        var builder = new StringBuilder();

        foreach (var character in text.Trim())
        {
            var current = TurkishCharacters.GetValueOrDefault(character, char.ToLowerInvariant(character));

            if (char.IsAsciiLetterOrDigit(current))
            {
                builder.Append(current);
            }
            else if (builder.Length > 0 && builder[^1] != '-')
            {
                builder.Append('-');
            }
        }

        return builder.ToString().Trim('-');
    }
}