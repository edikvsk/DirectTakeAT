using DTDCWrapperLib;
using FlaUI.Core.AutomationElements;
using System.Diagnostics;
using System.Drawing;
using System.Text.Json;

namespace DTDCTests
{
    /// <summary>
    /// Общие шаги тестов Direct Play: запуск с настройками по умолчанию, загрузка видео, проверки UI.
    /// Настройки пользователя (settings.json и раскладка панелей layout.xml) сохраняются перед тестом и возвращаются после него.
    /// </summary>
    public static class DPTestBase
    {
        /// <summary>Общая сетевая папка с тестовыми видео Direct Play.</summary>
        public static string VideoDirectory => Environment.GetEnvironmentVariable("DIRECTPLAY_TEST_VIDEO_DIR") is { Length: > 0 } directory
            ? directory : @"\\192.168.10.100\MLFiles\MediaTest\DP";
        public static string VideoPath => Path.Combine(VideoDirectory, "QA_B_25fps_90s.mov");
        const int VideoLoadDelayMilliseconds = 3000;

        static FileStream? sessionLock;
        static bool ownsSession;
        static DPSettingsBackup? settingsBackup;
        static string? artifactsDirectory;

        // Раскладку панелей DP сохраняет при закрытии (DT-482). Без неё в бэкапе скрытая в одном тесте панель
        // оставалась скрытой во всех следующих.
        static string LayoutFile => Path.Combine(DPWrapper.SettingsFolder, "layout.xml");
        // Папки архива DP хранит в общем с Direct Take списке; тест, добавивший папку архива, не должен оставлять её пользователю.
        static string ArchiveRootsFile => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "Medialooks", "Direct Take", "archive-roots.json");
        static string[] UserFiles => new[] { DPWrapper.SettingsFile, LayoutFile, ArchiveRootsFile };
        public static string ArtifactsDirectory => artifactsDirectory ??=
            Path.Combine(Path.GetTempPath(), "DirectPlay-tests", $"{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Environment.ProcessId}-{Guid.NewGuid():N}");

        /// <summary>
        /// Путь к DirectPlay.exe: по умолчанию установленный DP, переменная окружения DIRECTPLAY_EXE задаёт другой (например, сборку)
        /// </summary>
        public static void ApplyCustomPath()
        {
            string? custom = Environment.GetEnvironmentVariable("DIRECTPLAY_EXE");
            if (!string.IsNullOrWhiteSpace(custom))
                DPWrapper.PathToDP = custom;
            Assert.IsTrue(File.Exists(DPWrapper.PathToDP), $"Direct Play is not found: {DPWrapper.PathToDP}");
            FileVersionInfo version = FileVersionInfo.GetVersionInfo(DPWrapper.PathToDP);
            Console.WriteLine($"Direct Play executable: {DPWrapper.PathToDP}; file version: {version.FileVersion}; product version: {version.ProductVersion}");
        }

