using DTDCWrapperLib;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Diagnostics;
using static DTDCTests.Helpers;

namespace DTDCTests
{
    public static class DCTestBase
    {
        /// <summary>
        /// Initializes the application for testing.
        /// </summary>
        /// <param name="deletePresets">Удалять ли пресеты перед запуском (true по умолчанию)</param>
        public static void InitializeApplication(bool deletePresets = true)
        {
            Helpers.ApplicationCloser.CloseProcessesGracefully("DirectConvert");

            // Принудительная очистка памяти перед запуском приложения
            Helpers.ForceMemoryCleanup();
            
            // Даем системе время на стабилизацию после очистки памяти и завершения процессов
            System.Threading.Thread.Sleep(3000);

            if (deletePresets)
                Helpers.DeletePresets();
            DCWrapper.RunAndCaptureDC();
            DCWrapper.ContinueTrial();

            // Даем время на полную инициализацию UI после запуска
            System.Threading.Thread.Sleep(3000);

            Assert.IsNotNull(DCWrapper.GetMainWindow(), "DC is not opened");
        }

        /// <summary>
        /// Добавляет источник NDI и проверяет, что он успешно добавлен.
        /// </summary>
        /// <param name="ndiSourceName">Имя источника NDI.</param>
        public static void AddNDISource(string ndiSourceName)
        {
            // Дополнительная задержка после очистки NDI и BMD ресурсов
            System.Threading.Thread.Sleep(3000); // Увеличим до 3 секунд для NDI
            
            // Добавление источника NDI
            DCWrapper.Sources.AddEdit();
            
            // Даем время на инициализацию UI элементов (NDI требует больше времени)
            System.Threading.Thread.Sleep(2000); // Увеличим до 2 секунд
            
            DCWrapper.Sources.NDISource(ndiSourceName);

            // Проверка, что источник добавлен
            string sourceInfo = DCWrapper.GetSourceInfo(0);
            Assert.IsFalse(string.IsNullOrEmpty(sourceInfo), "Source is not added");
        }

        /// <summary>
        /// Добавляет источник Network и проверяет, что он успешно добавлен.
        /// </summary>
        /// <param link="networkSourceURL">Ссылка на Network.</param>
        public static void AddNetworkSource(string networkSourceURL)
        {
            // Дополнительная задержка после очистки NDI и BMD ресурсов
            System.Threading.Thread.Sleep(3000); // Увеличим до 3 секунд для Network
            
            // Добавление источника Network
            DCWrapper.Sources.AddEdit();
            
            // Даем время на инициализацию UI элементов (Network требует больше времени)
            System.Threading.Thread.Sleep(2000); // Увеличим до 2 секунд
            
            DCWrapper.Sources.NetworkSource(networkSourceURL);

            // Проверка, что источник добавлен
            string sourceInfo = DCWrapper.GetSourceInfo(0);
            Assert.IsFalse(string.IsNullOrEmpty(sourceInfo), "Source is not added");
        }

        /// <summary>
        /// Добавляет источник Webcam и проверяет, что он успешно добавлен.
        /// </summary>
        /// <param name="webcamSourceName">Имя видео источника Hardware.</param>
        /// <param name="webcamAudioDevice">Имя аудио источника Hardware.</param>
        public static void AddWebcamSource(string webcamSourceName, string webcamAudioDevice)
        {
            // Даем время на инициализацию hardware enumeration
            System.Threading.Thread.Sleep(5000);

            for (int attempt = 0; attempt < 10; attempt++)
            {
                try
                {
                    // Добавляем новый источник
                    DCWrapper.Sources.AddEdit();
                    System.Threading.Thread.Sleep(3000);

                    // Устанавливаем Hardware тип и device
                    DCWrapper.Sources.HWSource(videoDevice: webcamSourceName, audioDevice: webcamAudioDevice);
                    System.Threading.Thread.Sleep(2000);

                    // Проверяем несколько индексов
                    for (int i = 0; i < 5; i++)
                    {
                        string sourceInfo = DCWrapper.GetSourceInfo(i);
                        if (!string.IsNullOrEmpty(sourceInfo))
                        {
                            Console.WriteLine($"AddWebcamSource: источник добавлен на попытке {attempt + 1}: [{i}] {sourceInfo}");
                            return;
                        }
                    }
                    Console.WriteLine($"AddWebcamSource: попытка {attempt + 1}/10 — все источники пусты");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"AddWebcamSource: попытка {attempt + 1}/10 — ошибка: {ex.Message}");
                }

                Thread.Sleep(5000);
            }
            Assert.Fail("Source is not added after 10 attempts");
        }

        /// <summary>
        /// Добавляет источник BMD и проверяет, что он успешно добавлен.
        /// </summary>
        /// <param name="SDI_IN">Имя видео источника Hardware для ввода.</param>
        public static void AddBMDSource(string SDI_IN)
        {
            // Дополнительная задержка после очистки NDI и BMD ресурсов
            System.Threading.Thread.Sleep(3000); // Увеличим до 3 секунд для BMD
            
            // Добавление источника Webcam
            DCWrapper.Sources.AddEdit();
            
            // Даем время на инициализацию UI элементов (BMD требует больше времени)
            System.Threading.Thread.Sleep(2000); // Увеличим до 2 секунд
            
            DCWrapper.Sources.HWSource(videoDevice: SDI_IN);

            // Проверка, что источник добавлен
            string sourceInfo = DCWrapper.GetSourceInfo(0);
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
            DCWrapper.Channels.SetChannel(channelIndex, sourceIndex, new int[0]);
            await Task.Delay(2000); // Ожидание обновления превью

            // Задержка для обработки
            await Task.Delay(2000);

            // Получение изображения превью
            var previewImage = DCWrapper.GetPreviewBitmap(channelIndex);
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
            DCWrapper.Channels.SetChannel(channelIndex, subChannelIndex, new int[1]);

            // Задержка для обработки
            await Task.Delay(5000);

            // Проверка, что информация о назначении не пуста
            Assert.IsFalse(string.IsNullOrEmpty(DCWrapper.GetDestinationInfo(destinationInfoIndex)), "Destination error");
        }

        /// <summary>
        /// Закрывает приложение и проверяет, что процесс был корректно завершён.
        /// </summary>
        /// <param name="processName">Имя процесса, который необходимо закрыть (например, "DirectConvert").</param>
        /// <remarks>
        /// Если процесс не завершается самостоятельно, он будет принудительно завершён, 
        /// и тест завершится с ошибкой.
        /// </remarks>
        public static async Task CloseAppAndCheckProcess(string processName)
        {
            // Проверка наличия активного окна с сообщением
            try
            {
                string messageWindow = DCWrapper.OkForMessageWindow();
                if (!string.IsNullOrEmpty(messageWindow))
                {
                    Console.WriteLine($"Обнаружено активное окно: {messageWindow}. Попытка закрытия...");
                    DCWrapper.OkForMessageWindow();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"CloseAppAndCheckProcess: Failed to handle message window: {ex.Message}");
            }

            // Закрытие приложения через обёртку
            try
            {
                DCWrapper.CloseApp();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"CloseAppAndCheckProcess: CloseApp failed ({ex.Message}). Proceeding with process-level cleanup...");
            }
            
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

            // Дополнительная задержка для освобождения файловых хэндлов предыдущим процессом
            await Task.Delay(2000);
        }
    }
}
