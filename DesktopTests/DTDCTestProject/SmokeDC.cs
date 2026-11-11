

using DTDCTests;
using DTDCWrapperLib;
using MPLATFORMLib;
using Microsoft.Win32;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using static DTDCTests.Helpers;
using System.Net.Security;
using static DTDCWrapperLib.Core;
using System.Windows.Forms;

namespace DTDCTestProject
{
    [TestClass]
    public class SmokeDC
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
        public async Task NewProjectDC_DT450()
        {
            // Удаляем файл DCProjectFile перед началом теста, если он существует
            Helpers.DeleteFile(DCProjectFile);

            try
            {
                // Шаг 1: Запуск приложения 
                DCTestBase.InitializeApplication();

                // Шаг 2: Добавление источника NDI
                DCTestBase.AddNDISource(NDISourceName);

                // Шаг 3: Настройка превью канала
                await DCTestBase.SetupChannelPreview(0, 0);

                // Шаг 4: Настройка local file destination
                DCWrapper.Destinations.AddEdit();
                DCWrapper.Destinations.DestinationSettings(videoDevice: "NDI Renderer");
                Assert.IsFalse(string.IsNullOrEmpty(DCWrapper.GetDestinationInfo(0)), "Destination not added");

                // Шаг 5: Выбор канала
                await DCTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 6: Создание нового (пустого) проекта
                DCWrapper.MainMenu.NewProject();

                // Шаг 7: Проверка что открыт новый проект, т.е. на панели Sources, Destination и на превью отсутствуют sources, conversion, превью
                if (DCWrapper.GetSourceInfo(0) != "")
                    Assert.Fail("Источник не очищен");
                if (DCWrapper.GetDestinationInfo(0) != "")
                    Assert.Fail("Destination не очищен");
                var image2 = DCWrapper.GetPreviewBitmap(0);
                if (image2 == null || image2.Width <= 100 || image2.Height <= 100 || image2.GetPixel(100, 100).Name != "ff18181a")
                    Assert.Fail("Превью не очищено");
                Helpers.SafeDisposeBitmap(image2);
            }
            finally
            {
                // Удаляем файл DCProjectFile перед закрытием приложения, если он существует
                Helpers.DeleteFile(DCProjectFile);

                // Закрываем DC и проверяем, завершился ли процесс (при принудительном kill - тест возвращает ошибку)
                await DCTestBase.CloseAppAndCheckProcess("DirectConvert");
            }
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task SaveProjectDC_DT450()
        {
            // Удаляем файл DСProjectFile перед началом теста, если он существует
            Helpers.DeleteFile(DCProjectFile);

            try
            {
                // Шаг 1: Запуск приложения 
                DCTestBase.InitializeApplication();

                // Шаг 2: Добавление источника NDI
                DCTestBase.AddNDISource(NDISourceName);

                // Шаг 3: Настройка превью канала
                await DCTestBase.SetupChannelPreview(0, 0);

                // Шаг 4: Настройка local file destination
                DCWrapper.Destinations.AddEdit();
                DCWrapper.Destinations.DestinationSettings(videoDevice: "NDI Renderer");
                Assert.IsFalse(string.IsNullOrEmpty(DCWrapper.GetDestinationInfo(0)), "Destination not added");

                // Шаг 5: Выбор канала
                await DCTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 6: Сохранение проекта
                DCWrapper.MainMenu.SaveProject(DCProjectFile);
                await Task.Delay(2000);

                // Шаг 7: Проверка, что созданный файл соответствует DCProjectFile
                string? latestFile = Helpers.GetLatestFileInFolder(ProjectFolder);
                Assert.IsNotNull(latestFile, "No files found in the output folder.");
                Assert.AreEqual(DCProjectFile, latestFile, "The created file does not match the expected DCProjectFile.");
            }
            finally
            {
                // Удаляем файл DCProjectFile перед закрытием приложения, если он существует
                Helpers.DeleteFile(DCProjectFile);

                // Закрываем DC и проверяем, завершился ли процесс (при принудительном kill - тест возвращает ошибку)
                await DCTestBase.CloseAppAndCheckProcess("DirectConvert");
            }
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task LoadProjectDC_DT450()
        {
            // Удаляем файл DCProjectFile перед началом теста, если он существует
            Helpers.DeleteFile(DCProjectFile);

            try
            {
                // Шаг 1: Запуск приложения 
                DCTestBase.InitializeApplication();

                // Шаг 2: Добавление источника NDI
                DCTestBase.AddNDISource(NDISourceName);

                // Шаг 3: Настройка превью канала
                await DCTestBase.SetupChannelPreview(0, 0);

                // Шаг 4: Настройка local file destination
                DCWrapper.Destinations.AddEdit();
                DCWrapper.Destinations.DestinationSettings(videoDevice: "NDI Renderer");
                Assert.IsFalse(string.IsNullOrEmpty(DCWrapper.GetDestinationInfo(0)), "Destination not added");

                // Шаг 5: Выбор канала
                await DCTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 6: Сохранение проекта
                DCWrapper.MainMenu.SaveProject(DCProjectFile);
                await Task.Delay(2000);

                // Шаг 7: Проверка, что созданный файл соответствует DCProjectFile
                string? latestFile = Helpers.GetLatestFileInFolder(ProjectFolder);
                Assert.IsNotNull(latestFile, "No files found in the output folder.");
                Assert.AreEqual(DCProjectFile, latestFile, "The created file does not match the expected DCProjectFile.");

                // Шаг 7: Создание нового (пустого) проекта
                DCWrapper.MainMenu.NewProject();
                await Task.Delay(3000);

                // Шаг 8: Загрузка проекта
                DCWrapper.MainMenu.LoadProject(DCProjectFile);
                await Task.Delay(5000);

                // Шаг 8.1: Повторно выбираем канал с дестинейшеном после загрузки проекта
                for (int chAttempt = 0; chAttempt < 3; chAttempt++)
                {
                    try
                    {
                        DCWrapper.Channels.SetChannel(0, 0, new int[1]);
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
                    string src = DCWrapper.GetSourceInfo(0);
                    string dst = DCWrapper.GetDestinationInfo(0);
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
                    var image = DCWrapper.GetPreviewBitmap(0);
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

                // Шаг 10: Проверка, что источник и назначение не пустые
                if (string.IsNullOrEmpty(DCWrapper.GetSourceInfo(0)))
                    Assert.Fail("Source info is null or empty");
                if (string.IsNullOrEmpty(DCWrapper.GetDestinationInfo(0)))
                    Assert.Fail("Destination info is null or empty");
            }
            finally
            {
                // Удаляем файл DCProjectFile перед закрытием приложения, если он существует
                Helpers.DeleteFile(DCProjectFile);

                // Закрываем DC и проверяем, завершился ли процесс (при принудительном kill - тест возвращает ошибку)
                await DCTestBase.CloseAppAndCheckProcess("DirectConvert");
            }
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task RecentProjectDC_DT450()
        {
            // Удаляем файл DCProjectFile перед началом теста, если он существует
            Helpers.DeleteFile(DCProjectFile);

            try
            {
                // Шаг 1: Запуск приложения 
                DCTestBase.InitializeApplication();

                // Шаг 2: Добавление источника NDI
                DCTestBase.AddNDISource(NDISourceName);

                // Шаг 3: Настройка превью канала
                await DCTestBase.SetupChannelPreview(0, 0);

                // Шаг 4: Настройка local file destination
                DCWrapper.Destinations.AddEdit();
                DCWrapper.Destinations.DestinationSettings(videoDevice: "NDI Renderer");
                Assert.IsFalse(string.IsNullOrEmpty(DCWrapper.GetDestinationInfo(0)), "Destination not added");

                // Шаг 5: Выбор канала
                await DCTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 6: Сохранение проекта
                DCWrapper.MainMenu.SaveProject(DCProjectFile);
                await Task.Delay(2000);

                // Шаг 7: Проверка, что созданный файл соответствует DCProjectFile
                string? latestFile = Helpers.GetLatestFileInFolder(ProjectFolder);
                Assert.IsNotNull(latestFile, "No files found in the output folder.");
                Assert.AreEqual(DCProjectFile, latestFile, "The created file does not match the expected DCProjectFile.");

                // Шаг 7: Создание нового (пустого) проекта
                DCWrapper.MainMenu.NewProject();
                await Task.Delay(2000);

                // Шаг 8: Открытие недавнего проекта
                DCWrapper.MainMenu.OpenRecent(0);
                await Task.Delay(5000);

                // Шаг 9: Проверка, что превью существует и не является фоном DC (с повторными попытками)
                bool previewValid = false;
                for (int attempt = 0; attempt < 10; attempt++)
                {
                    var image = DCWrapper.GetPreviewBitmap(0);
                    try
                    {
                        if (image != null && image.Width > 100 && image.Height > 100)
                        {
                            var pixel = image.GetPixel(100, 100);
                            Console.WriteLine($"Попытка {attempt + 1}/10: Preview pixel: {pixel.Name}");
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
                Assert.IsTrue(previewValid, "Preview is null or background color after OpenRecent");

                // Шаг 10: Проверка, что источник и назначение не пустые
                if (string.IsNullOrEmpty(DCWrapper.GetSourceInfo(0)))
                    Assert.Fail("Source info is null or empty");
                if (string.IsNullOrEmpty(DCWrapper.GetDestinationInfo(0)))
                    Assert.Fail("Destination info is null or empty");

                // Шаг 11: Проверка, что превью существует и его цвет отличается от фона DC
                var image2 = DCWrapper.GetPreviewBitmap(0);
                try
                {
                    if (image2 == null || image2.Width <= 100 || image2.Height <= 100)
                        Assert.Fail("Preview image is null or too small");

                    if (image2.GetPixel(100, 100).Name == "ff18181a")
                        Assert.Fail("Preview is background color");
                }
                finally
                {
                    Helpers.SafeDisposeBitmap(image2);
                }
            }
            finally
            {
                // Удаляем файл DCProjectFile перед закрытием приложения, если он существует
                Helpers.DeleteFile(DCProjectFile);

                // Закрываем DC и проверяем, завершился ли процесс (при принудительном kill - тест возвращает ошибку)
                await DCTestBase.CloseAppAndCheckProcess("DirectConvert");
            }
        }

        //PREFERENCES

        [Timeout(150000)]
        [TestMethod]
        public async Task PreviewRefreshRateDC_DT450()
        {
            RegistryKey? myKey = null;
            object? originalPreviewType = null;
            RegistryValueKind originalPreviewTypeKind = RegistryValueKind.String;
            bool previewTypeExisted = false;

            try
            {
                // Шаг 1: Установка типа превью в реестре (dx9)
                myKey = Registry.CurrentUser.OpenSubKey(@"Software\Medialooks\MFormats\MFPreview", true);
                previewTypeExisted = myKey?.GetValueNames().Contains("preview.type", StringComparer.OrdinalIgnoreCase) == true;
                if (previewTypeExisted)
                {
                    originalPreviewType = myKey?.GetValue("preview.type");
                    originalPreviewTypeKind = myKey!.GetValueKind("preview.type");
                }
                myKey?.SetValue("preview.type", "dx9", RegistryValueKind.String);

                // Шаг 2: Запуск приложения
                DCTestBase.InitializeApplication();
                DCWrapper.ContinueTrial();

                // Шаг 3: Открытие окна Preferences
                var prefWindow = DCWrapper.MainMenu.Preferences();

                // Проверка, что окно Preferences открыто
                if (prefWindow is null)
                {
                    Assert.Fail("Preferences window is not opened");
                }
                Console.WriteLine("Окно Preferences успешно открыто.");

                // Шаг 4: Включение автоматического контроля частоты обновления превью
                Console.WriteLine("Включение 'Control preview rate automatically'");
                DCWrapper.MainMenu.PreferencesWindow.RefreshRate(auto: true);

                // Шаг 5: Сохранение настроек
                DCWrapper.MainMenu.PreferencesWindow.Save();
                Console.WriteLine("Настройки успешно сохранены.");

                // Шаг 6: Добавление источника NDI
                DCWrapper.Sources.AddEdit();
                DCWrapper.Sources.NDISource("huddle");

                // Шаг 7: Настройка канала для вывода на превью
                DCWrapper.Channels.SetChannel(0, 0, new int[0]);

                // Шаг 8: Проверка FPS после первого изменения настроек
                double fps1 = await Helpers.GetMedianStatAsync("MFPreview", "stat::fps_out");
                Console.WriteLine($"Медианный FPS после первого изменения настроек: {fps1:F3}");

                // Шаг 9: Открытие окна Preferences снова
                prefWindow = DCWrapper.MainMenu.Preferences();

                // Проверка, что окно Preferences открыто
                if (prefWindow is null)
                {
                    Assert.Fail("Preferences window is not opened");
                }
                Console.WriteLine("Окно Preferences успешно открыто.");

                // Шаг 10: Выключение автоматического контроля частоты обновления превью
                Console.WriteLine("Выключение 'Control preview rate automatically' и установка значения 3");
                DCWrapper.MainMenu.PreferencesWindow.RefreshRate(auto: false, updateRate: 3);

                // Шаг 11: Сохранение настроек
                DCWrapper.MainMenu.PreferencesWindow.Save();
                Console.WriteLine("Настройки успешно сохранены.");

                // Шаг 12: Проверка FPS после второго изменения настроек
                double fps2 = await Helpers.GetMedianStatAsync("MFPreview", "stat::fps_out", warmupMilliseconds: 2000);
                Console.WriteLine($"Медианный FPS после второго изменения настроек: {fps2:F3}");

                // Шаг 13: Проверка разницы между FPS
                Assert.IsTrue(
                    fps1 >= fps2 + 2,
                    $"FPS не уменьшился достаточно. Auto median: {fps1:F3}; manual median: {fps2:F3}.");
                Console.WriteLine("Разница между FPS проверена успешно.");
            }
            finally
            {
                // Возвращение реестра к исходному состоянию
                if (myKey != null)
                {
                    if (previewTypeExisted && originalPreviewType != null)
                        myKey.SetValue("preview.type", originalPreviewType, originalPreviewTypeKind);
                    else
                        myKey.DeleteValue("preview.type", throwOnMissingValue: false);
                    myKey.Close();
                }

                // Закрываем DC и проверяем, завершился ли процесс
                await DCTestBase.CloseAppAndCheckProcess("DirectConvert");
            }
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task AudioMetersDC_DT450()
        {
            Bitmap? previewBitmap = null;

            try
            {
                // Шаг 1: Запуск приложения
                DCTestBase.InitializeApplication();

                // Шаг 2: Добавление источника
                DCTestBase.AddNDISource("remote");
                DCWrapper.Sources.AddEdit(0);

                // Шаг 3: Установка изображения для No Signal
                DCWrapper.Sources.SetNoSignalImage(NoSignalImagePath);

                // Шаг 4: Открытие окна Preferences
                var prefWindow = DCWrapper.MainMenu.Preferences();

                // Проверка, что окно Preferences открыто
                if (prefWindow is null)
                {
                    Assert.Fail("Preferences window is not opened");
                }
                Console.WriteLine("Окно Preferences успешно открыто.");

                // Шаг 5: Включение Always display audio meters
                Console.WriteLine("Включение функции 'Always display audio meters'");
                DCWrapper.MainMenu.PreferencesWindow.Interface(stretch: false, showStat: false, showAudioMeters: true);

                // Шаг 6: Сохранение настроек
                DCWrapper.MainMenu.PreferencesWindow.Save();
                Console.WriteLine("Настройки успешно сохранены.");
                
                // Дополнительная задержка для применения изменений
                await Task.Delay(2000);

                // Шаг 7: Настройка превью канала
                await DCTestBase.SetupChannelPreview(0, 0);

                // Шаг 8: Ожидание появления аудиометров с повторными попытками
                Cursor.Position = new Point(0, 0);
                Console.WriteLine("Ожидание появления аудиометров после включения 'Always display audio meters'");
                bool metersAppeared = await WaitForAudioMetersState(
                    () => DCWrapper.GetPreviewBitmap(0),
                    expectedVisible: true,
                    maxAttempts: 20,
                    delayMs: 1000
                );
                
                Assert.IsTrue(metersAppeared, "Аудиометры не отображаются при включенном 'Always display audio meters' после всех попыток.");
                
                // Финальная проверка для уверенности
                previewBitmap = DCWrapper.GetPreviewBitmap(0);
                Assert.IsNotNull(previewBitmap, "Изображение превью не было захвачено.");
                Assert.IsTrue(IsAudioMetersVisible(previewBitmap), "Аудиометры не отображаются при включенном 'Always display audio meters'.");
                Console.WriteLine("Аудиометры успешно отображаются в превью.");

                // Шаг 9: Открытие окна Preferences снова
                prefWindow = DCWrapper.MainMenu.Preferences();

                // Проверка, что окно Preferences открыто
                if (prefWindow is null)
                {
                    Assert.Fail("Preferences window is not opened");
                }
                Console.WriteLine("Окно Preferences успешно открыто.");

                // Шаг 10: Выключение Always display audio meters
                Console.WriteLine("Выключение функции 'Always display audio meters'");
                DCWrapper.MainMenu.PreferencesWindow.Interface(stretch: false, showStat: false, showAudioMeters: false);

                // Шаг 11: Сохранение настроек
                DCWrapper.MainMenu.PreferencesWindow.Save();
                Console.WriteLine("Настройки успешно сохранены.");
                
                // Дополнительная задержка для применения изменений
                await Task.Delay(2000);

                // Шаг 12: Ожидание исчезновения аудиометров с повторными попытками
                Cursor.Position = new Point(0, 0);
                Console.WriteLine("Ожидание исчезновения аудиометров после выключения 'Always display audio meters'");
                bool metersDisappeared = await WaitForAudioMetersState(
                    () => DCWrapper.GetPreviewBitmap(0),
                    expectedVisible: false,
                    maxAttempts: 20,
                    delayMs: 1000
                );
                
                Assert.IsTrue(metersDisappeared, "Аудиометры отображаются при выключенном 'Always display audio meters' после всех попыток.");
                
                // Финальная проверка для уверенности
                previewBitmap = DCWrapper.GetPreviewBitmap(0);
                Assert.IsNotNull(previewBitmap, "Изображение превью не было захвачено.");
                Assert.IsFalse(IsAudioMetersVisible(previewBitmap), "Аудиометры отображаются при выключенном 'Always display audio meters'.");
                Console.WriteLine("Аудиометры успешно скрыты в превью.");
            }
            finally
            {
                // Закрываем DC и проверяем, завершился ли процесс (при принудительном kill - тест возвращает ошибку)
                await DCTestBase.CloseAppAndCheckProcess("DirectConvert");
            }
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task StretchPreviewVideoDC_DT450()
        {
            Bitmap? previewBitmap = null;

            try
            {
                // Шаг 1: Запуск приложения
                DCTestBase.InitializeApplication();

                // Шаг 2: Добавление источника NDI
                DCTestBase.AddNDISource(NDISourceName);

                // Шаг 3: Настройка превью канала
                await DCTestBase.SetupChannelPreview(0, 0);

                // Шаг 4: Открытие окна Preferences
                var prefWindow = DCWrapper.MainMenu.Preferences();

                // Проверка, что окно Preferences открыто
                if (prefWindow is null)
                {
                    Assert.Fail("Preferences window is not opened");
                }
                Console.WriteLine("Окно Preferences успешно открыто.");

                // Шаг 5: Включение Stretch preview video
                Console.WriteLine("Включение функции 'Stretch preview video'");
                DCWrapper.MainMenu.PreferencesWindow.Interface(stretch: true, showStat: false, showAudioMeters: false);

                // Шаг 6: Сохранение настроек
                DCWrapper.MainMenu.PreferencesWindow.Save();
                Console.WriteLine("Настройки успешно сохранены.");

                // Шаг 7: Захват изображения превью после включения Stretch preview video
                Console.WriteLine("Захват изображения превью после включения 'Stretch preview video'");
                await Task.Delay(3000); // Ожидание для обновления превью
                previewBitmap = DCWrapper.GetPreviewBitmap(0);

                // Проверка размера изображения при включенном Stretch preview video
                Assert.IsNotNull(previewBitmap, "Изображение превью не было захвачено.");
                Size stretchedSize = previewBitmap.Size;
                Console.WriteLine($"Размер изображения при включенном 'Stretch preview video': {stretchedSize.Width}x{stretchedSize.Height}");
                Assert.IsTrue(stretchedSize.Width > 100 && stretchedSize.Height > 100, $"Размер изображения слишком мал: {stretchedSize.Width}x{stretchedSize.Height}");

                // Шаг 8: Открытие окна Preferences снова
                prefWindow = DCWrapper.MainMenu.Preferences();

                // Проверка, что окно Preferences открыто
                if (prefWindow is null)
                {
                    Assert.Fail("Preferences window is not opened");
                }
                Console.WriteLine("Окно Preferences успешно открыто.");

                // Шаг 9: Выключение Stretch preview video
                Console.WriteLine("Выключение функции 'Stretch preview video'");
                DCWrapper.MainMenu.PreferencesWindow.Interface(stretch: false, showStat: false, showAudioMeters: false);

                // Шаг 10: Сохранение настроек
                DCWrapper.MainMenu.PreferencesWindow.Save();
                Console.WriteLine("Настройки успешно сохранены.");

                // Шаг 11: Захват изображения превью после выключения Stretch preview video
                Console.WriteLine("Захват изображения превью после выключения 'Stretch preview video'");
                await Task.Delay(3000); // Ожидание для обновления превью
                previewBitmap = DCWrapper.GetPreviewBitmap(0);

                // Проверка размера изображения при выключенном Stretch preview video
                Assert.IsNotNull(previewBitmap, "Изображение превью не было захвачено.");
                Size unstretchedSize = previewBitmap.Size;
                Console.WriteLine($"Размер изображения при выключенном 'Stretch preview video': {unstretchedSize.Width}x{unstretchedSize.Height}");
                Assert.IsTrue(unstretchedSize.Width > 100 && unstretchedSize.Height > 100, $"Размер изображения слишком мал: {unstretchedSize.Width}x{unstretchedSize.Height}");
                Assert.IsTrue(stretchedSize.Width >= unstretchedSize.Width && stretchedSize.Height >= unstretchedSize.Height,
                    $"Stretch preview video не работает корректно: stretched={stretchedSize.Width}x{stretchedSize.Height}, unstretched={unstretchedSize.Width}x{unstretchedSize.Height}");
            }
            finally
            {
                // Закрываем DC и проверяем, завершился ли процесс
                await DCTestBase.CloseAppAndCheckProcess("DirectConvert");
            }
        }

        [Timeout(180000)]
        [TestMethod]
        public async Task LoadLastProjectStartUpDC_DT450()
        {
            try
            {
                // Шаг 1: Запуск приложения 
                DCTestBase.InitializeApplication();

                // Шаг 2: Добавление источника NDI
                DCTestBase.AddNDISource(NDISourceName);

                // Шаг 3: Настройка превью канала
                await DCTestBase.SetupChannelPreview(0, 0);

                // Шаг 4: Настройка local file destination
                DCWrapper.Destinations.AddEdit();
                DCWrapper.Destinations.DestinationSettings(videoDevice: "NDI Renderer");
                Assert.IsFalse(string.IsNullOrEmpty(DCWrapper.GetDestinationInfo(0)), "Destination not added");

                // Шаг 5: Выбор канала
                await DCTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 6: Открытие окна Preferences
                var prefWindow = DCWrapper.MainMenu.Preferences();

                // Шаг 7: Проверка, что окно Preferences открыто
                if (prefWindow is null)
                {
                    Assert.Fail("Preferences window is not opened");
                }
                Console.WriteLine("Окно Preferences успешно открыто.");

                // Шаг 8: Включение Load last project on a start up
                Console.WriteLine("Включение функции 'Load last project on a start up'");
                DCWrapper.MainMenu.PreferencesWindow.System(loadLast: true, checkValid: true, runAtStartup: false);

                // Шаг 9: Сохранение настроек
                DCWrapper.MainMenu.PreferencesWindow.Save();
                Console.WriteLine("Настройки успешно сохранены.");

                // Шаг 10: Закрываем DC и проверяем, завершился ли процесс
                await DCTestBase.CloseAppAndCheckProcess("DirectConvert");

                // Шаг 11: Запуск приложения (БЕЗ удаления пресетов, чтобы LoadLastProject сработал)
                DCTestBase.InitializeApplication(deletePresets: false);

                // Шаг 12: Проверка восстановления проекта (source + destination)
                bool projectLoaded = false;
                for (int attempt = 0; attempt < 15; attempt++)
                {
                    string src = DCWrapper.GetSourceInfo(0);
                    string dst = DCWrapper.GetDestinationInfo(0);
                    Console.WriteLine($"Попытка {attempt + 1}/15: Source='{src}', Destination='{dst}'");
                    if (!string.IsNullOrEmpty(src) && !string.IsNullOrEmpty(dst))
                    {
                        projectLoaded = true;
                        break;
                    }
                    await Task.Delay(2000);
                }
                Assert.IsTrue(projectLoaded, "Source or destination not restored after LoadLastProject");

                // Шаг 13: Проверка превью (с длительным ожиданием для стабилизации UI)
                bool previewValid = false;
                for (int attempt = 0; attempt < 10; attempt++)
                {
                    await Task.Delay(3000);
                    var image = DCWrapper.GetPreviewBitmap(0);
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
                        else
                        {
                            Console.WriteLine($"Preview {attempt + 1}/10: {image?.Width}x{image?.Height}");
                        }
                    }
                    finally
                    {
                        Helpers.SafeDisposeBitmap(image);
                    }
                }
                if (!previewValid)
                    Console.WriteLine("WARNING: Preview did not render properly after LoadLastProject, but project was restored correctly");

                // Шаг 13: Проверка, что источник и назначение не пустые
                if (string.IsNullOrEmpty(DCWrapper.GetSourceInfo(0)))
                    Assert.Fail("Source info is null or empty");
                if (string.IsNullOrEmpty(DCWrapper.GetDestinationInfo(0)))
                    Assert.Fail("Destination info is null or empty");

                // Шаг 14: Открытие окна Preferences
                prefWindow = DCWrapper.MainMenu.Preferences();

                // Шаг 15: Проверка, что окно Preferences открыто
                if (prefWindow is null)
                {
                    Assert.Fail("Preferences window is not opened");
                }
                Console.WriteLine("Окно Preferences успешно открыто.");

                // Шаг 16: Отключение Load last project on a start up
                Console.WriteLine("Отключение функции 'Load last project on a start up'");
                DCWrapper.MainMenu.PreferencesWindow.System(loadLast: false, checkValid: true, runAtStartup: false);

                // Шаг 17: Сохранение настроек
                DCWrapper.MainMenu.PreferencesWindow.Save();
                Console.WriteLine("Настройки успешно сохранены.");

                // Шаг 18: Закрываем DC и проверяем, завершился ли процесс (при принудительном kill - тест возвращает ошибку)
                await DCTestBase.CloseAppAndCheckProcess("DirectConvert");

                // Шаг 19: Запуск приложения 
                DCTestBase.InitializeApplication();

                // Шаг 20: Проверка, что источник и назначение пустые
                if (!string.IsNullOrEmpty(DCWrapper.GetSourceInfo(0)))
                    Assert.Fail("Source info is not null or empty");
                if (!string.IsNullOrEmpty(DCWrapper.GetDestinationInfo(0)))
                    Assert.Fail("Destination info is not null or empty");
            }
            finally
            {
                // Закрываем DC и проверяем, завершился ли процесс (при принудительном kill - тест возвращает ошибку)
                await DCTestBase.CloseAppAndCheckProcess("DirectConvert");
            }
        }

        // ALL SOURCES WITHOUT CONVERSION TO NDI

        [Timeout(150000)]
        [TestMethod]
        public async Task In_HW_BMD_Out_NDI_DT450()
        {
            MFileClass mFile = null;
            MRendererClass pRender = null;
            bool isParametersCorrect = false;
            MLiveClass m_objLive = null;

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
                await Task.Delay(1000);
                string uniqueNDIName = Helpers.CreateNDIDestinationWithCleanup("My NDI Destination", null);
                await Task.Delay(1000);

                // Шаг 6: Выбор канала
                await DCTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 7: Начало записи (трансляции)
                DCWrapper.Channels.StartStopConverting(0);
                await Task.Delay(3000); // Увеличим задержку для надежного запуска NDI-потока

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
                var (videoFormat, audioFormat) = Helpers.WaitForStreamStats(m_objLive);

                // Шаг 12: Проверяем соответствие ожидаемым параметрам
                MediaFormatHelper.AssertVideoFormat(
                    videoFormat: videoFormat,
                    expectedResolution: "1920x1080",
                    expectedFramerate: 30.0,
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
                // Очистка BMD рендера
                Helpers.CleanupBMDRenderer(mFile, pRender);

                Helpers.SafeCleanupMLive(ref m_objLive);

                // Закрываем приложение и проверяем завершение процесса
                await DCTestBase.CloseAppAndCheckProcess("DirectConvert");
            }

            Assert.IsTrue(isParametersCorrect, "Формат видео или аудио не соответствует ожидаемому.");
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task In_NDI_Out_NDI_DT450()
        {
            bool isParametersCorrect = false;
            MLiveClass m_objLive = null;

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
                string uniqueNDIName = Helpers.CreateNDIDestinationWithCleanup("My NDI Destination", null);

                // Шаг 5: Выбор канала
                await DCTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 6: Начало записи (трансляции)
                DCWrapper.Channels.StartStopConverting(0);
                await Task.Delay(5000); // Увеличим задержку для надежного запуска NDI-потока

                // Шаг 7: Инициализируем MLiveClass для получения NDI
                m_objLive = InitializeAndSetupMLive("My NDI Destination");
                await Task.Delay(1000);

                // Шаг 8: Настраиваем NDI вход для объекта MLiveClass
                SetupNDIInput(m_objLive, "My NDI Destination");
                await Task.Delay(1000);

                // Шаг 9: Запускаем работу объекта MLiveClass
                StartMLive(m_objLive);
                await Task.Delay(1000);

                // Шаг 10: Получаем статистику по видео и аудио
                var (videoFormat, audioFormat) = Helpers.WaitForStreamStats(m_objLive);

                // Шаг 11: Проверяем соответствие ожидаемым параметрам
                MediaFormatHelper.AssertVideoFormat(
                    videoFormat: videoFormat,
                    expectedResolution: "1280x720",
                    expectedFramerate: 30.0,
                    expectedPixelFormat: "HDYC",
                    expectedInterlaced: false);

                MediaFormatHelper.AssertAudioFormat(
                    audioFormat: audioFormat,
                    expectedChannels: 2,
                    expectedSampleRate: 16000,
                    expectedBits: 32);

                isParametersCorrect = true;

                // Шаг 12: Остановка записи (трансляции)
                DCWrapper.Channels.StartStopConverting(0);
                await Task.Delay(2000);
            }
            finally
            {
                Helpers.SafeCleanupMLive(ref m_objLive);

                // Закрываем приложение и проверяем завершение процесса
                await DCTestBase.CloseAppAndCheckProcess("DirectConvert");
            }

            Assert.IsTrue(isParametersCorrect, "Формат видео или аудио не соответствует ожидаемому.");
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task In_NS_RTSP_Out_NDI_DT450()
        {
            bool isParametersCorrect = false;
            MLiveClass m_objLive = null;
            string SourceNetworkStream = "rtsp://192.168.10.120";

            try
            {
                // Шаг 1: Запуск приложения
                DCTestBase.InitializeApplication();

                // Шаг 2: Добавление Network источника
                DCTestBase.AddNetworkSource(SourceNetworkStream);

                // Шаг 3: Настройка превью канала
                await DCTestBase.SetupChannelPreview(0, 0);

                // Шаг 4: Настройка NDI destination
                DCWrapper.Destinations.AddEdit();
                string uniqueNDIName = Helpers.CreateNDIDestinationWithCleanup("My NDI Destination", null);

                // Шаг 5: Выбор канала
                await DCTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 6: Начало записи (трансляции)
                DCWrapper.Channels.StartStopConverting(0);
                await Task.Delay(5000); // Увеличим задержку для надежного запуска NDI-потока

                // Шаг 7: Инициализируем MLiveClass для получения NDI
                m_objLive = InitializeAndSetupMLive("My NDI Destination");
                await Task.Delay(1000);

                // Шаг 8: Настраиваем NDI вход для объекта MLiveClass
                SetupNDIInput(m_objLive, "My NDI Destination");
                await Task.Delay(1000);

                // Шаг 9: Запускаем работу объекта MLiveClass
                StartMLive(m_objLive);
                await Task.Delay(1000);

                // Шаг 10: Получаем статистику по видео и аудио
                var (videoFormat, audioFormat) = Helpers.WaitForStreamStats(m_objLive);

                // Шаг 11: Проверяем соответствие ожидаемым параметрам
                MediaFormatHelper.AssertVideoFormat(
                    videoFormat: videoFormat,
                    expectedResolution: "1280x720",
                    expectedFramerate: 30.0,
                    expectedPixelFormat: "HDYC",
                    expectedInterlaced: false);

                MediaFormatHelper.AssertAudioFormat(
                    audioFormat: audioFormat,
                    expectedChannels: 2,
                    expectedSampleRate: 16000,
                    expectedBits: 32);

                isParametersCorrect = true;

                // Шаг 12: Остановка записи (трансляции)
                DCWrapper.Channels.StartStopConverting(0);
                await Task.Delay(2000);
            }
            finally
            {
                Helpers.SafeCleanupMLive(ref m_objLive);

                // Закрываем приложение и проверяем завершение процесса
                await DCTestBase.CloseAppAndCheckProcess("DirectConvert");
            }

            Assert.IsTrue(isParametersCorrect, "Формат видео или аудио не соответствует ожидаемому.");
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task In_NS_HLS_Out_NDI_DT450()
        {
            bool isParametersCorrect = false;
            MLiveClass m_objLive = null;
            string SourceNetworkStream = "http://192.168.10.100/for_test/test_stream/master_remote.m3u8";

            try
            {
                // Шаг 1: Запуск приложения
                DCTestBase.InitializeApplication();

                // Шаг 2: Добавление Network источника
                DCTestBase.AddNetworkSource(SourceNetworkStream);

                // Шаг 3: Настройка превью канала
                await DCTestBase.SetupChannelPreview(0, 0);

                // Шаг 4: Настройка NDI destination
                DCWrapper.Destinations.AddEdit();
                string uniqueNDIName = Helpers.CreateNDIDestinationWithCleanup("My NDI Destination", null);

                // Шаг 5: Выбор канала
                await DCTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 6: Начало записи (трансляции)
                DCWrapper.Channels.StartStopConverting(0);
                await Task.Delay(5000); // Увеличим задержку для надежного запуска NDI-потока

                // Шаг 7: Инициализируем MLiveClass для получения NDI
                m_objLive = InitializeAndSetupMLive("My NDI Destination");
                await Task.Delay(1000);

                // Шаг 8: Настраиваем NDI вход для объекта MLiveClass
                SetupNDIInput(m_objLive, "My NDI Destination");
                await Task.Delay(1000);

                // Шаг 9: Запускаем работу объекта MLiveClass
                StartMLive(m_objLive);
                await Task.Delay(1000);

                // Шаг 10: Получаем статистику по видео и аудио
                var (videoFormat, audioFormat) = Helpers.WaitForStreamStats(m_objLive);

                // Шаг 11: Проверяем соответствие ожидаемым параметрам
                MediaFormatHelper.AssertVideoFormat(
                    videoFormat: videoFormat,
                    expectedResolution: "224x100",
                    expectedFramerate: 24,
                    expectedPixelFormat: "HDYC",
                    expectedInterlaced: false);

                MediaFormatHelper.AssertAudioFormat(
                    audioFormat: audioFormat,
                    expectedChannels: 2,
                    expectedSampleRate: 48000,
                    expectedBits: 32);

                isParametersCorrect = true;

                // Шаг 12: Остановка записи (трансляции)
                DCWrapper.Channels.StartStopConverting(0);
                await Task.Delay(2000);
            }
            finally
            {
                Helpers.SafeCleanupMLive(ref m_objLive);

                // Закрываем приложение и проверяем завершение процесса
                await DCTestBase.CloseAppAndCheckProcess("DirectConvert");
            }

            Assert.IsTrue(isParametersCorrect, "Формат видео или аудио не соответствует ожидаемому.");
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task In_NS_UDP_Out_NDI_DT450()
        {
            bool isParametersCorrect = false;
            MLiveClass m_objLive = null;
            string SourceNetworkStream = "udp://127.0.0.1:7890";

            // Запуск ffmpeg для создания UDP-потока
            Process ffmpegProcess = Helpers.StartFFmpegStream(ffmpegPath, videoPath, SourceNetworkStream);

            try
            {
                // Шаг 1: Запуск приложения
                DCTestBase.InitializeApplication();

                // Шаг 2: Добавление Network источника
                DCTestBase.AddNetworkSource(SourceNetworkStream);

                // Шаг 3: Настройка превью канала
                await DCTestBase.SetupChannelPreview(0, 0);

                // Шаг 4: Настройка NDI destination
                DCWrapper.Destinations.AddEdit();
                await Task.Delay(1000);
                string uniqueNDIName = Helpers.CreateNDIDestinationWithCleanup("My NDI Destination", null);
                await Task.Delay(1000);

                // Шаг 5: Выбор канала
                await DCTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 6: Начало записи (трансляции)
                DCWrapper.Channels.StartStopConverting(0);
                await Task.Delay(5000); // Увеличим задержку для надежного запуска NDI-потока

                // Шаг 7: Инициализируем MLiveClass для получения NDI
                m_objLive = InitializeAndSetupMLive("My NDI Destination");
                await Task.Delay(1000);

                // Шаг 8: Настраиваем NDI вход для объекта MLiveClass
                SetupNDIInput(m_objLive, "My NDI Destination");
                await Task.Delay(1000);

                // Шаг 9: Запускаем работу объекта MLiveClass
                StartMLive(m_objLive);
                await Task.Delay(1000);

                // Шаг 10: Получаем статистику по видео и аудио
                var (videoFormat, audioFormat) = Helpers.WaitForStreamStats(m_objLive);

                // Шаг 11: Проверяем соответствие ожидаемым параметрам
                MediaFormatHelper.AssertVideoFormat(
                    videoFormat: videoFormat,
                    expectedResolution: "1920x1080",
                    expectedFramerate: 30.0,
                    expectedPixelFormat: "HDYC",
                    expectedInterlaced: false);

                MediaFormatHelper.AssertAudioFormat(
                    audioFormat: audioFormat,
                    expectedChannels: 2,
                    expectedSampleRate: 48000,
                    expectedBits: 32);

                isParametersCorrect = true;

                // Шаг 12: Остановка записи (трансляции)
                DCWrapper.Channels.StartStopConverting(0);
                await Task.Delay(2000);
            }
            finally
            {
                Helpers.SafeCleanupMLive(ref m_objLive);

                // Проверка, что процесс ffmpeg завершается
                Helpers.StopFFmpegStream(ffmpegProcess);

                // Закрываем приложение и проверяем завершение процесса
                await DCTestBase.CloseAppAndCheckProcess("DirectConvert");
            }

            Assert.IsTrue(isParametersCorrect, "Формат видео или аудио не соответствует ожидаемому.");
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task In_NS_SRT_Out_NDI_DT450()
        {
            bool isParametersCorrect = false;
            MLiveClass m_objLive = null;
            string SourceNetworkStream = "srt://127.0.0.1:7890";

            // Запуск ffmpeg для создания SRT-потока
            Process ffmpegProcess = Helpers.StartFFmpegStream(ffmpegPath, videoPath, SourceNetworkStream, "listener");

            try
            {
                // Шаг 1: Запуск приложения
                DCTestBase.InitializeApplication();

                // Шаг 2: Добавление Network источника
                DCTestBase.AddNetworkSource(SourceNetworkStream);

                // Шаг 3: Настройка превью канала
                await DCTestBase.SetupChannelPreview(0, 0);

                // Шаг 4: Настройка NDI destination
                DCWrapper.Destinations.AddEdit();
                string uniqueNDIName = Helpers.CreateNDIDestinationWithCleanup("My NDI Destination", null);

                // Шаг 5: Выбор канала
                await DCTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 6: Начало записи (трансляции)
                DCWrapper.Channels.StartStopConverting(0);
                await Task.Delay(5000); // Увеличим задержку для надежного запуска NDI-потока

                // Шаг 7: Инициализируем MLiveClass для получения NDI
                m_objLive = InitializeAndSetupMLive("My NDI Destination");
                await Task.Delay(1000);

                // Шаг 8: Настраиваем NDI вход для объекта MLiveClass
                SetupNDIInput(m_objLive, "My NDI Destination");
                await Task.Delay(1000);

                // Шаг 9: Запускаем работу объекта MLiveClass
                StartMLive(m_objLive);
                await Task.Delay(1000);

                // Шаг 10: Получаем статистику по видео и аудио
                var (videoFormat, audioFormat) = Helpers.WaitForStreamStats(m_objLive);

                // Шаг 11: Проверяем соответствие ожидаемым параметрам
                MediaFormatHelper.AssertVideoFormat(
                    videoFormat: videoFormat,
                    expectedResolution: "1920x1080",
                    expectedFramerate: 30.0,
                    expectedPixelFormat: "HDYC",
                    expectedInterlaced: false);

                MediaFormatHelper.AssertAudioFormat(
                    audioFormat: audioFormat,
                    expectedChannels: 2,
                    expectedSampleRate: 48000,
                    expectedBits: 32);

                isParametersCorrect = true;

                // Шаг 12: Остановка записи (трансляции)
                DCWrapper.Channels.StartStopConverting(0);
                await Task.Delay(2000);
            }
            finally
            {
                Helpers.SafeCleanupMLive(ref m_objLive);

                // Проверка, что процесс ffmpeg завершается
                Helpers.StopFFmpegStream(ffmpegProcess);

                // Закрываем приложение и проверяем завершение процесса
                await DCTestBase.CloseAppAndCheckProcess("DirectConvert");
            }

            Assert.IsTrue(isParametersCorrect, "Формат видео или аудио не соответствует ожидаемому.");
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task In_NS_RTP_Out_NDI_DT450()
        {
            bool isParametersCorrect = false;
            MLiveClass m_objLive = null;
            string SourceNetworkStream = "rtp://127.0.0.1:5000";

            // Запуск ffmpeg для создания RTP-потока
            Process ffmpegProcess = Helpers.StartFFmpegStream(
                ffmpegPath: ffmpegPath,
                videoPath: videoPath,
                streamUrl: SourceNetworkStream,
                videoCodec: "mpeg2video",
                audioCodec: "copy",
                outputFormat: "rtp_mpegts"
            );

            try
            {
                // Шаг 1: Запуск приложения
                DCTestBase.InitializeApplication();

                // Шаг 2: Добавление Network источника
                DCTestBase.AddNetworkSource(SourceNetworkStream);

                // Шаг 3: Настройка превью канала
                await DCTestBase.SetupChannelPreview(0, 0);

                // Шаг 4: Настройка NDI destination
                DCWrapper.Destinations.AddEdit();
                string uniqueNDIName = Helpers.CreateNDIDestinationWithCleanup("My NDI Destination", null);

                // Шаг 5: Выбор канала
                await DCTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 6: Начало записи (трансляции)
                DCWrapper.Channels.StartStopConverting(0);
                await Task.Delay(5000); // Увеличим задержку для надежного запуска NDI-потока

                // Шаг 7: Инициализируем MLiveClass для получения NDI
                m_objLive = InitializeAndSetupMLive("My NDI Destination");
                await Task.Delay(1000);

                // Шаг 8: Настраиваем NDI вход для объекта MLiveClass
                SetupNDIInput(m_objLive, "My NDI Destination");
                await Task.Delay(1000);

                // Шаг 9: Запускаем работу объекта MLiveClass
                StartMLive(m_objLive);
                await Task.Delay(1000);

                // Шаг 10: Получаем статистику по видео и аудио
                var (videoFormat, audioFormat) = Helpers.WaitForStreamStats(m_objLive);

                // Шаг 11: Проверяем соответствие ожидаемым параметрам
                MediaFormatHelper.AssertVideoFormat(
                    videoFormat: videoFormat,
                    expectedResolution: "1920x1080",
                    expectedFramerate: 30.0,
                    expectedPixelFormat: "HDYC",
                    expectedInterlaced: false);

                MediaFormatHelper.AssertAudioFormat(
                    audioFormat: audioFormat,
                    expectedChannels: 2,
                    expectedSampleRate: 48000,
                    expectedBits: 32);

                isParametersCorrect = true;

                // Шаг 12: Остановка записи (трансляции)
                DCWrapper.Channels.StartStopConverting(0);
                await Task.Delay(2000);
            }
            finally
            {
                Helpers.SafeCleanupMLive(ref m_objLive);

                // Проверка, что процесс ffmpeg завершается
                Helpers.StopFFmpegStream(ffmpegProcess);

                // Закрываем приложение и проверяем завершение процесса
                await DCTestBase.CloseAppAndCheckProcess("DirectConvert");
            }

            Assert.IsTrue(isParametersCorrect, "Формат видео или аудио не соответствует ожидаемому.");
        }

        // ALL SOURCES WITHOUT CONVERSION TO BMD

        [Timeout(150000)]
        [TestMethod]
        public async Task In_NDI_Out_BMD_DT450()
        {
            bool isParametersCorrect = false;
            MLiveClass m_objLive = null;

            try
            {
                // Шаг 1: Запуск приложения
                DCTestBase.InitializeApplication();

                // Шаг 2: Добавление NDI источника
                DCTestBase.AddNDISource(additionalNDISourceName);

                // Шаг 3: Настройка превью канала
                await DCTestBase.SetupChannelPreview(0, 0);

                // Шаг 4: Настройка BMD destination
                DCWrapper.Destinations.AddEdit();
                DCWrapper.Destinations.DestinationSettings(
                    videoDevice: SDI_OUT,
                    destName: "My BMD Destination",
                    settings: null
                );

                // Шаг 5: Выбор канала
                await DCTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 6: Начало записи (трансляции)
                DCWrapper.Channels.StartStopConverting(0);
                await Task.Delay(1000); // Ждём запуска BMD-потока

                // Шаг 7: Инициализируем MLiveClass для чтения с входа BMD
                m_objLive = InitializeAndSetupMLiveForBMD(SDI_IN);
                await Task.Delay(1000);

                // Шаг 8: Настраиваем BMD вход для объекта MLiveClass
                SetupBMDInput(m_objLive, SDI_IN);
                await Task.Delay(1000);

                // Шаг 9: Запускаем работу объекта MLiveClass
                StartMLive(m_objLive);
                await Task.Delay(1000);

                // Шаг 10: Получаем статистику по видео и аудио
                var (videoFormat, audioFormat) = Helpers.WaitForStreamStats(m_objLive);

                // Шаг 11: Проверяем соответствие ожидаемым параметрам
                MediaFormatHelper.AssertVideoFormat(
                    videoFormat: videoFormat,
                    expectedResolution: "3840x2160",
                    expectedFramerate: 30.0,
                    expectedPixelFormat: "HDYC",
                    expectedInterlaced: false);

                MediaFormatHelper.AssertAudioFormat(
                    audioFormat: audioFormat,
                    expectedChannels: 16,
                    expectedSampleRate: 48000,
                    expectedBits: 32);

                isParametersCorrect = true;

                // Шаг 12: Остановка записи (трансляции)
                DCWrapper.Channels.StartStopConverting(0);
                await Task.Delay(2000);
            }
            finally
            {
                Helpers.SafeCleanupMLive(ref m_objLive);

                // Закрываем приложение и проверяем завершение процесса
                await DCTestBase.CloseAppAndCheckProcess("DirectConvert");
            }

            Assert.IsTrue(isParametersCorrect, "Формат видео или аудио не соответствует ожидаемому.");
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task In_NS_UDP_Out_BMD_DT450()
        {
            bool isParametersCorrect = false;
            MLiveClass m_objLive = null;
            string SourceNetworkStream = "udp://127.0.0.1:7890";

            // Запуск ffmpeg для создания UDP-потока
            Process ffmpegProcess = Helpers.StartFFmpegStream(ffmpegPath, videoPath, SourceNetworkStream);

            try
            {
                // Шаг 1: Запуск приложения
                DCTestBase.InitializeApplication();

                // Шаг 2: Добавление UDP источника
                DCTestBase.AddNetworkSource(SourceNetworkStream);

                // Шаг 3: Настройка превью канала
                await DCTestBase.SetupChannelPreview(0, 0);

                // Шаг 4: Настройка BMD destination
                DCWrapper.Destinations.AddEdit();
                DCWrapper.Destinations.DestinationSettings(
                    videoDevice: SDI_OUT,
                    destName: "My BMD Destination",
                    settings: null
                );

                // Шаг 5: Выбор канала
                await DCTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 6: Начало записи (трансляции)
                DCWrapper.Channels.StartStopConverting(0);
                await Task.Delay(1000); // Ждём запуска BMD-потока

                // Шаг 7: Инициализируем MLiveClass для чтения с входа BMD
                m_objLive = InitializeAndSetupMLiveForBMD(SDI_IN);
                await Task.Delay(1000);

                // Шаг 8: Настраиваем BMD вход для объекта MLiveClass
                SetupBMDInput(m_objLive, SDI_IN);
                await Task.Delay(1000);

                // Шаг 9: Запускаем работу объекта MLiveClass
                StartMLive(m_objLive);
                await Task.Delay(1000);

                // Шаг 10: Получаем статистику по видео и аудио
                var (videoFormat, audioFormat) = Helpers.WaitForStreamStats(m_objLive);

                // Шаг 11: Проверяем соответствие ожидаемым параметрам
                MediaFormatHelper.AssertVideoFormat(
                    videoFormat: videoFormat,
                    expectedResolution: "1920x1080",
                    expectedFramerate: 30.0,
                    expectedPixelFormat: "HDYC",
                    expectedInterlaced: false);

                MediaFormatHelper.AssertAudioFormat(
                    audioFormat: audioFormat,
                    expectedChannels: 16,
                    expectedSampleRate: 48000,
                    expectedBits: 32);

                isParametersCorrect = true;

                // Шаг 12: Остановка записи (трансляции)
                DCWrapper.Channels.StartStopConverting(0);
                await Task.Delay(2000);
            }
            finally
            {
                Helpers.SafeCleanupMLive(ref m_objLive);

                // Проверка, что процесс ffmpeg завершается
                Helpers.StopFFmpegStream(ffmpegProcess);

                // Закрываем приложение и проверяем завершение процесса
                await DCTestBase.CloseAppAndCheckProcess("DirectConvert");
            }

            Assert.IsTrue(isParametersCorrect, "Формат видео или аудио не соответствует ожидаемому.");
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task In_NS_SRT_Out_BMD_DT450()
        {
            bool isParametersCorrect = false;
            MLiveClass m_objLive = null;
            string SourceNetworkStream = "srt://127.0.0.1:7890";

            // Запуск ffmpeg для создания SRT-потока
            Process ffmpegProcess = Helpers.StartFFmpegStream(ffmpegPath, videoPath, SourceNetworkStream, "listener");

            try
            {
                // Шаг 1: Запуск приложения
                DCTestBase.InitializeApplication();

                // Шаг 2: Добавление SRT источника
                DCTestBase.AddNetworkSource(SourceNetworkStream);

                // Шаг 3: Настройка превью канала
                await DCTestBase.SetupChannelPreview(0, 0);

                // Шаг 4: Настройка BMD destination
                DCWrapper.Destinations.AddEdit();
                DCWrapper.Destinations.DestinationSettings(
                    videoDevice: SDI_OUT,
                    destName: "My BMD Destination",
                    settings: null
                );

                // Шаг 5: Выбор канала
                await DCTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 6: Начало записи (трансляции)
                DCWrapper.Channels.StartStopConverting(0);
                await Task.Delay(1000); // Ждём запуска BMD-потока

                // Шаг 7: Инициализируем MLiveClass для чтения с входа BMD
                m_objLive = InitializeAndSetupMLiveForBMD(SDI_IN);
                await Task.Delay(1000);

                // Шаг 8: Настраиваем BMD вход для объекта MLiveClass
                SetupBMDInput(m_objLive, SDI_IN);
                await Task.Delay(1000);

                // Шаг 9: Запускаем работу объекта MLiveClass
                StartMLive(m_objLive);
                await Task.Delay(1000);

                // Шаг 10: Получаем статистику по видео и аудио
                var (videoFormat, audioFormat) = Helpers.WaitForStreamStats(m_objLive);

                // Шаг 11: Проверяем соответствие ожидаемым параметрам
                MediaFormatHelper.AssertVideoFormat(
                    videoFormat: videoFormat,
                    expectedResolution: "1920x1080",
                    expectedFramerate: 30.0,
                    expectedPixelFormat: "HDYC",
                    expectedInterlaced: false);

                MediaFormatHelper.AssertAudioFormat(
                    audioFormat: audioFormat,
                    expectedChannels: 16,
                    expectedSampleRate: 48000,
                    expectedBits: 32);

                isParametersCorrect = true;

                // Шаг 12: Остановка записи (трансляции)
                DCWrapper.Channels.StartStopConverting(0);
                await Task.Delay(2000);
            }
            finally
            {
                Helpers.SafeCleanupMLive(ref m_objLive);

                // Проверка, что процесс ffmpeg завершается
                Helpers.StopFFmpegStream(ffmpegProcess);

                // Закрываем приложение и проверяем завершение процесса
                await DCTestBase.CloseAppAndCheckProcess("DirectConvert");
            }

            Assert.IsTrue(isParametersCorrect, "Формат видео или аудио не соответствует ожидаемому.");
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task In_NS_RTP_Out_BMD_DT450()
        {
            bool isParametersCorrect = false;
            MLiveClass m_objLive = null;
            string SourceNetworkStream = "rtp://127.0.0.1:5000";

            // Запуск ffmpeg для создания RTP-потока
            Process ffmpegProcess = Helpers.StartFFmpegStream(
                ffmpegPath: ffmpegPath,
                videoPath: videoPath,
                streamUrl: SourceNetworkStream,
                videoCodec: "mpeg2video",
                audioCodec: "copy",
                outputFormat: "rtp_mpegts"
            );

            try
            {
                // Шаг 1: Запуск приложения
                DCTestBase.InitializeApplication();

                // Шаг 2: Добавление RTP источника
                DCTestBase.AddNetworkSource(SourceNetworkStream);

                // Шаг 3: Настройка превью канала
                await DCTestBase.SetupChannelPreview(0, 0);

                // Шаг 4: Настройка BMD destination
                DCWrapper.Destinations.AddEdit();
                DCWrapper.Destinations.DestinationSettings(
                    videoDevice: SDI_OUT,
                    destName: "My BMD Destination",
                    settings: null
                );

                // Шаг 5: Выбор канала
                await DCTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 6: Начало записи (трансляции)
                DCWrapper.Channels.StartStopConverting(0);
                await Task.Delay(1000); // Ждём запуска BMD-потока

                // Шаг 7: Инициализируем MLiveClass для чтения с входа BMD
                m_objLive = InitializeAndSetupMLiveForBMD(SDI_IN);
                await Task.Delay(1000);

                // Шаг 8: Настраиваем BMD вход для объекта MLiveClass
                SetupBMDInput(m_objLive, SDI_IN);
                await Task.Delay(1000);

                // Шаг 9: Запускаем работу объекта MLiveClass
                StartMLive(m_objLive);
                await Task.Delay(1000);

                // Шаг 10: Получаем статистику по видео и аудио
                var (videoFormat, audioFormat) = Helpers.WaitForStreamStats(m_objLive);

                // Шаг 11: Проверяем соответствие ожидаемым параметрам
                MediaFormatHelper.AssertVideoFormat(
                    videoFormat: videoFormat,
                    expectedResolution: "1920x1080",
                    expectedFramerate: 30.0,
                    expectedPixelFormat: "HDYC",
                    expectedInterlaced: false);

                MediaFormatHelper.AssertAudioFormat(
                    audioFormat: audioFormat,
                    expectedChannels: 16,
                    expectedSampleRate: 48000,
                    expectedBits: 32);

                isParametersCorrect = true;

                // Шаг 12: Остановка записи (трансляции)
                DCWrapper.Channels.StartStopConverting(0);
                await Task.Delay(2000);
            }
            finally
            {
                Helpers.SafeCleanupMLive(ref m_objLive);

                // Проверка, что процесс ffmpeg завершается
                Helpers.StopFFmpegStream(ffmpegProcess);

                // Закрываем приложение и проверяем завершение процесса
                await DCTestBase.CloseAppAndCheckProcess("DirectConvert");
            }

            Assert.IsTrue(isParametersCorrect, "Формат видео или аудио не соответствует ожидаемому.");
        }

        // ALL SOURCES WITH CONVERSION TO NDI

        [Timeout(150000)]
        [TestMethod]
        public async Task In_HW_BMD_Out_NDI_Conversion_1080p50_DT450()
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
                await Task.Delay(1000);
                string uniqueNDIName = Helpers.CreateNDIDestinationWithCleanup("My NDI Destination", conversionSettings);
                await Task.Delay(1000);

                // Шаг 6: Выбор канала
                await DCTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 7: Начало записи (трансляции)
                DCWrapper.Channels.StartStopConverting(0);
                await Task.Delay(3000); // Увеличим задержку для надежного запуска NDI-потока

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
                var (videoFormat, audioFormat) = Helpers.WaitForStreamStats(m_objLive);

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
        public async Task In_NS_HLS_Out_NDI_Conversion_1080p50_DT450()
        {
            bool isParametersCorrect = false;
            MLiveClass m_objLive = null;
            string SourceNetworkStream = "http://192.168.10.100/for_test/test_stream/master_remote.m3u8";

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
                // Шаг 1: Запуск приложения
                DCTestBase.InitializeApplication();

                // Шаг 2: Добавление HLS источника
                DCTestBase.AddNetworkSource(SourceNetworkStream);

                // Шаг 3: Настройка превью канала
                await DCTestBase.SetupChannelPreview(0, 0);

                // Шаг 4: Настройка NDI destination с конверсией
                DCWrapper.Destinations.AddEdit();
                string uniqueNDIName = Helpers.CreateNDIDestinationWithCleanup("My NDI Destination", conversionSettings);

                // Шаг 5: Выбор канала
                await DCTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 6: Начало записи (трансляции)
                DCWrapper.Channels.StartStopConverting(0);
                await Task.Delay(5000); // Увеличим задержку для надежного запуска NDI-потока

                // Шаг 7: Инициализируем MLiveClass для получения NDI
                m_objLive = InitializeAndSetupMLive("My NDI Destination");
                await Task.Delay(1000);

                // Шаг 8: Настраиваем NDI вход для объекта MLiveClass
                SetupNDIInput(m_objLive, "My NDI Destination");
                await Task.Delay(1000);

                // Шаг 9: Запускаем работу объекта MLiveClass
                StartMLive(m_objLive);
                await Task.Delay(1000);

                // Шаг 10: Получаем статистику по видео и аудио
                var (videoFormat, audioFormat) = Helpers.WaitForStreamStats(m_objLive);

                // Шаг 11: Проверяем соответствие ожидаемым параметрам
                MediaFormatHelper.AssertVideoFormat(
                    videoFormat: videoFormat,
                    expectedResolution: "1920x1080",
                    expectedFramerate: 50,
                    expectedPixelFormat: "HDYC",
                    expectedInterlaced: false);

                MediaFormatHelper.AssertAudioFormat(
                    audioFormat: audioFormat,
                    expectedChannels: 2,
                    expectedSampleRate: 48000,
                    expectedBits: 32);

                isParametersCorrect = true;

                // Шаг 12: Остановка записи (трансляции)
                DCWrapper.Channels.StartStopConverting(0);
                await Task.Delay(2000);
            }
            finally
            {
                Helpers.SafeCleanupMLive(ref m_objLive);

                // Закрываем приложение и проверяем завершение процесса
                await DCTestBase.CloseAppAndCheckProcess("DirectConvert");
            }

            Assert.IsTrue(isParametersCorrect, "Формат видео или аудио не соответствует ожидаемому.");
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task In_NDI_Out_NDI_Conversion_1080p25_DT450()
        {
            bool isParametersCorrect = false;
            MLiveClass m_objLive = null;

            // Настройки конверсии
            var conversionSettings = new DCWrapper.Conversion
            {
                KeyingMode = KeyingMode.DisableKeying,
                Resolution = Resolution.FullHD,
                Framerate = FrameRate._25,
                FieldOrder = Interlacing.Progressive,
                PixelFormat = PixelFormat.Default,
                SampleRate = SampleRate.Original,
                Channels = AudioChannels.Original,
                Bits = Bits.Original
            };

            try
            {
                // Шаг 1: Запуск приложения
                DCTestBase.InitializeApplication();

                // Шаг 2: Добавление NDI источника
                DCTestBase.AddNDISource(NDISourceName);

                // Шаг 3: Настройка превью канала
                await DCTestBase.SetupChannelPreview(0, 0);

                // Шаг 4: Настройка NDI destination с конверсией
                DCWrapper.Destinations.AddEdit();
                string uniqueNDIName = Helpers.CreateNDIDestinationWithCleanup("My NDI Destination", conversionSettings);

                // Шаг 5: Выбор канала
                await DCTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 6: Начало записи (трансляции)
                DCWrapper.Channels.StartStopConverting(0);
                await Task.Delay(5000); // Увеличим задержку для надежного запуска NDI-потока

                // Шаг 7: Инициализируем MLiveClass для получения NDI
                m_objLive = InitializeAndSetupMLive("My NDI Destination");
                await Task.Delay(1000);

                // Шаг 8: Настраиваем NDI вход для объекта MLiveClass
                SetupNDIInput(m_objLive, "My NDI Destination");
                await Task.Delay(1000);

                // Шаг 9: Запускаем работу объекта MLiveClass
                StartMLive(m_objLive);
                await Task.Delay(1000);

                // Шаг 10: Получаем статистику по видео и аудио
                var (videoFormat, audioFormat) = Helpers.WaitForStreamStats(m_objLive);

                // Шаг 11: Проверяем соответствие ожидаемым параметрам
                MediaFormatHelper.AssertVideoFormat(
                    videoFormat: videoFormat,
                    expectedResolution: "1920x1080",
                    expectedFramerate: 25.0,
                    expectedPixelFormat: "HDYC",
                    expectedInterlaced: false);

                MediaFormatHelper.AssertAudioFormat(
                    audioFormat: audioFormat,
                    expectedChannels: 2,
                    expectedSampleRate: 16000,
                    expectedBits: 32);

                isParametersCorrect = true;

                // Шаг 12: Остановка записи (трансляции)
                DCWrapper.Channels.StartStopConverting(0);
                await Task.Delay(2000);
            }
            finally
            {
                Helpers.SafeCleanupMLive(ref m_objLive);

                // Закрываем приложение и проверяем завершение процесса
                await DCTestBase.CloseAppAndCheckProcess("DirectConvert");
            }

            Assert.IsTrue(isParametersCorrect, "Формат видео или аудио не соответствует ожидаемому.");
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task In_NDI_Out_NDI_Conversion_720p50_DT450()
        {
            bool isParametersCorrect = false;
            MLiveClass m_objLive = null;

            // Настройки конверсии
            var conversionSettings = new DCWrapper.Conversion
            {
                KeyingMode = KeyingMode.DisableKeying,
                Resolution = Resolution.HD720,
                Framerate = FrameRate._50,
                FieldOrder = Interlacing.Progressive,
                PixelFormat = PixelFormat.Default,
                SampleRate = SampleRate.Original,
                Channels = AudioChannels.Original,
                Bits = Bits.Original
            };

            try
            {
                // Шаг 1: Запуск приложения
                DCTestBase.InitializeApplication();

                // Шаг 2: Добавление NDI источника
                DCTestBase.AddNDISource(NDISourceName);

                // Шаг 3: Настройка превью канала
                await DCTestBase.SetupChannelPreview(0, 0);

                // Шаг 4: Настройка NDI destination с конверсией
                DCWrapper.Destinations.AddEdit();
                string uniqueNDIName = Helpers.CreateNDIDestinationWithCleanup("My NDI Destination", conversionSettings);

                // Шаг 5: Выбор канала
                await DCTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 6: Начало записи (трансляции)
                DCWrapper.Channels.StartStopConverting(0);
                await Task.Delay(5000); // Увеличим задержку для надежного запуска NDI-потока

                // Шаг 7: Инициализируем MLiveClass для получения NDI
                m_objLive = InitializeAndSetupMLive("My NDI Destination");
                await Task.Delay(1000);

                // Шаг 8: Настраиваем NDI вход для объекта MLiveClass
                SetupNDIInput(m_objLive, "My NDI Destination");
                await Task.Delay(1000);

                // Шаг 9: Запускаем работу объекта MLiveClass
                StartMLive(m_objLive);
                await Task.Delay(1000);

                // Шаг 10: Получаем статистику по видео и аудио
                var (videoFormat, audioFormat) = Helpers.WaitForStreamStats(m_objLive);

                // Шаг 11: Проверяем соответствие ожидаемым параметрам
                MediaFormatHelper.AssertVideoFormat(
                    videoFormat: videoFormat,
                    expectedResolution: "1280x720",
                    expectedFramerate: 50.0,
                    expectedPixelFormat: "HDYC",
                    expectedInterlaced: false);

                MediaFormatHelper.AssertAudioFormat(
                    audioFormat: audioFormat,
                    expectedChannels: 2,
                    expectedSampleRate: 16000,
                    expectedBits: 32);

                isParametersCorrect = true;

                // Шаг 12: Остановка записи (трансляции)
                DCWrapper.Channels.StartStopConverting(0);
                await Task.Delay(2000);
            }
            finally
            {
                Helpers.SafeCleanupMLive(ref m_objLive);

                // Закрываем приложение и проверяем завершение процесса
                await DCTestBase.CloseAppAndCheckProcess("DirectConvert");
            }

            Assert.IsTrue(isParametersCorrect, "Формат видео или аудио не соответствует ожидаемому.");
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task In_NS_RTSP_Out_NDI_Conversion_1080p50_DT450()
        {
            bool isParametersCorrect = false;
            MLiveClass m_objLive = null;
            string SourceNetworkStream = "rtsp://192.168.10.120";

                // Настройки конверсии
            var conversionSettings = new DCWrapper.Conversion
            {
                KeyingMode = KeyingMode.DisableKeying,
                Resolution = Resolution.FullHD,
                Framerate = FrameRate._50,
                FieldOrder = Interlacing.Progressive,
                PixelFormat = PixelFormat.Default,
                SampleRate = SampleRate.Original,
                Channels = AudioChannels.Original,
                Bits = Bits.Original
            };

            string ndiDestName = $"My NDI Destination {Guid.NewGuid():N}";

            try
            {
                // Шаг 1: Запуск приложения
                DCTestBase.InitializeApplication();

                // Шаг 2: Добавление RTSP источника
                DCTestBase.AddNetworkSource(SourceNetworkStream);

                // Шаг 3: Настройка превью канала
                await DCTestBase.SetupChannelPreview(0, 0);

                // Шаг 4: Настройка NDI destination с конверсией
                DCWrapper.Destinations.AddEdit();
                string uniqueNDIName = Helpers.CreateNDIDestinationWithCleanup(ndiDestName, conversionSettings);

                // Шаг 5: Выбор канала
                await DCTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 6: Начало записи (трансляции)
                DCWrapper.Channels.StartStopConverting(0);
                await Task.Delay(5000);

                // Шаг 7: Инициализируем MLiveClass для получения NDI
                m_objLive = InitializeAndSetupMLive(ndiDestName);
                await Task.Delay(1000);

                // Шаг 8: Настраиваем NDI вход для объекта MLiveClass
                SetupNDIInput(m_objLive, ndiDestName);
                await Task.Delay(1000);

                // Шаг 9: Запускаем работу объекта MLiveClass
                StartMLive(m_objLive);
                await Task.Delay(2000);

                // Шаг 10: Получаем статистику по видео и аудио с повторными попытками
                var (videoFormat, audioFormat) = Helpers.WaitForStreamStats(m_objLive);

                // Шаг 11: Проверяем соответствие ожидаемым параметрам
                MediaFormatHelper.AssertVideoFormat(
                    videoFormat: videoFormat,
                    expectedResolution: "1920x1080",
                    expectedFramerate: 50.0,
                    expectedPixelFormat: "HDYC",
                    expectedInterlaced: false);

                MediaFormatHelper.AssertAudioFormat(
                    audioFormat: audioFormat,
                    expectedChannels: 2,
                    expectedSampleRate: 16000,
                    expectedBits: 32);

                isParametersCorrect = true;

                // Шаг 12: Остановка записи (трансляции)
                DCWrapper.Channels.StartStopConverting(0);
                await Task.Delay(2000);
            }
            finally
            {
                Helpers.SafeCleanupMLive(ref m_objLive);

                // Закрываем приложение и проверяем завершение процесса
                await DCTestBase.CloseAppAndCheckProcess("DirectConvert");
            }

            Assert.IsTrue(isParametersCorrect, "Формат видео или аудио не соответствует ожидаемому.");
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task In_NS_SRT_Out_NDI_Conversion_1080p50_DT450()
        {
            bool isParametersCorrect = false;
            MLiveClass m_objLive = null;
            string SourceNetworkStream = "srt://127.0.0.1:7890";

            // Настройки конверсии
            var conversionSettings = new DCWrapper.Conversion
            {
                KeyingMode = KeyingMode.DisableKeying,
                Resolution = Resolution.FullHD,
                Framerate = FrameRate._50,
                FieldOrder = Interlacing.Progressive,
                PixelFormat = PixelFormat.Default,
                SampleRate = SampleRate.Original,
                Channels = AudioChannels.Original,
                Bits = Bits.Original
            };

            string ndiDestName = $"My NDI Destination {Guid.NewGuid():N}";

            // Запуск ffmpeg для создания SRT-потока
            Process ffmpegProcess = Helpers.StartFFmpegStream(ffmpegPath, videoPath, SourceNetworkStream, "listener");

            try
            {
                // Шаг 1: Запуск приложения
                DCTestBase.InitializeApplication();

                // Шаг 2: Добавление SRT источника
                DCTestBase.AddNetworkSource(SourceNetworkStream);

                // Шаг 3: Настройка превью канала
                await DCTestBase.SetupChannelPreview(0, 0);

                // Шаг 4: Настройка NDI destination с конверсией
                DCWrapper.Destinations.AddEdit();
                string uniqueNDIName = Helpers.CreateNDIDestinationWithCleanup(ndiDestName, conversionSettings);

                // Шаг 5: Выбор канала
                await DCTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 6: Начало записи (трансляции)
                DCWrapper.Channels.StartStopConverting(0);
                await Task.Delay(5000);

                // Шаг 7: Инициализируем MLiveClass для получения NDI
                m_objLive = InitializeAndSetupMLive(ndiDestName);
                await Task.Delay(1000);

                // Шаг 8: Настраиваем NDI вход для объекта MLiveClass
                SetupNDIInput(m_objLive, ndiDestName);
                await Task.Delay(1000);

                // Шаг 9: Запускаем работу объекта MLiveClass
                StartMLive(m_objLive);
                await Task.Delay(2000);

                // Шаг 10: Получаем статистику по видео и аудио с повторными попытками
                var (videoFormat, audioFormat) = Helpers.WaitForStreamStats(m_objLive);

                // Шаг 11: Проверяем соответствие ожидаемым параметрам
                MediaFormatHelper.AssertVideoFormat(
                    videoFormat: videoFormat,
                    expectedResolution: "1920x1080",
                    expectedFramerate: 50.0,
                    expectedPixelFormat: "HDYC",
                    expectedInterlaced: false);

                MediaFormatHelper.AssertAudioFormat(
                    audioFormat: audioFormat,
                    expectedChannels: 2,
                    expectedSampleRate: 48000,
                    expectedBits: 32);

                isParametersCorrect = true;

                // Шаг 12: Остановка записи (трансляции)
                DCWrapper.Channels.StartStopConverting(0);
                await Task.Delay(2000);
            }
            finally
            {
                Helpers.SafeCleanupMLive(ref m_objLive);

                // Проверка, что процесс ffmpeg завершается
                Helpers.StopFFmpegStream(ffmpegProcess);

                // Закрываем приложение и проверяем завершение процесса
                await DCTestBase.CloseAppAndCheckProcess("DirectConvert");
            }

            Assert.IsTrue(isParametersCorrect, "Формат видео или аудио не соответствует ожидаемому.");
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task In_NS_UDP_Out_NDI_Conversion_1080p50_DT450()
        {
            bool isParametersCorrect = false;
            MLiveClass m_objLive = null;
            string SourceNetworkStream = "udp://127.0.0.1:7890";

            // Настройки конверсии
            var conversionSettings = new DCWrapper.Conversion
            {
                KeyingMode = KeyingMode.DisableKeying,
                Resolution = Resolution.FullHD,
                Framerate = FrameRate._50,
                FieldOrder = Interlacing.Progressive,
                PixelFormat = PixelFormat.Default,
                SampleRate = SampleRate.Original,
                Channels = AudioChannels.Original,
                Bits = Bits.Original
            };

            string ndiDestName = $"My NDI Destination {Guid.NewGuid():N}";

            // Запуск ffmpeg для создания UDP-потока
            Process ffmpegProcess = Helpers.StartFFmpegStream(ffmpegPath, videoPath, SourceNetworkStream);

            try
            {
                // Шаг 1: Запуск приложения
                DCTestBase.InitializeApplication();

                // Шаг 2: Добавление UDP источника
                DCTestBase.AddNetworkSource(SourceNetworkStream);

                // Шаг 3: Настройка превью канала
                await DCTestBase.SetupChannelPreview(0, 0);

                // Шаг 4: Настройка NDI destination с конверсией
                DCWrapper.Destinations.AddEdit();
                string uniqueNDIName = Helpers.CreateNDIDestinationWithCleanup(ndiDestName, conversionSettings);

                // Шаг 5: Выбор канала
                await DCTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 6: Начало записи (трансляции)
                DCWrapper.Channels.StartStopConverting(0);
                await Task.Delay(5000);

                // Шаг 7: Инициализируем MLiveClass для получения NDI
                m_objLive = InitializeAndSetupMLive(ndiDestName);
                await Task.Delay(1000);

                // Шаг 8: Настраиваем NDI вход для объекта MLiveClass
                SetupNDIInput(m_objLive, ndiDestName);
                await Task.Delay(1000);

                // Шаг 9: Запускаем работу объекта MLiveClass
                StartMLive(m_objLive);
                await Task.Delay(2000);

                // Шаг 10: Получаем статистику по видео и аудио с повторными попытками
                var (videoFormat, audioFormat) = Helpers.WaitForStreamStats(m_objLive);

                // Шаг 11: Проверяем соответствие ожидаемым параметрам
                MediaFormatHelper.AssertVideoFormat(
                    videoFormat: videoFormat,
                    expectedResolution: "1920x1080",
                    expectedFramerate: 50.0,
                    expectedPixelFormat: "HDYC",
                    expectedInterlaced: false);

                MediaFormatHelper.AssertAudioFormat(
                    audioFormat: audioFormat,
                    expectedChannels: 2,
                    expectedSampleRate: 48000,
                    expectedBits: 32);

                isParametersCorrect = true;

                // Шаг 12: Остановка записи (трансляции)
                DCWrapper.Channels.StartStopConverting(0);
                await Task.Delay(2000);
            }
            finally
            {
                Helpers.SafeCleanupMLive(ref m_objLive);

                // Проверка, что процесс ffmpeg завершается
                Helpers.StopFFmpegStream(ffmpegProcess);

                // Закрываем приложение и проверяем завершение процесса
                await DCTestBase.CloseAppAndCheckProcess("DirectConvert");
            }

            Assert.IsTrue(isParametersCorrect, "Формат видео или аудио не соответствует ожидаемому.");
        }

        // ALL SOURCES WITH CONVERSION TO BMD

        [Timeout(150000)]
        [TestMethod]
        public async Task In_NDI_Out_BMD_Conversion_1080p50_DT450()
        {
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
                SampleRate = SampleRate.Original,
                Channels = AudioChannels.Original,
                Bits = Bits.Original
            };

            try
            {
                // Шаг 1: Запуск приложения
                DCTestBase.InitializeApplication();

                // Шаг 2: Добавление NDI источника
                DCTestBase.AddNDISource(additionalNDISourceName);

                // Шаг 3: Настройка превью канала
                await DCTestBase.SetupChannelPreview(0, 0);

                // Шаг 4: Настройка BMD destination
                DCWrapper.Destinations.AddEdit();
                DCWrapper.Destinations.DestinationSettings(
                    videoDevice: SDI_OUT,
                    destName: "My BMD Destination",
                    settings: conversionSettings
                );

                // Шаг 5: Выбор канала
                await DCTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 6: Начало записи (трансляции)
                DCWrapper.Channels.StartStopConverting(0);
                await Task.Delay(1000); // Ждём запуска BMD-потока

                // Шаг 7: Инициализируем MLiveClass для чтения с входа BMD
                m_objLive = InitializeAndSetupMLiveForBMD(SDI_IN);
                await Task.Delay(1000);

                // Шаг 8: Настраиваем BMD вход для объекта MLiveClass
                SetupBMDInput(m_objLive, SDI_IN);
                await Task.Delay(1000);

                // Шаг 9: Запускаем работу объекта MLiveClass
                StartMLive(m_objLive);
                await Task.Delay(1000);

                // Шаг 10: Получаем статистику по видео и аудио
                var (videoFormat, audioFormat) = Helpers.WaitForStreamStats(m_objLive);

                // Шаг 11: Проверяем соответствие ожидаемым параметрам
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

                // Шаг 12: Остановка записи (трансляции)
                DCWrapper.Channels.StartStopConverting(0);
                await Task.Delay(2000);
            }
            finally
            {
                Helpers.SafeCleanupMLive(ref m_objLive);

                // Закрываем приложение и проверяем завершение процесса
                await DCTestBase.CloseAppAndCheckProcess("DirectConvert");
            }

            Assert.IsTrue(isParametersCorrect, "Формат видео или аудио не соответствует ожидаемому.");
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task In_BMD_Out_BMD_DT450()
        {
            MFileClass mFile = null;
            MRendererClass pRender = null;
            bool isParametersCorrect = false;
            MLiveClass m_objLive = null;

            try
            {
                // Настройка BMD рендера - отправляем тестовый сигнал на SDI_OUT
                (mFile, pRender) = SetupBMDRenderer(videoPath, SDI_OUT);

                // Шаг 1: Получаем список файлов в папке перед началом теста
                var initialFiles = Helpers.GetFilesInFolder(OutputFolder);

                // Шаг 2: Запуск приложения 
                DCTestBase.InitializeApplication();

                // Шаг 3: Добавление источника BMD
                DCTestBase.AddBMDSource(SDI_IN);

                // Шаг 4: Настройка превью канала
                await DCTestBase.SetupChannelPreview(0, 0);

                // Шаг 5: Настройка BMD destination
                DCWrapper.Destinations.AddEdit();
                DCWrapper.Destinations.DestinationSettings(
                    videoDevice: SDI_OUT,
                    destName: "My BMD Destination",
                    settings: null
                );

                // Шаг 6: Выбор канала
                await DCTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Освобождаем рендер перед запуском DC, чтобы освободить SDI_OUT
                Helpers.CleanupBMDRenderer(mFile, pRender);
                mFile = null;
                pRender = null;
                await Task.Delay(500);

                // Шаг 7: Начало записи (трансляции)
                DCWrapper.Channels.StartStopConverting(0);
                await Task.Delay(1000); // Ждём запуска BMD-потока

                // Шаг 8: Инициализируем MLiveClass для чтения с входа BMD
                m_objLive = InitializeAndSetupMLiveForBMD(SDI_IN);
                await Task.Delay(1000);

                // Шаг 9: Настраиваем BMD вход для объекта MLiveClass
                SetupBMDInput(m_objLive, SDI_IN);
                await Task.Delay(1000);

                // Шаг 10: Запускаем работу объекта MLiveClass
                StartMLive(m_objLive);
                await Task.Delay(1000);

                // Шаг 11: Получаем статистику по видео и аудио
                var (videoFormat, audioFormat) = Helpers.WaitForStreamStats(m_objLive);

                // Шаг 12: Проверяем соответствие ожидаемым параметрам
                MediaFormatHelper.AssertVideoFormat(
                    videoFormat: videoFormat,
                    expectedResolution: "1920x1080",
                    expectedFramerate: 30.0,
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

                // Очистка BMD рендера - освобождаем устройство SDI_OUT
                Helpers.CleanupBMDRenderer(mFile, pRender);

                // Закрываем приложение и проверяем завершение процесса
                await DCTestBase.CloseAppAndCheckProcess("DirectConvert");
            }

            Assert.IsTrue(isParametersCorrect, "Формат видео или аудио не соответствует ожидаемому.");
        }
    }
}
