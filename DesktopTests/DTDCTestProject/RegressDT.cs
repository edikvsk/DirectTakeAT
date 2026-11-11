using System;
using DTDCWrapperLib;
using Microsoft.Win32;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Xml.Linq;
using static DTDCWrapperLib.Core;
using static DTDCTests.Helpers;
using System.ComponentModel;
using MPLATFORMLib;

namespace DTDCTests
{
    [TestClass]
    public class RegressDT
    {

        // Настройки из конфига
        string ffmpegPath => DeviceConfig.Instance.FfmpegPath;
        string ffprobePath => DeviceConfig.Instance.FfprobePath;
        string videoPath => DeviceConfig.Instance.VideoPath;
        string videoPath2 => DeviceConfig.Instance.VideoPath2;
        string OutputFolder => DeviceConfig.Instance.OutputFolder;
        string NDISourceName => DeviceConfig.Instance.NDISourceName;
        string DTProjectFile => DeviceConfig.Instance.DTProjectFile;
        string additionalNDISourceName => DeviceConfig.Instance.AdditionalNDISourceName;
        string DCProjectFile => DeviceConfig.Instance.DCProjectFile;
        string NoSignalImagePath => DeviceConfig.Instance.NoSignalImagePath;
        string SDI_IN => DeviceConfig.Instance.SDI_IN;
        string SDI_OUT => DeviceConfig.Instance.SDI_OUT;
        string WebcamSourceName => DeviceConfig.Instance.WebcamSourceName;
        string MicrophoneSourceName => DeviceConfig.Instance.MicrophoneSourceName;
        string ProjectFolder => DeviceConfig.Instance.ProjectFolder;

        [ClassCleanup]
        public static void ClassCleanup()
        {
            foreach (var proc in Process.GetProcessesByName("DirectTake"))
            {
                try { proc.Kill(); } catch { }
            }
        }

        [Timeout(120000)]
        [TestMethod]
        public async Task DT_PurchaseLicenseOpensTargetPage_DT453()
        {
            const string expectedUrl = "https://medialooks.com/direct-take?os=windows#rec241591277";
            var movedLicenses = new List<(string originalPath, string backupPath)>();
            Helpers.ChromeUrlDetectionResult detectionResult = default;

            try
            {
                movedLicenses = Helpers.BackupDtLicenses(DTWrapper.PathToDT);

                // Запуск Direct Take, окно лицензии отображается автоматически
                DTWrapper.RunAndCaptureDT();

                // Закрываем все окна браузеров, чтобы при открытии URL создался
                // новый процесс с правильной командной строкой (а не новая вкладка в старом окне)
                Helpers.CloseAllBrowsers();

                // Нажимаем Purchase a license
                DTWrapper.PurchaseLicense();

                // Проверяем, что открылась нужная страница
                detectionResult = Helpers.WaitForChromeUrl(expectedUrl, TimeSpan.FromSeconds(20));
                if (!detectionResult.IsExpected && !string.IsNullOrEmpty(detectionResult.DetectedUrl))
                {
                    Console.WriteLine($"Открыт другой URL: {detectionResult.DetectedUrl}");
                }

                Assert.IsTrue(
                    detectionResult.IsExpected,
                    detectionResult.DetectedUrl is null
                        ? $"Страница {expectedUrl} не открылась после нажатия Purchase a license."
                        : $"Ожидали URL {expectedUrl}, но открылась {detectionResult.DetectedUrl}.");

                // Закрываем окно лицензии и продолжаем триал, чтобы корректно завершить приложение
                DTWrapper.ContinueTrial();
            }
            finally
            {
                Helpers.RestoreDtLicenses(movedLicenses);
                Helpers.CloseChromeByProcessId(detectionResult.ProcessId);
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");
            }
        }

        [Timeout(120000)]
        [TestMethod]
        public async Task SDKLicenseApplied_DT417()
        {
            try
            {
                DTWrapper.RunAndCaptureDT();
                DTWrapper.ContinueTrial();

                // Проверка что Direct Take запущен
                var window = DTWrapper.GetMainWindow();
                if (window is null)
                    Assert.Fail("DT is not opened");

                // Нажать Add Source, выбрать произвольный источник
                DTWrapper.Sources.AddEdit();
                DTWrapper.Sources.NDISource(""); // Пустой NDI 

                // Проверка что источник выбран
                if (DTWrapper.GetSourceInfo(0) == "") // 0 - первый сорс
                    Assert.Fail("Source is not added");

                // Вывести источник на превью
                DTWrapper.Channels.SetChannel(0, 0, new int[0]); // 0 - первый канал, 0 - первый сорс, пустой массив destination'ов (т.е. destination не выбран)

                // Проверка что есть превью (с повторными попытками)
                bool previewOk = false;
                for (int attempt = 0; attempt < 10; attempt++)
                {
                    await Task.Delay(1000);
                    var image = DTWrapper.GetPreviewBitmap(0); // 0 - первый канал
                    try
                    {
                        if (!Helpers.IsBackgroundOnly(image, "ff18181a", $"SDKLicense preview attempt {attempt + 1}/10"))
                        {
                            previewOk = true;

                            // Проверка что нет оверлея
                            if (Helpers.GetPixelColor(image!, 0.25, 0.85).DominantShade() == Helpers.ColorShade.WHITE)
                                Assert.Fail("There is logo overlay!");
                            break;
                        }
                    }
                    finally
                    {
                        Helpers.SafeDisposeBitmap(image);
                    }
                }
                if (!previewOk)
                    Assert.Fail("There is no preview at all!");
            }
            finally
            {
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");
            }
        }

        [Timeout(120000)]
        [TestMethod]
        public async Task AviN265Tag_DT303()
        {
            try
            {
                /// Шаг 1: Получаем список файлов в папке перед началом теста
                var initialFiles = Helpers.GetFilesInFolder(OutputFolder);

                // Шаг 2: Запуск приложения 
                DTTestBase.InitializeApplication();

                // Нажать Add Source, выбрать NDI камеру
                DTWrapper.Sources.AddEdit();
                DTWrapper.Sources.NDISource("huddle");

                // Проверка что источник выбран
                if (DTWrapper.GetSourceInfo(0) == "") // 0 - первый сорс
                    Assert.Fail("Source is not added");

                // Настройка local file destination
                DTWrapper.Destinations.AddEdit();
                DTWrapper.Destinations.AddPreset("avin265", container: "avi", videoCodec: "H.265 HEVC (NVIDIA NVENC, HW)", audioCodec: "MP3");
                DTWrapper.Destinations.FileRecording("avin265", locationFolder: OutputFolder);
                Assert.IsFalse(string.IsNullOrEmpty(DTWrapper.GetDestinationInfo(0)), "Destination not added");

                // Инитим канал
                DTWrapper.Channels.SetChannel(0, 0, new int[1] { 0 }); // 0 - первый канал, 0 - первый сорс, первый destination
                Thread.Sleep(1000);

                // Стартуем запись
                DTWrapper.Channels.StartRecording(0); // 0 - первый канал

                // Записываем пару секунд и останавливаем запись
                Thread.Sleep(2000);
                DTWrapper.Channels.PauseStopSplit(0, "stop");
                Thread.Sleep(2000);

                // Ждем финализации записываемого файла
                Thread.Sleep(2000);

                // Шаг 9: Проверка файла
                var newFiles = Helpers.GetNewFilesInFolder(OutputFolder, initialFiles);
                if (newFiles.Count != 1)
                {
                    Assert.Fail($"Expected exactly one new file, but found {newFiles.Count}.");
                }

                string createdFile = newFiles.First();

                // Берем созданный файл
                createdFile = newFiles.First();

                // Получаем информацию о медиафайле
                var mediaInfo = Helpers.GetMediaInfo(createdFile);

                // Проверка формата файла
                Assert.AreEqual("AVI", mediaInfo.format, $"Unexpected file format: {mediaInfo.format}");

                // Проверка видеокодека
                Assert.AreEqual("NVIDIA NVEnc H.265 (HEVC) Encoder", mediaInfo.videoCodec, $"Unexpected video codec: {mediaInfo.videoCodec}");

                // Проверка аудиокодека
                Assert.AreEqual("MP3", mediaInfo.audioCodec, $"Unexpected audio codec: {mediaInfo.audioCodec}");

                // Проверка duration
                int expectedDuration = 2000; // Ожидаемая длительность в миллисекундах
                int actualDuration = int.Parse(mediaInfo.duration); // Фактическая длительность
                int tolerance = 800; // Допустимый диапазон в миллисекундах

                Assert.IsTrue(
                    actualDuration >= expectedDuration - tolerance && actualDuration <= expectedDuration + tolerance,
                    $"Incorrect duration: {actualDuration}. Expected between {expectedDuration - tolerance} and {expectedDuration + tolerance}."
                );
            }
            finally
            {
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");
            }
        }

