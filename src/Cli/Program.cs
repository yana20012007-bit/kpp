using System.Globalization;
using System.Text;
using Core.Dto;
using Core.Import;

Console.OutputEncoding = Encoding.UTF8;

string path = args.Length > 0 ? args[0] : Path.Combine("data", "sample.csv");

if (!File.Exists(path))
{
    Console.WriteLine($"Файл не знайдено: {Path.GetFullPath(path)}");
    return 1;
}

string ext = Path.GetExtension(path).ToLowerInvariant();

ImportResult<ProductDto> result = ext switch
{
    ".csv" => ProductCsvImporter.Load(path),
    ".json" => ProductJsonImporter.Load(path),
    _ => throw new NotSupportedException($"Непідтримуваний формат файлу: '{ext}'")
};

Console.WriteLine($"Завантажено записів: {result.Items.Count}");

foreach (ProductDto item in result.Items.Take(5))
{
    Console.WriteLine($"  {item.Id,-7} {item.Name,-28} {item.Price.ToString("F2", CultureInfo.InvariantCulture),8}");
}

if (result.Errors.Count > 0)
{
    Console.WriteLine($"Пропущено рядків: {result.Errors.Count}");
    foreach (string err in result.Errors)
    {
        Console.WriteLine($"  ! {err}");
    }
}

int total = result.Items.Count + result.Errors.Count;
double errorPercent = total == 0 ? 0.0 : (double)result.Errors.Count / total * 100.0;

Console.WriteLine(
    $"Статистика: усього {total} / прийнято {result.Items.Count} / пропущено {result.Errors.Count} / помилок {errorPercent.ToString("F1", CultureInfo.InvariantCulture)}%");

return 0;