# Direct Take automation

В репозитории находятся два направления автоматизированного тестирования:

- [`DesktopTests`](DesktopTests/README.md) — C# / MSTest / FlaUI: UI-тесты Direct Take, Direct Convert и Direct Play.
- `DTRest` и `DTRest.Tests` — HTTP-клиент и автотесты REST API Direct Take на .NET 10 и xUnit v3.

Для desktop-проверок нужны Windows, установленные приложения, SDK и тестовое окружение. Перед запуском ознакомьтесь с требованиями и конфигурацией в [DesktopTests/README.md](DesktopTests/README.md).

## REST-тесты

| Папка | Назначение |
|---|---|
| `DTRest` | HTTP-транспорт, типизированные запросы и чтение JSON. `DirectTakeClient` сохраняет код и тело ответа. `DirectTakeApi` описывает операции Direct Take. |
| `DTRest.Tests/Api` | Проверки ресурсов, настроек и списков кодеков. |
| `DTRest.Tests/Scenarios` | Запись, стриминг, таймкоды и другие сценарии с медиаоборудованием. |
| `DTRest.Tests/Infrastructure` | Настройки стенда, очистка после теста и проверки инфраструктуры без стенда. |
| `DTRest.Tests/TestData` | Данные сценариев. Каждый тест получает независимые объекты и каталог артефактов. |

### Проверки без стенда

Установите .NET 10 SDK и выполните из корня репозитория:

    dotnet test .\DTRest.Tests\DTRest.Tests.csproj -c Release

Без настроек стенда выполняются локальные проверки HTTP-клиента и жизненного цикла тестов. Интеграционные сценарии отмечаются как пропущенные.

### Прогон на Direct Take

Предоставьте отдельный экземпляр Direct Take с доступным REST API. Перед прогоном оставьте пустой проект со свободными каналами и отключённым расписанием. Используйте один прогон на экземпляр. У Direct Take ряд операций изменяет общее состояние приложения, поэтому xUnit выполняет сценарии одного стенда последовательно.

| Переменная | Значение |
|---|---|
| `DIRECTTAKE_TEST_URL` | Корень REST API, например `http://127.0.0.1:порт/api/`. |
| `DIRECTTAKE_TEST_TOKEN` | Значение для заголовка `Authorization`. Храните в локальной переменной окружения или в секрете CI. |
| `DIRECTTAKE_TEST_ISOLATED` | `1` на выделенном экземпляре с пустым проектом. |
| `DIRECTTAKE_TEST_ARTIFACTS` | Каталог артефактов. Для удалённого стенда задайте общий путь, доступный Direct Take на запись и раннеру на чтение. По умолчанию используется `TestResults/directtake`. |

    dotnet test .\DTRest.Tests\DTRest.Tests.csproj -c Release --logger "trx;LogFileName=directtake-rest.trx"

При подготовке тест проверяет, что источники, пресеты и назначения отсутствуют. После сценария он останавливает записи, восстанавливает настройки, освобождает каналы и удаляет ресурсы, появившиеся в пустом тестовом проекте. При ошибке очистки следующие тесты этого стенда завершаются до изменения его состояния.

### Медиаоборудование

Для медиа-сценариев требуется Windows и `DIRECTTAKE_TEST_MEDIA=1`. Для сценариев из `Scenarios/MediaInterop` дополнительно задайте путь к подходящему `Interop.MPLATFORMLib.dll` из установленного MPlatform SDK в `DIRECTTAKE_TEST_INTEROP`. После этого та же команда сборки и запуска включает сценарии с COM. Разрядность раннера, SDK и MediaInfo должна совпадать.

Отдельные проверки требуют параметров стенда. Точную причину пропуска показывает xUnit.

- `DIRECTTAKE_TEST_MEDIA_FILE` и `DIRECTTAKE_TEST_INTERLACED_FILE` — пути к исходным видео.
- `DIRECTTAKE_TEST_PTZ_SOURCE` — имя NDI-источника для проверки записи с PTZ-камеры.
- `DIRECTTAKE_TEST_NDI_NAME` и `DIRECTTAKE_TEST_BMD_RENDERER` — имена доступных устройств.
- `DIRECTTAKE_TEST_UDP_URL`, `DIRECTTAKE_TEST_RTP_URL`, `DIRECTTAKE_TEST_HLS_URL` и `DIRECTTAKE_TEST_RTMP_URL` — адреса тестовых потоков. Для HLS и RTMP задайте отдельно `DIRECTTAKE_TEST_HLS_STREAM_KEY` и `DIRECTTAKE_TEST_RTMP_STREAM_KEY`.

Для начала можно прогнать только сценарий записи с PTZ:

    dotnet test .\DTRest.Tests\DTRest.Tests.csproj -c Release --filter "FullyQualifiedName~ScenarioRecordingPTZ"