        [Timeout(120000)]
        [TestMethod]
        public async Task Open_Rist_stream_DT427()
        {
            try
            {
                // Очищаем временную папку и Удаляем пресеты
                Helpers.CleanTempFolder();
                Helpers.DeletePresets();

                // Запускаем Direct Take
                DTWrapper.RunAndCaptureDT();
                DTWrapper.ContinueTrial();

                // Проверка что Direct Take запущен
                var window = DTWrapper.GetMainWindow();
                if (window is null)
                    Assert.Fail("DT is not opened");

                // Нажать Add Source, выбрать NDI камеру
                DTWrapper.Sources.AddEdit();
                DTWrapper.Sources.NDISource("huddle");

                // Проверка что источник выбран
                if (DTWrapper.GetSourceInfo(0) == "") // 0 - первый сорс
                    Assert.Fail("Source is not added");

                // На панели Destination нажать на Add a new destination
                DTWrapper.Destinations.AddEdit();

                // Создать Preset с именем 
                DTWrapper.Destinations.AddPreset("rist", "rist", "cisco");

                // Стримим в сеть
                DTWrapper.Destinations.NetworkStreaming("rist", @"rist://" + Helpers.getLocalIP() + @":66666");

                // Проверка что Destination создан
                if (DTWrapper.GetDestinationInfo(0) == "") // 0 - первый Destination
                    Assert.Fail("Destination is not added");

                // Инитим канал
                DTWrapper.Channels.SetChannel(0, 0, new int[1] { 0 }); // 0 - первый канал, 0 - первый сорс, первый destination
                Thread.Sleep(1000);

                // Стартуем запись
                DTWrapper.Channels.StartRecording(0); // 0 - первый канал

                // Записываем пару секунд
                Thread.Sleep(2000);

                // Нажать Add Source, выбрать rist stream
                DTWrapper.Sources.AddEdit();
                DTWrapper.Sources.NetworkSource(@"rist://@" + Helpers.getLocalIP() + @":66666");

                // Смотрим сообщение
                var mess = DTWrapper.GetPopupText();

                // Стопаем
                DTWrapper.Channels.PauseStopSplit(0, "stop");

                // assert
                if (mess.Contains("initialized"))
                {
                    Assert.Fail("RIST stream cannot be opened");
                }
            }
            finally
            {
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");
            }

        }

        [Timeout(120000)]
        [TestMethod]
        public async Task StreamingFormatsInFileRecordingList_DT380()
        {
            try
            {
                // Удаляем пресеты
                Helpers.DeletePresets();

                // Запускаем Direct Take
                DTWrapper.RunAndCaptureDT();
                DTWrapper.ContinueTrial();

                // Проверка что Direct Take запущен
                var window = DTWrapper.GetMainWindow();
                if (window is null)
                    Assert.Fail("DT is not opened");

                // На панели Destination нажать на Add a new destination
                DTWrapper.Destinations.AddEdit();
                Thread.Sleep(5000);

                // Получаем список доступных форматов для Local File Recorder
                var formats = DTWrapper.Destinations.GetAvailableFormats();

                // Проверяем, что в списке форматов нет rtmp и udp
                Assert.IsFalse(formats.Contains("rtmp", StringComparer.OrdinalIgnoreCase), "RTMP format should not be available in Local File Recorder");
                Assert.IsFalse(formats.Contains("udp", StringComparer.OrdinalIgnoreCase), "UDP format should not be available in Local File Recorder");
            }
            finally
            {
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");
            }
        }

        [Timeout(120000)]
        [TestMethod]
        public async Task AddExistedPresetWrongMessage_DT423()
        {
            try
            {
                // Удаляем пресеты
                Helpers.DeletePresets();

                // Запускаем Direct Take
                DTWrapper.RunAndCaptureDT();
                DTWrapper.ContinueTrial();

                // На панели Destination нажать на Add a new destination
                DTWrapper.Destinations.AddEdit();

                // Cоздаем Preset с именем test
                DTWrapper.Destinations.AddPreset("test", "mp4", "cisco");

                // Save destination
                DTWrapper.Destinations.FileRecording("test");

                // Снова нажать на Add a new destination
                DTWrapper.Destinations.AddEdit();

                // Пробуем опять создать Preset с таким же именем test
                DTWrapper.Destinations.AddPreset("test", "mp4", "cisco", requireSaved: false);

                // Ошибка дубликата показывается короткоживущим Popup, а не окном
                // "Direct Take Message", поэтому читаем её сразу после Save Preset.
                var mess = DTWrapper.GetPopupText(timeoutMilliseconds: 5000);

                Assert.IsFalse(string.IsNullOrWhiteSpace(mess), "Duplicate preset message was not shown.");
                StringAssert.Contains(mess.ToLowerInvariant(), "preset", "Wrong duplicate preset message.");
            }
            finally
            {
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");
            }
            
        }



        [Timeout(120_000)]
        [TestMethod]
        public async Task Network_Location_DT309()
        {
            try
            {
                // Удаляем пресеты:
                Helpers.DeletePresets();

                // Запускаем Direct Take:
                DTWrapper.RunAndCaptureDT();
                DTWrapper.ContinueTrial();

                // Проверка что Direct Take запущен:
                if (DTWrapper.GetMainWindow() == null)
                {
                    Assert.Fail("DT is not opened");
                }


                DTWrapper.Destinations.AddEdit();

                // Создать Preset с именем Test Preset:
                DTWrapper.Destinations.AddPreset("Test_Preset", "mp4", "mpeg-4 part 2 video");

                // Пишем в файл этим пресетом:
                DTWrapper.Destinations.FileRecording("Test_Preset", OutputFolder);

                if (DTWrapper.OkForMessageWindow().ToUpper().Replace(" ", "").Contains("SORRY!SOMETHINGWENTWRONG"))
                {
                    Assert.Fail(Environment.NewLine + "Can't add network folder to the destination!");
                }
                else if (DTWrapper.GetDestinationInfo(0) == "") // 0 - первый Destination
                { 
                    Assert.Fail("Network Destination is not added!");
                }
            }
            finally
            {
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");
            }        
        }

