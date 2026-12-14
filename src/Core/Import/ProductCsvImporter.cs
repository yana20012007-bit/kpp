using System.Globalization;
using System.Text;
using Core.Dto;

namespace Core.Import;

public static class ProductCsvImporter
{
    private const char Separator = ';';

    public static ImportResult<ProductDto> Load(string path)
    {
        List<ProductDto> items = [];
        List<string> errors = [];

        string[] lines = File.ReadAllLines(path, Encoding.UTF8);

        for (int i = 0; i < lines.Length; i++)
        {
            int lineNumber = i + 1;
            string line = lines[i];

            if (string.IsNullOrWhiteSpace(line) || line.StartsWith('#'))
                continue;

            if (lineNumber == 1 && line.StartsWith("id", StringComparison.OrdinalIgnoreCase))
                continue;

            switch (ParseLine(line))
            {
                case ParseOk ok:
                    items.Add(ok.Value);
                    break;

                case ParseFailed failed:
                    errors.Add($"рядок {lineNumber}: {failed.Reason}");
                    break;
            }
        }

        return new ImportResult<ProductDto>(items, errors);
    }

    private static ParseOutcome ParseLine(string line)
    {
        string[] parts = line.Split(Separator, StringSplitOptions.TrimEntries);

        return parts switch
        {
            { Length: < 3 } => new ParseFailed($"очікую мінімум 3 колонки, отримав {parts.Length}"),
            ["", _, _] or [_, "", _] => new ParseFailed("id або назва товару порожні"),
            [_, _, var priceText] when !decimal.TryParse(
                priceText,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out decimal price) || price < 0
                => new ParseFailed($"ціна '{priceText}' не є невід'ємним числом"),
            [var id, var name, var priceText] => new ParseOk(
                new ProductDto(
                    id,
                    name,
                    decimal.Parse(priceText, NumberStyles.Number, CultureInfo.InvariantCulture))),
            [var id, var name, var priceText, var note, ..] => new ParseOk(
                new ProductDto(
                    id,
                    name,
                    decimal.Parse(priceText, NumberStyles.Number, CultureInfo.InvariantCulture),
                    string.IsNullOrWhiteSpace(note) ? null : note))
        };
    }

    private abstract record ParseOutcome;
    private sealed record ParseOk(ProductDto Value) : ParseOutcome;
    private sealed record ParseFailed(string Reason) : ParseOutcome;
}