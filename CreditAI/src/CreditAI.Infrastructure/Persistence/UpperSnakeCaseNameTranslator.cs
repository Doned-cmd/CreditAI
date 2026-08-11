using System.Text;
using Npgsql;
using Npgsql.NameTranslation;

namespace CreditAI.Infrastructure.Persistence;

public sealed class UpperSnakeCaseNameTranslator
    : INpgsqlNameTranslator
{
    public string TranslateTypeName(string clrName)
    {
        return ToUpperSnakeCase(clrName);
    }

    public string TranslateMemberName(string clrName)
    {
        return ToUpperSnakeCase(clrName);
    }

    private static string ToUpperSnakeCase(
        string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        var result = new StringBuilder();

        for (var i = 0; i < value.Length; i++)
        {
            var current = value[i];

            if (char.IsUpper(current) &&
                i > 0 &&
                (
                    char.IsLower(value[i - 1]) ||
                    (
                        i + 1 < value.Length &&
                        char.IsLower(value[i + 1])
                    )
                ))
            {
                result.Append('_');
            }

            result.Append(
                char.ToUpperInvariant(current));
        }

        return result.ToString();
    }
}