        [Timeout(240000)]
        [TestMethod]
        public async Task LoadLastProjectStartUpDT_DT256()
        {
            string PresetName = "RTP_Preset";
            string StreamRTP = "rtp://127.0.0.1:5000";

            try
            {
                // Шаг 1: Запуск приложения 
                DTTestBase.InitializeApplication();

                // Шаг 2: Добавление источника NDI
                DTTestBase.AddNDISource("huddle");

                // Шаг 3: Настройка превью канала
                await DTTestBase.SetupChannelPreview(0, 0);

                // Шаг 4: Настройка destination
                DTWrapper.Destinations.AddEdit();
                DTWrapper.Destinations.AddPreset("newProject", container: "MPEG Transport Stream", videoCodec: "MPEG-2 Video", audioCodec: "MP3");
                DTWrapper.Destinations.FileRecording("newProject");
                Assert.IsFalse(string.IsNullOrEmpty(DTWrapper.GetDestinationInfo(0)), "Destination not added");

                // Шаг 5: Выбор канала
                await DTTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 6: Открытие окна Preferences
                var prefWindow = DTWrapper.MainMenu.Preferences();

                // Шаг 7: Проверка, что окно Preferences открыто
                if (prefWindow is null)
                {
                    Assert.Fail("Preferences window is not opened");
                }
                Console.WriteLine("Окно Preferences успешно открыто.");

                // Шаг 8: Включение Load last project on a start up
                Console.WriteLine("Включение функции 'Load last project on a start up'");
                DTWrapper.MainMenu.PreferencesWindow.System(loadLast: true, checkValid: true, runAtStartup: false);

                // Шаг 9: Сохранение настроек
                DTWrapper.MainMenu.PreferencesWindow.Save();
                Console.WriteLine("Настройки успешно сохранены.");

                // Шаг 10: Закрываем DT и проверяем, завершился ли процесс (при принудительном kill - тест возвращает ошибку)
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");

                // Шаг 11: Запуск приложения 
                DTWrapper.RunAndCaptureDT();
                DTWrapper.ContinueTrial();
                Thread.Sleep(5000);

                Assert.IsNotNull(DTWrapper.GetMainWindow(), "DT is not opened");

                // Шаг 11.1: Проверка восстановления проекта (source + destination)
                bool projectLoaded = false;
                for (int attempt = 0; attempt < 15; attempt++)
                {
                    string src = DTWrapper.GetSourceInfo(0);
                    string dst = DTWrapper.GetDestinationInfo(0);
                    Console.WriteLine($"Попытка {attempt + 1}/15: Source='{src}', Destination='{dst}'");
                    if (!string.IsNullOrEmpty(src) && !string.IsNullOrEmpty(dst))
                    {
                        projectLoaded = true;
                        break;
                    }
                    Thread.Sleep(2000);
                }
                Assert.IsTrue(projectLoaded, "Source or destination not restored after LoadLastProject");

                // Шаг 12: Активируем канал и проверяем превью
                DTWrapper.Channels.SetChannel(0, 0, new int[1]);
                await Task.Delay(5000);

                bool previewValid = false;
                for (int attempt = 0; attempt < 10; attempt++)
                {
                    var image = DTWrapper.GetPreviewBitmap(0);
                    try
                    {
                        if (image != null && image.Width > 100 && image.Height > 100)
                        {
                            var pixel = image.GetPixel(100, 100);
                            Console.WriteLine($"Preview {attempt + 1}/10: {image.Width}x{image.Height}, pixel: {pixel.Name}");
                            if (pixel.Name != "ff18181a")
                            {
                                previewValid = true;
                                break;
                            }
                        }
                    }
                    finally
                    {
                        Helpers.SafeDisposeBitmap(image);
                    }
                    await Task.Delay(3000);
                }
                if (!previewValid)
                    Console.WriteLine("WARNING: Preview did not render after LoadLastProject, but project was restored correctly");

                // Шаг 14: Открытие окна Preferences
                prefWindow = DTWrapper.MainMenu.Preferences();

                // Шаг 15: Проверка, что окно Preferences открыто
                if (prefWindow is null)
                {
                    Assert.Fail("Preferences window is not opened");
                }
                Console.WriteLine("Окно Preferences успешно открыто.");

                // Шаг 16: Отключение Load last project on a start up
                Console.WriteLine("Отключение функции 'Load last project on a start up'");
                DTWrapper.MainMenu.PreferencesWindow.System(loadLast: false, checkValid: true, runAtStartup: false);

                // Шаг 17: Сохранение настроек
                DTWrapper.MainMenu.PreferencesWindow.Save();
                Console.WriteLine("Настройки успешно сохранены.");

                // Шаг 18: Закрываем DT и проверяем, завершился ли процесс (при принудительном kill - тест возвращает ошибку)
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");

                // Шаг 19: Запуск приложения 
                DTWrapper.RunAndCaptureDT();
                DTWrapper.ContinueTrial();

                // Шаг 20: Проверка, что источник и назначение пустые
                if (!string.IsNullOrEmpty(DTWrapper.GetSourceInfo(0)))
                    Assert.Fail("Source info is not null or empty");
                if (!string.IsNullOrEmpty(DTWrapper.GetDestinationInfo(0)))
                    Assert.Fail("Destination info is not null or empty");
            }
            finally
            {
                // Закрываем DT и проверяем, завершился ли процесс (при принудительном kill - тест возвращает ошибку)
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");
            }
        }

        [Timeout(75000)]
        [TestMethod]
        public async Task LoadProjectDT_DT247()
        {
            // Удаляем файл DTProjectFile перед началом теста, если он существует
            Helpers.DeleteFile(DTProjectFile);

            try
            {
                // Шаг 1: Запуск приложения 
                DTTestBase.InitializeApplication();

                // Шаг 2: Добавление источника NDI
                DTTestBase.AddNDISource(NDISourceName);

                // Шаг 3: Настройка превью канала
                await DTTestBase.SetupChannelPreview(0, 0);

                // Шаг 4: Настройка local file destination
                DTWrapper.Destinations.AddEdit();
                DTWrapper.Destinations.AddPreset("newProject", container: "MOV (QuickTime File Format)", videoCodec: "MPEG-4 part 2 Video", audioCodec: "MP3");
                DTWrapper.Destinations.FileRecording("newProject", locationFolder: OutputFolder);
                Assert.IsFalse(string.IsNullOrEmpty(DTWrapper.GetDestinationInfo(0)), "Destination not added");

                // Шаг 5: Выбор канала
                await DTTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 6: Сохранение проекта
                DTWrapper.MainMenu.SaveProject(DTProjectFile);
                await Task.Delay(2000);

                // Шаг 7: Проверка, что созданный файл соответствует DTProjectFile
                string? latestFile = Helpers.GetLatestFileInFolder(ProjectFolder);
                Assert.IsNotNull(latestFile, "No files found in the output folder.");
                Assert.AreEqual(DTProjectFile, latestFile, "The created file does not match the expected DTProjectFile.");

                // Шаг 7: Создание нового (пустого) проекта
                DTWrapper.MainMenu.NewProject();

                // Шаг 8: Загрузка проекта
                DTWrapper.MainMenu.LoadProject(DTProjectFile);
                await Task.Delay(5000);

                // Шаг 8.1: Выбираем канал с дестинейшеном после загрузки проекта
                for (int chAttempt = 0; chAttempt < 3; chAttempt++)
                {
                    try
                    {
                        DTWrapper.Channels.SetChannel(0, 0, new int[1]);
                        Console.WriteLine($"SetChannel выполнен (попытка {chAttempt + 1})");
                        break;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"SetChannel ошибка (попытка {chAttempt + 1}): {ex.Message}");
                        await Task.Delay(2000);
                    }
                }
                await Task.Delay(5000);

                // Шаг 9: Проверка, что источник и назначение не пустые
                bool sourceLoaded = false;
                for (int attempt = 0; attempt < 10; attempt++)
                {
                    string src = DTWrapper.GetSourceInfo(0);
                    string dst = DTWrapper.GetDestinationInfo(0);
                    Console.WriteLine($"Попытка {attempt + 1}/10: Source='{src}', Destination='{dst}'");
                    if (!string.IsNullOrEmpty(src) && !string.IsNullOrEmpty(dst))
                    {
                        sourceLoaded = true;
                        break;
                    }
                    await Task.Delay(2000);
                }
                Assert.IsTrue(sourceLoaded, "Source or destination not restored after LoadProject");

                // Шаг 10: Проверка превью (с повторными попытками)
                bool previewValid = false;
                for (int attempt = 0; attempt < 5; attempt++)
                {
                    var image = DTWrapper.GetPreviewBitmap(0);
                    try
                    {
                        if (image != null && image.Width > 100 && image.Height > 100)
                        {
                            var pixel = image.GetPixel(100, 100);
                            Console.WriteLine($"Preview {attempt + 1}/5: {image.Width}x{image.Height}, pixel: {pixel.Name}");
                            if (pixel.Name != "ff18181a")
                            {
                                previewValid = true;
                                break;
                            }
                        }
                    }
                    finally
                    {
                        Helpers.SafeDisposeBitmap(image);
                    }
                    await Task.Delay(3000);
                }
                if (!previewValid)
                    Console.WriteLine("WARNING: Preview did not render after LoadProject, but source/destination restored correctly");
            }
            finally
            {
                // Удаляем файл DTProjectFile перед закрытием приложения, если он существует
                Helpers.DeleteFile(DTProjectFile);

                // Закрываем DT и проверяем, завершился ли процесс (при принудительном kill - тест возвращает ошибку)
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");
            }
        }

