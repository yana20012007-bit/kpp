using System.Text;
using System.Text.Json;
using Core;

Console.OutputEncoding = Encoding.UTF8;

bool asJson = args.Contains("--json", StringComparer.OrdinalIgnoreCase);
EnvironmentReport report = EnvironmentInfo.Collect();

if (asJson)
{
    Console.WriteLine(JsonSerializer.Serialize(report));
    return;
}

Console.WriteLine("CrossApp – інформація про середовище");
Console.WriteLine(new string('-', 52));
Console.WriteLine($"ОС             : {report.OsDescription}");
Console.WriteLine($"Runtime        : {report.FrameworkDescription}");
Console.WriteLine($"Архітектура    : {report.ProcessArchitecture}");
Console.WriteLine($"RID (визначено): {report.DetectedRid}");
Console.WriteLine($"RID (від .NET) : {report.ReportedRid}");
Console.WriteLine($"Каталог        : {report.BaseDirectory}");