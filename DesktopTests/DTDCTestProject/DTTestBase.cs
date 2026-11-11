using DTDCWrapperLib;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Diagnostics;
using static DTDCTests.Helpers;

namespace DTDCTests
{
    public static class DTTestBase
    {
        /// <summary>
        /// Initializes the application for testing.
        /// </summary>
        public static void InitializeApplication()
        {
            // Очистка каталога вывода перед запуском каждого теста,
            // чтобы исключить влияние файлов от предыдущих прогонов
            try
            {
                var outputFolder = DeviceConfig.Instance.OutputFolder;
                if (!string.IsNullOrWhiteSpace(outputFolder))
                {
                    Helpers.ClearOutputFolder(outputFolder);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to clear output folder on init: {ex.Message}");
                // Не прерываем инициализацию, но логируем проблему очистки
            }

            // Принудительная очистка памяти перед запуском приложения
            Helpers.ForceMemoryCleanup();
            
            // Даем системе время на стабилизацию после очистки памяти
            Thread.Sleep(3000);

            Helpers.DeletePresets();
            DTWrapper.RunAndCaptureDT();
            DTWrapper.ContinueTrial();

            Assert.IsNotNull(DTWrapper.GetMainWindow(), "DT is not opened");
        }

        /// <summary>
        /// Добавляет источник NDI и проверяет, что он успешно добавлен.
        /// </summary>
        /// <param name="ndiSourceName">Имя источника NDI.</param>
        public static void AddNDISource(string ndiSourceName)
        {
            // Добавление источника NDI
            DTWrapper.Sources.AddEdit();
            DTWrapper.Sources.NDISource(ndiSourceName);

            // Проверка, что источник добавлен
            string sourceInfo = DTWrapper.GetSourceInfo(0);
            Assert.IsFalse(string.IsNullOrEmpty(sourceInfo), "Source is not added");
        }

        /// <summary>
        /// Добавляет источник Network и проверяет, что он успешно добавлен.
        /// </summary>
        /// <param link="networkSourceURL">Ссылка на Network.</param>
        public static void AddNetworkSource(string networkSourceURL)
        {
            // Добавление источника Network
            DTWrapper.Sources.AddEdit();
            DTWrapper.Sources.NetworkSource(networkSourceURL);
            Thread.Sleep(2000);

            // Проверка, что источник добавлен
            string sourceInfo = DTWrapper.GetSourceInfo(0);
            Assert.IsFalse(string.IsNullOrEmpty(sourceInfo), "Source is not added");
        }

        /// <summary>
        /// Добавляет источник Webcam и проверяет, что он успешно добавлен.
        /// </summary>
        /// <param name="webcamSourceName">Имя видео источника Hardware.</param>
        /// <param name="webcamAudioDevice">Имя аудио источника Hardware.</param>
        public static void AddWebcamSource(string webcamSourceName, string webcamAudioDevice)
        {
            // Добавление источника Webcam
            DTWrapper.Sources.AddEdit();
            DTWrapper.Sources.HWSource(videoDevice: webcamSourceName, audioDevice: webcamAudioDevice);

            // Проверка, что источник добавлен
            string sourceInfo = DTWrapper.GetSourceInfo(0);
            Assert.IsFalse(string.IsNullOrEmpty(sourceInfo), "Source is not added");
        }

        /// <summary>
        /// Добавляет источник BMD и проверяет, что он успешно добавлен.
        /// </summary>
        /// <param name="SDI_IN">Имя видео источника Hardware для ввода.</param>
        public static void AddBMDSource(string SDI_IN)
        {
            // Добавление источника Webcam
            DTWrapper.Sources.AddEdit();
            DTWrapper.Sources.HWSource(videoDevice: SDI_IN);

            // Проверка, что источник добавлен
            string sourceInfo = DTWrapper.GetSourceInfo(0);
            Assert.IsFalse(string.IsNullOrEmpty(sourceInfo), "Source is not added");
        }

        /// <summary>
        /// Настраивает превью канала и проверяет, что превью корректно отображается.
        /// </summary>
        /// <param name="channelIndex">Индекс канала для настройки превью.</param>
        /// <param name="sourceIndex">Индекс источника для превью.</param>
        public static async Task SetupChannelPreview(int channelIndex, int sourceIndex)
        {
            // Настройка превью канала
            DTWrapper.Channels.SetChannel(channelIndex, sourceIndex, new int[0]);
            await Task.Delay(2000); // Ожидание обновления превью

            // Задержка для обработки
            await Task.Delay(2000);

            // Получение изображения превью
            var previewImage = DTWrapper.GetPreviewBitmap(channelIndex);
            try
            {
                // Проверка, что изображение превью не null
                Assert.IsNotNull(previewImage, "Preview image is null");

                // Проверка, что изображение содержит данные (не чёрный экран)
                bool isBackground = Helpers.IsBackgroundOnly(previewImage, "ff18181a", "SetupChannelPreview");
                Assert.IsFalse(isBackground, "No preview - image shows background color");
            }
            finally
            {
                Helpers.SafeDisposeBitmap(previewImage);
            }
        }

        /// <summary>
        /// Выбор канала и проверка корректности назначения.
        /// </summary>
        /// <param name="channelIndex">Индекс канала.</param>
        /// <param name="subChannelIndex">Индекс подканала.</param>
        /// <param name="destinationInfoIndex">Индекс для проверки информации о назначении.</param>
        public static async Task SelectChannelAndValidateDestination(int channelIndex, int subChannelIndex, int destinationInfoIndex)
        {
            // Установка канала
            DTWrapper.Channels.SetChannel(channelIndex, subChannelIndex, new int[1]);

            // Задержка для обработки
            await Task.Delay(5000);

            // Проверка, что информация о назначении не пуста
            Assert.IsFalse(string.IsNullOrEmpty(DTWrapper.GetDestinationInfo(destinationInfoIndex)), "Destination error");
        }

        /// <summary>
        /// Закрывает приложение и проверяет, что процесс был корректно завершён.
        /// </summary>
        /// <param name="processName">Имя процесса, который необходимо закрыть (например, "DirectTake").</param>
        /// <remarks>
        /// Если процесс не завершается самостоятельно, он будет принудительно завершён, 
        /// и тест завершится с ошибкой.
        /// </remarks>
        public static async Task CloseAppAndCheckProcess(string processName)
        {
            // Проверка наличия активного окна с сообщением
            string messageWindow = DTWrapper.OkForMessageWindow();
            if (!string.IsNullOrEmpty(messageWindow))
            {
                // Если есть активное окно, пытаемся его закрыть
                Console.WriteLine($"Обнаружено активное окно: {messageWindow}. Попытка закрытия...");
                DTWrapper.OkForMessageWindow();
            }

            // Закрытие приложения через обёртку
            DTWrapper.CloseApp();
            
            // Уменьшаем задержку и начинаем проверку процесса раньше
            await Task.Delay(3000);

            // Проверяем, завершился ли процесс
            var processes = Process.GetProcessesByName(processName);
            if (processes.Length == 0)
            {
                // Если процесс уже завершился, выполняем быструю очистку NDI ресурсов
                await Helpers.CleanupNDIResources();
                return;
            }

            // Если процесс еще работает, ждем еще немного
            await Task.Delay(2000);
            
            // Дополнительная очистка NDI ресурсов для надежности
            await Helpers.CleanupNDIResources();
            
            // Принудительная очистка памяти для освобождения Bitmap и других ресурсов
            Helpers.ForceMemoryCleanup();

            // Проверка, что процесс завершился
            bool processWasKilled = await ApplicationCloser.EnsureApplicationIsClosedAsync(processName);

            // Если процесс был принудительно завершён, тест завершается с ошибкой
            if (processWasKilled)
            {
                Assert.Fail($"Процесс '{processName}' был завершен принудительно.");
            }
        }
    }
}