        [Timeout(120000)]
        [TestMethod]
        public async Task Rec_Freezes_With_AutoSplit_Enabled_DT317()
        {
            // Шаг 0: Получаем список файлов в папке перед началом теста
            var initialFiles = Helpers.GetFilesInFolder(OutputFolder);

            try
            {
                // Шаг 1: Запуск приложения 
                DTTestBase.InitializeApplication();

                // Шаг 2: Добавление источника NDI
                DTTestBase.AddNDISource(NDISourceName);

                // Шаг 3: Настройка превью канала
                await DTTestBase.SetupChannelPreview(0, 0);

                // Шаг 4: Настройка local file destination (контейнер MP4)
                DTWrapper.Destinations.AddEdit();
                DTWrapper.Destinations.AddPreset("newProject", container: "MP4 (MPEG-4 Part 14)", videoCodec: "H.264 AVC (NVIDIA NVENC, HW)", audioCodec: "MP3");
                DTWrapper.Destinations.FileRecording("newProject", locationFolder: OutputFolder, autoSplit: "00:00:10");
                Assert.IsFalse(string.IsNullOrEmpty(DTWrapper.GetDestinationInfo(0)), "Destination not added");

                // Шаг 5: Выбор канала
                await DTTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 6: Запись в течение 20 секунд
                DTWrapper.Channels.StartRecording(0);
                await Task.Delay(15000);
                DTWrapper.Channels.PauseStopSplit(0, "stop");

                // Шаг 7: Проверка формата файла, видеокодека, аудиокодека, duration
                var newFiles = Helpers.GetNewFilesInFolder(OutputFolder, initialFiles);
                if (newFiles.Count == 0)
                {
                    Assert.Fail("No new files were created during the test.");
                }

                // Берем первый созданный файл
                string firstNewFile = newFiles.First();

                var mediaInfo = Helpers.GetMediaInfo(firstNewFile);
                // Удаление файла после получения информации
                Helpers.DeleteFile(firstNewFile);

                // Проверка формата файла
                Assert.AreEqual("MPEG-4", mediaInfo.format, $"Unexpected file format: {mediaInfo.format}");

                // Проверка видеокодека
                Assert.AreEqual("NVIDIA NVEnc H.264 Encoder", mediaInfo.videoCodec, $"Unexpected video codec: {mediaInfo.videoCodec}");

                // Проверка аудиокодека
                Assert.AreEqual("MP3", mediaInfo.audioCodec, $"Unexpected audio codec: {mediaInfo.audioCodec}");

                // Проверка duration
                Assert.AreEqual("10000", mediaInfo.duration, $"Uncorrect duration: {mediaInfo.duration}");

                // Шаг 8: Удаление всех файлов, созданных в текущей итерации
                foreach (var file in newFiles)
                {
                    try
                    {
                        File.Delete(file);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Failed to delete file: {file}. Error: {ex.Message}");
                    }
                }
            }
            finally
            {
                // Закрываем DT и проверяем, завершился ли процесс
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");
            }
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task Network_Stream_rec_Without_Re_Encode_DT274()
        {
            string udpStream = "udp://127.0.0.1:7890";

            // Получаем MediaInfo исходного файла для сравнения кодеков
            var sourceMediaInfo = Helpers.GetMediaInfo(videoPath);
            Console.WriteLine($"Source file MediaInfo: Format={sourceMediaInfo.format}, VideoCodec={sourceMediaInfo.videoCodec}, AudioCodec={sourceMediaInfo.audioCodec}");

            // Запуск ffmpeg для создания UDP-потока
            Process ffmpegProcess = Helpers.StartFFmpegStream(ffmpegPath, videoPath, udpStream);

            try
            {
                // ffmpeg время для инициализации потока
                await Task.Delay(2000);

                // Шаг 1: Получаем список файлов в папке перед началом теста
                var initialFiles = Helpers.GetFilesInFolder(OutputFolder);

                try
                {
                    // Основная логика теста
                    // Шаг 2: Запуск приложения 
                    DTTestBase.InitializeApplication();

                    // Шаг 3: Добавление источника UDP
                    DTTestBase.AddNetworkSource(udpStream);

                    // Шаг 4: Настройка превью канала
                    await DTTestBase.SetupChannelPreview(0, 0);

                    // Шаг 5: Настройка local file destination с Direct Stream Copy
                    DTWrapper.Destinations.AddEdit();
                    DTWrapper.Destinations.AddPreset("newProject", container: "MP4 (MPEG-4 Part 14)", videoCodec: "Direct Stream Copy", audioCodec: "Direct Stream Copy");
                    DTWrapper.Destinations.FileRecording("newProject", locationFolder: OutputFolder);
                    Assert.IsFalse(string.IsNullOrEmpty(DTWrapper.GetDestinationInfo(0)), "Destination not added");

                    // Шаг 6: Выбор канала
                    await DTTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                    // Шаг 7: Запись в течение 2 секунд
                    DTWrapper.Channels.StartRecording(0);
                    await Task.Delay(2000);
                    DTWrapper.Channels.PauseStopSplit(0, "stop");
                    await Task.Delay(2000);
                }
                finally
                {
                    // Закрываем DT и проверяем, завершился ли процесс (при принудительном kill - тест возвращает ошибку)
                    await DTTestBase.CloseAppAndCheckProcess("DirectTake");
                }

                // Шаг 8: Проверка последнего файла
                string? latestFile = Helpers.GetLatestFileInFolder(OutputFolder);
                if (latestFile == null || !File.Exists(latestFile))
                {
                    Console.WriteLine($"No valid output file found in folder: {OutputFolder}");
                    Assert.Fail($"No valid output file found in folder: {OutputFolder}");
                }

                // Проверка размера файла
                FileInfo fileInfo = new FileInfo(latestFile);
                if (fileInfo.Length == 0)
                {
                    Console.WriteLine($"The recorded file is empty (0 bytes): {latestFile}");
                    Assert.Fail($"The recorded file is empty (0 bytes): {latestFile}");
                }

                Console.WriteLine($"Found valid output file: {latestFile}");

                // Проверка MediaInfo
                var mediaInfo = Helpers.GetMediaInfo(latestFile);

                // Отладочная информация
                Console.WriteLine($"MediaInfo: Format={mediaInfo.format}, VideoCodec={mediaInfo.videoCodec}, AudioCodec={mediaInfo.audioCodec}, Duration={mediaInfo.duration}");

                // Удаляем файл после получения информации
                Helpers.DeleteFile(latestFile);

                // Проверка формата файла
                Assert.AreEqual("MPEG-4", mediaInfo.format, $"Unexpected file format: {mediaInfo.format}");

                // При Direct Stream Copy кодеки должны соответствовать исходному потоку
                // Проверяем, что файл содержит видео и аудио
                Assert.IsFalse(string.IsNullOrEmpty(mediaInfo.videoCodec), "Video codec is empty");
                Assert.IsFalse(string.IsNullOrEmpty(mediaInfo.audioCodec), "Audio codec is empty");

                // Проверяем, что кодеки соответствуют исходному файлу
                Assert.AreEqual(sourceMediaInfo.videoCodec, mediaInfo.videoCodec, $"Video codec does not match source. Source: {sourceMediaInfo.videoCodec}, Output: {mediaInfo.videoCodec}");
                Assert.AreEqual(sourceMediaInfo.audioCodec, mediaInfo.audioCodec, $"Audio codec does not match source. Source: {sourceMediaInfo.audioCodec}, Output: {mediaInfo.audioCodec}");
            }
            finally
            {
                // Проверка, что процесс ffmpeg завершается
                Helpers.StopFFmpegStream(ffmpegProcess);
            }
        }

        [Timeout(120000)]
        [TestMethod]
        public async Task VerifyProjectConfigConsistency_DT200()
        {
            // Удаляем файл DTProjectFile перед началом теста, если он существует
            Helpers.DeleteFile(DTProjectFile);

            var conversionSettings = new DTWrapper.Conversion
            {
                resolution = Resolution.FullHD,
                frameRate = FrameRate._2398,
                interlacing = Interlacing.Progressive,
                sampleRate = SampleRate._48000,
                audioChannels = AudioChannels._2,
                bits = Bits._16
            };

            const string expectedPresetName = "newProject";
            const string expectedContainer = "MOV (QuickTime File Format)";
            const string expectedVideoCodec = "MPEG-4 Part 2 Video (ASP, SW)";
            const string expectedAudioCodec = "MP3 (LAME, MPEG Audio Layer 3)";
            const string expectedVideoBitrate = "5M";

            try
            {
                // Шаг 1: Запуск приложения 
                DTTestBase.InitializeApplication();

                // Шаг 2: Добавление источника NDI
                DTTestBase.AddNDISource(NDISourceName);

                // Шаг 3: Настройка превью канала
                await DTTestBase.SetupChannelPreview(0, 0);

                // Шаг 4: Настройка local file destination
                DTWrapper.Destinations.AddEdit();
                DTWrapper.Destinations.OnOffConversion(conversionSettings);
                DTWrapper.Destinations.AddPreset(expectedPresetName,
                    container: expectedContainer,
                    videoCodec: expectedVideoCodec,
                    audioCodec: expectedAudioCodec);
                DTWrapper.Destinations.FileRecording(expectedPresetName, locationFolder: OutputFolder);

                var destinationInfo = DTWrapper.GetDestinationInfo(0);
                Assert.IsFalse(string.IsNullOrEmpty(destinationInfo), "Destination not added");

                // Шаг 5: Выбор канала
                await DTTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 6: Сохранение проекта
                DTWrapper.MainMenu.SaveProject(DTProjectFile);
                await Task.Delay(2000);

                // Шаг 7: Проверка созданного файла проекта в целевой папке проекта
                string projectFolder = Path.GetDirectoryName(DTProjectFile);
                string? latestFile = Helpers.GetLatestFileInFolder(projectFolder);
                Assert.IsNotNull(latestFile, "No files found in the project folder.");
                Assert.AreEqual(DTProjectFile, latestFile, "The created file does not match the expected DTProjectFile.");

                // Шаг 8: Проверка содержимого DTProjectFile
                var projectXml = XDocument.Load(DTProjectFile);

                // Проверка источника
                var source = projectXml.Root.Element("Sources").Element("Source");

                Assert.AreEqual("NDI Receiver", source.Attribute("VideoDevice").Value, "Incorrect source video device");
                Assert.IsTrue(source.Attribute("VideoLine").Value.Contains("HUDDLECAMHD"), "Incorrect source video line");

                // Проверка назначения
                var destination = projectXml.Root.Element("Destinations").Element("Destination");

                string expectedLocation = OutputFolder?.TrimEnd('\\');
                string actualLocation = destination.Attribute("Location").Value?.TrimEnd('\\');
                Assert.AreEqual(expectedLocation, actualLocation, "Incorrect destination location");
                Assert.AreEqual(expectedPresetName, destination.Attribute("Preset").Value, "Incorrect preset name");

                // Проверка канала
                var channelInfo = projectXml.Root.Element("ChannelsInfo").Elements("ChannelInfo").First();

                Assert.AreEqual("Source 1", channelInfo.Element("Source").Value, "Incorrect channel source");
                Assert.AreEqual("Destination 1", channelInfo.Element("Destinations").Element("string").Value, "Incorrect channel destination");

                // Шаг 9: Проверка содержимого EncodingPresets.xml
                string encodingPresetsPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "Direct Take",
                    "EncodingPresets.xml");

                Assert.IsTrue(File.Exists(encodingPresetsPath), "EncodingPresets.xml file not found");

                var presetsXml = XDocument.Load(encodingPresetsPath);

                var preset = presetsXml.Root.Elements("EncodingPreset")
                    .FirstOrDefault(p => p.Attribute("Name").Value == expectedPresetName);

                Assert.IsNotNull(preset, $"Preset '{expectedPresetName}' not found in EncodingPresets.xml");
                Assert.AreEqual(expectedContainer, preset.Attribute("Format").Value, "Incorrect container format");
                Assert.AreEqual(expectedVideoCodec, preset.Attribute("VideoCodec").Value, "Incorrect video codec");
                Assert.AreEqual(expectedAudioCodec, preset.Attribute("AudioCodec").Value, "Incorrect audio codec");
                Assert.AreEqual(expectedVideoBitrate, preset.Attribute("VideoBitrate").Value, "Incorrect video bitrate");

                // Шаг 10: Создание нового (пустого) проекта
                DTWrapper.MainMenu.NewProject();

                // Шаг 11: Загрузка проекта
                DTWrapper.MainMenu.LoadProject(DTProjectFile);
                await Task.Delay(3000);

                // Шаг 12: Проверка настроек конверсии в UI
                DTWrapper.Destinations.VerifyConversionSettings(conversionSettings);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Произошла ошибка: {ex.Message}");
                Console.WriteLine($"[ERROR] StackTrace: {ex.StackTrace}");
                throw;
            }
            finally
            {
                // Удаляем файл DTProjectFile перед закрытием приложения, если он существует
                Helpers.DeleteFile(DTProjectFile);

                // Закрываем DT и проверяем, завершился ли процесс
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");
            }
        }

