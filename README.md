# DirectTakeAT - автотесты REST API и Windows UI

[![REST infrastructure](https://github.com/edikvsk/DirectTakeAT/actions/workflows/rest-checks.yml/badge.svg?branch=master)](https://github.com/edikvsk/DirectTakeAT/actions/workflows/rest-checks.yml)

Портфолио QA Automation Engineer на примере продуктов Medialooks для записи, воспроизведения и конвертации видео. В репозитории есть REST-автотесты Direct Take и UI-автотесты для Direct Take, Direct Convert и Direct Play.

## Мой вклад

- Разрабатывал REST-автотесты Direct Take на C# и xUnit. Автоматизировал сценарии записи с камеры, RTP-стриминга и проверки доступных кодеков.
- С нуля разработал фреймворк UI-тестирования на C#, MSTest и FlaUI. Вынес работу с интерфейсом в обёртки и автоматизировал smoke- и регрессионные сценарии Windows-приложений.

## Что посмотреть в коде

| Сценарий | Что проверяет тест | Код |
|---|---|---|
| Запись видео через REST API | Настраивает канал и запускает запись HTTP-командами. Ждёт нужного состояния канала и проверяет, что полученный файл имеет формат MPEG-4. | [Сценарий записи с PTZ-камеры](DTRest.Tests/Scenarios/Media/ScenarioRecordingPTZ.cs) |
| Регрессия экспорта в Windows UI | Перемещает конец выделенного отрезка к началу и проверяет, что пустой диапазон не превращается в запрос на экспорт всего файла. | [Автотест Direct Play](DesktopTests/DTDCTestProject/RegressDP.cs#L2731) |
| Восстановление тестового стенда | Проверяет, что тесты отклоняют занятый проект, распознают свободные каналы и останавливают запись перед удалением тестовых ресурсов. | [Проверки инфраструктуры](DTRest.Tests/Infrastructure/DirectTakeInfrastructureTests.cs) |

## Архитектура

```mermaid
flowchart LR
    Tests["REST-тесты · xUnit"] --> Api["Операции Direct Take"]
    Api --> Client["HTTP-клиент"]
    Tests --> Setup["Подготовка и очистка проекта"]
    Setup --> Client
    Client --> Target["REST API Direct Take"]
```

- [DTRest](DTRest) — HTTP-клиент, операции API и модели запросов.
- [DTRest.Tests](DTRest.Tests) — проверки ресурсов и настроек, медиа-сценарии, данные и жизненный цикл тестов. Каждый сценарий получает отдельный каталог артефактов. Тесты, меняющие состояние стенда, выполняются последовательно.
- [DesktopTests](DesktopTests) — UI-обёртки и smoke- и регрессионные проверки.

## Быстрый запуск

Установите .NET 10 SDK и выполните из корня проекта:

```shell
dotnet test DTRest.Tests/DTRest.Tests.csproj -c Release --filter "FullyQualifiedName~DirectTakeInfrastructureTests"
```

Для этого прогона достаточно .NET 10 SDK. Тесты проверяют HTTP-клиент и очистку проекта на имитации API. [GitHub Actions](.github/workflows/rest-checks.yml) запускает те же проверки и сохраняет отчёт TRX.

Для запуска на реальном экземпляре Direct Take см. [настройку REST-стенда](docs/rest-testing.md). Требования к Windows UI и медиазависимостям описаны в [инструкции для DesktopTests](DesktopTests/README.md).
