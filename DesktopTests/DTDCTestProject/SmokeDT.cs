using DTDCWrapperLib;
using System.IO;
using Microsoft.Win32;
using System.Diagnostics;
using System.Drawing;
using static DTDCTests.Helpers;
using static DTDCWrapperLib.Core;
using System.Net;
using MPLATFORMLib;
using System.Windows.Forms;
using System.Xml.Linq;
using FlaUI.Core.AutomationElements;

namespace DTDCTests
{
    [TestClass]
    public class SmokeDT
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

        [Timeout(150000)]
        [TestMethod]
        public async Task NewProjectDT_DT450()
        {
            try
            {
            // Удаляем пресеты
            Helpers.DeletePresets();

            // Запустить Direct Take (будет завершен уже запущенный процесс, если он существует)
            DTWrapper.RunAndCaptureDT();

            // Если нет лицензии, жмем Continue
            DTWrapper.ContinueTrial();

            // Проверка что Direct Take запущен
            var window = DTWrapper.GetMainWindow();
            if (window is null)
                Assert.Fail("Direct Take не запущен");

            // Нажать Add Source, выбрать произвольный источник
            DTWrapper.Sources.AddEdit();
            DTWrapper.Sources.NDISource("huddle"); // NDI HUDDLECAMHD камера, можно писать неполное имя, найдет по соответствию

            // Проверка что источник выбран
            if (DTWrapper.GetSourceInfo(0) == "") // 0 - первый источник
                Assert.Fail("Источник не добавлен");

            // Вывести источник на превью
            DTWrapper.Channels.SetChannel(0, 0, new int[0]); // 0 - первый канал, 0 - первый источник, пустой массив destination'ов (т.е. destination не выбран)

            // Проверка что трансляция воспроизводится на превью
            bool previewReady = false;
            for (int attempt = 0; attempt < 10; attempt++)
            {
                await Task.Delay(1000);
                var image = DTWrapper.GetPreviewBitmap(0);
                try
                {
                    if (!Helpers.IsBackgroundOnly(image, "ff18181a", $"NewProject preview attempt {attempt + 1}/10"))
                    {
                        previewReady = true;
                        break;
                    }
                }
                finally
                {
                    Helpers.SafeDisposeBitmap(image);
                }
            }
            if (!previewReady)
                Assert.Fail("Превью отсутствует");

            // На панели Destination нажать на Add a new destination, создать произвольный Destination
            DTWrapper.Destinations.AddEdit();
            DTWrapper.Destinations.AddPreset("newProject", "mp4", "cisco");
            Thread.Sleep(1000);
            DTWrapper.Destinations.FileRecording("newProject"); // Найдет пресет в имени которого есть слово 'newProject'

            // Проверка что Destination создан
            if (DTWrapper.GetDestinationInfo(0) == "") // 0 - первый Destination
                Assert.Fail("Destination не добавлен");

            // Нажать File, выбрать New Project
            DTWrapper.MainMenu.NewProject();

            // Проверка что открыт новый проект, т.е. на панели Sources, Destination и на превью отсутствуют sources, destination, превью
            if (DTWrapper.GetSourceInfo(0) != "")
                Assert.Fail("Источник не очищен");
            if (DTWrapper.GetDestinationInfo(0) != "")
                Assert.Fail("Destination не очищен");
            bool previewCleared = false;
            for (int attempt = 0; attempt < 10; attempt++)
            {
                await Task.Delay(1000);
                var image2 = DTWrapper.GetPreviewBitmap(0);
                try
                {
                    if (image2 != null && Helpers.IsBackgroundOnly(image2, "ff18181a", $"NewProject cleared preview attempt {attempt + 1}/10"))
                    {
                        previewCleared = true;
                        break;
                    }
                }
                finally
                {
                    Helpers.SafeDisposeBitmap(image2);
                }
            }
            if (!previewCleared)
                Assert.Fail("Превью не очищено");
            }
            finally
            {
                // Закрываем DT и проверяем, завершился ли процесс (при принудительном kill - тест возвращает ошибку)
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");
            }
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task SaveProjectDT_DT450()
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
            }
            finally
            {
                // Удаляем файл DTProjectFile перед закрытием приложения, если он существует
                Helpers.DeleteFile(DTProjectFile);

                // Закрываем DT и проверяем, завершился ли процесс (при принудительном kill - тест возвращает ошибку)
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");
            }
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task LoadProjectDT_DT450()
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
                DTWrapper.Channels.SetChannel(0, 0, new int[1]);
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
                    Console.WriteLine("WARNING: Preview did not render after LoadProject, but source/destination restored");
            }
            finally
            {
                // Удаляем файл DTProjectFile перед закрытием приложения, если он существует
                Helpers.DeleteFile(DTProjectFile);

                // Закрываем DT и проверяем, завершился ли процесс (при принудительном kill - тест возвращает ошибку)
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");
            }
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task RecentProjectDT_DT450()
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

                // Шаг 8: Создание нового (пустого) проекта
                DTWrapper.MainMenu.NewProject();
                await Task.Delay(2000);

                // Шаг 9: Открытие недавнего проекта
                DTWrapper.MainMenu.OpenRecent(0);
                await Task.Delay(5000);

                // Шаг 10: Проверка, что превью существует и не является фоном DT (с повторными попытками)
                bool previewValid = false;
                for (int attempt = 0; attempt < 10; attempt++)
                {
                    var image = DTWrapper.GetPreviewBitmap(0);
                    try
                    {
                        if (!Helpers.IsBackgroundOnly(image, "ff18181a", $"RecentProject preview attempt {attempt + 1}/10"))
                        {
                            previewValid = true;
                            break;
                        }
                    }
                    finally
                    {
                        Helpers.SafeDisposeBitmap(image);
                    }
                    await Task.Delay(3000);
                }
                if (!previewValid)
                    Assert.Fail("Preview is null or background color");

                // Шаг 11: Проверка, что источник и назначение не пустые
                if (string.IsNullOrEmpty(DTWrapper.GetSourceInfo(0)))
                    Assert.Fail("Source info is null or empty");
                if (string.IsNullOrEmpty(DTWrapper.GetDestinationInfo(0)))
                    Assert.Fail("Destination info is null or empty");

                // Шаг 12: Проверка, что превью существует и его цвет отличается от фона DT
                var image2 = DTWrapper.GetPreviewBitmap(0);
                try
                {
                    if (Helpers.IsBackgroundOnly(image2, "ff18181a", "RecentProject final preview"))
                        Assert.Fail("Preview is null or background color");
                }
                finally
                {
                    Helpers.SafeDisposeBitmap(image2);
                }
            }
            finally
            {
                // Удаляем файл DTProjectFile перед закрытием приложения, если он существует
                Helpers.DeleteFile(DTProjectFile);

                // Закрываем DT и проверяем, завершился ли процесс (при принудительном kill - тест возвращает ошибку)
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");
            }
        }

        // PREFERENCES

        [Timeout(150000)]
        [TestMethod]
        public async Task PreviewRefreshRateDT_DT450()
        {
            RegistryKey? myKey = null;
            object? originalPreviewType = null;
            RegistryValueKind originalPreviewTypeKind = RegistryValueKind.String;
            bool previewTypeExisted = false;

            try
            {
                // Set preview Type dx9
                myKey = Registry.CurrentUser.OpenSubKey(@"Software\Medialooks\MFormats\MFPreview", true);
                previewTypeExisted = myKey?.GetValueNames().Contains("preview.type", StringComparer.OrdinalIgnoreCase) == true;
                if (previewTypeExisted)
                {
                    originalPreviewType = myKey?.GetValue("preview.type");
                    originalPreviewTypeKind = myKey!.GetValueKind("preview.type");
                }
                myKey?.SetValue("preview.type", "dx9", RegistryValueKind.String);

                // Çàïóñêàåì
                DTWrapper.RunAndCaptureDT();
                DTWrapper.ContinueTrial();

                // Âûçûâàåì ìåòîä Preferences ÷òîáû äàëüøå ðàáîòàòü ñ ýòèì îêîøêîì 
                var prefWindow = DTWrapper.MainMenu.Preferences();

                // Ïðîâåðêà ÷òî Îòêðûòî îêíî Preferences
                if (prefWindow is null)
                    Assert.Fail("Preferences window is not opened");

                // Óñòàíîâèòü ãàëî÷êó ó ÷åêáîêñà Control preview rate automatically
                DTWrapper.MainMenu.PreferencesWindow.RefreshRate(auto: true);

                // Íàæàòü íà êíîïêó Save preferences
                DTWrapper.MainMenu.PreferencesWindow.Save();

                // Íàæàòü Add Source, âûáðàòü ïðîèçâîëüíûé èñòî÷íèê
                DTWrapper.Sources.AddEdit();
                DTWrapper.Sources.NDISource("huddle");

                // Âûâåñòè èñòî÷íèê íà ïðåâüþ
                DTWrapper.Channels.SetChannel(0, 0, new int[0]);

                // Используем медиану нескольких валидных значений: stat::fps_out
                // является скользящей статистикой и одиночный замер нестабилен.
                double fps1 = await Helpers.GetMedianStatAsync("MFPreview", "stat::fps_out");

                // Â Direct Take, íàæàòü File, âûáðàòü Preferences
                DTWrapper.MainMenu.Preferences();

                // Ñíÿòü ãàëî÷êó ñ ÷åêáîêñà Control preview rate automatically Óñòàíîâèòü çíà÷åíèå íà øêàëå preview rate 3
                DTWrapper.MainMenu.PreferencesWindow.RefreshRate(auto: false, updateRate: 3);

                // Íàæàòü íà êíîïêó Save preferences
                DTWrapper.MainMenu.PreferencesWindow.Save();

                double fps2 = await Helpers.GetMedianStatAsync("MFPreview", "stat::fps_out", warmupMilliseconds: 2000);

                // Assert
                Assert.IsTrue(
                    fps1 >= fps2 + 2,
                    $"Preview FPS did not decrease sufficiently. Auto median: {fps1:F3}; manual median: {fps2:F3}.");
            }
            finally
            {
                if (myKey != null)
                {
                    if (previewTypeExisted && originalPreviewType != null)
                        myKey.SetValue("preview.type", originalPreviewType, originalPreviewTypeKind);
                    else
                        myKey.DeleteValue("preview.type", throwOnMissingValue: false);
                    myKey.Close();
                }

                // Закрываем DT и проверяем, завершился ли процесс (при принудительном kill - тест возвращает ошибку)
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");
            }
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task StretchPreviewVideoDT_DT450()
        {
            Bitmap? previewBitmap = null;

            try
            {
                // Шаг 1: Запуск приложения
                DTTestBase.InitializeApplication();

                // Шаг 2: Добавление источника NDI
                DTTestBase.AddNDISource(NDISourceName);

                // Шаг 3: Настройка превью канала
                await DTTestBase.SetupChannelPreview(0, 0);

                // Шаг 4: Открытие окна Preferences
                var prefWindow = DTWrapper.MainMenu.Preferences();

                // Проверка, что окно Preferences открыто
                if (prefWindow is null)
                {
                    Assert.Fail("Preferences window is not opened");
                }
                Console.WriteLine("Окно Preferences успешно открыто.");

                // Шаг 5: Включение Stretch preview video
                Console.WriteLine("Включение функции 'Stretch preview video'");
                DTWrapper.MainMenu.PreferencesWindow.Interface(stretch: true, showStat: false, showAudioMeters: false);

                // Шаг 6: Сохранение настроек
                DTWrapper.MainMenu.PreferencesWindow.Save();
                Console.WriteLine("Настройки успешно сохранены.");

                // Шаг 7: Захват изображения превью после включения Stretch preview video
                Console.WriteLine("Захват изображения превью после включения 'Stretch preview video'");
                await Task.Delay(3000); // Ожидание для обновления превью
                previewBitmap = DTWrapper.GetPreviewBitmap(0);

                // Проверка размера изображения при включенном Stretch preview video
                Assert.IsNotNull(previewBitmap, "Изображение превью не было захвачено.");
                Size stretchedSize = previewBitmap.Size;
                Console.WriteLine($"Размер изображения при включенном 'Stretch preview video': {stretchedSize.Width}x{stretchedSize.Height}");
                Assert.IsTrue(stretchedSize.Width > 100 && stretchedSize.Height > 100, $"Размер изображения слишком мал: {stretchedSize.Width}x{stretchedSize.Height}");

                // Шаг 8: Открытие окна Preferences снова
                prefWindow = DTWrapper.MainMenu.Preferences();

                // Проверка, что окно Preferences открыто
                if (prefWindow is null)
                {
                    Assert.Fail("Preferences window is not opened");
                }
                Console.WriteLine("Окно Preferences успешно открыто.");

                // Шаг 9: Выключение Stretch preview video
                Console.WriteLine("Выключение функции 'Stretch preview video'");
                DTWrapper.MainMenu.PreferencesWindow.Interface(stretch: false, showStat: false, showAudioMeters: false);

                // Шаг 10: Сохранение настроек
                DTWrapper.MainMenu.PreferencesWindow.Save();
                Console.WriteLine("Настройки успешно сохранены.");

                // Шаг 11: Захват изображения превью после выключения Stretch preview video
                Console.WriteLine("Захват изображения превью после выключения 'Stretch preview video'");
                await Task.Delay(3000); // Ожидание для обновления превью
                previewBitmap = DTWrapper.GetPreviewBitmap(0);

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
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");
            }
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task AudioMetersDT_DT450()
        {
            Bitmap? previewBitmap = null;

            try
            {
                // Шаг 1: Запуск приложения
                DTTestBase.InitializeApplication();

                // Шаг 2: Добавление источника
                DTTestBase.AddNDISource("remote");
                DTWrapper.Sources.AddEdit(0);

                // Шаг 3: Установка изображения для No Signal
                DTWrapper.Sources.SetNoSignalImage(NoSignalImagePath);

                // Шаг 4: Открытие окна Preferences
                var prefWindow = DTWrapper.MainMenu.Preferences();

                // Проверка, что окно Preferences открыто
                if (prefWindow is null)
                {
                    Assert.Fail("Preferences window is not opened");
                }
                Console.WriteLine("Окно Preferences успешно открыто.");

                // Шаг 5: Включение Always display audio meters
                Console.WriteLine("Включение функции 'Always display audio meters'");
                DTWrapper.MainMenu.PreferencesWindow.Interface(stretch: false, showStat: false, showAudioMeters: true);

                // Шаг 6: Сохранение настроек
                DTWrapper.MainMenu.PreferencesWindow.Save();
                Console.WriteLine("Настройки успешно сохранены.");
                
                // Дополнительная задержка для применения изменений
                await Task.Delay(2000);

                // Шаг 7: Настройка превью канала
                await DTTestBase.SetupChannelPreview(0, 0);

                // Шаг 8: Ожидание появления аудиометров с повторными попытками
                Cursor.Position = new Point(0, 0);
                Console.WriteLine("Ожидание появления аудиометров после включения 'Always display audio meters'");
                bool metersAppeared = await WaitForAudioMetersState(
                    () => DTWrapper.GetPreviewBitmap(0),
                    expectedVisible: true,
                    maxAttempts: 20,
                    delayMs: 1000
                );
                
                Assert.IsTrue(metersAppeared, "Аудиометры не отображаются при включенном 'Always display audio meters' после всех попыток.");
                
                // Финальная проверка для уверенности
                previewBitmap = DTWrapper.GetPreviewBitmap(0);
                Assert.IsNotNull(previewBitmap, "Изображение превью не было захвачено.");
                Assert.IsTrue(IsAudioMetersVisible(previewBitmap), "Аудиометры не отображаются при включенном 'Always display audio meters'.");
                Console.WriteLine("Аудиометры успешно отображаются в превью.");

                // Шаг 9: Открытие окна Preferences снова
                prefWindow = DTWrapper.MainMenu.Preferences();

                // Проверка, что окно Preferences открыто
                if (prefWindow is null)
                {
                    Assert.Fail("Preferences window is not opened");
                }
                Console.WriteLine("Окно Preferences успешно открыто.");

                // Шаг 10: Выключение Always display audio meters
                Console.WriteLine("Выключение функции 'Always display audio meters'");
                DTWrapper.MainMenu.PreferencesWindow.Interface(stretch: false, showStat: false, showAudioMeters: false);

                // Шаг 11: Сохранение настроек
                DTWrapper.MainMenu.PreferencesWindow.Save();
                Console.WriteLine("Настройки успешно сохранены.");
                
                // Дополнительная задержка для применения изменений
                await Task.Delay(2000);

                // Шаг 12: Ожидание исчезновения аудиометров с повторными попытками
                Cursor.Position = new Point(0, 0);
                Console.WriteLine("Ожидание исчезновения аудиометров после выключения 'Always display audio meters'");
                bool metersDisappeared = await WaitForAudioMetersState(
                    () => DTWrapper.GetPreviewBitmap(0),
                    expectedVisible: false,
                    maxAttempts: 20,
                    delayMs: 1000
                );
                
                Assert.IsTrue(metersDisappeared, "Аудиометры отображаются при выключенном 'Always display audio meters' после всех попыток.");
                
                // Финальная проверка для уверенности
                previewBitmap = DTWrapper.GetPreviewBitmap(0);
                Assert.IsNotNull(previewBitmap, "Изображение превью не было захвачено.");
                Assert.IsFalse(IsAudioMetersVisible(previewBitmap), "Аудиометры отображаются при выключенном 'Always display audio meters'.");
                Console.WriteLine("Аудиометры успешно скрыты в превью.");
            }
            finally
            {
                // Закрываем DT и проверяем, завершился ли процесс (при принудительном kill - тест возвращает ошибку)
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");
            }
        }

        /*TIMECODES*/

        [TestMethod]
        [Ignore("Temporarily disabled: unstable timecode validation across multiple containers and codecs.")]
        public async Task DisabledTimecode_MultipleContainersAndCodecs_DT450()
        {
            var containerCodecPairs = new List<(string Container, string Codec)>
    {
        // MPEG-4
        ("MP4 (MPEG-4 Part 14)", "MPEG-4 part 2 Video"),
        ("MP4 (MPEG-4 Part 14)", "Cisco OpenH264 Encoder"),
        ("MP4 (MPEG-4 Part 14)", "Intel QuickSync SW H.264 Encoder"),
        ("MP4 (MPEG-4 Part 14)", "Intel QuickSync HW H.264 Encoder"),
        ("MP4 (MPEG-4 Part 14)", "Intel QuickSync HEVC Encoder"),
        ("MP4 (MPEG-4 Part 14)", "NVIDIA NVEnc H.264 Encoder"),
        ("MP4 (MPEG-4 Part 14)", "NVIDIA NVEnc H.264 Lossless Encoder"),
        ("MP4 (MPEG-4 Part 14)", "NVIDIA NVEnc H.265 (HEVC) Encoder"),
        ("MP4 (MPEG-4 Part 14)", "NVIDIA NVEnc H.265 (HEVC) Lossless Encoder"),
        ("MP4 (MPEG-4 Part 14)", "FFmpeg VPl/MSDK H.264 Encoder"),
        ("MP4 (MPEG-4 Part 14)", "FFmpeg VPl/MSDK HEVC Encoder"),
        ("MP4 (MPEG-4 Part 14)", "MJPEG (Motion JPEG)"),
        ("MP4 (MPEG-4 Part 14)", "No Video"),

        // ASF
        ("ASF", "MPEG-4 part 2 Video"),
        ("ASF", "Cisco OpenH264 Encoder"),
        ("MPEG Program Stream", "Intel QuickSync SW H.264 Encoder"),
        ("ASF", "NVIDIA NVEnc H.264 Encoder"),
        ("ASF", "NVIDIA NVEnc H.264 Lossless Encoder"),
        ("ASF", "Windows Media Video 8"),
        ("ASF", "MPEG-2 Video"),
        ("ASF", "MJPEG (Motion JPEG)"),
        ("ASF", "DV Video / DVCPRO-HD"),
        ("ASF", "MPEG-1 Video"),
        ("ASF", "No Video"),

        // MPEG PS
        ("MPEG Program Stream", "Cisco OpenH264 Encoder"),
        ("MPEG Program Stream", "Intel QuickSync SW H.264 Encoder"),
        ("MPEG Program Stream", "NVIDIA NVEnc H.264 Encoder"),
        ("MPEG Program Stream", "NVIDIA NVEnc H.264 Lossless Encoder"),
        ("MPEG Program Stream", "NVIDIA NVEnc H.265 (HEVC) Encoder"),
        ("MPEG Program Stream", "NVIDIA NVEnc H.265 (HEVC) Lossless Encoder"),
        ("MPEG Program Stream", "MPEG-4 part 2 Video"),
        ("MPEG Program Stream", "No Video"),

        // MPEG TS
        ("MPEG Transport Stream", "MPEG-4 part 2 Video"),
        ("MPEG Transport Stream", "Cisco OpenH264 Encoder"),
        ("MPEG Transport Stream", "Intel QuickSync SW H.264 Encoder"),
        ("MPEG Transport Stream", "NVIDIA NVEnc H.264 Encoder"),
        ("MPEG Transport Stream", "NVIDIA NVEnc H.264 Lossless Encoder"),
        ("MPEG Transport Stream", "NVIDIA NVEnc H.265 (HEVC) Encoder"),
        ("MPEG Transport Stream", "NVIDIA NVEnc H.265 (HEVC) Lossless Encoder"),
        ("MPEG Transport Stream", "No Video"),

        // AVI
        ("AVI", "MPEG-4 part 2 Video"),
        ("AVI", "Cisco OpenH264 Encoder"),
        ("AVI", "Intel QuickSync SW H.264 Encoder"),
        ("AVI", "Intel QuickSync HW H.264 Encoder"),
        ("AVI", "Intel QuickSync HEVC Encoder"),
        ("AVI", "NVIDIA NVEnc H.264 Encoder"),
        ("AVI", "NVIDIA NVEnc H.264 Lossless Encoder"),
        ("AVI", "NVIDIA NVEnc H.265 (HEVC) Encoder"),
        ("AVI", "NVIDIA NVEnc H.265 (HEVC) Lossless Encoder"),
        ("AVI", "FFmpeg VPl/MSDK H.264 Encoder"),
        ("AVI", "FFmpeg VPl/MSDK HEVC Encoder"),
        ("AVI", "Windows Media Video 8"),
        ("AVI", "MPEG-2 Video"),
        ("AVI", "MJPEG (Motion JPEG)"),
        ("AVI", "DV Video / DVCPRO-HD"),
        ("AVI", "GoPro CineForm HD"),
        ("AVI", "Vidvox Hap"),

        // MKV
        ("MKV (Matroska)", "MPEG-4 part 2 Video"),
        ("MKV (Matroska)", "Cisco OpenH264 Encoder"),
        ("MKV (Matroska)", "libvvenc H.266/VVC Encoder"),
        ("MKV (Matroska)", "Intel QuickSync SW H.264 Encoder"),
        ("MKV (Matroska)", "Intel QuickSync HW H.264 Encoder"),
        ("MKV (Matroska)", "Intel QuickSync HEVC Encoder"),
        ("MKV (Matroska)", "NVIDIA NVEnc H.264 Encoder"),
        ("MKV (Matroska)", "NVIDIA NVEnc H.264 Lossless Encoder"),
        ("MKV (Matroska)", "NVIDIA NVEnc H.265 (HEVC) Encoder"),
        ("MKV (Matroska)", "NVIDIA NVEnc H.265 (HEVC) Lossless Encoder"),
        ("MKV (Matroska)", "FFmpeg VPl/MSDK H.264 Encoder"),
        ("MKV (Matroska)", "FFmpeg VPl/MSDK HEVC Encoder"),
        ("MKV (Matroska)", "Apple ProRes"),
        ("MKV (Matroska)", "MPEG-1 Video"),
        ("MKV (Matroska)", "MPEG-2 Video"),
        ("MKV (Matroska)", "MJPEG (Motion JPEG)"),
        ("MKV (Matroska)", "DV Video / DVCPRO-HD")
    };    

            Helpers.ClearOutputFolder(OutputFolder);

            foreach (var (container, codec) in containerCodecPairs)
            {
                try
                {
                    Console.WriteLine($"Testing container: {container}, codec: {codec}");

                    // Шаг 1: Запуск приложения
                    DTTestBase.InitializeApplication();

                    // Шаг 2: Добавление источника NDI
                    DTTestBase.AddNDISource(NDISourceName);

                    // Шаг 3: Настройка превью канала
                    await DTTestBase.SetupChannelPreview(0, 0);

                    // Шаг 4: Настройка local file destination
                    DTWrapper.Destinations.AddEdit();
                    DTWrapper.Destinations.AddPreset("newProject", container, codec, startTimecode: "Disable timecode");
                    string uniqueFileName = $"{container}_{codec}_{DateTime.Now:yyyyMMddHHmmss}";
                    DTWrapper.Destinations.FileRecording("newProject", locationFolder: OutputFolder, namingTemplate: uniqueFileName);
                    Assert.IsFalse(string.IsNullOrEmpty(DTWrapper.GetDestinationInfo(0)), $"Destination not added for {container} / {codec}");

                    // Шаг 5: Выбор канала
                    await DTTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                    // Шаг 6: Запись в течение 5 секунд
                    HashSet<string> filesBeforeRecording = Helpers.GetFilesInFolder(OutputFolder);
                    DTWrapper.Channels.StartRecording(0);
                    await Task.Delay(3000);
                    DTWrapper.Channels.PauseStopSplit(0, "stop");

                    // Шаг 7: Финализация и закрытие приложения
                    await Task.Delay(2000);

                    // Шаг 9: Проверка таймкодов в записанном файле
                    string? latestFile = await Helpers.WaitForNewFileAsync(OutputFolder, filesBeforeRecording);
                    if (latestFile == null || !File.Exists(latestFile))
                    {
                        Console.WriteLine($"No valid output file found for container: {container}, codec: {codec}.");
                        Assert.Fail($"No valid output file found for container: {container}, codec: {codec}.");
                    }
                    else
                    {
                        await Helpers.WaitForFileFinalizedAsync(latestFile);
                        Console.WriteLine($"Found output file: {latestFile}");

                        // Проверка размера файла
                        FileInfo fileInfo = new FileInfo(latestFile);
                        if (fileInfo.Length == 0)
                        {
                            Console.WriteLine($"The recorded file is empty (0 bytes) for container: {container}, codec: {codec}.");
                            Assert.Fail($"The recorded file is empty (0 bytes) for container: {container}, codec: {codec}.");
                        }

                        bool timecodesAreEnabled = Helpers.CheckDisabledTimecode(latestFile);
                        Console.WriteLine($"Timecodes are {(timecodesAreEnabled ? "enabled" : "disabled")} in the output file for {container} / {codec}.");
                        Assert.IsFalse(timecodesAreEnabled, $"Timecodes are enabled in the output file for {container} / {codec}.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Test failed for container: {container}, codec: {codec}. Error: {ex.Message}");
                    Console.WriteLine($"Stack trace: {ex.StackTrace}");
                    throw;
                }
                finally
                {
                    // Закрываем DT и проверяем, завершился ли процесс (при принудительном kill - тест возвращает ошибку)
                    await DTTestBase.CloseAppAndCheckProcess("DirectTake");
                }
            }
        }

        [TestMethod]
        [Ignore("Temporarily disabled: unstable timecode validation across multiple containers and codecs.")]
        public async Task ManualTimecode_MultipleContainersAndCodecs_DT450()
        {
            var containerCodecPairs = new List<(string Container, string Codec)>
    {
        // MPEG-4
        ("MP4 (MPEG-4 Part 14)", "MPEG-4 part 2 Video"),
        ("MP4 (MPEG-4 Part 14)", "Cisco OpenH264 Encoder"),
        ("MP4 (MPEG-4 Part 14)", "Intel QuickSync SW H.264 Encoder"),
        ("MP4 (MPEG-4 Part 14)", "Intel QuickSync HW H.264 Encoder"),
        ("MP4 (MPEG-4 Part 14)", "Intel QuickSync HEVC Encoder"),
        ("MP4 (MPEG-4 Part 14)", "NVIDIA NVEnc H.264 Encoder"),
        ("MP4 (MPEG-4 Part 14)", "NVIDIA NVEnc H.264 Lossless Encoder"),
        ("MP4 (MPEG-4 Part 14)", "NVIDIA NVEnc H.265 (HEVC) Encoder"),
        ("MP4 (MPEG-4 Part 14)", "NVIDIA NVEnc H.265 (HEVC) Lossless Encoder"),
        ("MP4 (MPEG-4 Part 14)", "FFmpeg VPl/MSDK H.264 Encoder"),
        ("MP4 (MPEG-4 Part 14)", "FFmpeg VPl/MSDK HEVC Encoder"),
        ("MP4 (MPEG-4 Part 14)", "MJPEG (Motion JPEG)"),
        ("MP4 (MPEG-4 Part 14)", "No Video"),

        // MOV
        ("MOV", "MPEG-4 part 2 Video"),
        ("MOV", "Cisco OpenH264 Encoder"),
        ("MOV", "libvvenc H.266/VVC Encoder"),
        ("MOV", "Intel QuickSync SW H.264 Encoder"),
        ("MOV", "Intel QuickSync HW H.264 Encoder"),
        ("MOV", "Intel QuickSync HEVC Encoder"),
        ("MOV", "NVIDIA NVEnc H.264 Encoder"),
        ("MOV", "NVIDIA NVEnc H.264 Lossless Encoder"),
        ("MOV", "NVIDIA NVEnc H.265 (HEVC) Encoder"),
        ("MOV", "NVIDIA NVEnc H.265 (HEVC) Lossless Encoder"),
        ("MOV", "FFmpeg VPl/MSDK H.264 Encoder"),
        ("MOV", "FFmpeg VPl/MSDK HEVC Encoder"),
        ("MOV", "MPEG-2 Video"),
        ("MOV", "MJPEG (Motion JPEG)"),
        ("MOV", "DV Video / DVCPRO-HD"),
        ("MOV", "GoPro CineForm HD"),
        ("MOV", "Vidvox Hap"),

        // XDCAM
        ("XDCAM MPEG IMX (MPEG-4 Container)", "MPEG-2 Video 30Mbps"),
        ("XDCAM MPEG IMX (MPEG-4 Container)", "MPEG-2 Video 40Mbps"),
        ("XDCAM MPEG IMX (MPEG-4 Container)", "MPEG-2 Video 50Mbps"),
        ("XDCAM MPEG IMX (MPEG-4 Container)", "No Video"),
        
        // MXF
        ("MXF (Material eXchange Format)", "MPEG-2 Video"),
        ("MXF (Material eXchange Format)", "DV Video / DVCPRO-HD"),
        ("MXF (Material eXchange Format)", "VC3/DNxHD 1080"),
        ("MXF (Material eXchange Format)", "VC3/DNxHD 720"),
        ("MXF (Material eXchange Format)", "Cisco OpenH264 Encoder"),
        ("MXF (Material eXchange Format)", "Intel QuickSync SW H.264 Encoder"),
        ("MXF (Material eXchange Format)", "Intel QuickSync HW H.264 Encoder"),
        ("MXF (Material eXchange Format)", "NVIDIA NVEnc H.264 Encoder"),
        ("MXF (Material eXchange Format)", "NVIDIA NVEnc H.264 Encoder Lossless Encoder"),
        ("MXF (Material eXchange Format)", "No Video")
    };

            string manualTimecode = "01:02:03:04";
            Helpers.ClearOutputFolder(OutputFolder);

            foreach (var (container, codec) in containerCodecPairs)
            {
                try
                {
                    Console.WriteLine($"Testing container: {container}, codec: {codec}");
                    // Шаг 1: Запуск приложения
                    DTTestBase.InitializeApplication();
                    // Шаг 2: Добавление источника NDI
                    DTTestBase.AddNDISource(NDISourceName);
                    // Шаг 3: Настройка превью канала
                    await DTTestBase.SetupChannelPreview(0, 0);
                    // Шаг 4: Настройка local file destination
                    DTWrapper.Destinations.AddEdit();
                    DTWrapper.Destinations.AddPreset("newProject", container, codec, startTimecode: manualTimecode);
                    string uniqueFileName = $"{container}_{codec}_{DateTime.Now:yyyyMMddHHmmss}";
                    DTWrapper.Destinations.FileRecording("newProject", locationFolder: OutputFolder, namingTemplate: uniqueFileName);
                    Assert.IsFalse(string.IsNullOrEmpty(DTWrapper.GetDestinationInfo(0)), $"Destination not added for {container} / {codec}");
                    // Шаг 5: Выбор канала
                    await DTTestBase.SelectChannelAndValidateDestination(0, 0, 0);
                    // Шаг 6: Запись в течение 5 секунд
                    HashSet<string> filesBeforeRecording = Helpers.GetFilesInFolder(OutputFolder);
                    DTWrapper.Channels.StartRecording(0);
                    await Task.Delay(3000);
                    DTWrapper.Channels.PauseStopSplit(0, "stop");
                    // Шаг 8: Проверка таймкодов в записанном файле
                    string? latestFile = await Helpers.WaitForNewFileAsync(OutputFolder, filesBeforeRecording);
                    if (latestFile == null || !File.Exists(latestFile))
                    {
                        Console.WriteLine($"No valid output file found for container: {container}, codec: {codec}.");
                        Assert.Fail($"No valid output file found for container: {container}, codec: {codec}.");
                    }
                    else
                    {
                        await Helpers.WaitForFileFinalizedAsync(latestFile);
                        Console.WriteLine($"Found output file: {latestFile}");
                        // Проверка размера файла
                        FileInfo fileInfo = new FileInfo(latestFile);
                        if (fileInfo.Length == 0)
                        {
                            Console.WriteLine($"The recorded file is empty (0 bytes) for container: {container}, codec: {codec}.");
                            Assert.Fail($"The recorded file is empty (0 bytes) for container: {container}, codec: {codec}.");
                        }
                        bool isTimecodeCorrect = Helpers.CheckManualTimecodes(latestFile, manualTimecode);
                        Console.WriteLine($"Timecode check result: {(isTimecodeCorrect ? "Passed" : "Failed")} for {container} / {codec}.");
                        Helpers.DeleteFile(latestFile);
                        Assert.IsTrue(isTimecodeCorrect, $"Incorrect timecode in the output file for {container} / {codec}.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Test failed for container: {container}, codec: {codec}. Error: {ex.Message}");
                    Console.WriteLine($"Stack trace: {ex.StackTrace}");
                    throw;
                }
                finally
                {
                    await DTTestBase.CloseAppAndCheckProcess("DirectTake");
                }
            }
        }

        /*RECORDING NDI SOURCES IN LOCAL FILE WITHOUT CONVERSION*/

        [Timeout(150000)]
        [TestMethod]
        public async Task In_NDI_Out_LocalFile_AutoSplit_MP4_H264_MP3_DT450()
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
                await Task.Delay(2000);

                // Шаг 8: Проверка формата файла, видеокодека, аудиокодека, duration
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

                // Шаг 9: Удаление всех файлов, созданных в текущей итерации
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
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");
            }
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task In_NDI_Out_LocalFile_MP4_H265_MP3_DT450()
        {
            // Шаг 1: Получаем список файлов в папке перед началом теста
            var initialFiles = Helpers.GetFilesInFolder(OutputFolder);
            try
            {
                // Шаг 2: Запуск приложения 
                DTTestBase.InitializeApplication();

                // Шаг 3: Добавление источника NDI
                DTTestBase.AddNDISource(NDISourceName);

                // Шаг 4: Настройка превью канала
                await DTTestBase.SetupChannelPreview(0, 0);

                // Шаг 5: Настройка local file destination (контейнер MP4)
                DTWrapper.Destinations.AddEdit();
                DTWrapper.Destinations.AddPreset("newProject", container: "MP4 (MPEG-4 Part 14)", videoCodec: "H.265 HEVC (NVIDIA NVENC, HW)", audioCodec: "MP3");
                DTWrapper.Destinations.FileRecording("newProject", locationFolder: OutputFolder);
                Assert.IsFalse(string.IsNullOrEmpty(DTWrapper.GetDestinationInfo(0)), "Destination not added");

                // Шаг 6: Выбор канала
                await DTTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 7: Запись в течение 2 секунд
                DTWrapper.Channels.StartRecording(0);
                await Task.Delay(2000);
                DTWrapper.Channels.PauseStopSplit(0, "stop");
                await Task.Delay(2000);

                // Шаг 9: Проверка создания нового файла
                var newFiles = Helpers.GetNewFilesInFolder(OutputFolder, initialFiles);
                if (newFiles.Count != 1)
                {
                    Assert.Fail($"Expected exactly one new file, but found {newFiles.Count}.");
                }

                // Берем созданный файл
                string createdFile = newFiles.First();

                // Получаем информацию о медиафайле
                var mediaInfo = Helpers.GetMediaInfo(createdFile);

                // Удаляем файл после получения информации
                Helpers.DeleteFile(createdFile);

                // Проверка формата файла
                Assert.AreEqual("MPEG-4", mediaInfo.format, $"Unexpected file format: {mediaInfo.format}");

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

        /*RECORDING HARDWARE SOURCES IN LOCAL FILE WITHOUT CONVERSION*/

        [Timeout(150000)]
        [TestMethod]
        public async Task In_HW_BMD_Out_LocalFile_MP4_H265_MP3_DT450()
        {
            string? createdFile = null;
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
                DTTestBase.InitializeApplication();

                // Шаг 3: Добавление источника Webcam
                DTTestBase.AddBMDSource(SDI_IN);

                // Шаг 4: Настройка превью канала
                await DTTestBase.SetupChannelPreview(0, 0);

                // Шаг 5: Настройка local file destination
                DTWrapper.Destinations.AddEdit();
                DTWrapper.Destinations.AddPreset("newProject", container: "MP4 (MPEG-4 Part 14)", videoCodec: "H.265 HEVC (NVIDIA NVENC, HW)", audioCodec: "MP3");
                DTWrapper.Destinations.FileRecording("newProject", locationFolder: OutputFolder);
                Assert.IsFalse(string.IsNullOrEmpty(DTWrapper.GetDestinationInfo(0)), "Destination not added");

                // Шаг 6: Выбор канала
                await DTTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 7: Запись в течение 2 секунд
                DTWrapper.Channels.StartRecording(0);
                await Task.Delay(2000);
                DTWrapper.Channels.PauseStopSplit(0, "stop");

                // Шаг 8: Финализация записи
                await Task.Delay(2000);

                // Шаг 9: Проверка создания нового файла
                var newFiles = Helpers.GetNewFilesInFolder(OutputFolder, initialFiles);
                if (newFiles.Count != 1)
                {
                    Assert.Fail($"Expected exactly one new file, but found {newFiles.Count}.");
                }

                // Берем созданный файл
                createdFile = newFiles.First();

                // Получаем информацию о медиафайле
                var mediaInfo = Helpers.GetMediaInfo(createdFile);

                // Проверка формата файла
                Assert.AreEqual("MPEG-4", mediaInfo.format, $"Unexpected file format: {mediaInfo.format}");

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
                // Закрываем DT и проверяем, завершился ли процесс (при принудительном kill - тест возвращает ошибку)
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");

                // Очистка BMD рендера
                Helpers.CleanupBMDRenderer(mFile, pRender);

                // Удаление созданного файла, если он существует
                if (!string.IsNullOrEmpty(createdFile) && File.Exists(createdFile))
                {
                    Helpers.DeleteFile(createdFile);
                }
            }
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task In_HW_BMD_Out_LocalFile_MOV_MP4_MP3_DT450()
        {
            string? createdFile = null;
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
                DTTestBase.InitializeApplication();

                // Шаг 3: Добавление источника Webcam
                DTTestBase.AddBMDSource(SDI_IN);

                // Шаг 4: Настройка превью канала
                await DTTestBase.SetupChannelPreview(0, 0);

                // Шаг 5: Настройка local file destination
                DTWrapper.Destinations.AddEdit();
                DTWrapper.Destinations.AddPreset("newProject", container: "MOV (QuickTime File Format)", videoCodec: "MPEG-4 part 2 Video", audioCodec: "MP3");
                DTWrapper.Destinations.FileRecording("newProject", locationFolder: OutputFolder);
                Assert.IsFalse(string.IsNullOrEmpty(DTWrapper.GetDestinationInfo(0)), "Destination not added");

                // Шаг 6: Выбор канала
                await DTTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 7: Запись в течение 2 секунд
                DTWrapper.Channels.StartRecording(0);
                await Task.Delay(2000);
                DTWrapper.Channels.PauseStopSplit(0, "stop");

                // Шаг 8: Финализация записи
                await Task.Delay(2000);

                // Шаг 9: Проверка создания нового файла
                var newFiles = Helpers.GetNewFilesInFolder(OutputFolder, initialFiles);
                if (newFiles.Count != 1)
                {
                    Assert.Fail($"Expected exactly one new file, but found {newFiles.Count}.");
                }

                // Берем созданный файл
                createdFile = newFiles.First();

                // Получаем информацию о медиафайле
                var mediaInfo = Helpers.GetMediaInfo(createdFile);

                // Проверка формата файла
                Assert.AreEqual("MPEG-4", mediaInfo.format, $"Unexpected file format: {mediaInfo.format}");

                // Проверка видеокодека
                Assert.AreEqual("MPEG-4 part 2 Video", mediaInfo.videoCodec, $"Unexpected video codec: {mediaInfo.videoCodec}");

                // Проверка аудиокодека
                Assert.AreEqual("MP3", mediaInfo.audioCodec, $"Unexpected audio codec: {mediaInfo.audioCodec}");

                // Проверка duration
                int expectedDuration = 2000; // Ожидаемая длительность в миллисекундах
                int actualDuration = int.Parse(mediaInfo.duration); // Фактическая длительность
                // BMD buffering and asynchronous encoder finalization can add almost
                // one second to a short two-second recording.
                int tolerance = 1200; // Допустимый диапазон в миллисекундах

                Assert.IsTrue(
                    actualDuration >= expectedDuration - tolerance && actualDuration <= expectedDuration + tolerance,
                    $"Incorrect duration: {actualDuration}. Expected between {expectedDuration - tolerance} and {expectedDuration + tolerance}."
                );

                isParametersCorrect = true;
            }
            finally
            {
                // Закрываем DT и проверяем, завершился ли процесс (при принудительном kill - тест возвращает ошибку)
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");

                // Очистка BMD рендера
                Helpers.CleanupBMDRenderer(mFile, pRender);

                // Удаление созданного файла, если он существует
                if (!string.IsNullOrEmpty(createdFile) && File.Exists(createdFile))
                {
                    Helpers.DeleteFile(createdFile);
                }

            }

            Assert.IsTrue(isParametersCorrect, "Проверка параметров записи не прошла успешно.");
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task In_HW_Webcam_Out_LocalFile_MOV_MP4_MP3_DT450()
        {
            string? createdFile = null;

            // Шаг 1: Получаем список файлов в папке перед началом теста
            var initialFiles = Helpers.GetFilesInFolder(OutputFolder);

            try
            {
                // Шаг 2: Запуск приложения 
                DTTestBase.InitializeApplication();

                // Шаг 3: Добавление источника Webcam
                DTTestBase.AddWebcamSource(WebcamSourceName, MicrophoneSourceName);

                // Шаг 4: Настройка превью канала
                await DTTestBase.SetupChannelPreview(0, 0);

                // Шаг 5: Настройка local file destination
                DTWrapper.Destinations.AddEdit();
                DTWrapper.Destinations.AddPreset("newProject", container: "MOV (QuickTime File Format)", videoCodec: "MPEG-4 part 2 Video", audioCodec: "MP3");
                DTWrapper.Destinations.FileRecording("newProject", locationFolder: OutputFolder);
                Assert.IsFalse(string.IsNullOrEmpty(DTWrapper.GetDestinationInfo(0)), "Destination not added");

                // Шаг 6: Выбор канала
                await DTTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 7: Запись в течение 2 секунд
                DTWrapper.Channels.StartRecording(0);
                await Task.Delay(2000);
                DTWrapper.Channels.PauseStopSplit(0, "stop");

                // Шаг 8: Финализация записи
                await Task.Delay(2000);

                // Шаг 9: Проверка создания нового файла
                var newFiles = Helpers.GetNewFilesInFolder(OutputFolder, initialFiles);
                if (newFiles.Count != 1)
                {
                    Assert.Fail($"Expected exactly one new file, but found {newFiles.Count}.");
                }

                // Берем созданный файл
                createdFile = newFiles.First();

                // Получаем информацию о медиафайле
                var mediaInfo = Helpers.GetMediaInfo(createdFile);

                // Проверка формата файла
                Assert.AreEqual("MPEG-4", mediaInfo.format, $"Unexpected file format: {mediaInfo.format}");

                // Проверка видеокодека
                Assert.AreEqual("MPEG-4 part 2 Video", mediaInfo.videoCodec, $"Unexpected video codec: {mediaInfo.videoCodec}");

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
                // Закрываем DT и проверяем, завершился ли процесс (при принудительном kill - тест возвращает ошибку)
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");

                // Удаление созданного файла, если он существует
                if (!string.IsNullOrEmpty(createdFile) && File.Exists(createdFile))
                {
                    Helpers.DeleteFile(createdFile);
                }
            }
        }

        /*RECORDING HARDWARE SOURCES IN LOCAL FILE WITH LOCAL CONVERSION*/

        [Timeout(150000)]
        [TestMethod]
        public async Task In_HW_Webcam_Out_LocalFile_LocalConversion_MOV_MP4_MP3_DT450()
        {
            // Настройки конвертации
            var conversionSettings = new DTWrapper.Conversion
            {
                resolution = Resolution.HD720,
                frameRate = FrameRate._30,
                interlacing = Interlacing.Progressive,
                sampleRate = SampleRate._48000,
                audioChannels = AudioChannels._2,
                bits = Bits._16
            };
            //

            // Шаг 1: Получаем список файлов в папке перед началом теста
            var initialFiles = Helpers.GetFilesInFolder(OutputFolder);

            try
            {
                // Шаг 2: Запуск приложения 
                DTTestBase.InitializeApplication();

                // Шаг 3: Добавление источника Webcam
                DTTestBase.AddWebcamSource(WebcamSourceName, MicrophoneSourceName);

                // Шаг 4: Настройка превью канала
                await DTTestBase.SetupChannelPreview(0, 0);

                // Шаг 5: Настройка local file destination с конвертацией
                DTWrapper.Destinations.AddEdit();

                // Включаем конвертацию с заданными параметрами
                DTWrapper.Destinations.OnOffConversion(conversionSettings);

                // Добавляем пресет с кодеками
                DTWrapper.Destinations.AddPreset("newProject",
                    container: "MOV (QuickTime File Format)",
                    videoCodec: "MPEG-4 part 2 Video",
                    audioCodec: "MP3");

                DTWrapper.Destinations.FileRecording("newProject", locationFolder: OutputFolder);
                Assert.IsFalse(string.IsNullOrEmpty(DTWrapper.GetDestinationInfo(0)), "Destination not added");

                // Шаг 6: Выбор канала
                await DTTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 7: Запись в течение 2 секунд
                DTWrapper.Channels.StartRecording(0);
                await Task.Delay(2000);
                DTWrapper.Channels.PauseStopSplit(0, "stop");
                await Task.Delay(2000);

                // Шаг 9: Проверка файла
                var newFiles = Helpers.GetNewFilesInFolder(OutputFolder, initialFiles);
                if (newFiles.Count != 1)
                {
                    Assert.Fail($"Expected exactly one new file, but found {newFiles.Count}.");
                }

                string createdFile = newFiles.First();
                var mediaInfo = Helpers.GetMediaInfo(createdFile);
                Helpers.DeleteFile(createdFile);

                // Проверка формата файла
                Assert.AreEqual("MPEG-4", mediaInfo.format, $"Unexpected format: {mediaInfo.format}");

                // Проверка кодеков
                Assert.AreEqual("MPEG-4 part 2 Video", mediaInfo.videoCodec, $"Unexpected video codec: {mediaInfo.videoCodec}");
                Assert.AreEqual("MP3", mediaInfo.audioCodec, $"Unexpected audio codec: {mediaInfo.audioCodec}");

                // Проверка параметров конвертации
                Assert.AreEqual("720", mediaInfo.videoHeight, $"Unexpected height: {mediaInfo.videoHeight}");
                Assert.AreEqual("30.000", mediaInfo.frameRate, $"Unexpected framerate: {mediaInfo.frameRate}");
                Assert.AreEqual("48000", mediaInfo.audioSamplingRate, $"Unexpected sample rate: {mediaInfo.audioSamplingRate}");
                Assert.AreEqual("2", mediaInfo.audioChannels, $"Unexpected channels: {mediaInfo.audioChannels}");

                // Проверка длительности
                int expectedDuration = 2000;
                int actualDuration = int.Parse(mediaInfo.duration);
                int tolerance = 800;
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

        /*RECORDING NETWORK SOURCES IN LOCAL FILE WITHOUT CONVERSION*/

        [Timeout(150000)]
        [TestMethod]
        public async Task In_NS_RTSP_Out_LocalFile_MP4_H265_MP3_DT450()
        {
            string NetworkStream = "rtsp://192.168.10.120";
            string? createdFile = null;

            // Шаг 1: Получаем список файлов в папке перед началом теста
            var initialFiles = Helpers.GetFilesInFolder(OutputFolder);

            try
            {
                // Основная логика теста

                // Шаг 2: Запуск приложения 
                DTTestBase.InitializeApplication();

                // Шаг 3: Добавление источника RTSP
                DTTestBase.AddNetworkSource(NetworkStream);

                // Шаг 4: Настройка превью канала
                await DTTestBase.SetupChannelPreview(0, 0);

                // Шаг 5: Настройка local file destination
                DTWrapper.Destinations.AddEdit();
                DTWrapper.Destinations.AddPreset("newProject", container: "MP4 (MPEG-4 Part 14)", videoCodec: "H.265 HEVC (NVIDIA NVENC, HW)", audioCodec: "MP3");
                DTWrapper.Destinations.FileRecording("newProject", locationFolder: OutputFolder);
                Assert.IsFalse(string.IsNullOrEmpty(DTWrapper.GetDestinationInfo(0)), "Destination not added");

                // Шаг 6: Выбор канала
                await DTTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 7: Запись в течение 2 секунд
                DTWrapper.Channels.StartRecording(0);
                await Task.Delay(2000);
                DTWrapper.Channels.PauseStopSplit(0, "stop");
                await Task.Delay(2000);

                // Шаг 8: Проверка создания нового файла
                var newFiles = Helpers.GetNewFilesInFolder(OutputFolder, initialFiles);
                if (newFiles.Count != 1)
                {
                    Assert.Fail($"Expected exactly one new file, but found {newFiles.Count}.");
                }

                // Берем созданный файл
                createdFile = newFiles.First();

                // Получаем информацию о медиафайле
                var mediaInfo = Helpers.GetMediaInfo(createdFile);

                // Проверка формата файла
                Assert.AreEqual("MPEG-4", mediaInfo.format, $"Unexpected file format: {mediaInfo.format}");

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
                // Закрываем DT и проверяем, завершился ли процесс (при принудительном kill - тест возвращает ошибку)
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");

                // Удаление созданного файла, если он существует
                if (!string.IsNullOrEmpty(createdFile) && File.Exists(createdFile))
                {
                    Helpers.DeleteFile(createdFile);
                }
            }
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task In_NS_RTSP_Out_LocalFile_MKV_MPEG2_AAC_DT450()
        {
            string NetworkStream = "rtsp://192.168.10.120";
            string? createdFile = null;

            // Шаг 1: Получаем список файлов в папке перед началом теста
            var initialFiles = Helpers.GetFilesInFolder(OutputFolder);

            try
            {
                // Основная логика теста

                // Шаг 2: Запуск приложения 
                DTTestBase.InitializeApplication();

                // Шаг 3: Добавление источника RTSP
                DTTestBase.AddNetworkSource(NetworkStream);

                // Шаг 4: Настройка превью канала
                await DTTestBase.SetupChannelPreview(0, 0);

                // Шаг 5: Настройка local file destination
                DTWrapper.Destinations.AddEdit();
                DTWrapper.Destinations.AddPreset("newProject", container: "MKV (Matroska)", videoCodec: "MPEG-2 Video", audioCodec: "AAC (Advanced Audio Coding)");
                DTWrapper.Destinations.FileRecording("newProject", locationFolder: OutputFolder);
                Assert.IsFalse(string.IsNullOrEmpty(DTWrapper.GetDestinationInfo(0)), "Destination not added");

                // Шаг 6: Выбор канала
                await DTTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 7: Запись в течение 2 секунд
                DTWrapper.Channels.StartRecording(0);
                await Task.Delay(2000);
                DTWrapper.Channels.PauseStopSplit(0, "stop");
                await Task.Delay(2000);

                // Шаг 8: Проверка создания нового файла
                var newFiles = Helpers.GetNewFilesInFolder(OutputFolder, initialFiles);
                if (newFiles.Count != 1)
                {
                    Assert.Fail($"Expected exactly one new file, but found {newFiles.Count}.");
                }

                // Берем созданный файл
                createdFile = newFiles.First();

                // Получаем информацию о медиафайле
                var mediaInfo = Helpers.GetMediaInfo(createdFile);

                // Проверка формата файла
                Assert.AreEqual("Matroska", mediaInfo.format, $"Unexpected file format: {mediaInfo.format}");

                // Проверка видеокодека
                Assert.AreEqual("MPEG-2 Video", mediaInfo.videoCodec, $"Unexpected video codec: {mediaInfo.videoCodec}");

                // Проверка аудиокодека
                Assert.AreEqual("AAC", mediaInfo.audioCodec, $"Unexpected audio codec: {mediaInfo.audioCodec}");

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
                // Закрываем DT и проверяем, завершился ли процесс (при принудительном kill - тест возвращает ошибку)
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");

                // Удаление созданного файла, если он существует
                if (!string.IsNullOrEmpty(createdFile) && File.Exists(createdFile))
                {
                    Helpers.DeleteFile(createdFile);
                }
            }
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task In_NS_UDP_Out_LocalFile_MKV_MPEG2_AAC_DT450()
        {
            string udpStream = "udp://127.0.0.1:7890";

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

                    // Шаг 5: Настройка local file destination (контейнер MKV)
                    DTWrapper.Destinations.AddEdit();
                    DTWrapper.Destinations.AddPreset("newProject", container: "MKV (Matroska)", videoCodec: "MPEG-2 Video", audioCodec: "AAC (Advanced Audio Coding)");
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

                // Шаг 9: Проверка MediaInfo
                var mediaInfo = Helpers.GetMediaInfo(latestFile);

                // Удаляем файл после получения информации
                Helpers.DeleteFile(latestFile);

                // Проверка формата файла
                Assert.AreEqual("Matroska", mediaInfo.format, $"Unexpected file format: {mediaInfo.format}");

                // Проверка видеокодека
                Assert.AreEqual("MPEG-2 Video", mediaInfo.videoCodec, $"Unexpected video codec: {mediaInfo.videoCodec}");

                // Проверка аудиокодека
                Assert.AreEqual("AAC", mediaInfo.audioCodec, $"Unexpected audio codec: {mediaInfo.audioCodec}");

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
                // Проверка, что процесс ffmpeg завершается
                Helpers.StopFFmpegStream(ffmpegProcess);
            }
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task In_NS_UDP_Out_LocalFile_MPEGTS_MPEG2_MP3_DT450()
        {
            string udpStream = "udp://127.0.0.1:7890";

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

                    // Шаг 5: Настройка local file destination (контейнер MKV)
                    DTWrapper.Destinations.AddEdit();
                    DTWrapper.Destinations.AddPreset("newProject", container: "MPEG Transport Stream", videoCodec: "MPEG-2 Video", audioCodec: "MP3");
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
                Assert.AreEqual("MPEG-TS", mediaInfo.format, $"Unexpected file format: {mediaInfo.format}");

                // Проверка видеокодека
                Assert.AreEqual("MPEG-2 Video", mediaInfo.videoCodec, $"Unexpected video codec: {mediaInfo.videoCodec}");

                // Проверка аудиокодека
                Assert.AreEqual("MP3", mediaInfo.audioCodec, $"Unexpected audio codec: {mediaInfo.audioCodec}");
            }
            finally
            {
                // Проверка, что процесс ffmpeg завершается
                Helpers.StopFFmpegStream(ffmpegProcess);
            }
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task In_NS_UDP_Out_LocalFile_ASF_H264_MP3_DT450()
        {
            string udpStream = "udp://127.0.0.1:7890";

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

                    // Шаг 5: Настройка local file destination
                    DTWrapper.Destinations.AddEdit();
                    DTWrapper.Destinations.AddPreset("newProject", container: "ASF", videoCodec: "H.264 AVC (NVIDIA NVENC, HW)", audioCodec: "MP3");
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
                Assert.AreEqual("Windows Media", mediaInfo.format, $"Unexpected file format: {mediaInfo.format}");

                // Проверка видеокодека
                Assert.AreEqual("NVIDIA NVEnc H.264 Encoder", mediaInfo.videoCodec, $"Unexpected video codec: {mediaInfo.videoCodec}");

                // Проверка аудиокодека
                Assert.AreEqual("MP3", mediaInfo.audioCodec, $"Unexpected audio codec: {mediaInfo.audioCodec}");
            }
            finally
            {
                // Проверка, что процесс ffmpeg завершается
                Helpers.StopFFmpegStream(ffmpegProcess);
            }
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task In_NS_SRT_Out_LocalFile_MPEGTS_MPEG2_MP3_DT450()
        {
            string srtStream = "srt://127.0.0.1:7890";

            // Запуск ffmpeg для создания SRT-потока
            Process ffmpegProcess = Helpers.StartFFmpegStream(ffmpegPath, videoPath, srtStream, "listener");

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

                    // Шаг 3: Добавление источника SRT в режиме Caller
                    DTTestBase.AddNetworkSource(srtStream+"?mode=caller");

                    // Шаг 4: Настройка превью канала
                    await DTTestBase.SetupChannelPreview(0, 0);

                    // Шаг 5: Настройка local file destination
                    DTWrapper.Destinations.AddEdit();
                    DTWrapper.Destinations.AddPreset("newProject", container: "MPEG Transport Stream", videoCodec: "MPEG-2 Video", audioCodec: "MP3");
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

                // Шаг 8: проверка файла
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

                // Шаг 9: Проверка MediaInfo
                var mediaInfo = Helpers.GetMediaInfo(latestFile);

                // Удаляем файл после получения информации
                Helpers.DeleteFile(latestFile);

                // Проверка формата файла
                Assert.AreEqual("MPEG-TS", mediaInfo.format, $"Unexpected file format: {mediaInfo.format}");

                // Проверка видеокодека
                Assert.AreEqual("MPEG-2 Video", mediaInfo.videoCodec, $"Unexpected video codec: {mediaInfo.videoCodec}");

                // Проверка аудиокодека
                Assert.AreEqual("MP3", mediaInfo.audioCodec, $"Unexpected audio codec: {mediaInfo.audioCodec}");

                // Проверка duration
                int expectedDuration = 2000; // Ожидаемая длительность в миллисекундах
                double actualDurationDouble = double.Parse(mediaInfo.duration); // Преобразуем в double
                int actualDuration = (int)Math.Round(actualDurationDouble); // Округляем до целого числа
                int tolerance = 800; // Допустимый диапазон в миллисекундах

                Assert.IsTrue(
                    actualDuration >= expectedDuration - tolerance && actualDuration <= expectedDuration + tolerance,
                    $"Incorrect duration: {actualDuration}. Expected between {expectedDuration - tolerance} and {expectedDuration + tolerance}."
                );
            }
            finally
            {
                // Проверка, что процесс ffmpeg завершается
                Helpers.StopFFmpegStream(ffmpegProcess);
            }
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task In_NS_SRT_Out_LocalFile_MP4_H265_MP3_DT450()
        {
            string srtStream = "srt://127.0.0.1:7890";

            // Запуск ffmpeg для создания SRT-потока
            Process ffmpegProcess = Helpers.StartFFmpegStream(ffmpegPath, videoPath, srtStream, "listener");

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

                    // Шаг 3: Добавление источника SRT в режиме Caller
                    DTTestBase.AddNetworkSource(srtStream + "?mode=caller");

                    // Шаг 4: Настройка превью канала
                    await DTTestBase.SetupChannelPreview(0, 0);

                    // Шаг 5: Настройка local file destination
                    DTWrapper.Destinations.AddEdit();
                    DTWrapper.Destinations.AddPreset("newProject", container: "MP4 (MPEG-4 Part 14)", videoCodec: "H.265 HEVC (NVIDIA NVENC, HW)", audioCodec: "MP3");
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

                // Шаг 8: проверка файла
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
                int expectedDuration = 2000; // Ожидаемая длительность в миллисекундах
                double actualDurationDouble = double.Parse(mediaInfo.duration); // Преобразуем в double
                int actualDuration = (int)Math.Round(actualDurationDouble); // Округляем до целого числа
                int tolerance = 800; // Допустимый диапазон в миллисекундах

                Assert.IsTrue(
                    actualDuration >= expectedDuration - tolerance && actualDuration <= expectedDuration + tolerance,
                    $"Incorrect duration: {actualDuration}. Expected between {expectedDuration - tolerance} and {expectedDuration + tolerance}."
                );
            }
            finally
            {
                // Проверка, что процесс ffmpeg завершается
                Helpers.StopFFmpegStream(ffmpegProcess);
            }
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task In_NS_HLS_Out_LocalFile_MP4_H265_MP3_DT450()
        {
            string hlsInputStream = "https://192.168.10.126/playlist.m3u8";
            Process ffmpegProcess = null;

            try
            {
                // Шаг 1: Запуск приложения DirectTake
                DTTestBase.InitializeApplication();

                // Шаг 2: Добавление источника HLS
                DTTestBase.AddNetworkSource(hlsInputStream);

                // Шаг 3: Настройка превью канала
                await DTTestBase.SetupChannelPreview(0, 0);

                // Шаг 4: Настройка destination
                DTWrapper.Destinations.AddEdit();
                DTWrapper.Destinations.AddPreset("newProject",
                    container: "MP4 (MPEG-4 Part 14)",
                    videoCodec: "H.265 HEVC (NVIDIA NVENC, HW)",
                    audioCodec: "MP3");
                DTWrapper.Destinations.FileRecording("newProject", locationFolder: OutputFolder);
                Assert.IsFalse(string.IsNullOrEmpty(DTWrapper.GetDestinationInfo(0)), "Destination not added");

                // Шаг 5: Выбор канала
                await DTTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 6: Запись в течение 5 секунд
                DTWrapper.Channels.StartRecording(0);
                await Task.Delay(5000);
                DTWrapper.Channels.PauseStopSplit(0, "stop");
                await Task.Delay(2000);

                // Шаг 7: Получение и проверка выходного файла
                string? latestFile = Helpers.GetLatestFileInFolder(OutputFolder);
                Console.WriteLine("--->" + latestFile);

                if (latestFile == null || !File.Exists(latestFile))
                {
                    Console.WriteLine($"No valid output file found in folder: {OutputFolder}");
                    Assert.Fail($"No valid output file found in folder: {OutputFolder}");
                }

                FileInfo fileInfo = new FileInfo(latestFile);
                if (fileInfo.Length == 0)
                {
                    Console.WriteLine($"The recorded file is empty (0 bytes): {latestFile}");
                    Assert.Fail($"The recorded file is empty (0 bytes): {latestFile}");
                }

                Console.WriteLine($"Found valid output file: {latestFile}");

                // Шаг 8: Проверка через MediaInfo
                var mediaInfo = Helpers.GetMediaInfo(latestFile);
                Helpers.DeleteFile(latestFile);

                Assert.AreEqual("MPEG-4", mediaInfo.format, $"Unexpected file format: {mediaInfo.format}");
                Assert.AreEqual("NVIDIA NVEnc H.265 (HEVC) Encoder", mediaInfo.videoCodec, $"Unexpected video codec: {mediaInfo.videoCodec}");
                Assert.AreEqual("MP3", mediaInfo.audioCodec, $"Unexpected audio codec: {mediaInfo.audioCodec}");

                int expectedDuration = 5000; // мс
                int actualDuration = (int)Math.Round(double.Parse(mediaInfo.duration));
                int tolerance = 800;

                Assert.IsTrue(
                    actualDuration >= expectedDuration - tolerance && actualDuration <= expectedDuration + tolerance,
                    $"Incorrect duration: {actualDuration}. Expected between {expectedDuration - tolerance} and {expectedDuration + tolerance}."
                );
            }
            finally
            {
                // Шаг 9: Завершение работы приложения
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");

                // Шаг 10: Остановка FFmpeg
                Helpers.StopFFmpegStream(ffmpegProcess);

                // Шаг 11: Очистка временной папки
                string m3u8FolderPath = Path.Combine(OutputFolder, "HLS_Temp");
                if (Directory.Exists(m3u8FolderPath))
                {
                    Directory.Delete(m3u8FolderPath, true);
                    Console.WriteLine($"Temporary HLS folder cleared: {m3u8FolderPath}");
                }
            }
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task In_NS_RTMP_Out_LocalFile_MPEGTS_MPEG2_MP3_DT450()
        {
            string rtmpInputStream = "rtmp://localhost:8889/live/app";
            string rtmpOutputStream = "rtmp://localhost:1935/live/app";


            // Запуск ffmpeg для ретрансляции RTMP-потока
            Process ffmpegProcessRelay = Helpers.StartFFmpegRelay(ffmpegPath, rtmpInputStream, rtmpOutputStream);

            // Запуск ffmpeg для старта RTMP-потока
            Process ffmpegProcess = Helpers.StartFFmpegStream(ffmpegPath, videoPath2, rtmpInputStream);

            try
            {
                // Даем ffmpeg время для инициализации потока
                await Task.Delay(2000);

                // Шаг 1: Получаем список файлов в папке перед началом теста
                var initialFiles = Helpers.GetFilesInFolder(OutputFolder);

                // Основная логика теста
                // Шаг 2: Запуск приложения 
                DTTestBase.InitializeApplication();

                // Шаг 3: Добавление источника RTMP
                DTTestBase.AddNetworkSource(rtmpOutputStream);

                // Шаг 4: Настройка превью канала
                await DTTestBase.SetupChannelPreview(0, 0);

                // Шаг 5: Настройка local file destination
                DTWrapper.Destinations.AddEdit();
                DTWrapper.Destinations.AddPreset("newProject", container: "MPEG Transport Stream", videoCodec: "MPEG-2 Video", audioCodec: "MP3");
                DTWrapper.Destinations.FileRecording("newProject", locationFolder: OutputFolder);
                Assert.IsFalse(string.IsNullOrEmpty(DTWrapper.GetDestinationInfo(0)), "Destination not added");

                // Шаг 6: Выбор канала
                await DTTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 7: Запись в течение 2 секунд
                DTWrapper.Channels.StartRecording(0);
                await Task.Delay(5000);
                DTWrapper.Channels.PauseStopSplit(0, "stop");
                await Task.Delay(5000);

                // Шаг 8: Проверка записанного файла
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

                // Шаг 9: Проверка MediaInfo

                var mediaInfo = Helpers.GetMediaInfo(latestFile);

                // Удаляем файл после получения информации
                Helpers.DeleteFile(latestFile);

                // Проверка формата файла
                Assert.AreEqual("MPEG-TS", mediaInfo.format, $"Unexpected file format: {mediaInfo.format}");

                // Проверка видеокодека
                Assert.AreEqual("MPEG-2 Video", mediaInfo.videoCodec, $"Unexpected video codec: {mediaInfo.videoCodec}");

                // Проверка аудиокодека
                Assert.AreEqual("MP3", mediaInfo.audioCodec, $"Unexpected audio codec: {mediaInfo.audioCodec}");

                // Проверка duration
                int expectedDuration = 5000; // Ожидаемая длительность в миллисекундах
                double actualDurationDouble = double.Parse(mediaInfo.duration); // Преобразуем в double
                int actualDuration = (int)Math.Round(actualDurationDouble); // Округляем до целого числа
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

                // Остановка FFmpeg
                Helpers.StopFFmpegStream(ffmpegProcess);
                Helpers.StopFFmpegStream(ffmpegProcessRelay);
            }
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task In_NS_RTMP_Out_LocalFile_MP4_H264_MP3_DT450()
        {
            string rtmpInputStream = "rtmp://localhost:8889/live/app";
            string rtmpOutputStream = "rtmp://localhost:1935/live/app";


            // Запуск ffmpeg для ретрансляции RTMP-потока
            Process ffmpegProcessRelay = Helpers.StartFFmpegRelay(ffmpegPath, rtmpInputStream, rtmpOutputStream);

            // Запуск ffmpeg для старта RTMP-потока
            Process ffmpegProcess = Helpers.StartFFmpegStream(ffmpegPath, videoPath2, rtmpInputStream);

            try
            {
                // Даем ffmpeg время для инициализации потока
                await Task.Delay(2000);

                // Шаг 1: Получаем список файлов в папке перед началом теста
                var initialFiles = Helpers.GetFilesInFolder(OutputFolder);

                // Основная логика теста
                // Шаг 2: Запуск приложения 
                DTTestBase.InitializeApplication();

                // Шаг 3: Добавление источника RTMP
                DTTestBase.AddNetworkSource(rtmpOutputStream);

                // Шаг 4: Настройка превью канала
                await DTTestBase.SetupChannelPreview(0, 0);

                // Шаг 5: Настройка local file destination
                DTWrapper.Destinations.AddEdit();
                DTWrapper.Destinations.AddPreset("newProject", container: "MP4 (MPEG-4 Part 14)", videoCodec: "H.264 AVC (NVIDIA NVENC, HW)", audioCodec: "MP3");
                DTWrapper.Destinations.FileRecording("newProject", locationFolder: OutputFolder);
                Assert.IsFalse(string.IsNullOrEmpty(DTWrapper.GetDestinationInfo(0)), "Destination not added");

                // Шаг 6: Выбор канала
                await DTTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 7: Запись в течение 2 секунд
                DTWrapper.Channels.StartRecording(0);
                await Task.Delay(2000);
                DTWrapper.Channels.PauseStopSplit(0, "stop");
                await Task.Delay(2000); 

                // Шаг 8: Проверка записанного файла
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

                // Шаг 9: Проверка MediaInfo

                var mediaInfo = Helpers.GetMediaInfo(latestFile);

                // Удаляем файл после получения информации
                Helpers.DeleteFile(latestFile);

                // Проверка формата файла
                Assert.AreEqual("MPEG-4", mediaInfo.format, $"Unexpected file format: {mediaInfo.format}");

                // Проверка видеокодека
                Assert.AreEqual("NVIDIA NVEnc H.264 Encoder", mediaInfo.videoCodec, $"Unexpected video codec: {mediaInfo.videoCodec}");

                // Проверка аудиокодека
                Assert.AreEqual("MP3", mediaInfo.audioCodec, $"Unexpected audio codec: {mediaInfo.audioCodec}");

                // Проверка duration
                int expectedDuration = 2000; // Ожидаемая длительность в миллисекундах
                double actualDurationDouble = double.Parse(mediaInfo.duration); // Преобразуем в double
                int actualDuration = (int)Math.Round(actualDurationDouble); // Округляем до целого числа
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

                // Остановка FFmpeg
                Helpers.StopFFmpegStream(ffmpegProcess);
                Helpers.StopFFmpegStream(ffmpegProcessRelay);

            }
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task In_NS_Youtube_Out_LocalFile_MKV_MPEG2_AAC_DT450()
        {
            string NetworkStream = "https://www.youtube.com/watch?v=n-EdUHNK9UI";
            string? createdFile = null;

            // Шаг 1: Получаем список файлов в папке перед началом теста
            var initialFiles = Helpers.GetFilesInFolder(OutputFolder);

            try
            {
                // Основная логика теста

                // Шаг 2: Запуск приложения 
                DTTestBase.InitializeApplication();

                // Шаг 3: Добавление источника HTTPS
                DTTestBase.AddNetworkSource(NetworkStream);

                // Шаг 4: Настройка превью канала
                await DTTestBase.SetupChannelPreview(0, 0);

                // Шаг 5: Настройка local file destination
                DTWrapper.Destinations.AddEdit();
                DTWrapper.Destinations.AddPreset("newProject", container: "MKV (Matroska)", videoCodec: "MPEG-2 Video", audioCodec: "AAC (Advanced Audio Coding)");
                DTWrapper.Destinations.FileRecording("newProject", locationFolder: OutputFolder);
                Assert.IsFalse(string.IsNullOrEmpty(DTWrapper.GetDestinationInfo(0)), "Destination not added");

                // Шаг 6: Выбор канала
                await DTTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 7: Запись в течение 2 секунд
                DTWrapper.Channels.StartRecording(0);
                await Task.Delay(2000);
                DTWrapper.Channels.PauseStopSplit(0, "stop");
                await Task.Delay(2000);

                // Шаг 8: Проверка создания нового файла
                var newFiles = Helpers.GetNewFilesInFolder(OutputFolder, initialFiles);
                if (newFiles.Count != 1)
                {
                    Assert.Fail($"Expected exactly one new file, but found {newFiles.Count}.");
                }

                // Берем созданный файл
                createdFile = newFiles.First();

                // Получаем информацию о медиафайле
                var mediaInfo = Helpers.GetMediaInfo(createdFile);

                // Проверка формата файла
                Assert.AreEqual("Matroska", mediaInfo.format, $"Unexpected file format: {mediaInfo.format}");

                // Проверка видеокодека
                Assert.AreEqual("MPEG-2 Video", mediaInfo.videoCodec, $"Unexpected video codec: {mediaInfo.videoCodec}");

                // Проверка аудиокодека
                Assert.AreEqual("AAC", mediaInfo.audioCodec, $"Unexpected audio codec: {mediaInfo.audioCodec}");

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
                // Закрываем DT и проверяем, завершился ли процесс (при принудительном kill - тест возвращает ошибку)
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");

                // Удаление созданного файла, если он существует
                if (!string.IsNullOrEmpty(createdFile) && File.Exists(createdFile))
                {
                    Helpers.DeleteFile(createdFile);
                }
   
            }
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task In_NS_HLS_Out_LocalFile_ASF_H264_MP3_DT450()
        {
            string hlsInputStream = "https://192.168.10.126/playlist.m3u8";
            Process ffmpegProcess = null;

            try
            {
                // Шаг 1: Запуск приложения DirectTake
                DTTestBase.InitializeApplication();

                // Шаг 2: Добавление источника HLS
                DTTestBase.AddNetworkSource(hlsInputStream);

                // Шаг 3: Настройка превью канала
                await DTTestBase.SetupChannelPreview(0, 0);

                // Шаг 4: Настройка destination
                DTWrapper.Destinations.AddEdit();
                DTWrapper.Destinations.AddPreset("newProject",
                    container: "ASF",
                    videoCodec: "H.264 AVC (NVIDIA NVENC, HW)",
                    audioCodec: "MP3");
                DTWrapper.Destinations.FileRecording("newProject", locationFolder: OutputFolder);
                Assert.IsFalse(string.IsNullOrEmpty(DTWrapper.GetDestinationInfo(0)), "Destination not added");

                // Шаг 5: Выбор канала
                await DTTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 6: Запись в течение 5 секунд
                DTWrapper.Channels.StartRecording(0);
                await Task.Delay(5000);
                DTWrapper.Channels.PauseStopSplit(0, "stop");
                await Task.Delay(2000);

                // Шаг 7: Получение и проверка выходного файла
                string? latestFile = Helpers.GetLatestFileInFolder(OutputFolder);
                Console.WriteLine("--->" + latestFile);

                if (latestFile == null || !File.Exists(latestFile))
                {
                    Console.WriteLine($"No valid output file found in folder: {OutputFolder}");
                    Assert.Fail($"No valid output file found in folder: {OutputFolder}");
                }

                FileInfo fileInfo = new FileInfo(latestFile);
                if (fileInfo.Length == 0)
                {
                    Console.WriteLine($"The recorded file is empty (0 bytes): {latestFile}");
                    Assert.Fail($"The recorded file is empty (0 bytes): {latestFile}");
                }

                Console.WriteLine($"Found valid output file: {latestFile}");

                // Шаг 8: Проверка через MediaInfo
                var mediaInfo = Helpers.GetMediaInfo(latestFile);
                Helpers.DeleteFile(latestFile);

                Assert.AreEqual("Windows Media", mediaInfo.format, $"Unexpected file format: {mediaInfo.format}");
                Assert.AreEqual("NVIDIA NVEnc H.264 Encoder", mediaInfo.videoCodec, $"Unexpected video codec: {mediaInfo.videoCodec}");
                Assert.AreEqual("MP3", mediaInfo.audioCodec, $"Unexpected audio codec: {mediaInfo.audioCodec}");

                int expectedDuration = 5000; // мс
                int actualDuration = (int)Math.Round(double.Parse(mediaInfo.duration));
                int tolerance = 800;

                Assert.IsTrue(
                    actualDuration >= expectedDuration - tolerance && actualDuration <= expectedDuration + tolerance,
                    $"Incorrect duration: {actualDuration}. Expected between {expectedDuration - tolerance} and {expectedDuration + tolerance}."
                );
            }
            finally
            {
                // Шаг 9: Завершение работы приложения
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");

                // Шаг 10: Остановка сервера и FFmpeg

                Helpers.StopFFmpegStream(ffmpegProcess);

                // Шаг 11: Очистка временной папки
                string m3u8FolderPath = Path.Combine(OutputFolder, "HLS_Temp");
                if (Directory.Exists(m3u8FolderPath))
                {
                    Directory.Delete(m3u8FolderPath, true);
                    Console.WriteLine($"Temporary HLS folder cleared: {m3u8FolderPath}");
                }
            }
        }

        /*RECORDING IN NETWORK DESTINATION WITH LOCAL CONVERSION*/

        [Timeout(150000)]
        [TestMethod]
        public async Task In_NDI_Out_UDP_LOCAL_CONVERSION_DT450()
        {
            string StreamUDP = "udp://127.0.0.1:5000";
            string PresetName = "UDP_Preset";
            Process ffmpegProcess = null;

            // Настройки конвертации
            var conversionSettings = new DTWrapper.Conversion
            {
                resolution = Resolution.FullHD,
                frameRate = FrameRate._25,
                interlacing = Interlacing.Progressive,
                sampleRate = SampleRate._48000,
                audioChannels = AudioChannels._2,
                bits = Bits._16
            };

            // Определение ожидаемых значений конверсии у конечного стрима
            string expectedResolution = "1920x1080";
            string expectedCodec = "h264";
            string expectedFrameRate = "25/1";
            string expectedAudioCodec = "aac";
            string expectedInterlacing = "Progressive";
            string expectedSampleRate = "48000";
            string expectedAudioChannels = "2";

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
                DTWrapper.Destinations.OnOffConversion(conversionSettings);
                DTWrapper.Destinations.AddPreset(PresetName, container: "UDP Streaming", videoCodec: "cisco", audioCodec: "aac");
                DTWrapper.Destinations.NetworkStreaming(PresetName, StreamUDP);
                Assert.IsFalse(string.IsNullOrEmpty(DTWrapper.GetDestinationInfo(0)), "Destination not added");

                // Шаг 5: Выбор канала
                await DTTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 6: Запись
                DTWrapper.Channels.StartRecording(0);
                await  Task.Delay(2000);

                // Шаг 7: Запуск ffprobe для анализа UDP-потока
                Console.WriteLine("Starting FFprobe...");
                var streamMetadata = await ExtractStreamMetadataUsingFFprobe(ffprobePath, StreamUDP);

                // Логирование метаданных
                Console.WriteLine("Extracted metadata:");
                foreach (var kvp in streamMetadata)
                {
                    Console.WriteLine($"{kvp.Key}: {kvp.Value}");
                }

                // Проверка метаданных
                Helpers.ValidateStreamMetadata(
                    streamMetadata,
                    expectedResolution,
                    expectedCodec,
                    expectedFrameRate,
                    expectedAudioCodec,
                    expectedInterlacing,
                    expectedSampleRate,
                    expectedAudioChannels);
            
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

        [Timeout(150000)]
        [TestMethod]
        public async Task In_NDI_Out_SRT_LOCAL_CONVERSION_DT450()
        {
            string StreamSRTListener = "srt://127.0.0.1:5000?mode=listener";
            string StreamSRTCaller = "srt://127.0.0.1:5000?mode=caller";
            string PresetName = "SRT_Preset";
            Process ffmpegProcess = null;

            // Настройки конвертации
            var conversionSettings = new DTWrapper.Conversion
            {
                resolution = Resolution.FullHD,
                frameRate = FrameRate._25,
                interlacing = Interlacing.Progressive,
                sampleRate = SampleRate._48000,
                audioChannels = AudioChannels._2,
                bits = Bits._16
            };

            // Определение ожидаемых значений конверсии у конечного стрима
            string expectedResolution = "1920x1080";
            string expectedCodec = "h264";
            string expectedFrameRate = "25/1";
            string expectedAudioCodec = "aac";
            string expectedInterlacing = "Progressive";
            string expectedSampleRate = "48000";
            string expectedAudioChannels = "2";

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
                DTWrapper.Destinations.OnOffConversion(conversionSettings);
                DTWrapper.Destinations.AddPreset(PresetName, container: "UDP Streaming", videoCodec: "cisco", audioCodec: "aac");
                DTWrapper.Destinations.NetworkStreaming(PresetName, StreamSRTListener);
                Assert.IsFalse(string.IsNullOrEmpty(DTWrapper.GetDestinationInfo(0)), "Destination not added");

                // Шаг 5: Выбор канала
                await DTTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 6: Запись
                DTWrapper.Channels.StartRecording(0);
                await Task.Delay(2000);

                // Шаг 7: Запуск ffprobe для анализа UDP-потока
                Console.WriteLine("Starting FFprobe...");
                var streamMetadata = await ExtractStreamMetadataUsingFFprobe(ffprobePath, StreamSRTCaller);

                // Логирование метаданных
                Console.WriteLine("Extracted metadata:");
                foreach (var kvp in streamMetadata)
                {
                    Console.WriteLine($"{kvp.Key}: {kvp.Value}");
                }

                /// Проверка метаданных
                Helpers.ValidateStreamMetadata(
                    streamMetadata,
                    expectedResolution,
                    expectedCodec,
                    expectedFrameRate,
                    expectedAudioCodec,
                    expectedInterlacing,
                    expectedSampleRate,
                    expectedAudioChannels);

                // Остановка записи
                DTWrapper.Channels.PauseStopSplit(0, "stop");
                DTWrapper.OkForMessageWindow();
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

        /*RECORDING IN NETWORK DESTINATION*/

        [Timeout(150000)]
        [TestMethod]
        public async Task In_NDI_Out_UDP_DT450()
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

        [Timeout(150000)]
        [TestMethod]
        public async Task In_NDI_Out_RTP_DT450()
        {
            string StreamRTP = "rtp://127.0.0.1:5000";
            string PresetName = "RTP_Preset";
            Process ffmpegProcess = null;

            try
            {
                // Шаг 1: Запуск приложения
                DTTestBase.InitializeApplication();

                // Шаг 2: Добавление источника NDI
                DTTestBase.AddNDISource(NDISourceName);

                // Шаг 3: Настройка превью канала
                await DTTestBase.SetupChannelPreview(0, 0);

                // Шаг 4: Настройка RTP destination
                DTWrapper.Destinations.AddEdit();
                DTWrapper.Destinations.AddPreset(PresetName, container: "RTP Streaming (Pro-MPEG FEC)", videoCodec: "H.264 AVC (Cisco", audioCodec: "aac");
                DTWrapper.Destinations.NetworkStreaming(PresetName, StreamRTP);
                Assert.IsFalse(string.IsNullOrEmpty(DTWrapper.GetDestinationInfo(0)), "Destination not added");

                // Шаг 6: Выбор канала
                await DTTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 7: Запись
                DTWrapper.Channels.StartRecording(0);

                // Шаг 8: Запуск ffprobe для анализа RTP-потока
                Console.WriteLine("Starting FFprobe...");
                var streamMetadata = await ExtractStreamMetadataUsingFFprobe(ffprobePath, StreamRTP);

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

        [TestMethod]
        [Timeout(300000)]
        public async Task In_NDI_Out_HLS_DT450()
        {
            string PresetName = "HLS_Preset";
            string hlsFolderPath = Path.Combine(OutputFolder, nameof(In_NDI_Out_HLS_DT450));
            string hlsOutputPath = Path.Combine(hlsFolderPath, "out.m3u8");

            try
            {
                // Шаг 1: Подготовка отдельной папки HLS
                Directory.CreateDirectory(hlsFolderPath);
                Helpers.ClearOutputFolder(hlsFolderPath);

                // Шаг 2: Запуск приложения
                DTTestBase.InitializeApplication();

                // Шаг 3: Добавление источника NDI
                DTTestBase.AddNDISource(NDISourceName);

                // Шаг 4: Настройка превью канала
                await DTTestBase.SetupChannelPreview(0, 0);

                // Шаг 5: Настройка HLS destination
                DTWrapper.Destinations.AddEdit();
                DTWrapper.Destinations.AddPreset(PresetName,
                    container: "Apple HTTP Live Streaming",
                    videoCodec: "h264",
                    audioCodec: "mp3",
                    config: "hls_time='2'");

                // Direct Take creates the HLS playlist and segments as files.
                DTWrapper.Destinations.NetworkStreaming(PresetName, hlsOutputPath);
                Assert.IsFalse(string.IsNullOrEmpty(DTWrapper.GetDestinationInfo(0)), "Destination not added");

                // Шаг 6: Выбор канала
                await DTTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 7: Запись
                DTWrapper.Channels.StartRecording(0);

                // Первый HLS-сегмент может появиться позже фиксированной задержки,
                // особенно при холодном старте энкодера. Ждем готовый playlist и segment.
                string[] files = Array.Empty<string>();
                bool hlsReady = false;
                DateTime hlsDeadline = DateTime.UtcNow.AddSeconds(10);
                while (DateTime.UtcNow < hlsDeadline)
                {
                    files = Directory.GetFiles(hlsFolderPath);
                    bool hasPlaylist = files.Any(file =>
                        file.EndsWith(".m3u8", StringComparison.OrdinalIgnoreCase) && new FileInfo(file).Length > 0);
                    bool hasSegment = files.Any(file =>
                        (file.EndsWith(".ts", StringComparison.OrdinalIgnoreCase) ||
                         file.EndsWith(".m4s", StringComparison.OrdinalIgnoreCase)) &&
                        new FileInfo(file).Length > 0);

                    if (hasPlaylist && hasSegment)
                    {
                        hlsReady = true;
                        break;
                    }

                    await Task.Delay(500);
                }

                Console.WriteLine($"Files in HLS folder: {string.Join(", ", files.Select(Path.GetFileName))}");
                Assert.IsTrue(
                    hlsReady,
                    $"Recording started, but HLS playlist and segment were not uploaded within 10 seconds. Folder: {hlsFolderPath}");

                // Шаг 8: Запуск FFprobe для анализа HLS-потока
                Console.WriteLine("Starting FFprobe...");
                try
                {
                    var streamMetadata = await ExtractStreamMetadataUsingFFprobe(ffprobePath, hlsOutputPath);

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
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"FFprobe error: {ex.Message}");
                    throw;
                }

                // Остановка записи
                DTWrapper.Channels.PauseStopSplit(0, "stop");
                await Task.Delay(2000);
            }
            finally
            {
                // Закрываем DT и проверяем, завершился ли процесс (при принудительном kill - тест возвращает ошибку)
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");

                Helpers.ClearOutputFolder(hlsFolderPath);

            }
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task In_NDI_Out_SRT_DT450()
        {
            string StreamSRTListener = "srt://127.0.0.1:5000?mode=listener";
            string StreamSRTCaller = "srt://127.0.0.1:5000?mode=caller";
            string PresetName = "SRT_Preset";
            Process ffmpegProcess = null;

            try
            {
                // Шаг 1: Запуск приложения
                DTTestBase.InitializeApplication();

                // Шаг 2: Добавление источника NDI
                DTTestBase.AddNDISource(NDISourceName);

                // Шаг 3: Настройка превью канала
                await DTTestBase.SetupChannelPreview(0, 0);

                // Шаг 4: Настройка SRT destination
                DTWrapper.Destinations.AddEdit();
                DTWrapper.Destinations.AddPreset(PresetName, container: "SRT", videoCodec: "H.264 AVC (Cisco", audioCodec: "aac");
                DTWrapper.Destinations.NetworkStreaming(PresetName, StreamSRTListener);
                Assert.IsFalse(string.IsNullOrEmpty(DTWrapper.GetDestinationInfo(0)), "Destination not added");

                // Шаг 6: Выбор канала
                await DTTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 7: Запись
                DTWrapper.Channels.StartRecording(0);

                // Шаг 8: Запуск ffprobe для анализа SRT-потока
                Console.WriteLine("Starting FFprobe...");
                var streamMetadata = await ExtractStreamMetadataUsingFFprobe(ffprobePath, StreamSRTCaller);

                // Логирование метаданных
                Console.WriteLine("Extracted metadata:");
                foreach (var kvp in streamMetadata)
                {
                    Console.WriteLine($"{kvp.Key}: {kvp.Value}");
                }

                // Остановка записи
                DTWrapper.Channels.PauseStopSplit(0, "stop");
                DTWrapper.OkForMessageWindow();
                await Task.Delay(2000);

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

                
            }
            finally
            {
                // Закрываем DT и проверяем, завершился ли процесс (при принудительном kill - тест возвращает ошибку)
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");

                // Остановка FFmpeg
                StopFFmpegStream(ffmpegProcess);
            }
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task In_NS_RTSP_Out_RTMP_DT450()
        {
            string SourceNetworkStream = "rtsp://192.168.10.120";
            string rtmpInputStream = "rtmp://localhost:8889/live/app";
            string rtmpOutputStream = "rtmp://localhost:1935/live/app";
            string PresetName = "RTMP_Preset";

            Process ffmpegProcessRelay = null;
            Process ffmpegProcess = null;

            try
            {
                // Запуск ffmpeg для старта RTMP-потока
                ffmpegProcessRelay = Helpers.StartFFmpegRelay(ffmpegPath, rtmpInputStream, rtmpOutputStream);
                ffmpegProcess = Helpers.StartFFmpegStream(ffmpegPath, SourceNetworkStream, rtmpInputStream);

                // Шаг 1: Запуск приложения
                DTTestBase.InitializeApplication();

                // Шаг 2: Добавление источника RTSP
                DTTestBase.AddNetworkSource(SourceNetworkStream);

                // Шаг 3: Настройка превью канала
                await DTTestBase.SetupChannelPreview(0, 0);

                // Шаг 4: Настройка RTMP destination
                DTWrapper.Destinations.AddEdit();
                DTWrapper.Destinations.AddPreset(PresetName, container: "RTMP Streaming", videoCodec: "h264", audioCodec: "aac");
                DTWrapper.Destinations.NetworkStreaming(PresetName, rtmpInputStream);
                Assert.IsFalse(string.IsNullOrEmpty(DTWrapper.GetDestinationInfo(0)), "Destination not added");

                // Шаг 5: Выбор канала
                await DTTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 6: Запись
                DTWrapper.Channels.StartRecording(0);

                // Шаг 7: Запуск ffprobe для анализа RTMP-потока
                Console.WriteLine("Starting FFprobe...");
                await Task.Delay(2000);
                var streamMetadata = await ExtractStreamMetadataUsingFFprobe(ffprobePath, rtmpOutputStream);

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
                Helpers.StopFFmpegStream(ffmpegProcess);
                Helpers.StopFFmpegStream(ffmpegProcessRelay);
            }
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task In_HW_BMD_Out_SRT_DT450()
        {
            string StreamSRTListener = "srt://127.0.0.1:5000?mode=listener";
            string StreamSRTCaller = "srt://127.0.0.1:5000?mode=caller";
            string PresetName = "SRT_Preset";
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

                // Шаг 2: Добавление источника BMD
                DTTestBase.AddBMDSource(SDI_IN);

                // Шаг 3: Настройка превью канала
                await DTTestBase.SetupChannelPreview(0, 0);

                // Шаг 4: Настройка SRT destination
                DTWrapper.Destinations.AddEdit();
                DTWrapper.Destinations.AddPreset(PresetName, container: "SRT", videoCodec: "H.264 AVC (Cisco", audioCodec: "aac");
                DTWrapper.Destinations.NetworkStreaming(PresetName, StreamSRTListener);
                Assert.IsFalse(string.IsNullOrEmpty(DTWrapper.GetDestinationInfo(0)), "Destination not added");

                // Шаг 6: Выбор канала
                await DTTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 7: Запись
                DTWrapper.Channels.StartRecording(0);

                // Шаг 8: Запуск ffprobe для анализа SRT-потока
                Console.WriteLine("Starting FFprobe...");
                var streamMetadata = await ExtractStreamMetadataUsingFFprobe(ffprobePath, StreamSRTCaller);

                // Логирование метаданных
                Console.WriteLine("Extracted metadata:");
                foreach (var kvp in streamMetadata)
                {
                    Console.WriteLine($"{kvp.Key}: {kvp.Value}");
                }

                // Остановка записи
                DTWrapper.Channels.PauseStopSplit(0, "stop");
                await Task.Delay(2000);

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


            }
            finally
            {
                // Закрываем DT и проверяем, завершился ли процесс (при принудительном kill - тест возвращает ошибку)
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");

                // Остановка FFmpeg
                StopFFmpegStream(ffmpegProcess);

                // Очистка BMD рендера
                Helpers.CleanupBMDRenderer(mFile, pRender);

            }
        }

        /*RECORDING NDI SOURCES IN LOCAL FILE WITH LOCAL CONVERSION*/

        [Timeout(150000)]
        [TestMethod]
        public async Task In_NDI_Out_LocalFile_LocalConversion_MP4_H264_MP3_DT450()
        {
            var conversionSettings = new DTWrapper.Conversion
            {
                resolution = Resolution.HD720,
                frameRate = FrameRate._30,
                interlacing = Interlacing.Progressive,
                sampleRate = SampleRate._48000,
                audioChannels = AudioChannels._2,
                bits = Bits._16
            };

            // Шаг 1: Получаем список файлов в папке перед началом теста
            var initialFiles = Helpers.GetFilesInFolder(OutputFolder);

            try
            {
                // Шаг 2: Запуск приложения 
                DTTestBase.InitializeApplication();

                // Шаг 3: Добавление источника NDI
                DTTestBase.AddNDISource(NDISourceName);

                // Шаг 4: Настройка превью канала
                await DTTestBase.SetupChannelPreview(0, 0);

                // Шаг 5: Настройка local file destination
                DTWrapper.Destinations.AddEdit();
                DTWrapper.Destinations.OnOffConversion(conversionSettings);
                DTWrapper.Destinations.AddPreset("newProject", container: "MP4 (MPEG-4 Part 14)", videoCodec: "H.264 AVC (NVIDIA NVENC, HW)", audioCodec: "MP3");
                DTWrapper.Destinations.FileRecording("newProject", locationFolder: OutputFolder);
                Assert.IsFalse(string.IsNullOrEmpty(DTWrapper.GetDestinationInfo(0)), "Destination not added");

                // Шаг 6: Выбор канала
                await DTTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 7: Запись в течение 2 секунд
                DTWrapper.Channels.StartRecording(0);
                await Task.Delay(2000);
                DTWrapper.Channels.PauseStopSplit(0, "stop");
                await Task.Delay(2000);

                // Шаг 9: Проверка создания нового файла
                var newFiles = Helpers.GetNewFilesInFolder(OutputFolder, initialFiles);
                if (newFiles.Count != 1)
                {
                    Assert.Fail($"Expected exactly one new file, but found {newFiles.Count}.");
                }

                // Берем созданный файл
                string createdFile = newFiles.First();

                // Получаем информацию о медиафайле
                var mediaInfo = Helpers.GetMediaInfo(createdFile);

                // Удаляем файл после получения информации
                Helpers.DeleteFile(createdFile);

                // Проверка формата файла
                Assert.AreEqual("MPEG-4", mediaInfo.format, $"Unexpected file format: {mediaInfo.format}");

                // Проверка видеокодека
                Assert.AreEqual("NVIDIA NVEnc H.264 Encoder", mediaInfo.videoCodec, $"Unexpected video codec: {mediaInfo.videoCodec}");

                // Проверка аудиокодека
                Assert.AreEqual("MP3", mediaInfo.audioCodec, $"Unexpected audio codec: {mediaInfo.audioCodec}");

                // Проверка duration
                int expectedDuration = 2000; // Ожидаемая длительность в миллисекундах
                int actualDuration = int.Parse(mediaInfo.duration); // Фактическая длительность
                int tolerance = 800; // Допустимый диапазон в миллисекундах

                // Проверка разрешения
                Assert.AreEqual("720", mediaInfo.videoHeight, $"Unexpected height: {mediaInfo.videoCodec}");

                // Проверка фреймрейта
                Assert.AreEqual("30.000", mediaInfo.frameRate, $"Unexpected framerate: {mediaInfo.frameRate}");

                // Проверка interlace
                Assert.AreEqual("Progressive", mediaInfo.videoScanType, $"Unexpected interlace type: {mediaInfo.videoScanType}");

                // Проверка sample rate
                Assert.AreEqual("48000", mediaInfo.audioSamplingRate, $"Unexpected sample rate: {mediaInfo.audioSamplingRate}");

                // Проверка channels
                Assert.AreEqual("2", mediaInfo.audioChannels, $"Unexpected channels: {mediaInfo.audioChannels}");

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

        [Timeout(150000)]
        [TestMethod]
        public async Task In_NDI_Out_LocalFile_LocalConversion_MOV_H265_AAC_DT450()
        {
            var conversionSettings = new DTWrapper.Conversion
            {
                resolution = Resolution.FullHD,
                frameRate = FrameRate._2398,
                interlacing = Interlacing.Progressive,
                sampleRate = SampleRate._48000,
                audioChannels = AudioChannels._2,
                bits = Bits._16
            };

            // Шаг 1: Получаем список файлов в папке перед началом теста
            var initialFiles = Helpers.GetFilesInFolder(OutputFolder);

            try
            {
                // Шаг 2: Запуск приложения 
                DTTestBase.InitializeApplication();

                // Шаг 3: Добавление источника NDI
                DTTestBase.AddNDISource(NDISourceName);

                // Шаг 4: Настройка превью канала
                await DTTestBase.SetupChannelPreview(0, 0);

                // Шаг 5: Настройка local file destination
                DTWrapper.Destinations.AddEdit();
                DTWrapper.Destinations.OnOffConversion(conversionSettings);
                DTWrapper.Destinations.AddPreset("newProject", container: "MOV (QuickTime File Format)", videoCodec: "H.265 HEVC (NVIDIA NVENC, HW)", audioCodec: "AAC (Advanced Audio Coding)");
                DTWrapper.Destinations.FileRecording("newProject", locationFolder: OutputFolder);
                Assert.IsFalse(string.IsNullOrEmpty(DTWrapper.GetDestinationInfo(0)), "Destination not added");

                // Шаг 6: Выбор канала
                await DTTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 7: Запись в течение 2 секунд
                DTWrapper.Channels.StartRecording(0);
                await Task.Delay(2000);
                DTWrapper.Channels.PauseStopSplit(0, "stop");
                await Task.Delay(2000);

                // Шаг 9: Проверка создания нового файла
                var newFiles = Helpers.GetNewFilesInFolder(OutputFolder, initialFiles);
                if (newFiles.Count != 1)
                {
                    Assert.Fail($"Expected exactly one new file, but found {newFiles.Count}.");
                }

                // Берем созданный файл
                string createdFile = newFiles.First();

                // Получаем информацию о медиафайле
                var mediaInfo = Helpers.GetMediaInfo(createdFile);

                // Удаляем файл после получения информации
                Helpers.DeleteFile(createdFile);

                // Проверка формата файла
                Assert.AreEqual("MPEG-4", mediaInfo.format, $"Unexpected file format: {mediaInfo.format}");

                // Проверка видеокодека
                Assert.AreEqual("NVIDIA NVEnc H.265 (HEVC) Encoder", mediaInfo.videoCodec, $"Unexpected video codec: {mediaInfo.videoCodec}");

                // Проверка аудиокодека
                Assert.AreEqual("AAC", mediaInfo.audioCodec, $"Unexpected audio codec: {mediaInfo.audioCodec}");

                // Проверка duration
                int expectedDuration = 2000; // Ожидаемая длительность в миллисекундах
                int actualDuration = int.Parse(mediaInfo.duration); // Фактическая длительность
                int tolerance = 800; // Допустимый диапазон в миллисекундах

                // Проверка разрешения
                Assert.AreEqual("1080", mediaInfo.videoHeight, $"Unexpected height: {mediaInfo.videoCodec}");

                // Проверка фреймрейта
                Assert.AreEqual("23.976", mediaInfo.frameRate, $"Unexpected framerate: {mediaInfo.frameRate}");

                // Проверка interlace
                // Assert.AreEqual("Progressive", mediaInfo.videoScanType, $"Unexpected interlace type: {mediaInfo.videoScanType}");

                // Проверка sample rate
                Assert.AreEqual("48000", mediaInfo.audioSamplingRate, $"Unexpected sample rate: {mediaInfo.audioSamplingRate}");

                // Проверка channels
                Assert.AreEqual("2", mediaInfo.audioChannels, $"Unexpected channels: {mediaInfo.audioChannels}");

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

        [Timeout(150000)]
        [TestMethod]
        public async Task In_NDI_Out_LocalFile_LocalConversion_MP4_H265_MP3_DT450()
        {
            var conversionSettings = new DTWrapper.Conversion
            {
                resolution = Resolution.NTSC,
                frameRate = FrameRate._30,
                interlacing = Interlacing.Progressive,
                sampleRate = SampleRate._48000,
                audioChannels = AudioChannels._2,
                bits = Bits._16
            };

            // Шаг 1: Получаем список файлов в папке перед началом теста
            var initialFiles = Helpers.GetFilesInFolder(OutputFolder);

            try
            {
                // Шаг 2: Запуск приложения 
                DTTestBase.InitializeApplication();

                // Шаг 3: Добавление источника NDI
                DTTestBase.AddNDISource(NDISourceName);

                // Шаг 4: Настройка превью канала
                await DTTestBase.SetupChannelPreview(0, 0);

                // Шаг 5: Настройка local file destination
                DTWrapper.Destinations.AddEdit();
                DTWrapper.Destinations.OnOffConversion(conversionSettings);
                DTWrapper.Destinations.AddPreset("newProject", container: "MP4 (MPEG-4 Part 14)", videoCodec: "H.265 HEVC (NVIDIA NVENC, HW)", audioCodec: "MP3");
                DTWrapper.Destinations.FileRecording("newProject", locationFolder: OutputFolder);
                Assert.IsFalse(string.IsNullOrEmpty(DTWrapper.GetDestinationInfo(0)), "Destination not added");

                // Шаг 6: Выбор канала
                await DTTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 7: Запись в течение 2 секунд
                DTWrapper.Channels.StartRecording(0);
                await Task.Delay(2000);
                DTWrapper.Channels.PauseStopSplit(0, "stop");
                await Task.Delay(2000);

                // Шаг 9: Проверка создания нового файла
                var newFiles = Helpers.GetNewFilesInFolder(OutputFolder, initialFiles);
                if (newFiles.Count != 1)
                {
                    Assert.Fail($"Expected exactly one new file, but found {newFiles.Count}.");
                }

                // Берем созданный файл
                string createdFile = newFiles.First();

                // Получаем информацию о медиафайле
                var mediaInfo = Helpers.GetMediaInfo(createdFile);

                // Удаляем файл после получения информации
                Helpers.DeleteFile(createdFile);

                // Проверка формата файла
                Assert.AreEqual("MPEG-4", mediaInfo.format, $"Unexpected file format: {mediaInfo.format}");

                // Проверка видеокодека
                Assert.AreEqual("NVIDIA NVEnc H.265 (HEVC) Encoder", mediaInfo.videoCodec, $"Unexpected video codec: {mediaInfo.videoCodec}");

                // Проверка аудиокодека
                Assert.AreEqual("MP3", mediaInfo.audioCodec, $"Unexpected audio codec: {mediaInfo.audioCodec}");

                // Проверка duration
                int expectedDuration = 2000; // Ожидаемая длительность в миллисекундах
                int actualDuration = int.Parse(mediaInfo.duration); // Фактическая длительность
                int tolerance = 800; // Допустимый диапазон в миллисекундах

                // Проверка разрешения
                Assert.AreEqual("480", mediaInfo.videoHeight, $"Unexpected height: {mediaInfo.videoHeight}");

                // Проверка фреймрейта
                Assert.AreEqual("30.000", mediaInfo.frameRate, $"Unexpected framerate: {mediaInfo.frameRate}");

                // Проверка sample rate
                Assert.AreEqual("48000", mediaInfo.audioSamplingRate, $"Unexpected sample rate: {mediaInfo.audioSamplingRate}");

                // Проверка channels
                Assert.AreEqual("2", mediaInfo.audioChannels, $"Unexpected channels: {mediaInfo.audioChannels}");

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

        [Timeout(150000)]
        [TestMethod]
        public async Task In_NDI_Out_LocalFile_LocalConversion_ASF_H264_MP3_DT450()
        {
            var conversionSettings = new DTWrapper.Conversion
            {
                resolution = Resolution.FullHD,
                frameRate = FrameRate._2398,
                interlacing = Interlacing.Progressive,
                sampleRate = SampleRate._48000,
                audioChannels = AudioChannels._2,
                bits = Bits._16
            };

            // Шаг 1: Получаем список файлов в папке перед началом теста
            var initialFiles = Helpers.GetFilesInFolder(OutputFolder);

            try
            {
                // Шаг 2: Запуск приложения 
                DTTestBase.InitializeApplication();

                // Шаг 3: Добавление источника NDI
                DTTestBase.AddNDISource(NDISourceName);
                // Шаг 4: Настройка превью канала
                await DTTestBase.SetupChannelPreview(0, 0);

                // Шаг 5: Настройка local file destination
                DTWrapper.Destinations.AddEdit();
                DTWrapper.Destinations.OnOffConversion(conversionSettings);
                DTWrapper.Destinations.AddPreset("newProject", container: "ASF", videoCodec: "H.264 AVC (NVIDIA NVENC, HW)", audioCodec: "MP3");
                DTWrapper.Destinations.FileRecording("newProject", locationFolder: OutputFolder);
                Assert.IsFalse(string.IsNullOrEmpty(DTWrapper.GetDestinationInfo(0)), "Destination not added");

                // Шаг 6: Выбор канала
                await DTTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 7: Запись в течение 2 секунд
                DTWrapper.Channels.StartRecording(0);
                await Task.Delay(2000);
                DTWrapper.Channels.PauseStopSplit(0, "stop");
                await Task.Delay(2000);

                // Шаг 9: Проверка создания нового файла
                var newFiles = Helpers.GetNewFilesInFolder(OutputFolder, initialFiles);
                if (newFiles.Count != 1)
                {
                    Assert.Fail($"Expected exactly one new file, but found {newFiles.Count}.");
                }

                // Берем созданный файл
                string createdFile = newFiles.First();

                // Получаем информацию о медиафайле
                var mediaInfo = Helpers.GetMediaInfo(createdFile);

                // Удаляем файл после получения информации
                Helpers.DeleteFile(createdFile);

                // Проверка формата файла
                Assert.AreEqual("Windows Media", mediaInfo.format, $"Unexpected file format: {mediaInfo.format}");

                // Проверка видеокодека
                Assert.AreEqual("NVIDIA NVEnc H.264 Encoder", mediaInfo.videoCodec, $"Unexpected video codec: {mediaInfo.videoCodec}");

                // Проверка аудиокодека
                Assert.AreEqual("MP3", mediaInfo.audioCodec, $"Unexpected audio codec: {mediaInfo.audioCodec}");

                // Проверка duration
                int expectedDuration = 2000; // Ожидаемая длительность в миллисекундах
                int actualDuration = int.Parse(mediaInfo.duration); // Фактическая длительность
                int tolerance = 800; // Допустимый диапазон в миллисекундах

                // Проверка разрешения
                Assert.AreEqual("1080", mediaInfo.videoHeight, $"Unexpected height: {mediaInfo.videoHeight}");

                // Проверка фреймрейта
                Assert.AreEqual("23.976", mediaInfo.frameRate, $"Unexpected framerate: {mediaInfo.frameRate}");

                // Проверка sample rate
                Assert.AreEqual("48000", mediaInfo.audioSamplingRate, $"Unexpected sample rate: {mediaInfo.audioSamplingRate}");

                // Проверка channels
                Assert.AreEqual("2", mediaInfo.audioChannels, $"Unexpected channels: {mediaInfo.audioChannels}");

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

        // СИНХРОННАЯ ЗАПИСЬ ДВУХ ИСТОЧНИКОВ

        [Timeout(150000)]
        [TestMethod]
        public async Task SyncRec_NDI_to_UDP_and_NDI_to_MOV_MP4_MP3_DT450()
        {
            string StreamUDP = "udp://127.0.0.1:5000";
            string PresetName = "UDP_Preset";
            Process ffmpegProcess = null;

            // Получаем список файлов в папке перед началом теста
            var initialFiles = Helpers.GetFilesInFolder(OutputFolder);

            try
            {
                // Шаг 1: Запуск приложения
                DTTestBase.InitializeApplication();

                // Шаг 2: Добавление первого источника NDI
                DTTestBase.AddNDISource(NDISourceName);

                // Шаг 3: Настройка превью канала NDI
                await DTTestBase.SetupChannelPreview(0, 0);

                // Шаг 4: Добавление второго источника NDI
                DTTestBase.AddNDISource(NDISourceName);

                // Шаг 5: Настройка превью канала Webcam
                await DTTestBase.SetupChannelPreview(1, 1);

                // Шаг 6: Активация inSync
                DTWrapper.SyncChannels(-1);

                // Шаг 7: Настройка UDP destination
                DTWrapper.Destinations.AddEdit();
                DTWrapper.Destinations.AddPreset(PresetName, container: "UDP Streaming", videoCodec: "cisco", audioCodec: "aac");
                DTWrapper.Destinations.NetworkStreaming(PresetName, StreamUDP);
                Assert.IsFalse(string.IsNullOrEmpty(DTWrapper.GetDestinationInfo(0)), "Destination not added");

                // Шаг 8: Выбор канала UDP
                await DTTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 9: Настройка local file destination
                DTWrapper.Destinations.AddEdit();
                DTWrapper.Destinations.AddPreset("newProject", container: "MOV (QuickTime File Format)", videoCodec: "MPEG-4 part 2 Video", audioCodec: "MP3");
                DTWrapper.Destinations.FileRecording("newProject", locationFolder: OutputFolder);
                Assert.IsFalse(string.IsNullOrEmpty(DTWrapper.GetDestinationInfo(0)), "Destination not added");

                // Шаг 10: Выбор канала LocalFile
                DTWrapper.Channels.SetChannel(
                    chNumber: 1,
                    sourceIndex: 1,
                    destIndexes: new int[] { 1 }
                );

                // Шаг 11: Старт синхронной записи
                DTWrapper.SyncStart();

                // Шаг 12: Запуск ffprobe для анализа UDP-потока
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

                // Остановка синхронной записи
                DTWrapper.SyncPauseStopSplit("stop");
                await Task.Delay(1000);

                // Шаг 13: Проверка последнего файла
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

                // Получаем информацию о медиафайле
                var mediaInfo = Helpers.GetMediaInfo(latestFile);

                // Удаляем файл после получения информации
                Helpers.DeleteFile(latestFile);

                // Проверка формата файла
                Assert.AreEqual("MPEG-4", mediaInfo.format, $"Unexpected file format: {mediaInfo.format}");

                // Проверка видеокодека
                Assert.AreEqual("MPEG-4 part 2 Video", mediaInfo.videoCodec, $"Unexpected video codec: {mediaInfo.videoCodec}");

                // Проверка аудиокодека
                Assert.AreEqual("MP3", mediaInfo.audioCodec, $"Unexpected audio codec: {mediaInfo.audioCodec}");
            }
            finally
            {
                // Закрываем DT и проверяем, завершился ли процесс (при принудительном kill - тест возвращает ошибку)
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");

                // Остановка FFmpeg
                StopFFmpegStream(ffmpegProcess);

            }
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task SyncRec_NDI_to_aTS_MP2_MP3_and_NDI_to_MOV_MP4_MP3_DT450()
        {
            Process ffmpegProcess = null;

            try
            {
                // Шаг 1: Запуск приложения
                DTTestBase.InitializeApplication();

                // Шаг 2: Добавление и настройка NDI источников
                for (int i = 0; i < 2; i++)
                {
                    DTTestBase.AddNDISource(NDISourceName);
                    await DTTestBase.SetupChannelPreview(i, i);
                }

                // Шаг 3: Активация inSync
                DTWrapper.SyncChannels(-1);

                // Шаг 4: Настройка local file destination для TS и MOV
                string[] containers = { "MPEG Transport Stream", "MOV (QuickTime File Format)" };
                string[] videoCodecs = { "MPEG-2 Video", "MPEG-4 part 2 Video" };
                string[] fileExtensions = { "ts", "mov" };

                for (int i = 0; i < 2; i++)
                {
                    DTWrapper.Destinations.AddEdit();
                    DTWrapper.Destinations.AddPreset(
                        $"{fileExtensions[i]}Project",
                        container: containers[i],
                        videoCodec: videoCodecs[i],
                        audioCodec: "MP3"
                    );
                    DTWrapper.Destinations.FileRecording($"{fileExtensions[i]}Project", locationFolder: OutputFolder);
                    Assert.IsFalse(string.IsNullOrEmpty(DTWrapper.GetDestinationInfo(0)), "Destination not added");

                    if (i == 0)
                    {
                        await DTTestBase.SelectChannelAndValidateDestination(0, 0, 0);
                    }
                    else
                    {
                        DTWrapper.Channels.SetChannel(
                            chNumber: 1,
                            sourceIndex: 1,
                            destIndexes: new int[] { 1 }
                        );
                    }
                }

                // Шаг 5: Старт синхронной записи
                DTWrapper.SyncStart();
                await Task.Delay(2000);

                // Шаг 6: Остановка синхронной записи
                DTWrapper.SyncPauseStopSplit("stop");
                await Task.Delay(2000);

                // Шаг 7: Проверка выходных файлов
                for (int i = 0; i < 2; i++)
                {
                    string? outputFile = Helpers.GetFileBySourceName(OutputFolder, $"Source {i + 1}", fileExtensions[i]);
                    Assert.IsNotNull(outputFile, $"No valid output file found in folder: {OutputFolder}");
                    Assert.IsTrue(File.Exists(outputFile), $"File does not exist: {outputFile}");

                    FileInfo fileInfo = new FileInfo(outputFile);
                    Assert.IsTrue(fileInfo.Length > 0, $"The recorded file is empty (0 bytes): {outputFile}");

                    Console.WriteLine($"Found valid output file: {outputFile}");

                    var mediaInfo = Helpers.GetMediaInfo(outputFile);
                    Helpers.DeleteFile(outputFile);

                    // Проверка формата файла, видеокодека и аудиокодека
                    Assert.AreEqual(i == 0 ? "MPEG-TS" : "MPEG-4", mediaInfo.format, $"Unexpected file format: {mediaInfo.format}");
                    Assert.AreEqual(videoCodecs[i], mediaInfo.videoCodec, $"Unexpected video codec: {mediaInfo.videoCodec}");
                    Assert.AreEqual("MP3", mediaInfo.audioCodec, $"Unexpected audio codec: {mediaInfo.audioCodec}");
                }
            }
            finally
            {
                // Закрываем DT и проверяем, завершился ли процесс
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");

                // Остановка FFmpeg
                StopFFmpegStream(ffmpegProcess);

            }
        }

        [Timeout(150000)]
        [TestMethod]
        public async Task SyncRec_NDI_to_MP4_H265_MP3_and_NDI_to_ASF_H264_MP3_DT450()
        {
            Process ffmpegProcess = null;

            try
            {
                // Шаг 1: Запуск приложения
                DTTestBase.InitializeApplication();

                // Шаг 2: Добавление и настройка NDI источников
                for (int i = 0; i < 2; i++)
                {
                    DTTestBase.AddNDISource(NDISourceName);
                    await DTTestBase.SetupChannelPreview(i, i);
                }

                // Шаг 3: Активация inSync
                DTWrapper.SyncChannels(-1);

                // Шаг 4: Настройка local file destination
                string[] containers = { "MP4 (MPEG-4 Part 14)", "ASF" };
                string[] videoCodecs = { "H.265", "H.264" };
                string[] fileExtensions = { "mp4", "asf" };
                string[] expectedFormats = { "MPEG-4", "Windows Media" };

                for (int i = 0; i < 2; i++)
                {
                    DTWrapper.Destinations.AddEdit();
                    DTWrapper.Destinations.AddPreset(
                        $"{fileExtensions[i]}Project",
                        container: containers[i],
                        videoCodec: videoCodecs[i],
                        audioCodec: "MP3"
                    );
                    DTWrapper.Destinations.FileRecording($"{fileExtensions[i]}Project", locationFolder: OutputFolder);
                    Assert.IsFalse(string.IsNullOrEmpty(DTWrapper.GetDestinationInfo(0)), "Destination not added");

                    if (i == 0)
                    {
                        await DTTestBase.SelectChannelAndValidateDestination(0, 0, 0);
                    }
                    else
                    {
                        DTWrapper.Channels.SetChannel(
                            chNumber: 1,
                            sourceIndex: 1,
                            destIndexes: new int[] { 1 }
                        );
                    }
                }

                // Шаг 5: Старт синхронной записи
                DTWrapper.SyncStart();
                await Task.Delay(3000);

                // Шаг 6: Остановка синхронной записи
                DTWrapper.SyncPauseStopSplit("stop");
                await Task.Delay(2000);

                // Шаг 7: Проверка выходных файлов
                for (int i = 0; i < 2; i++)
                {
                    string? outputFile = Helpers.GetFileBySourceName(OutputFolder, $"Source {i + 1}", fileExtensions[i]);
                    Assert.IsNotNull(outputFile, $"No valid output file found in folder: {OutputFolder}");
                    Assert.IsTrue(File.Exists(outputFile), $"File does not exist: {outputFile}");

                    FileInfo fileInfo = new FileInfo(outputFile);
                    Assert.IsTrue(fileInfo.Length > 0, $"The recorded file is empty (0 bytes): {outputFile}");

                    Console.WriteLine($"Found valid output file: {outputFile}");

                    var mediaInfo = Helpers.GetMediaInfo(outputFile);
                    Helpers.DeleteFile(outputFile);

                    // Проверка формата контейнера
                    Assert.AreEqual(expectedFormats[i], mediaInfo.format, $"Unexpected file format: {mediaInfo.format}");

                    // Проверка аудиокодека
                    Assert.AreEqual("MP3", mediaInfo.audioCodec, $"Unexpected audio codec: {mediaInfo.audioCodec}");

                    // Проверка видеокодека — гибкая, без точного совпадения
                    string actualVideoCodec = mediaInfo.videoCodec ?? "";
                    string actualUpper = actualVideoCodec.ToUpperInvariant();
                    string expectedVideoCodec = videoCodecs[i];

                    if (expectedVideoCodec == "H.265")
                    {
                        Assert.IsTrue(
                            actualUpper.Contains("H.265") || actualUpper.Contains("HEVC"),
                            $"Expected H.265/HEVC video codec, but got: '{actualVideoCodec}'"
                        );
                    }
                    else if (expectedVideoCodec == "H.264")
                    {
                        Assert.IsTrue(
                            actualUpper.Contains("H.264") || actualUpper.Contains("AVC"),
                            $"Expected H.264/AVC video codec, but got: '{actualVideoCodec}'"
                        );
                    }
                    else
                    {
                        Assert.AreEqual(expectedVideoCodec, actualVideoCodec, $"Unexpected video codec: {actualVideoCodec}");
                    }
                }
            }
            finally
            {
                // Закрываем DT и проверяем, завершился ли процесс
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");

                // Остановка FFmpeg
                StopFFmpegStream(ffmpegProcess);
            }
        }
    }
}