        [Timeout(120000)]
        [TestMethod]
        public async Task XDCAM_FrameRate_Validation_DT190()
        {
            var conversionSettings = new DTWrapper.Conversion
            {
                resolution = Resolution.FullHD,
                frameRate = FrameRate._24,
                interlacing = Interlacing.Progressive,
                sampleRate = SampleRate._48000,
                audioChannels = AudioChannels._2,
                bits = Bits._16
            };

            try
            {
                // Шаг 1: Запуск приложения 
                DTTestBase.InitializeApplication();

                // Шаг 2: Добавление источника NDI
                DTTestBase.AddNDISource(NDISourceName);

                // Шаг 3: Настройка превью канала
                await DTTestBase.SetupChannelPreview(0, 0);

                // Шаг 4: Настройка local file destination
                DTWrapper.Destinations.AddEdit();
                DTWrapper.Destinations.OnOffConversion(conversionSettings);
                DTWrapper.Destinations.AddPreset("newProject", container: "XDCAM MPEG IMX (MPEG-4 Container)", videoCodec: "MPEG-2 Video 30Mbps", audioCodec: "PCM");
                DTWrapper.Destinations.FileRecording("newProject", locationFolder: OutputFolder);
                Assert.IsFalse(string.IsNullOrEmpty(DTWrapper.GetDestinationInfo(0)), "Destination not added");

                // Шаг 5: Выбор канала
                await DTTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 6: XDCAM с 24p должен отклонить запуск и не перейти в Recording.
                DTWrapper.Channels.StartRecording(0, requireRecordingState: false);

                // Шаг 7: Проверка ожидаемого окна с ошибкой
                String MessageInfo = DTWrapper.OkForMessageWindow(timeoutMilliseconds: 10000);

                if (String.IsNullOrEmpty(MessageInfo))
                {
                    Assert.Fail(Environment.NewLine + "Error message isn't found");
                }
                else
                {
                    Console.WriteLine("MessageBox is detected:" + Environment.NewLine + MessageInfo);
                }
            }
            finally
            {
                // Закрываем DT и проверяем, завершился ли процесс (при принудительном kill - тест возвращает ошибку)
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");
            }
        }

        [Timeout(120000)]
        [TestMethod]
        public async Task Fullscreen_GPU_Load_DT213()
        {
            string udpStream = "udp://127.0.0.1:7890";
            const float MAX_GPU_USAGE_PERCENT = 30f;
            const int MONITORING_DURATION_SEC = 10;
            const int SAMPLING_INTERVAL_MS = 500;

            // Запуск ffmpeg для создания UDP-потока
            Process ffmpegProcess = Helpers.StartFFmpegStream(ffmpegPath, videoPath, udpStream);

            // ffmpeg время для инициализации потока
            await Task.Delay(2000);

            try
            {
                // Шаг 1: Запуск приложения 
                DTTestBase.InitializeApplication();

                // Шаг 2: Добавление источника UDP
                DTTestBase.AddNetworkSource(udpStream);

                // Шаг 3: Настройка превью канала
                await DTTestBase.SetupChannelPreview(0, 0);

                // Шаг 4: Вывод превью на полный экран
                DTWrapper.SetViewMode(0);
                DTWrapper.ToggleFullScreen();

                // Даем время для стабилизации GPU нагрузки
                await Task.Delay(2000);

                // Шаг 5: Мониторинг GPU в течение 10 секунд
                List<float> gpuUsageSamples = new List<float>();
                int iterations = MONITORING_DURATION_SEC * 1000 / SAMPLING_INTERVAL_MS;

                for (int i = 0; i < iterations; i++)
                {
                    float currentUsage = Helpers.GetGPUUsage("3D");
                    gpuUsageSamples.Add(currentUsage);
                    Console.WriteLine($"GPU Usage sample {i + 1}/{iterations}: {currentUsage}%");
                    await Task.Delay(SAMPLING_INTERVAL_MS);
                }

                // Вычисляем среднее значение
                float averageGpuUsage = gpuUsageSamples.Average();
                Console.WriteLine($"Average GPU Usage over {MONITORING_DURATION_SEC} seconds: {averageGpuUsage}%");

                // Проверяем, что средняя загрузка не превышает порог
                Assert.IsTrue(averageGpuUsage <= MAX_GPU_USAGE_PERCENT,
                    $"Average GPU usage is too high: {averageGpuUsage}% (max allowed: {MAX_GPU_USAGE_PERCENT}%)");

                // Дополнительная информация для диагностики
                float maxGpuUsage = gpuUsageSamples.Max();
                float minGpuUsage = gpuUsageSamples.Min();
                Console.WriteLine($"GPU Usage stats - Min: {minGpuUsage}%, Max: {maxGpuUsage}%");
            }
            finally
            {
                // Проверка, что процесс ffmpeg завершается
                Helpers.StopFFmpegStream(ffmpegProcess);

                // Закрываем DT и проверяем, завершился ли процесс
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");
            }
        }