        /// <summary>
        /// Последовательный запуск с собственным бэкапом настроек; старые аварийные копии не применяются.
        /// </summary>
        public static void InitializeApplication(bool defaultSettings = true)
        {
            ApplyCustomPath();
            if (sessionLock != null)
                throw new InvalidOperationException("A Direct Play test session is already active in this testhost.");
            string lockDirectory = Path.Combine(Path.GetTempPath(), "DirectPlay-tests");
            Directory.CreateDirectory(lockDirectory);
            try
            {
                // Unlike Mutex, this ownership can be released by MSTest cleanup on another thread.
                sessionLock = new FileStream(Path.Combine(lockDirectory, "automation.lock"),
                    FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
                ownsSession = true;
            }
            catch (IOException ex) when ((ex.HResult & 0xFFFF) is 32 or 33)
            {
                Assert.Inconclusive("Another Direct Play automation session owns the application/settings.");
            }
            artifactsDirectory = null;
            Directory.CreateDirectory(ArtifactsDirectory);
            Console.WriteLine($"Direct Play test artifacts: {ArtifactsDirectory}");
            // Preserve a current user's session by closing normally before backing up its saved settings.
            // A windowless/hung pre-existing process is reported, rather than silently killed by setup.
            DPWrapper.CloseRunningInstancesGracefully(15000);
            settingsBackup = new DPSettingsBackup(ArtifactsDirectory, UserFiles);
            if (defaultSettings)
            {
                foreach (string file in UserFiles)
                {
                    if (File.Exists(file))
                        File.Delete(file);
                }
            }

            DPWrapper.LaunchDP();
            Assert.IsNotNull(DPWrapper.GetMainWindow(), "DP is not opened");
            DPWrapper.ContinueTrial();
            DPWrapper.WaitForReady();
        }

        /// <summary>Перезапускает DP с заданными roots, сохраняя исходный бэкап текущей тестовой сессии.</summary>
        public static void RestartWithArchiveRoots(params string[] roots)
        {
            if (!ownsSession || settingsBackup == null)
                throw new InvalidOperationException("Initialize a Direct Play test session before changing its archive roots.");
            if (roots.Length == 0 || roots.Any(root => !Directory.Exists(root)))
                throw new ArgumentException("The test archive roots must be existing directories.", nameof(roots));

            DPWrapper.CloseApp();
            Assert.IsTrue(DPWrapper.WaitForExit(15000), "Direct Play did not exit before changing the test archive roots.");
            string json = JsonSerializer.Serialize(roots.Select(Path.GetFullPath).ToArray());
            Directory.CreateDirectory(Path.GetDirectoryName(ArchiveRootsFile)!);
            File.WriteAllText(ArchiveRootsFile, json);
            File.WriteAllText(Path.Combine(ArtifactsDirectory, "archive-roots-test.json"), json);
            Console.WriteLine("Direct Play test archive roots: " + json);

            Assert.IsNotNull(DPWrapper.LaunchDP(), "Direct Play did not restart with the test archive roots.");
            DPWrapper.ContinueTrial();
            DPWrapper.WaitForReady();
        }

        /// <summary>
        /// Завершает DP, если он ещё работает, и возвращает настройки пользователя
        /// </summary>
        public static void Cleanup(TestContext? context = null)
        {
            // A skipped/failed setup that did not acquire this session must not close someone else's DP.
            if (!ownsSession) return;
            var errors = new List<string>();
            bool? RunningState()
            {
                try { return DPWrapper.IsRunning; }
                catch (Exception ex) { errors.Add($"Cannot inspect Direct Play processes: {ex}"); return null; }
            }
            try
            {
                if (context != null && context.CurrentTestOutcome != UnitTestOutcome.Passed)
                    CollectDiagnostics($"Test outcome before cleanup: {context.CurrentTestOutcome}.");
                if (settingsBackup != null && RunningState() == true)
                {
                    try
                    {
                        bool hasWindow = false;
                        if (DPWrapper.LaunchedProcessId is int pid)
                        {
                            try
                            {
                                using Process process = Process.GetProcessById(pid);
                                process.Refresh();
                                hasWindow = !process.HasExited && process.MainWindowHandle != IntPtr.Zero;
                            }
                            catch (ArgumentException) { }
                        }
                        // A closed window with a hung process has no Close button to query via UIA.
                        if (hasWindow) DPWrapper.CloseApp();
                        if (!DPWrapper.WaitForExit(10000))
                        {
                            errors.Add("Direct Play did not exit within 10 s after closing.");
                            CollectDiagnostics(errors[^1]);
                        }
                    }
                    catch (Exception ex)
                    {
                        errors.Add($"Direct Play close failed: {ex}");
                        CollectDiagnostics(errors[^1]);
                    }
                    if (RunningState() == true)
                    {
                        try { DPWrapper.KillLaunchedProcess(); }
                        catch (Exception ex) { errors.Add($"Forced cleanup failed: {ex}"); }
                    }
                }
            }
            catch (Exception ex) { errors.Add($"Unexpected cleanup error: {ex}"); }
            finally
            {
                try
                {
                    if (settingsBackup != null)
                    {
                        if (RunningState() == false)
                        {
                            try { settingsBackup.Restore(); }
                            catch (Exception ex) { errors.Add($"Settings restore failed: {ex}"); }
                        }
                        else
                            errors.Add("Settings were not restored because Direct Play is running or its state is unknown. The original backup is preserved.");
                    }
                    try
                    {
                        if (context != null && Directory.Exists(ArtifactsDirectory))
                            foreach (string file in Directory.GetFiles(ArtifactsDirectory))
                                AttachArtifact(context, file);
                    }
                    catch (Exception ex) { errors.Add($"Attaching cleanup artifacts failed: {ex}"); }
                }
                finally
                {
                    settingsBackup = null;
                    ownsSession = false;
                    try { sessionLock?.Dispose(); }
                    catch (Exception ex) { errors.Add($"Releasing the test session lock failed: {ex}"); }
                    finally { sessionLock = null; }
                }
            }
            if (errors.Count > 0)
                Assert.Fail("Direct Play cleanup failed: " + string.Join(Environment.NewLine, errors));
        }

        public static void CollectDiagnostics(string reason)
        {
            try
            {
                Directory.CreateDirectory(ArtifactsDirectory);
                var lines = new List<string> { reason, $"UTC: {DateTime.UtcNow:O}" };
                bool hasWindow = false;
                foreach (Process process in Process.GetProcessesByName(DPWrapper.ProcessName))
                {
                    using (process)
                    {
                        try
                        {
                            process.Refresh();
                            IntPtr handle = process.MainWindowHandle;
                            hasWindow |= handle != IntPtr.Zero;
                            lines.Add($"PID={process.Id}; started={process.StartTime:O}; responding={process.Responding}; window={handle}");
                        }
                        catch (Exception ex) { lines.Add($"Process diagnostic: {ex.Message}"); }
                    }
                }
                File.WriteAllLines(Path.Combine(ArtifactsDirectory, $"diagnostics-{Guid.NewGuid():N}.txt"), lines);
                try
                {
                    string log = Path.Combine(DPWrapper.SettingsFolder, "Logs", "Direct Play.log");
                    if (File.Exists(log))
                    {
                        using var input = new FileStream(log, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                        using var output = File.Create(Path.Combine(ArtifactsDirectory, $"Direct-Play-{Guid.NewGuid():N}.log"));
                        input.CopyTo(output);
                    }
                }
                catch (Exception ex) { Console.WriteLine($"DP log capture: {ex.Message}"); }
                try
                {
                    var window = hasWindow ? DPWrapper.GetMainWindow() : null;
                    if (window != null)
                    {
                        using Bitmap image = DPWrapper.CaptureElement(window);
                        image.Save(Path.Combine(ArtifactsDirectory, $"window-{Guid.NewGuid():N}.png"));
                    }
                }
                catch (Exception ex) { Console.WriteLine($"DP window capture: {ex.Message}"); }
            }
            catch (Exception ex) { Console.WriteLine($"DP diagnostics unavailable: {ex.Message}"); }
        }

        static void AttachArtifact(TestContext context, string file)
        {
            // The original settings can contain API tokens; keep their recovery backup local.
            if (Path.GetFileName(file).StartsWith("settings-original", StringComparison.Ordinal)) return;
            try { context.AddResultFile(file); }
            catch (Exception ex) { context.WriteLine($"Cannot attach {file}: {ex.Message}"); }
        }

        public static void AssertUiChecks(TestContext context, IEnumerable<UiCheckResult> checks)
        {
            UiCheckResult[] results = checks.ToArray();
            foreach (var result in results)
            {
                context.WriteLine($"{result.Status}: {result.Name}: {result.Message}");
                foreach (string file in result.Artifacts) AttachArtifact(context, file);
            }
            UiCheckResult[] failed = results.Where(r => r.Status == UiCheckStatus.Failed).ToArray();
            Assert.AreEqual(0, failed.Length, string.Join("; ", failed.Select(r => r.Name + ": " + r.Message)));
            UiCheckResult[] skipped = results.Where(r => r.Status == UiCheckStatus.Skipped).ToArray();
            if (skipped.Length > 0)
                Assert.Inconclusive("Checks not executed: " + string.Join("; ", skipped.Select(r => r.Name + ": " + r.Message)));
            Assert.IsTrue(results.Length > 0, "No UI checks were executed.");
        }

        /// <summary>
        /// Добавляет видео в мультивью, проверяет источники и даёт декодеру 3 секунды на загрузку.
        /// </summary>
        public static void AddVideo(params string[] paths)
        {
            foreach (string path in paths)
            {
                Assert.IsTrue(File.Exists(path), $"Test video is not available: {path}");
                Console.WriteLine($"Direct Play test video: {path}");
            }
            int before = DPWrapper.Multiview.SourceCount;
            DPWrapper.Multiview.AddFiles(paths);
            Assert.AreEqual(before + paths.Length, DPWrapper.Multiview.SourceCount, "Not every video was added to the multiview");
            WaitForVideoLoad();
        }

        /// <summary>Пауза после добавления или восстановления источников перед проверками видео.</summary>
        public static void WaitForVideoLoad()
        {
            Console.WriteLine($"Waiting {VideoLoadDelayMilliseconds / 1000} s for video decoding after adding sources.");
            Thread.Sleep(VideoLoadDelayMilliseconds);
        }

        /// <summary>
        /// Ждёт, пока счётчик станет ненулевым (воспроизведение пошло)
        /// </summary>
        public static bool WaitForNonZero(Func<string> counter, int timeoutMilliseconds = 10000)
        {
            var stopwatch = Stopwatch.StartNew();
            while (stopwatch.ElapsedMilliseconds < timeoutMilliseconds)
            {
                if (TimecodeValue.TryParse(counter(), out double position) && position > 0)
                    return true;
                Thread.Sleep(200);
            }
            return false;
        }

        /// <summary>
        /// Ждёт двух изменений валидного счётчика: ненулевая неподвижная позиция не означает Play.
        /// </summary>
        public static bool WaitForPositionChange(Func<string> counter, string baseline, int timeoutMilliseconds = 10000)
        {
            if (!TimecodeValue.TryParse(baseline, out double previous))
                throw new FormatException($"Invalid playback baseline: '{baseline}'.");
            var stopwatch = Stopwatch.StartNew();
            int changes = 0;
            string last = baseline;
            while (stopwatch.ElapsedMilliseconds < timeoutMilliseconds)
            {
                last = counter();
                if (TimecodeValue.TryParse(last, out double position) && Math.Abs(position - previous) > 0.0001)
                {
                    previous = position;
                    if (++changes >= 2) return true;
                }
                Thread.Sleep(200);
            }
            Console.WriteLine($"No sustained position change: baseline='{baseline}', last='{last}', changes={changes}.");
            return false;
        }

        /// <summary>
        /// Секунды из счётчика; некорректные значения дают NaN, кадровая доля требует FPS.
        /// </summary>
        public static double TimecodeSeconds(string timecode, double? fps = null) =>
            TimecodeValue.TryParse(timecode, out double seconds, fps) ? seconds : double.NaN;

        /// <summary>
        /// Ждёт, пока счётчик дойдёт до seconds
        /// </summary>
        public static bool WaitForSeconds(Func<string> counter, double seconds, int timeoutMilliseconds)
        {
            var stopwatch = Stopwatch.StartNew();
            while (stopwatch.ElapsedMilliseconds < timeoutMilliseconds)
            {
                if (TimecodeSeconds(counter()) >= seconds)
                    return true;
                Thread.Sleep(250);
            }
            return false;
        }

        /// <summary>
        /// Таймкод нулевой (00:00:00.000, 00:00:00:00): есть цифры и все они нули
        /// </summary>
        public static bool IsZeroTimecode(string timecode)
        {
            return TimecodeValue.TryParse(timecode, out double seconds) && seconds == 0;
        }

        /// <summary>
        /// Проверка, что текст в поле ввода стоит по центру по вертикали
        /// </summary>
        /// <returns>Результат Passed/Failed/Skipped; пропущенная проверка не равна успешной.</returns>
        public static UiCheckResult CheckTextVerticallyCentered(string fieldName, AutomationElement textBox, string sampleText = "123")
        {
            try
            {
                if (string.IsNullOrEmpty(GetValue(textBox)))
                {
                    // Пустое поле только для чтения (например, токен REST без лицензии REST API) проверить нечем
                    if (!textBox.Patterns.Value.IsSupported || textBox.Patterns.Value.Pattern.IsReadOnly.Value)
                    {
                        Console.WriteLine($"{fieldName}: skipped, the read-only field is empty on this machine");
                        return UiCheckResult.Skip(fieldName, "The read-only field is empty on this machine.");
                    }
                    textBox.Patterns.Value.Pattern.SetValue(sampleText);
                }
                Thread.Sleep(200);
                Rectangle field = textBox.BoundingRectangle;
                Rectangle? text = DPWrapper.GetTextBounds(textBox);
                if (text == null || text.Value.Height == 0)
                    return UiCheckResult.Fail(fieldName, "The text position is not available.");
                double offset = (text.Value.Top + text.Value.Height / 2.0) - (field.Top + field.Height / 2.0);
                double tolerance = Math.Max(2.0, field.Height * 0.08);
                Console.WriteLine($"{fieldName}: field {field}, text {text.Value}, vertical offset {offset:0.0} px (tolerance {tolerance:0.0})");
                string details = $"field {field}, text {text.Value}, offset {offset:0.0} px, tolerance {tolerance:0.0} px";
                if (Math.Abs(offset) <= tolerance)
                    return UiCheckResult.Pass(fieldName, details);
                var captures = new List<string>();
                // Token values are not needed to diagnose the shared field template.
                if (!fieldName.Contains("token", StringComparison.OrdinalIgnoreCase))
                {
                    try
                    {
                        Directory.CreateDirectory(ArtifactsDirectory);
                        string safeName = string.Concat(fieldName.Select(c => char.IsLetterOrDigit(c) ? c : '_'));
                        string path = Path.Combine(ArtifactsDirectory, $"DT485_text_{safeName}_{Guid.NewGuid():N}.png");
                        using Bitmap image = DPWrapper.CaptureElement(textBox);
                        image.Save(path);
                        captures.Add(path);
                    }
                    catch (Exception ex) { details += $"; capture unavailable: {ex.Message}"; }
                }
                return UiCheckResult.Fail(fieldName, details, captures.ToArray());
            }
            catch (Exception ex)
            {
                return UiCheckResult.Fail(fieldName, $"{ex.GetType().Name} {ex.Message} {FirstStackLine(ex)}");
            }
        }

        static string FirstStackLine(Exception ex)
        {
            return ex.StackTrace?.Split('\n').FirstOrDefault()?.Trim() ?? "";
        }

        static string GetValue(AutomationElement textBox)
        {
            return textBox.Patterns.Value.IsSupported ? textBox.Patterns.Value.Pattern.Value.Value ?? "" : textBox.Name ?? "";
        }

        /// <summary>
        /// Проверка, что галочка отмеченного чекбокса стоит по центру квадрата. Чекбокс отмечается на время проверки.
        /// </summary>
        /// <returns>Результат измерения с парой снимков; рамка не принимается за галочку.</returns>
        public static UiCheckResult CheckCheckMarkCentered(string checkBoxName, AutomationElement checkBox)
        {
            // Недоступный чекбокс (например, лицензия без REST API) не отметить: проверка пропускается
            if (!checkBox.IsEnabled)
            {
                Console.WriteLine($"{checkBoxName}: skipped, the check box is disabled on this machine");
                return UiCheckResult.Skip(checkBoxName, "The checkbox is disabled on this machine.");
            }
            bool? wasChecked = null;
            UiCheckResult? result = null;
            var captures = new List<string>();
            try
            {
                wasChecked = DPWrapper.IsChecked(checkBox);
                DPWrapper.SetChecked(checkBox, false);
                using Bitmap before = DPWrapper.CaptureElement(checkBox);
                DPWrapper.SetChecked(checkBox, true);
                using Bitmap image = DPWrapper.CaptureElement(checkBox);
                Directory.CreateDirectory(ArtifactsDirectory);
                string safeName = string.Concat(checkBoxName.Select(c => char.IsLetterOrDigit(c) ? c : '_'));
                foreach (var capture in new[] { (Name: "unchecked", Image: before), (Name: "checked", Image: image) })
                {
                    string path = Path.Combine(ArtifactsDirectory, $"DT485_{safeName}_{capture.Name}_{Guid.NewGuid():N}.png");
                    capture.Image.Save(path);
                    captures.Add(path);
                }
                CheckMarkAnalysis analysis = DPCheckMarkAnalyzer.Analyze(image, before);
                string details = analysis.Error != null
                    ? "The image could not be measured: " + analysis.Error
                    : $"box {analysis.Box}, mark {analysis.Mark}, offset ({analysis.Dx:0.0}, {analysis.Dy:0.0}) px, tolerance {analysis.Tolerance:0.0} px";
                Console.WriteLine($"{checkBoxName}: {details}");
                result = analysis.IsCentered
                    ? UiCheckResult.Pass(checkBoxName, details, captures.ToArray())
                    : UiCheckResult.Fail(checkBoxName, details, captures.ToArray());
            }
            catch (Exception ex)
            {
                result = UiCheckResult.Fail(checkBoxName, $"{ex.GetType().Name} {ex.Message} {FirstStackLine(ex)}", captures.ToArray());
            }
            finally
            {
                if (wasChecked.HasValue)
                {
                    try { DPWrapper.SetChecked(checkBox, wasChecked.Value); }
                    catch (Exception ex)
                    {
                        result = UiCheckResult.Fail(checkBoxName,
                            $"{result?.Message}; checkbox state restore failed: {ex.Message}", captures.ToArray());
                    }
                }
            }
            return result!;
        }

        /// <summary>
        /// Пустые места в полосе миниатюр дорожки: колонки, где виден только фон дорожки
        /// </summary>
        /// <returns>Самый длинный пустой участок и доля пустых колонок</returns>
        public static (int LongestGap, double EmptyFraction) AnalyzeThumbnailBand(Bitmap lane)
        {
            // Дорожка 36 DIP: полоса миниатюр y = 5.5..24 DIP, ниже waveform. Берём середину полосы.
            double scale = lane.Height / 36.0;
            int top = (int)Math.Ceiling(8 * scale);
            int bottom = (int)Math.Floor(21 * scale);
            int longest = 0, run = 0, empty = 0;
            for (int x = 0; x < lane.Width; x++)
            {
                int min = 255, max = 0, sum = 0, count = 0;
                for (int y = top; y <= bottom; y++)
                {
                    Color c = lane.GetPixel(x, y);
                    int luminance = (c.R * 299 + c.G * 587 + c.B * 114) / 1000;
                    min = Math.Min(min, luminance);
                    max = Math.Max(max, luminance);
                    sum += luminance;
                    count++;
                }
                double mean = sum / (double)count;
                // Фон дорожки - градиент 40..60: ровный и тёмно-серый
                bool isEmpty = max - min < 12 && mean >= 32 && mean <= 66;
                if (isEmpty)
                {
                    empty++;
                    run++;
                    longest = Math.Max(longest, run);
                }
                else
                {
                    run = 0;
                }
            }
            return (longest, lane.Width == 0 ? 1.0 : empty / (double)lane.Width);
        }
    }
}
