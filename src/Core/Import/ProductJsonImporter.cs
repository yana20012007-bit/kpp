using System.Text;
using System.Text.Json;
using Core.Dto;

namespace Core.Import;

public static class ProductJsonImporter
{
    public static ImportResult<ProductDto> Load(string path)
    {
        string json = File.ReadAllText(path, Encoding.UTF8);

        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        List<ProductDto> rawItems = JsonSerializer.Deserialize<List<ProductDto>>(json, options) ?? [];
        List<ProductDto> validItems = [];
        List<string> errors = [];

        for (int i = 0; i < rawItems.Count; i++)
        {
            int itemNumber = i + 1;
            ProductDto item = rawItems[i];

            if (string.IsNullOrWhiteSpace(item.Id) || string.IsNullOrWhiteSpace(item.Name))
            {
                errors.Add($"елемент #{itemNumber}: порожній Id або Name");
                continue;
            }

            if (item.Price < 0)
            {
                errors.Add($"елемент #{itemNumber}: ціна {item.Price} не є невід'ємним числом");
                continue;
            }

            validItems.Add(item);
        }

        return new ImportResult<ProductDto>(validItems, errors);
    }
}