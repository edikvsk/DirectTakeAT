# Запуск REST-тестов Direct Take

## Локальный прогон

Установите .NET 10 SDK и выполните из корня репозитория:

```shell
dotnet test DTRest.Tests/DTRest.Tests.csproj -c Release --filter "FullyQualifiedName~DirectTakeInfrastructureTests"
```

Класс `DirectTakeInfrastructureTests` проверяет HTTP-запросы, обработку ошибок, безопасную подготовку проекта и восстановление стенда через имитацию API. Ту же команду выполняет [GitHub Actions](../.github/workflows/rest-checks.yml). Результат прогона доступен как TRX в артефактах workflow.

## Прогон на выделенном стенде

Подготовьте экземпляр Direct Take с доступным REST API. Откройте пустой проект со свободными каналами и отключённым расписанием. Используйте один прогон на экземпляр. У Direct Take ряд операций изменяет общее состояние приложения, поэтому xUnit выполняет сценарии одного стенда последовательно.

| Переменная | Значение |
|---|---|
| `DIRECTTAKE_TEST_URL` | Корень REST API, например `http://127.0.0.1:8080/api/`. |
| `DIRECTTAKE_TEST_TOKEN` | Значение для заголовка `Authorization`. Храните в локальной переменной окружения или в секрете CI. |
| `DIRECTTAKE_TEST_ISOLATED` | `1` на выделенном экземпляре с пустым проектом. |
| `DIRECTTAKE_TEST_ARTIFACTS` | Каталог артефактов. Для удалённого стенда задайте общий путь, доступный Direct Take на запись и раннеру на чтение. По умолчанию используется `TestResults/directtake`. |

```shell
dotnet test DTRest.Tests/DTRest.Tests.csproj -c Release --logger "trx;LogFileName=directtake-rest.trx"
```

Перед тестом [TestProject](../DTRest.Tests/Infrastructure/TestProject.cs) проверяет, что источники, пресеты и назначения отсутствуют. После сценария он останавливает записи, освобождает каналы, удаляет созданные ресурсы и восстанавливает настройки. При ошибке очистки следующие тесты этого стенда завершаются до изменения его состояния.

## Медиаоборудование

Для медиа-сценариев требуется Windows и `DIRECTTAKE_TEST_MEDIA=1`. Для сценариев из `DTRest.Tests/Scenarios/MediaInterop` дополнительно задайте путь к подходящему `Interop.MPLATFORMLib.dll` из установленного MPlatform SDK в `DIRECTTAKE_TEST_INTEROP`. После этого та же команда сборки и запуска включает сценарии с COM. Разрядность раннера, SDK и MediaInfo должна совпадать.

Отдельные проверки требуют параметров стенда. Причину пропуска показывает xUnit.

- `DIRECTTAKE_TEST_MEDIA_FILE` и `DIRECTTAKE_TEST_INTERLACED_FILE` — пути к исходным видео.
- `DIRECTTAKE_TEST_PTZ_SOURCE` — имя NDI-источника для проверки записи с PTZ-камеры.
- `DIRECTTAKE_TEST_NDI_NAME` и `DIRECTTAKE_TEST_BMD_RENDERER` — имена доступных устройств.
- `DIRECTTAKE_TEST_UDP_URL`, `DIRECTTAKE_TEST_RTP_URL`, `DIRECTTAKE_TEST_HLS_URL` и `DIRECTTAKE_TEST_RTMP_URL` — адреса тестовых потоков. Для HLS и RTMP задайте отдельно `DIRECTTAKE_TEST_HLS_STREAM_KEY` и `DIRECTTAKE_TEST_RTMP_STREAM_KEY`.

Пример запуска только сценария записи с PTZ:

```shell
dotnet test DTRest.Tests/DTRest.Tests.csproj -c Release --filter "FullyQualifiedName~ScenarioRecordingPTZ"
```