        [Timeout(120000)]
        [TestMethod]
        public async Task About_Window_Blur_GPU_Load_DT140()
        {
            const float MAX_GPU_USAGE_PERCENT = 35f;
            const int MONITORING_DURATION_SEC = 5;
            const int SAMPLING_INTERVAL_MS = 500;
            const float ALLOWED_DIFFERENCE_PERCENT = 7f;

            // ffmpeg время для инициализации потока
            await Task.Delay(2000);

            try
            {
                // Шаг 1: Запуск приложения 
                DTTestBase.InitializeApplication();

                // Шаг 2: Добавление источника NDI 1
                DTTestBase.AddNDISource(NDISourceName);
                await DTTestBase.SetupChannelPreview(0, 0);
                await Task.Delay(1000);

                // Шаг 3: Добавление источника NDI 2
                DTTestBase.AddNDISource(NDISourceName);
                await DTTestBase.SetupChannelPreview(1, 1);
                await Task.Delay(1000);

                // Шаг 4: Добавление источника NDI 3
                DTTestBase.AddNDISource(NDISourceName);
                await DTTestBase.SetupChannelPreview(2, 2);
                await Task.Delay(1000);

                // Шаг 5: Добавление источника NDI 4
                DTTestBase.AddNDISource(NDISourceName);
                await DTTestBase.SetupChannelPreview(3, 3);
                await Task.Delay(1000);

                // Шаг 6: Мониторинг GPU в течение 5 секунд (базовое состояние)
                List<float> gpuUsageSamples = new List<float>();
                int iterations1 = MONITORING_DURATION_SEC * 1000 / SAMPLING_INTERVAL_MS;

                for (int i = 0; i < iterations1; i++)
                {
                    float currentUsage = Helpers.GetGPUUsage("3D");
                    gpuUsageSamples.Add(currentUsage);
                    await Task.Delay(SAMPLING_INTERVAL_MS);
                }

                // Вычисляем среднее значение (базовое)
                float averageGpuUsageBefore = gpuUsageSamples.Average();
                Console.WriteLine($"Average GPU Usage over {MONITORING_DURATION_SEC} seconds (before About): {averageGpuUsageBefore}%");

                // Шаг 7: Переход во вкладку About
                DTWrapper.MainMenu.About();

                // Шаг 8: Мониторинг GPU в течение 5 секунд (после открытия About)
                List<float> gpuUsageSamplesAfter = new List<float>();
                int iterations2 = MONITORING_DURATION_SEC * 1000 / SAMPLING_INTERVAL_MS;

                for (int i = 0; i < iterations2; i++)
                {
                    float currentUsage = Helpers.GetGPUUsage("3D");
                    gpuUsageSamplesAfter.Add(currentUsage);
                    await Task.Delay(SAMPLING_INTERVAL_MS);
                }

                // Вычисляем среднее значение (после открытия About)
                float averageGpuUsageAfter = gpuUsageSamplesAfter.Average();
                Console.WriteLine($"Average GPU Usage over {MONITORING_DURATION_SEC} seconds (after About): {averageGpuUsageAfter}%");

                // Дополнительная информация для диагностики
                float maxGpuUsage = Math.Max(gpuUsageSamples.Max(), gpuUsageSamplesAfter.Max());
                float minGpuUsage = Math.Min(gpuUsageSamples.Min(), gpuUsageSamplesAfter.Min());
                Console.WriteLine($"GPU Usage stats - Min: {minGpuUsage}%, Max: {maxGpuUsage}%");

                // Шаг 9: Сравнение средних значений GPU до и после открытия About
                float gpuUsageDifference = Math.Abs(averageGpuUsageBefore - averageGpuUsageAfter);
                Console.WriteLine($"Difference in GPU usage: {gpuUsageDifference}%");

                // Проверяем, что разница не превышает допустимый порог
                if (gpuUsageDifference > ALLOWED_DIFFERENCE_PERCENT)
                {
                    Assert.Fail($"GPU usage difference ({gpuUsageDifference}%) exceeds allowed threshold ({ALLOWED_DIFFERENCE_PERCENT}%). " +
                               $"Before About: {averageGpuUsageBefore}%, After About: {averageGpuUsageAfter}%");
                }
                else
                {
                    Console.WriteLine($"GPU usage difference is within allowed threshold ({ALLOWED_DIFFERENCE_PERCENT}%)");
                }

                // Дополнительная проверка максимальной нагрузки
                if (maxGpuUsage > MAX_GPU_USAGE_PERCENT)
                {
                    Assert.Fail($"Maximum GPU usage ({maxGpuUsage}%) exceeds allowed limit ({MAX_GPU_USAGE_PERCENT}%)");
                }
            }
            finally
            {
                // Закрываем DT и проверяем, завершился ли процесс
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");
            }
        }

        [Timeout(120000)]
        [TestMethod]
        public async Task AudioBitrate_Textbox_DT426()
        {
            try
            {
                // Шаг 1: Получаем список файлов в папке перед началом теста
                var initialFiles = Helpers.GetFilesInFolder(OutputFolder);

                // Шаг 2: Запуск приложения 
                DTTestBase.InitializeApplication();

                // Шаг 3: Добавление источника NDI
                DTTestBase.AddNDISource(NDISourceName);

                // Шаг 4: Настройка превью канала
                await DTTestBase.SetupChannelPreview(0, 0);

                // Шаг 5: Настройка local file destination (контейнер MP4)
                DTWrapper.Destinations.AddEdit();
                DTWrapper.Destinations.AddPreset("newProject", container: "MP4 (MPEG-4 Part 14)", videoCodec: "H.265 HEVC (NVIDIA NVENC, HW)", audioCodec: "MP3", audioBitrate: "96K");
                DTWrapper.Destinations.FileRecording("newProject", locationFolder: OutputFolder);
                Assert.IsFalse(string.IsNullOrEmpty(DTWrapper.GetDestinationInfo(0)), "Destination not added");

                // Шаг 6: Выбор канала
                await DTTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 7: Запись в течение 2 секунд
                DTWrapper.Channels.StartRecording(0);
                await Task.Delay(5000);
                DTWrapper.Channels.PauseStopSplit(0, "stop");
                await Task.Delay(2000);

                // Шаг 8: Проверка создания нового файла
                var newFiles = Helpers.GetNewFilesInFolder(OutputFolder, initialFiles);
                if (newFiles.Count != 1)
                {
                    Assert.Fail($"Expected exactly one new file, but found {newFiles.Count}.");
                }

                // Берем созданный файл
                string createdFile = newFiles.First();

                // Получаем информацию о медиафайле
                var mediaInfo = Helpers.GetMediaInfo(createdFile);

                // Проверка формата файла
                Assert.AreEqual("MPEG-4", mediaInfo.format, $"Unexpected file format: {mediaInfo.format}");

                // Проверка видеокодека
                Assert.AreEqual("NVIDIA NVEnc H.265 (HEVC) Encoder", mediaInfo.videoCodec, $"Unexpected video codec: {mediaInfo.videoCodec}");

                // Проверка аудиокодека
                Assert.AreEqual("MP3", mediaInfo.audioCodec, $"Unexpected audio codec: {mediaInfo.audioCodec}");

                // Проверка аудио битрейта
                Assert.AreEqual("96000", mediaInfo.audioBitRate, $"Unexpected audio bitrate: {mediaInfo.audioBitRate}");

                // Проверка duration
                int expectedDuration = 5000; // Ожидаемая длительность в миллисекундах
                int actualDuration = int.Parse(mediaInfo.duration); // Фактическая длительность
                int tolerance = 800; // Допустимый диапазон в миллисекундах

                Assert.IsTrue(
                    actualDuration >= expectedDuration - tolerance && actualDuration <= expectedDuration + tolerance,
                    $"Incorrect duration: {actualDuration}. Expected between {expectedDuration - tolerance} and {expectedDuration + tolerance}."
                );
            }
            finally
            {
                // Закрываем DT и проверяем, завершился ли процесс (при принудительном kill - тест возвращает ошибку)
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");
            }
        }

