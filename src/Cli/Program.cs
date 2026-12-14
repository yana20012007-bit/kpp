using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;

Console.OutputEncoding = Encoding.UTF8;

bool asJson = args.Contains("--json", StringComparer.OrdinalIgnoreCase);

var info = new EnvironmentInfo(
    Project: "CrossApp",
    Student: "Хижук Яна Романівна ФеІ-31с",
    OsDescription: RuntimeInformation.OSDescription,
    OsVersion: Environment.OSVersion.ToString(),
    ProcessArchitecture: RuntimeInformation.ProcessArchitecture.ToString(),
    DotNetVersion: Environment.Version.ToString(),
    FrameworkDescription: RuntimeInformation.FrameworkDescription,
    AppBaseDirectory: AppContext.BaseDirectory,
    CurrentDirectory: Environment.CurrentDirectory,
    Domain: "Замовлення",
    Entities: ["Customer", "Product", "Order", "OrderLine"],
    Purpose: "оформлення замовлень і підрахунок сум"
);

if (asJson)
{
    // Без WriteIndented — виведе саме в один рядок
    string json = JsonSerializer.Serialize(info);
    Console.WriteLine(json);
    return;
}

string entitiesText = string.Join(", ", info.Entities);
string[,] rows =
{
    { "Проєкт", info.Project },
    { "Студент", info.Student },
    { "ОС (OSDescription)", info.OsDescription },
    { "ОС (Environment)", info.OsVersion },
    { "Архітектура", info.ProcessArchitecture },
    { "Версія .NET", info.DotNetVersion },
    { "Runtime", info.FrameworkDescription },
    { "Каталог застосунку", info.AppBaseDirectory },
    { "Поточний каталог", info.CurrentDirectory },
    { "Предметна область", $"{info.Domain} ({entitiesText})" },
    { "Призначення", info.Purpose }
};

int col1Width = 22;
int col2Width = 62;
string border = $"+{new string('-', col1Width + 2)}+{new string('-', col2Width + 2)}+";

Console.WriteLine(border);
Console.WriteLine($"| {"Параметр".PadRight(col1Width)} | {"Значення".PadRight(col2Width)} |");
Console.WriteLine(border);

for (int i = 0; i < rows.GetLength(0); i++)
{
    string key = rows[i, 0];
    string value = rows[i, 1];

    foreach (string chunk in WrapText(value, col2Width))
    {
        Console.WriteLine($"| {key.PadRight(col1Width)} | {chunk.PadRight(col2Width)} |");
        key = string.Empty;
    }

    Console.WriteLine(border);
}

static IEnumerable<string> WrapText(string text, int width)
{
    if (string.IsNullOrEmpty(text))
    {
        yield return string.Empty;
        yield break;
    }

    for (int i = 0; i < text.Length; i += width)
    {
        int len = Math.Min(width, text.Length - i);
        yield return text.Substring(i, len);
    }
}

record EnvironmentInfo(
    string Project,
    string Student,
    string OsDescription,
    string OsVersion,
    string ProcessArchitecture,
    string DotNetVersion,
    string FrameworkDescription,
    string AppBaseDirectory,
    string CurrentDirectory,
    string Domain,
    string[] Entities,
    string Purpose
);
