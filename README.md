# CrossApp

Наскрізний проєкт з крос-платформного програмування.

**Предметна область:** Замовлення.
**Сутності:** Customer (клієнт), Product (товар), Order (замовлення), OrderLine (рядок замовлення).
**Призначення:** оформлення замовлень і підрахунок сум.

## Запуск

```bash
dotnet build
dotnet run --project src/Cli
## Публікація self-contained (порівняння RID)

| RID | Розмір каталогу `publish` |
| --- | --- |
| `win-x64` | 76,83 МБ |
| `linux-x64` | 78,79 МБ |

Порівняння: `self-contained` збірка під `linux-x64` вийшла більшою за збірку під `win-x64`, оскільки для кожної цільової платформи вкладається свій набір компонентів runtime та залежностей під відповідну ОС і архітектуру.
## Структура CrossApp (Лабораторна 2)

* `src/Core` — бібліотека класів (`EnvironmentInfo`, `EnvironmentReport`), у майбутньому тут будуть каталоги `Dto/`, `Domain/`, `Storage/` для предметної області «Замовлення» (`Customer`, `Product`, `Order`, `OrderLine`).
* `src/Cli` — консольний застосунок, який посилається на `Core` (`ProjectReference`) і відповідає лише за вивід даних.

## Команди

```bash
dotnet build
dotnet run --project src/Cli
dotnet run --project src/Cli -- --json
dotnet publish src/Cli -c Release -r win-x64 --self-contained true -o out/self-contained
dotnet publish src/Cli -c Release -r win-x64 --self-contained false -o out/framework-dependent
| Режим / параметр | Розмір | Файлів | Потрібен runtime |
| --- | --- | --- | --- |
| `self-contained` | 76,85 МБ | 194 | ні |
| `framework-dependent` | 0,19 МБ | 7 | так (.NET 10) |
| `single-file` | 70,15 МБ | 3 | ні |
| `trimmed` | 19.54 МБ | 35 | ні |