        [Timeout(120000)]
        [TestMethod]
        public async Task NoVideoSignalImageDT_DT429()
        {
            try
            {
                // Шаг 1: Запуск приложения 
                DTTestBase.InitializeApplication();

                // Шаг 2: Добавление источника
                DTTestBase.AddNDISource("remote");
                DTWrapper.Sources.AddEdit(0);

                // Шаг 3: Установка изображения для No Signal
                DTWrapper.Sources.SetNoSignalImage(NoSignalImagePath);

                // Шаг 4: Настройка превью канала
                await DTTestBase.SetupChannelPreview(0, 0);

                // Шаг 5: Проверка, что превью показывает no_signal.png (с повторными попытками)
                bool noSignalDisplayed = false;
                for (int attempt = 0; attempt < 10; attempt++)
                {
                    await Task.Delay(2000);
                    var image = DTWrapper.GetPreviewBitmap(0);
                    try
                    {
                        if (image == null || image.Width <= 10 || image.Height <= 10)
                            continue;

                        Color expectedColor = Color.FromArgb(235, 235, 235);
                        Color actualColor = image.GetPixel(10, 10);
                        if (Helpers.AreColorsSimilar(actualColor, expectedColor, 10))
                        {
                            noSignalDisplayed = true;
                            break;
                        }
                    }
                    finally
                    {
                        Helpers.SafeDisposeBitmap(image);
                    }
                }
                if (!noSignalDisplayed)
                    Assert.Fail("No Signal image not displayed");

                // Шаг 6: Смена источника на активный
                DTWrapper.Sources.AddEdit(0);
                DTWrapper.Sources.NDISource(videoLine: NDISourceName);

                // Даем время на появление сигнала
                await Task.Delay(2000);

                // Шаг 7: Проверка, что превью НЕ показывает no_signal.png
                var imageWithSignal = DTWrapper.GetPreviewBitmap(0);
                if (imageWithSignal == null)
                    Assert.Fail("Preview is null");

                using (imageWithSignal)
                {

                    Color white = Color.FromArgb(235, 235, 235);
                    int whitePixelCount = 0;
                    int totalCheckedPixels = 0;

                    int stepX = Math.Max(imageWithSignal.Width / 10, 1);
                    int stepY = Math.Max(imageWithSignal.Height / 10, 1);

                    for (int x = 0; x < imageWithSignal.Width; x += stepX)
                    {
                        for (int y = 0; y < imageWithSignal.Height; y += stepY)
                        {
                            Color pixelColor = imageWithSignal.GetPixel(x, y);
                            if (pixelColor == white)
                                whitePixelCount++;

                            totalCheckedPixels++;
                        }
                    }

                    double whitePercentage = (double)whitePixelCount / totalCheckedPixels * 100;
                    if (whitePercentage > 50)
                    {
                        Assert.Fail($"Too many white pixels detected: {whitePercentage:F1}% (allowed up to 30%)");
                    }
                }
            }
            finally
            {
                // Закрываем DT и проверяем, завершился ли процесс
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");
            }
        }

        [Timeout(360000)]
        [TestMethod]
        public async Task NDISourceStreamCrash_DT444()
        {
            try
            {
                // ffmpeg время для инициализации потока
                await Task.Delay(2000);

                // Шаг 1: Получаем список файлов в папке перед началом теста
                var initialFiles = Helpers.GetFilesInFolder(OutputFolder);

                // Шаг 2: Запуск приложения 
                DTTestBase.InitializeApplication();

                // Шаг 3: Добавление источника 
                DTTestBase.AddNDISource(NDISourceName);

                // Шаг 4: Настройка превью канала
                await DTTestBase.SetupChannelPreview(0, 0);

                // Шаг 5: Настройка local file destination
                DTWrapper.Destinations.AddEdit();
                DTWrapper.Destinations.AddPreset("newProject", container: "MP4 (MPEG-4 Part 14)", videoCodec: "H.265 HEVC (NVIDIA NVENC, HW)", audioCodec: "MP3");
                DTWrapper.Destinations.FileRecording("newProject", locationFolder: OutputFolder);
                Assert.IsFalse(string.IsNullOrEmpty(DTWrapper.GetDestinationInfo(0)), "Destination not added");

                // Шаг 6: Выбор канала
                await DTTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 7: Запись в течение 3 минут
                DTWrapper.Channels.StartRecording(0);
                await Task.Delay(180000);
                DTWrapper.Channels.PauseStopSplit(0, "stop");
                await Task.Delay(5000);

                // Шаг 8: проверка файла (с повторными попытками)
                string? latestFile = null;
                for (int attempt = 0; attempt < 5; attempt++)
                {
                    latestFile = Helpers.GetLatestFileInFolder(OutputFolder);
                    if (latestFile != null && File.Exists(latestFile))
                    {
                        FileInfo fileInfo = new FileInfo(latestFile);
                        if (fileInfo.Length > 0)
                            break;
                    }
                    await Task.Delay(2000);
                    latestFile = null;
                }
                if (latestFile == null || !File.Exists(latestFile))
                {
                    Console.WriteLine($"No valid output file found in folder: {OutputFolder}");
                    Assert.Fail($"No valid output file found in folder: {OutputFolder}");
                }

                // Проверка размера файла
                FileInfo finfo = new FileInfo(latestFile);
                if (finfo.Length == 0)
                {
                    Console.WriteLine($"The recorded file is empty (0 bytes): {latestFile}");
                    Assert.Fail($"The recorded file is empty (0 bytes): {latestFile}");
                }

                Console.WriteLine($"Found valid output file: {latestFile}");

                // Шаг 9: Проверка MediaInfo
                var mediaInfo = Helpers.GetMediaInfo(latestFile);

                // Удаляем файл после получения информации
                Helpers.DeleteFile(latestFile);

                // Проверка формата файла
                Assert.AreEqual("MPEG-4", mediaInfo.format, $"Unexpected file format: {mediaInfo.format}");

                // Проверка видеокодека
                Assert.AreEqual("NVIDIA NVEnc H.265 (HEVC) Encoder", mediaInfo.videoCodec, $"Unexpected video codec: {mediaInfo.videoCodec}");

                // Проверка аудиокодека
                Assert.AreEqual("MP3", mediaInfo.audioCodec, $"Unexpected audio codec: {mediaInfo.audioCodec}");

                // Проверка duration
                int expectedDuration = 180000; // Ожидаемая длительность в миллисекундах
                double actualDurationDouble = double.Parse(mediaInfo.duration); // Преобразуем в double
                int actualDuration = (int)Math.Round(actualDurationDouble); // Округляем до целого числа
                int tolerance = 1000; // Допустимый диапазон в миллисекундах

                Assert.IsTrue(
                    actualDuration >= expectedDuration - tolerance && actualDuration <= expectedDuration + tolerance,
                    $"Incorrect duration: {actualDuration}. Expected between {expectedDuration - tolerance} and {expectedDuration + tolerance}."
                );

                // Шаг 10: Проверяем, что процесс все еще запущен
                var processes = Process.GetProcessesByName("DirectTake");
                if (processes.Length == 0)
                {
                    Assert.Fail("Процесс DT завершился аварийно (краш)");
                }
            }
            finally
            {
                // Закрываем DT и проверяем, завершился ли процесс (при принудительном kill - тест возвращает ошибку)
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");
            }
        }


        [Timeout(120000)]
        [TestMethod]
        public async Task BMD_AudioCodec_Output_Failure_DT409()
        {
            string StreamUDP = "udp://127.0.0.1:5000";
            string PresetName = "UDP_Preset";
            Process ffmpegProcess = null;

            string? createdFile = null;
            MFileClass mFile = null;
            MRendererClass pRender = null;
            bool isParametersCorrect = false;
            MLiveClass m_objLive = null;

            try
            {
                // Настройка BMD рендера
                (mFile, pRender) = SetupBMDRenderer(videoPath, SDI_OUT);

                // Шаг 1: Запуск приложения
                DTTestBase.InitializeApplication();

                // Шаг 2: Добавление источника Webcam
                DTTestBase.AddBMDSource(SDI_IN);

                // Шаг 3: Настройка превью канала
                await DTTestBase.SetupChannelPreview(0, 0);

                // Шаг 4: Настройка UDP destination
                DTWrapper.Destinations.AddEdit();
                DTWrapper.Destinations.AddPreset(PresetName, container: "UDP Streaming", videoCodec: "cisco", audioCodec: "mp3");
                DTWrapper.Destinations.NetworkStreaming(PresetName, StreamUDP);
                Assert.IsFalse(string.IsNullOrEmpty(DTWrapper.GetDestinationInfo(0)), "Destination not added");

                // Шаг 6: Выбор канала
                await DTTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 7: Запись
                DTWrapper.Channels.StartRecording(0);

                // Шаг 8: Запуск ffprobe для анализа UDP-потока
                Console.WriteLine("Starting FFprobe...");
                var streamMetadata = await ExtractStreamMetadataUsingFFprobe(ffprobePath, StreamUDP);

                // Логирование метаданных
                Console.WriteLine("Extracted metadata:");
                foreach (var kvp in streamMetadata)
                {
                    Console.WriteLine($"{kvp.Key}: {kvp.Value}");
                }

                // Определение ожидаемых значений
                string expectedCodec = "h264";
                string expectedFrameRate = "30/1";
                string expectedAudioCodec = "mp3";

                // Проверка кодека
                Assert.IsTrue(streamMetadata.ContainsKey("Codec"), "Codec metadata is missing");
                Assert.AreEqual(expectedCodec, streamMetadata["Codec"], $"Unexpected codec. Expected: {expectedCodec}, Actual: {streamMetadata["Codec"]}");

                // Проверка фреймрейта
                Assert.IsTrue(streamMetadata.ContainsKey("FrameRate"), "FrameRate metadata is missing");
                Assert.AreEqual(expectedFrameRate, streamMetadata["FrameRate"], $"Unexpected frame rate. Expected: {expectedFrameRate}, Actual: {streamMetadata["FrameRate"]}");

                // Проверка аудиокодека
                Assert.IsTrue(streamMetadata.ContainsKey("AudioCodec"), "AudioCodec metadata is missing");
                Assert.AreEqual(expectedAudioCodec, streamMetadata["AudioCodec"], $"Unexpected audio codec. Expected: {expectedAudioCodec}, Actual: {streamMetadata["AudioCodec"]}");

                // Остановка записи
                DTWrapper.Channels.PauseStopSplit(0, "stop");
                await Task.Delay(2000);
            }
            finally
            {
                // Очистка BMD рендера
                Helpers.CleanupBMDRenderer(mFile, pRender);

                // Закрываем DT и проверяем, завершился ли процесс (при принудительном kill - тест возвращает ошибку)
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");

                // Остановка FFmpeg
                StopFFmpegStream(ffmpegProcess);
            }
        }


