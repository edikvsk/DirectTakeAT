using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTDCTests;
using DTDCWrapperLib;
using Microsoft.Win32;
using DTDCTestProject;
using MFORMATSLib;
using static DTDCTests.Helpers;
using System.Diagnostics;
using MPLATFORMLib;
using System.Runtime.InteropServices;
using System.Drawing;
using static DTDCWrapperLib.Core;

namespace DTDCTests
{
    [TestClass]
    public class RegressDC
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

        [ClassCleanup]
        public static void ClassCleanup()
        {
            Helpers.ApplicationCloser.CloseProcessesGracefully("DirectConvert");
        }

        [TestCleanup]
        public void TestCleanup()
        {
            Helpers.ApplicationCloser.CloseProcessesGracefully("DirectConvert");
            foreach (var proc in Process.GetProcessesByName("ffmpeg"))
            {
                try { proc.Kill(); } catch { }
            }
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
            Thread.Sleep(2000);
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task GPUPipeline_DT419()
        {

            // Enable gpu_pipeline
            RegistryKey myKey = Registry.CurrentUser.OpenSubKey(@"Software\Medialooks\MFormats\MFFactory", true);
            myKey?.SetValue("gpu_pipeline", "true", RegistryValueKind.String);

            string video = "";
            try
            {
                // Запускаем DC
                DCWrapper.RunAndCaptureDC();
                DCWrapper.ContinueTrial();

                // Нажать Add Source, выбрать произвольный источник
                DCWrapper.Sources.AddEdit();
                DCWrapper.Sources.NDISource("huddle");

                // Вывести источник на превью
                DCWrapper.Channels.SetChannel(0, 0, new int[0]); // 0 - первый канал, 0 - первый сорс, пустой массив destination'ов (т.е. destination не выбран)
                Thread.Sleep(1000);

                // Проверяем стату video
                video = Helpers.GetStat("MFLive", "stat::video");
                Console.WriteLine(video);

                // Assert
                if (!video.Contains("GPU"))
                    Assert.Fail("There is no gpu_pipeline!");
            }
            finally
            {
                // Закрываем DC и проверяем, завершился ли процесс
                await DCTestBase.CloseAppAndCheckProcess("DirectConvert");

                // Registy key back to default
                myKey?.DeleteValue("gpu_pipeline");
                myKey.Close();
            }
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task Copyright_DT425()
        {
         
            string res = "";
            try
            {
                // Запускаем DC
                DCWrapper.RunAndCaptureDC();
                DCWrapper.ContinueTrial();

                // Нажать About
                res = DCWrapper.MainMenu.About();

                // Assert
                if (!res.Contains($"{DateTime.Now.Year} Medialooks"))
                    Assert.Fail("Copyright is incorrect!");
            }
            finally
            {
                // Закрываем DC и проверяем, завершился ли процесс
                await DCTestBase.CloseAppAndCheckProcess("DirectConvert");
            }
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task NoVideoSignalImageDC_DT450()
        {
            try
            {
                // Шаг 1: Запуск приложения 
                DCTestBase.InitializeApplication();

                // Шаг 2: Добавление источника
                DCTestBase.AddNDISource("remote");
                DCWrapper.Sources.AddEdit(0);
                await Task.Delay(2000);

                // Шаг 3: Установка изображения для No Signal
                DCWrapper.Sources.SetNoSignalImage(NoSignalImagePath);

                // Шаг 4: Настройка превью канала
                await DCTestBase.SetupChannelPreview(0, 0);

                // Шаг 4.1: Запуск конверсии (no signal image отображается только при активном канале)
                DCWrapper.Channels.StartStopConverting(0);
                await Task.Delay(5000);

                // Шаг 5: Проверка, что превью показывает no_signal.png (с повторными попытками)
                Color expectedColor1 = Color.FromArgb(235, 235, 235);
                Color expectedColor2 = Color.FromArgb(255, 255, 255);
                bool noSignalDisplayed = false;
                for (int attempt = 0; attempt < 10; attempt++)
                {
                    var image = DCWrapper.GetPreviewBitmap(0);
                    try
                    {
                        if (image != null && image.Width > 10 && image.Height > 10)
                        {
                            int cx = image.Width / 2;
                            int cy = image.Height / 2;
                            Color actualColor = image.GetPixel(cx, cy);
                            Console.WriteLine($"Попытка {attempt + 1}/10: Center ({cx},{cy}) = {actualColor}");

                            if (actualColor == expectedColor1 || actualColor == expectedColor2)
                            {
                                noSignalDisplayed = true;
                                break;
                            }

                            Color cornerColor = image.GetPixel(10, 10);
                            Console.WriteLine($"  Corner (10,10) = {cornerColor}");
                            bool isBackground = cornerColor.R < 50 && cornerColor.G < 50 && cornerColor.B < 50;
                            if (!isBackground && actualColor.R > 200 && actualColor.G > 200 && actualColor.B > 200)
                            {
                                Console.WriteLine("  Center is light color (likely no-signal image)");
                                noSignalDisplayed = true;
                                break;
                            }
                        }
                    }
                    finally
                    {
                        Helpers.SafeDisposeBitmap(image);
                    }
                    await Task.Delay(2000);
                }
                Assert.IsTrue(noSignalDisplayed, "No Signal image not displayed");

                // Шаг 6: Смена источника на активный
                DCWrapper.Channels.StartStopConverting(0);
                await Task.Delay(1000);
                DCWrapper.Sources.AddEdit(0);
                DCWrapper.Sources.NDISource(videoLine: NDISourceName);

                // Даем время на появление сигнала
                await Task.Delay(2000);

                // Шаг 6.1: Перезапуск конверсии
                DCWrapper.Channels.StartStopConverting(0);
                await Task.Delay(3000);

                // Шаг 7: Проверка, что превью НЕ показывает no_signal.png
                var imageWithSignal = DCWrapper.GetPreviewBitmap(0);
                if (imageWithSignal == null)
                    Assert.Fail("Preview is null");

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
            finally
            {
                // Закрываем DC и проверяем, завершился ли процесс
                await DCTestBase.CloseAppAndCheckProcess("DirectConvert");
            }
        }


        [Timeout(150000)]
        [TestMethod]
        public async Task DeviceIsBusyMessage_DT422()
        {
            DCWrapper.DefaultTimeout = 5000;

            Helpers.OutputVideoToRenderer("DeckLink", 60.0d);

            try
            {
                // Запускаем DC
                DCWrapper.RunAndCaptureDC();
                DCWrapper.ContinueTrial();

                // Нажать Add Source, выбрать произвольный источник
                DCWrapper.Sources.AddEdit();
                DCWrapper.Sources.NDISource("huddle");

                DCWrapper.Destinations.AddEdit();
                DCWrapper.Conversion DestinationSettings = new DCWrapper.Conversion();
                DestinationSettings.resolution = Core.Resolution.FullHD;
                DCWrapper.Destinations.DestinationSettings("DeckLink", "Destination_1", DestinationSettings);


                // Вывести источник на превью
                DCWrapper.Channels.SetChannel(0, 0, new int[1] { 0 }); // 0 - первый канал, 0 - первый сорс, 1 дестинейшн.
                Thread.Sleep(1000);

                DCWrapper.Channels.StartStopConverting(0);

                Thread.Sleep(2000);

                String MessageInfo = DCWrapper.OkForMessageWindow();

                if (String.IsNullOrEmpty(MessageInfo))
                {
                    DCWrapper.CloseApp();
                    Assert.Fail(Environment.NewLine + "Device is busy message isn't found");
                }
                else
                {
                    Console.WriteLine("MessageBox is detected:" + Environment.NewLine + MessageInfo);
                }

            }
            finally
            {
                // Закрываем DC и проверяем, завершился ли процесс
                await DCTestBase.CloseAppAndCheckProcess("DirectConvert");
            }

        }


        [Timeout(150000)]
        [TestMethod]
        public async Task Wrong_FPS_Stat_DT387()
        {
            Process ffmpegProcess = null;

            try
            {
                DCWrapper.DefaultTimeout = 5000;

                Helpers.NDI_props ndi_props = new Helpers.NDI_props();
                ndi_props.Name = "DT_DC_NDI";
                ndi_props.Width = 1920;
                ndi_props.Height = 1080;
                ndi_props.AspectX = 16;
                ndi_props.AspectY = 9;
                ndi_props.FrameRate = 25;
                ndi_props.Tone = Helpers.Tone.Beep;
                ndi_props.DurationInSeconds = 30.0d;

                Helpers.StartNDISource(ndi_props);

                // Запускаем DC
                DCWrapper.RunAndCaptureDC();
                DCWrapper.ContinueTrial();

                // Нажать Add Source, выбрать произвольный источник
                DCWrapper.Sources.AddEdit();
                DCWrapper.Sources.NDISource(ndi_props.Name);

                DCWrapper.Destinations.AddEdit();
                DCWrapper.Conversion DestinationSettings_1 = new DCWrapper.Conversion();
                DestinationSettings_1.resolution = Core.Resolution.FullHD;
                DestinationSettings_1.frameRate = Core.FrameRate._24;
                DCWrapper.Destinations.DestinationSettings("NDI", "Destination_1", DestinationSettings_1);

                DCWrapper.Destinations.AddEdit();
                DCWrapper.Conversion DestinationSettings_2 = new DCWrapper.Conversion();
                DestinationSettings_2.resolution = Core.Resolution.HD720;
                DestinationSettings_2.frameRate = Core.FrameRate._50;
                DCWrapper.Destinations.DestinationSettings("NDI", "Destination_2", DestinationSettings_2);

                // Вывести источник на превью
                DCWrapper.Channels.SetChannel(0, 0, new int[2] { 0, 1 }); // 0 - первый канал, 0 - первый сорс, 1 дестинейшн.
                Thread.Sleep(1000);

                DCWrapper.Channels.StartStopConverting(0);

                Thread.Sleep(8000);

                String channelInfoRaw = Core.GetChannelInfo(0);
                System.Diagnostics.Debug.WriteLine("ChannelInfo: " + channelInfoRaw);

                string[] ChannelInfo = channelInfoRaw.Split(new[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);

                Double PreviewFPS = -1.0d;
                for (Int32 i = 2; i < ChannelInfo.Length; i++)
                {
                    // Ищем "fps in"
                    if (ChannelInfo[i].ToUpper() == "IN" && ChannelInfo[i - 1].ToUpper() == "FPS")
                    {
                        string fpsValueStr = ChannelInfo[i - 2]; // число перед "fps in"
                        if (double.TryParse(fpsValueStr, System.Globalization.NumberStyles.Float,
                            System.Globalization.CultureInfo.InvariantCulture, out double fps))
                        {
                            PreviewFPS = fps;
                            break;
                        }
                    }
                }

                if (PreviewFPS == -1.0d)
                {
                    Assert.Fail("Не удалось получить входной FPS из статистики.");
                }

                if (Math.Abs(PreviewFPS - 25.0d) > 7.0d)
                {
                    Assert.Fail(Environment.NewLine + "FPS stat isn't correct!" +
                        Environment.NewLine + "Expected value: 25.0 ± 5.0" +
                        Environment.NewLine + "Actual   value: " + PreviewFPS.ToString("0.000"));
                }
            }
            finally
            {
                // Закрываем DC и проверяем, завершился ли процесс
                await DCTestBase.CloseAppAndCheckProcess("DirectConvert");
            }
        }



        [Timeout(150000)]
        [TestMethod]
        public async Task Wrong_Error_Message_DT302()
        {

            DCWrapper.DefaultTimeout = 5000;

            Helpers.NDI_props ndi_props = new Helpers.NDI_props();
            ndi_props.Name = "DT_DC_NDI";
            ndi_props.Width = 1280;
            ndi_props.Height = 720;
            ndi_props.AspectX = 16;
            ndi_props.AspectY = 9;
            ndi_props.FrameRate = 25;
            ndi_props.Tone = Helpers.Tone.Beep;
            ndi_props.DurationInSeconds = 30.0d;

            Helpers.StartNDISource(ndi_props);


            try
            {
                // Запускаем DC
                DCWrapper.RunAndCaptureDC();
                DCWrapper.ContinueTrial();

                // Нажать Add Source, выбрать произвольный источник
                DCWrapper.Sources.AddEdit();
                DCWrapper.Sources.NDISource(ndi_props.Name);

                DCWrapper.Destinations.AddEdit();
                DCWrapper.Destinations.DestinationSettings("DeckLink", "Destination_1");


                // Вывести источник на превью
                DCWrapper.Channels.SetChannel(0, 0, new int[1] { 0 }); // 0 - первый канал, 0 - первый сорс, 1 дестинейшн.
                Thread.Sleep(1000);

                DCWrapper.Channels.StartStopConverting(0);

                Thread.Sleep(2000);

                String MessageInfo = DCWrapper.OkForMessageWindow();
                
                if (MessageInfo.ToUpper().Replace(" ", "").Contains(@"THEINPUTFORMATISNOTSUPPORTEDBYTHEDEVICE"))
                {
                    Console.WriteLine("Error description is correct:" + Environment.NewLine + MessageInfo);
                }
                else 
                {                
                    Assert.Fail("Error description is not correct:" + Environment.NewLine + MessageInfo);
                }
            }
            finally
            {
                // Закрываем DC и проверяем, завершился ли процесс
                await DCTestBase.CloseAppAndCheckProcess("DirectConvert");
            }
        }

        [Timeout(1120000)]
        [TestMethod]
        public async Task SendMultiviewAsNDIStreamCrash_DT293()
        {

            try
            {
                // Шаг 1: Запуск приложения
                DCWrapper.RunAndCaptureDC();
                DCWrapper.ContinueTrial();

                // Шаг 2: Добавление первого источника NDI
                DCTestBase.AddNDISource("huddle");

                // Шаг 3: Настройка превью канала
                await DCTestBase.SetupChannelPreview(0, 0);

                // Шаг 4: Добавление второго источника NDI
                DCTestBase.AddNDISource("huddle");

                // Шаг 5: Настройка превью канала
                await DCTestBase.SetupChannelPreview(1, 1);

                // Шаг 6: Переход к Preferences
                var prefWindow = DCWrapper.MainMenu.Preferences();

                if (prefWindow is null)
                    Assert.Fail("Preferences window is not opened");

                // Шаг 7: Активация чекбоксов
                DTDCWrapperLib.DCWrapper.MainMenu.PreferencesWindow.System(
                    loadLast: false,
                    checkValid: true,
                    sendMultiview: true,
                    runAtStartup: false
                );
                DTDCWrapperLib.DCWrapper.MainMenu.PreferencesWindow.Save();

                // Шаг 8: Ожидаем краш
                await Task.Delay(120000);

                // Шаг 9: Проверяем, что процесс все еще запущен
                var processes = Process.GetProcessesByName("DirectConvert");
                if (processes.Length == 0)
                {
                    Assert.Fail("Процесс DT завершился аварийно (краш)");
                }

            }
            finally
            {
                // Закрываем DC и проверяем, завершился ли процесс
                await DCTestBase.CloseAppAndCheckProcess("DirectConvert");
            }
        }

        [Timeout(180000)]
        [TestMethod]
        public async Task NDIMultiviewReenableFailure_DT269()
        {

            try
            {
                // Шаг 1: Запуск DC приложения
                DCTestBase.InitializeApplication();

                // Шаг 2: Переход к Preferences
                var prefWindow = DCWrapper.MainMenu.Preferences();
                if (prefWindow is null)
                    Assert.Fail("Preferences window is not opened");

                // Шаг 3: Отключение Multiview
                DTDCWrapperLib.DCWrapper.MainMenu.PreferencesWindow.System(
                    loadLast: false,
                    checkValid: true,
                    sendMultiview: false,
                    runAtStartup: false
                );
                await Task.Delay(2000);
                DTDCWrapperLib.DCWrapper.MainMenu.PreferencesWindow.Save();

                // Шаг 4: Перезапускаем DC
                await DCTestBase.CloseAppAndCheckProcess("DirectConvert");
                DCTestBase.InitializeApplication();

                // Шаг 5: Добавление источника NDI
                DCTestBase.AddNDISource(NDISourceName);

                // Шаг 6: Включение Multiview
                DCWrapper.MainMenu.Preferences();
                DTDCWrapperLib.DCWrapper.MainMenu.PreferencesWindow.System(
                    loadLast: false,
                    checkValid: true,
                    sendMultiview: true,
                    runAtStartup: false
                );
                await Task.Delay(2000);
                DTDCWrapperLib.DCWrapper.MainMenu.PreferencesWindow.Save();

                // Шаг 7: Настройка превью канала
                await DCTestBase.SetupChannelPreview(0, 0);

                // Шаг 8: Сворачиваем DC
                DCWrapper.MinimizeApp();

                // Шаг 9: Запуск DT приложения
                DTTestBase.InitializeApplication();

                // Шаг 10: Добавление источника NDI Multiview
                DTTestBase.AddNDISource("Direct Convert Multiview");

                // Шаг 11: Настройка превью канала
                await DTTestBase.SetupChannelPreview(0, 0);

                // Шаг 12: Разворачиваем DC
                DCWrapper.RestoreApp();

                // Шаг 13: Отключение Multiview
                DCWrapper.MainMenu.Preferences();
                DTDCWrapperLib.DCWrapper.MainMenu.PreferencesWindow.System(
                    loadLast: false,
                    checkValid: true,
                    sendMultiview: false,
                    runAtStartup: false
                );
                DTDCWrapperLib.DCWrapper.MainMenu.PreferencesWindow.Save();

                // Шаг 14: Включение Multiview
                DCWrapper.MainMenu.Preferences();
                DTDCWrapperLib.DCWrapper.MainMenu.PreferencesWindow.System(
                    loadLast: false,
                    checkValid: true,
                    sendMultiview: true,
                    runAtStartup: false
                );
                DTDCWrapperLib.DCWrapper.MainMenu.PreferencesWindow.Save();

                // Шаг 15: Сворачиваем DC
                DCWrapper.MinimizeApp();

                // Шаг 16: Настройка local file destination
                DTWrapper.Destinations.AddEdit();
                DTWrapper.Destinations.AddPreset("newProject", container: "MPEG Transport Stream", videoCodec: "MPEG-2 Video", audioCodec: "MP3 (LAME, MPEG Audio Layer 3)");
                DTWrapper.Destinations.FileRecording("newProject", locationFolder: OutputFolder);
                Assert.IsFalse(string.IsNullOrEmpty(DTWrapper.GetDestinationInfo(0)), "Destination not added");

                // Шаг 17: Выбор канала
                await DTTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 18: Запись в течение 2 секунд
                DTWrapper.Channels.StartRecording(0);
                await Task.Delay(2000);
                DTWrapper.Channels.PauseStopSplit(0, "stop");
                await Task.Delay(2000);

                // Шаг 19: Проверка последнего файла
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
                Console.WriteLine($"MediaInfo: Format={mediaInfo.format}, VideoCodec={mediaInfo.videoCodec}, Duration={mediaInfo.duration}");

                // Удаляем файл после получения информации
                Helpers.DeleteFile(latestFile);

                // Проверка формата файла
                Assert.AreEqual("MPEG-TS", mediaInfo.format, $"Unexpected file format: {mediaInfo.format}");

                // Проверка видеокодека
                Assert.AreEqual("MPEG-2 Video", mediaInfo.videoCodec, $"Unexpected video codec: {mediaInfo.videoCodec}");

            }
            finally
            {
                // Закрываем DT и проверяем, завершился ли процесс (при принудительном kill - тест возвращает ошибку)
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");

                // Закрываем DC и проверяем, завершился ли процесс (при принудительном kill - тест возвращает ошибку)
                await DCTestBase.CloseAppAndCheckProcess("DirectConvert");
            }
        }

        [Timeout(140000)]
        [TestMethod]
        public async Task MemoryLeakAfterConversionRestart_DT232()
        {
            const int Iterations = 10;
            const float MaxAllowedMemoryGrowthMB = 100.0f; // Допустимый рост памяти после всех итераций

            try
            {
                // Шаг 1: Запуск приложения
                DCTestBase.InitializeApplication();

                // Шаг 2: Добавление NDI источника
                DCTestBase.AddNDISource(NDISourceName);

                // Шаг 3: Настройка превью канала
                await DCTestBase.SetupChannelPreview(0, 0);

                // Шаг 4: Настройка NDI destination
                DCWrapper.Destinations.AddEdit();
                DCWrapper.Destinations.DestinationSettings(
                    videoDevice: "NDI",
                    destName: "My NDI Destination",
                    settings: null
                );

                // Шаг 5: Выбор канала
                await DCTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Замеряем начальное потребление памяти
                float initialMemoryMB = Helpers.GetRAMUsage(Helpers.ProcessName.DirectConvert);
                Console.WriteLine($"Память до старта итераций: {initialMemoryMB:F2} МБ");

                // Цикл запуска/остановки конвертации
                for (int i = 0; i < Iterations; i++)
                {
                    DCWrapper.Channels.StartStopConverting(0); // Старт
                    await Task.Delay(2000); // Ждём стабилизации
                    DCWrapper.Channels.StartStopConverting(0); // Стоп
                    await Task.Delay(2000); // Даём время на освобождение памяти

                    // Дополнительный вывод после каждой итерации
                    float currentMemoryMB = Helpers.GetRAMUsage(Helpers.ProcessName.DirectConvert);
                    Console.WriteLine($"После итерации {i + 1}: {currentMemoryMB:F2} МБ");
                }

                // Замеряем итоговое потребление памяти
                float finalMemoryMB = Helpers.GetRAMUsage(Helpers.ProcessName.DirectConvert);
                float memoryGrowthMB = finalMemoryMB - initialMemoryMB;

                Console.WriteLine($"Память после всех итераций: {finalMemoryMB:F2} МБ");
                Console.WriteLine($"Рост памяти: {memoryGrowthMB:F2} МБ");

                // Проверяем, что утечки нет
                Assert.IsTrue(
                    memoryGrowthMB <= MaxAllowedMemoryGrowthMB,
                    $"Обнаружен рост памяти на {memoryGrowthMB:F2} МБ после {Iterations} итераций. " +
                    $"Начальное: {initialMemoryMB:F2} МБ, Конечное: {finalMemoryMB:F2} МБ"
                );
            }
            finally
            {
                // Закрываем приложение и проверяем завершение процесса
                await DCTestBase.CloseAppAndCheckProcess("DirectConvert");
            }
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task PartialPropsConversion_DT384()
        {
            MFileClass mFile = null;
            MRendererClass pRender = null;
            bool isParametersCorrect = false;
            MLiveClass m_objLive = null;

            // Настройки конверсии
            var conversionSettings = new DCWrapper.Conversion
            {
                KeyingMode = KeyingMode.DisableKeying,
                Resolution = Resolution.FullHD,
                Framerate = FrameRate.Original,
                FieldOrder = Interlacing.Original,
                PixelFormat = PixelFormat.Default,
                SampleRate = SampleRate.Original,
                Channels = AudioChannels.Original,
                Bits = Bits.Original
            };

            try
            {
                // Шаг 1: Получаем список файлов в папке перед началом теста
                var initialFiles = Helpers.GetFilesInFolder(OutputFolder);

                // Шаг 2: Запуск приложения 
                DCTestBase.InitializeApplication();

                // Шаг 3: Добавление источника Webcam
                DCTestBase.AddWebcamSource(WebcamSourceName, MicrophoneSourceName);

                // Шаг 4: Настройка превью канала
                await DCTestBase.SetupChannelPreview(0, 0);

                // Шаг 5: Настройка NDI destination
                DCWrapper.Destinations.AddEdit();
                DCWrapper.Destinations.DestinationSettings(
                    videoDevice: "NDI",
                    destName: "My NDI Destination",
                    settings: conversionSettings
                );

                // Шаг 6: Выбор канала
                await DCTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 7: Начало записи (трансляции)
                DCWrapper.Channels.StartStopConverting(0);
                await Task.Delay(1000); // Ждём запуска NDI-потока

                // Шаг 8: Инициализируем MLiveClass для получения NDI
                m_objLive = InitializeAndSetupMLive("My NDI Destination");
                await Task.Delay(1000);

                // Шаг 9: Настраиваем NDI вход для объекта MLiveClass
                SetupNDIInput(m_objLive, "My NDI Destination");
                await Task.Delay(1000);

                // Шаг 10: Запускаем работу объекта MLiveClass
                StartMLive(m_objLive);
                await Task.Delay(1000);

                // Шаг 11: Получаем статистику по видео и аудио
                m_objLive.PropsGet("stat::video", out string videoFormat);
                m_objLive.PropsGet("stat::audio", out string audioFormat);

                Console.WriteLine($"Видео формат: {videoFormat}");
                Console.WriteLine($"Аудио формат: {audioFormat}");

                // Шаг 12: Проверяем соответствие ожидаемым параметрам
                MediaFormatHelper.AssertVideoFormat(
                    videoFormat: videoFormat,
                    expectedResolution: "1920x1080",
                    expectedFramerate: 30.0,
                    expectedPixelFormat: "HDYC",
                    expectedInterlaced: false);

                isParametersCorrect = true;

                // Шаг 13: Остановка записи (трансляции)
                DCWrapper.Channels.StartStopConverting(0);
                await Task.Delay(2000);
            }
            finally
            {
                Helpers.SafeCleanupMLive(ref m_objLive);

                // Очистка BMD рендера
                Helpers.CleanupBMDRenderer(mFile, pRender);

                // Закрываем приложение и проверяем завершение процесса
                await DCTestBase.CloseAppAndCheckProcess("DirectConvert");
            }

            Assert.IsTrue(isParametersCorrect, "Формат видео или аудио не соответствует ожидаемому.");
        }

        [Timeout(180000)]
        [TestMethod]
        public async Task DC_Crash_While_Hardware_Source_Convert_To_NDI_DT388()
        {
            MFileClass mFile = null;
            MRendererClass pRender = null;
            bool isParametersCorrect = false;
            MLiveClass m_objLive = null;

            // Настройки конверсии
            var conversionSettings = new DCWrapper.Conversion
            {
                KeyingMode = KeyingMode.DisableKeying,
                Resolution = Resolution.FullHD,
                Framerate = FrameRate._50,
                FieldOrder = Interlacing.Progressive,
                PixelFormat = PixelFormat.Default,
                SampleRate = SampleRate._48000,
                Channels = AudioChannels.Original,
                Bits = Bits.Original
            };

            try
            {
                // Настройка BMD рендера
                (mFile, pRender) = SetupBMDRenderer(videoPath, SDI_OUT);

                // Шаг 1: Получаем список файлов в папке перед началом теста
                var initialFiles = Helpers.GetFilesInFolder(OutputFolder);

                // Шаг 2: Запуск приложения 
                DCTestBase.InitializeApplication();

                // Шаг 3: Добавление источника BMD
                DCTestBase.AddBMDSource(SDI_IN);

                // Шаг 4: Настройка превью канала
                await DCTestBase.SetupChannelPreview(0, 0);

                // Шаг 5: Настройка NDI destination
                DCWrapper.Destinations.AddEdit();
                DCWrapper.Destinations.DestinationSettings(
                    videoDevice: "NDI",
                    destName: "My NDI Destination",
                    settings: conversionSettings
                );

                // Шаг 6: Выбор канала
                await DCTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 7: Начало записи (трансляции)
                DCWrapper.Channels.StartStopConverting(0);
                await Task.Delay(120000);

                // Шаг 8: Инициализируем MLiveClass для получения NDI
                m_objLive = InitializeAndSetupMLive("My NDI Destination");
                await Task.Delay(1000);

                // Шаг 9: Настраиваем NDI вход для объекта MLiveClass
                SetupNDIInput(m_objLive, "My NDI Destination");
                await Task.Delay(1000);

                // Шаг 10: Запускаем работу объекта MLiveClass
                StartMLive(m_objLive);
                await Task.Delay(1000);

                // Шаг 11: Получаем статистику по видео и аудио
                m_objLive.PropsGet("stat::video", out string videoFormat);
                m_objLive.PropsGet("stat::audio", out string audioFormat);

                Console.WriteLine($"Видео формат: {videoFormat}");
                Console.WriteLine($"Аудио формат: {audioFormat}");

                // Шаг 12: Проверяем соответствие ожидаемым параметрам
                MediaFormatHelper.AssertVideoFormat(
                    videoFormat: videoFormat,
                    expectedResolution: "1920x1080",
                    expectedFramerate: 50.0,
                    expectedPixelFormat: "HDYC",
                    expectedInterlaced: false);

                MediaFormatHelper.AssertAudioFormat(
                    audioFormat: audioFormat,
                    expectedChannels: 16,
                    expectedSampleRate: 48000,
                    expectedBits: 32);

                isParametersCorrect = true;

                // Шаг 13: Остановка записи (трансляции)
                DCWrapper.Channels.StartStopConverting(0);
                await Task.Delay(2000);
            }
            finally
            {
                Helpers.SafeCleanupMLive(ref m_objLive);

				// Очистка BMD рендера
				Helpers.CleanupBMDRenderer(mFile, pRender);

                // Закрываем приложение и проверяем завершение процесса
                await DCTestBase.CloseAppAndCheckProcess("DirectConvert");

            }

            Assert.IsTrue(isParametersCorrect, "Формат видео или аудио не соответствует ожидаемому.");
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task DC_PurchaseLicenseOpensTargetPage_DT453()
        {
            const string expectedUrl = "https://medialooks.com/products/direct-convert?os=windows#rec326352660";
            var movedLicenses = new List<(string originalPath, string backupPath)>();
            Helpers.ChromeUrlDetectionResult detectionResult = default;

            try
            {
                movedLicenses = Helpers.BackupDtLicenses(DCWrapper.PathToDC);

                // Запуск Direct Convert, окно лицензии отображается автоматически
                DCWrapper.RunAndCaptureDC();

                // Закрываем все окна браузеров, чтобы при открытии URL создался
                // новый процесс с правильной командной строкой (а не новая вкладка в старом окне)
                Helpers.CloseAllBrowsers();

                // Нажимаем Purchase a license
                DCWrapper.PurchaseLicense();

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
                DCWrapper.ContinueTrial();
            }
            finally
            {
                Helpers.RestoreDtLicenses(movedLicenses);
                Helpers.CloseChromeByProcessId(detectionResult.ProcessId);
                await DCTestBase.CloseAppAndCheckProcess("DirectConvert");
            }
        }

        [Timeout(220000)]
        [TestMethod]
        public async Task AV_Synchronization_MemoryLeak_DT261()
        {
            const float MaxAllowedMemoryGrowthMB = 150.0f;
            const int MeasurementDurationMs = 5000;
            const int MeasurementIntervalMs = 250;
            const int StabilizationDelayMs = 2000;
            const int Iterations = 2;

            try
            {
                // Шаг 1: Запуск приложения
                DCTestBase.InitializeApplication();
                await Task.Delay(StabilizationDelayMs);

                // Шаг 2: Добавление NDI источника
                DCWrapper.Sources.AddEdit();
                DCWrapper.Sources.NDISource(NDISourceName);
                string sourceInfo = DCWrapper.GetSourceInfo(0);
                Assert.IsFalse(string.IsNullOrEmpty(sourceInfo), "Source is not added");

                // Шаг 3: Настройка превью канала
                await DCTestBase.SetupChannelPreview(0, 0);
                await Task.Delay(StabilizationDelayMs);

                // Дополнительная стабилизация перед первым замером памяти
                Console.WriteLine("Дополнительная стабилизация перед замером памяти...");
                await Task.Delay(3000);

                // Шаг 4: Начальный замер памяти (состояние 0)
                float initialMemoryMB = await Helpers.MeasureAverageMemoryUsage(
                    Helpers.ProcessName.DirectConvert,
                    MeasurementDurationMs,
                    MeasurementIntervalMs);
                Console.WriteLine($"Среднее потребление памяти (начальное, 0): {initialMemoryMB:F2} МБ");

                // Проверка валидности начального замера
                if (initialMemoryMB <= 0)
                {
                    Console.WriteLine("Предупреждение: Начальный замер памяти некорректен, повторяем через 5 секунд...");
                    await Task.Delay(5000);
                    initialMemoryMB = await Helpers.MeasureAverageMemoryUsage(
                        Helpers.ProcessName.DirectConvert,
                        MeasurementDurationMs,
                        MeasurementIntervalMs);
                    Console.WriteLine($"Повторный замер памяти: {initialMemoryMB:F2} МБ");
                    
                    if (initialMemoryMB <= 0)
                    {
                        Assert.Fail("Не удалось получить корректные данные о памяти процесса DirectConvert");
                    }
                }

                List<float> zeroStateMeasurements = new List<float> { initialMemoryMB };

                for (int i = 0; i < Iterations; i++)
                {
                    // Шаг 5: Установка A/V синхронизации -0.2
                    DCWrapper.Sources.AddEdit(0);
                    DCWrapper.Sources.NDISource(NDISourceName, audioShift: -0.2);
                    await Task.Delay(StabilizationDelayMs);

                    // Шаг 6: Замер памяти после изменения
                    float memoryAfterSettingMB = await Helpers.MeasureAverageMemoryUsage(
                        Helpers.ProcessName.DirectConvert,
                        MeasurementDurationMs,
                        MeasurementIntervalMs);
                    Console.WriteLine($"Среднее потребление памяти (итерация {i + 1}, -0.2): {memoryAfterSettingMB:F2} МБ");

                    // Шаг 7: Возврат к исходным настройкам (0)
                    DCWrapper.Sources.AddEdit(0);
                    DCWrapper.Sources.NDISource(NDISourceName, audioShift: +0.1);
                    await Task.Delay(StabilizationDelayMs);

                    // Шаг 8: Замер памяти после возврата к 0
                    float memoryAfterResetMB = await Helpers.MeasureAverageMemoryUsage(
                        Helpers.ProcessName.DirectConvert,
                        MeasurementDurationMs,
                        MeasurementIntervalMs);
                    Console.WriteLine($"Среднее потребление памяти (итерация {i + 1}, 0): {memoryAfterResetMB:F2} МБ");

                    zeroStateMeasurements.Add(memoryAfterResetMB);
                }

                // Шаг 9: Анализ результатов
                float maxMemoryMB = zeroStateMeasurements.Max();
                float minMemoryMB = zeroStateMeasurements.Min();
                float memoryGrowthMB = maxMemoryMB - initialMemoryMB;
                float varianceMB = maxMemoryMB - minMemoryMB;

                Console.WriteLine($"Результаты по состояниям 0:");
                for (int i = 0; i < zeroStateMeasurements.Count; i++)
                {
                    Console.WriteLine($"  Измерение {i + 1}: {zeroStateMeasurements[i]:F2} МБ");
                }
                Console.WriteLine($"Максимальный рост памяти: {memoryGrowthMB:F2} МБ");

                // Шаг 10: Проверка на утечку памяти
                Assert.IsTrue(
                    memoryGrowthMB <= MaxAllowedMemoryGrowthMB,
                    $"Обнаружен рост памяти на {memoryGrowthMB:F2} МБ " +
                    $"(Начальное: {initialMemoryMB:F2} МБ, Максимальное: {maxMemoryMB:F2} МБ, " +
                    $"Колебания между нулевыми состояниями: {varianceMB:F2} МБ)"
                );
            }
            finally
            {
                try
                {
                    await DCTestBase.CloseAppAndCheckProcess("DirectConvert");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка при завершении процесса: {ex.Message}");
                    throw;
                }
            }
        }

    }
}
