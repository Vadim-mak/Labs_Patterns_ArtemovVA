# Лабораторные работы по дисциплине «Паттерны проектирования»

**Выполнил:** Артемов Вадим Сергеевич  
**Направление:** 09.03.04 «Программная инженерия»  
**Вариант:** 1 — приложение «Интерактивная карта»  
**Технологии:** C#, .NET 8, UML (Graphviz), Microsoft Word (DOCX)

## Состав комплекта

Комплект содержит 15 самостоятельных проектов .NET 8. Для каждой работы подготовлены исходный код, исходник диаграммы UML (`.dot`), изображение диаграммы (`.png`) и отчёт DOCX.

| Работа | Тема |
|---:|---|
| 01 | Builder |
| 02 | Abstract Factory, Prototype |
| 03 | Adapter, Bridge |
| 04 | Composite, Decorator |
| 05 | Facade, Flyweight |
| 06 | Proxy |
| 07 | Command, Iterator |
| 08 | Chain of Responsibility |
| 09 | Mediator, Memento |
| 10 | Observer, State |
| 11 | Strategy, Template Method |
| 12 | Clean Architecture |
| 13 | Circuit Breaker |
| 14 | Repository |
| 15 | Thread Pool |

## Запуск одной лабораторной

Требуется установленный .NET 8 SDK. Например:

```powershell
cd Lab01/src
dotnet restore
dotnet run
```

## Сборка всех проектов

Из корневого каталога репозитория в PowerShell:

```powershell
.\build-all.ps1
```

Скрипт собирает каждый проект отдельно и завершает работу с ненулевым кодом, если хотя бы одна сборка завершилась ошибкой.

## Структура

- `LabXX/src/` — исходный код и файл проекта `.csproj`;
- `LabXX/uml/` — исходник диаграммы `.dot` и изображение `.png`;
- `LabXX/report/` — отчёт DOCX.

В лабораторной №12 слои Clean Architecture физически разделены на `Domain`, `Application`, `Infrastructure` и `Presentation`.

**Примечание о проверке:** исходные файлы и отчёты обновлены, диаграммы `.dot` проверены рендерингом Graphviz. В среде подготовки отсутствует .NET SDK, поэтому фактическая компиляция и запуск C# проектов здесь не подтверждены. Их необходимо выполнить командой `build-all.ps1` на компьютере с .NET 8 SDK.