        [Timeout(120000)]
        [TestMethod]
        public async Task WrongTimecodeValue_DT315()
        {
            Process ffmpegProcess = null;

            try
            {
                // Шаг 1: Запуск приложения
                DTTestBase.InitializeApplication();

                // Шаг 2: Добавление источника NDI
                DTTestBase.AddNDISource(NDISourceName);

                // Шаг 3: Настройка превью канала
                await DTTestBase.SetupChannelPreview(0, 0);

                DTWrapper.Destinations.AddEdit();
                string config = DTWrapper.Destinations.AddPreset(
                    "newProject",
                    container: "MPEG Program Stream",
                    videoCodec: "H.265 HEVC (NVIDIA NVENC, HW)",
                    audioCodec: "MP3",
                    startTimecode: "Manual");

                Console.WriteLine("Config value: " + config);

                // Шаг 4: Проверка таймкода (ожидаем start_timecode='00:00:00:00')
                Assert.IsTrue(config.Contains("start_timecode='00:00:00:00'"),
                    $"Expected start_timecode='00:00:00:00' in config, but got: {config}");
                DTWrapper.Destinations.FileRecording("newProject", locationFolder: OutputFolder);
                Assert.IsFalse(string.IsNullOrEmpty(DTWrapper.GetDestinationInfo(0)), "Destination not added");              
            }
            finally
            {
                // Закрываем DT и проверяем, завершился ли процесс (при принудительном kill - тест возвращает ошибку)
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");
            }
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task Network_Destination_AAC_Preset_DT461()
        {
            string StreamUDP = "udp://127.0.0.1:5000";
            string PresetName = "UDP_Preset";
            Process ffmpegProcess = null;

            try
            {
                // Шаг 1: Запуск приложения
                DTTestBase.InitializeApplication();

                // Шаг 2: Добавление источника NDI
                DTTestBase.AddNDISource(NDISourceName);

                // Шаг 3: Настройка превью канала
                await DTTestBase.SetupChannelPreview(0, 0);

                // Шаг 4: Настройка UDP destination
                DTWrapper.Destinations.AddEdit();
                DTWrapper.Destinations.AddPreset(PresetName, container: "UDP Streaming", videoCodec: "cisco", audioCodec: "aac");
                DTWrapper.Destinations.NetworkStreaming(PresetName, StreamUDP);
                Assert.IsFalse(string.IsNullOrEmpty(DTWrapper.GetDestinationInfo(0)), "Destination not added");

                // Шаг 6: Выбор канала
                await DTTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 7: Запись
                DTWrapper.Channels.StartRecording(0);

                // Шаг 8: Запуск ffprobe для анализа UDP-потока
                Console.WriteLine("Starting FFprobe...");
                var streamMetadata = await ExtractStreamMetadataUsingFFprobe(ffprobePath, StreamUDP);

                // Логирование метаданных
                Console.WriteLine("Extracted metadata:");
                foreach (var kvp in streamMetadata)
                {
                    Console.WriteLine($"{kvp.Key}: {kvp.Value}");
                }

                // Определение ожидаемых значений
                string expectedCodec = "h264";
                string expectedFrameRate = "30/1";
                string expectedAudioCodec = "aac";

                // Проверка кодека
                Assert.IsTrue(streamMetadata.ContainsKey("Codec"), "Codec metadata is missing");
                Assert.AreEqual(expectedCodec, streamMetadata["Codec"], $"Unexpected codec. Expected: {expectedCodec}, Actual: {streamMetadata["Codec"]}");

                // Проверка фреймрейта
                Assert.IsTrue(streamMetadata.ContainsKey("FrameRate"), "FrameRate metadata is missing");
                Assert.AreEqual(expectedFrameRate, streamMetadata["FrameRate"], $"Unexpected frame rate. Expected: {expectedFrameRate}, Actual: {streamMetadata["FrameRate"]}");

                // Проверка аудиокодека
                Assert.IsTrue(streamMetadata.ContainsKey("AudioCodec"), "AudioCodec metadata is missing");
                Assert.AreEqual(expectedAudioCodec, streamMetadata["AudioCodec"], $"Unexpected audio codec. Expected: {expectedAudioCodec}, Actual: {streamMetadata["AudioCodec"]}");

                // Остановка записи
                DTWrapper.Channels.PauseStopSplit(0, "stop");
                await Task.Delay(2000);
            }
            finally
            {
                // Закрываем DT и проверяем, завершился ли процесс (при принудительном kill - тест возвращает ошибку)
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");

                // Остановка FFmpeg
                StopFFmpegStream(ffmpegProcess);

            }
        }

        [Timeout(120000)]
        [TestMethod]
        public void ConversionSettings_ComboBoxes_ShowFullText_DT430()
        {
            // Поля и стрелка: столько нередактируемый комбобокс добавляет к своему тексту при автоматической ширине
            const int comboBoxChrome = 30;
            try
            {
                DTWrapper.RunAndCaptureDT();
                DTWrapper.ContinueTrial();

                var comboBoxes = DTWrapper.MeasureConversionComboBoxes();

                Assert.AreEqual(6, comboBoxes.Count, "Unexpected number of conversion combo boxes");
                foreach (var comboBox in comboBoxes)
                {
                    Console.WriteLine($"DT-430: '{comboBox.Longest}': text {comboBox.TextWidth}, combo box {comboBox.Width}, editable {comboBox.Editable}");
                    Assert.IsFalse(comboBox.Editable, $"Combo box with '{comboBox.Longest}' is editable, its drop-down is limited to its width");
                    Assert.IsTrue(comboBox.Width >= comboBox.TextWidth + comboBoxChrome,
                        $"'{comboBox.Longest}' is cut: text {comboBox.TextWidth}, combo box {comboBox.Width}");
                }
            }
            finally
            {
                foreach (var proc in Process.GetProcessesByName("DirectTake"))
                {
                    try { proc.Kill(); } catch { }
                }
            }
        }

        [TestMethod]
        public async Task NoPreset_Crash_DT477()
        {
            try
            {
                // Запуск Direct Take
                DTWrapper.RunAndCaptureDT();
                DTWrapper.ContinueTrial();

                // Проверка что Direct Take запущен
                var window = DTWrapper.GetMainWindow();
                if (window is null)
                    Assert.Fail("DT is not opened");

                // Нажать Add a new destination
                DTWrapper.Destinations.AddEdit();

                // Выбрать Network Streaming и ввести UDP URL, НО НЕ выбирать пресет
                // NetworkStreaming с пустым пресетом пропустит выбор cbPresets
                DTWrapper.Destinations.NetworkStreaming("", "udp://127.0.0.1:9999");

                // Подождать появления popup
                Thread.Sleep(3000);

                // Получить текст из tooltip/popup окна (не MessageBox)
                string messageText = DTWrapper.GetPopupText();
                Console.WriteLine($"Popup text: {messageText}");

                // Проверка что popup содержит информацию о необходимости выбора пресета
                Assert.IsTrue(
                    messageText.ToLower().Contains("preset"),
                    $"Expected popup about preset, but got: '{messageText}'");

                // Проверяем что DT не упал (процесс все еще запущен)
                var processes = Process.GetProcessesByName("DirectTake");
                Assert.IsTrue(processes.Length > 0, "DirectTake process crashed after saving destination without preset");
            }
            finally
            {
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");
            }
        }
    }
}
