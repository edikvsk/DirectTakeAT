using DTDCWrapperLib;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Input;
using FlaUI.Core.WindowsAPI;
using MediaInfoLib;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Text.Json;

namespace DTDCTests
{
    /// <summary>Общие действия и измерения для UI-тестов DP; ожидаемые результаты задают сами тесты.</summary>
    internal static class DPTestHelpers
    {
        public static void LoadLinkedVideo(string? path = null)
        {
            DPTestBase.AddVideo(path ?? DPTestBase.VideoPath);
            DPWrapper.Multiview.SelectSource(0);
            if (DPWrapper.Multiview.SourceCount != 1 || !DPWrapper.IsChecked(DPWrapper.Timeline.GetLinkToggle(0)))
                throw new InvalidOperationException("Для этого сценария нужен один загруженный Linked-источник.");
        }

        /// <summary>Нажимает Play и наблюдает изменения обеих позиций, а не только ненулевой счётчик.</summary>
        public static bool PlayAndWaitForMovement()
        {
            string master = DPWrapper.Transport.MasterPosition;
            string source = DPWrapper.Multiview.GetSourcePosition(0);
            DPWrapper.Transport.Play();
            bool sourceMoved = DPTestBase.WaitForPositionChange(() => DPWrapper.Multiview.GetSourcePosition(0), source);
            bool masterMoved = DPTestBase.WaitForPositionChange(() => DPWrapper.Transport.MasterPosition, master);
            return sourceMoved && masterMoved;
        }

        /// <summary>Снимает несколько позиций после обработки последнего кадра; не оценивает результат за тест.</summary>
        public static DPPositionSamples ObservePlaybackPositions(int sourceIndex = 0)
        {
            Thread.Sleep(300);
            var master = new double[5];
            var source = new double[5];
            for (int sample = 0; sample < master.Length; sample++)
            {
                if (sample > 0) Thread.Sleep(250);
                master[sample] = ReadPosition(DPWrapper.Transport.MasterPosition);
                source[sample] = ReadPosition(DPWrapper.Multiview.GetSourcePosition(sourceIndex));
            }
            return new DPPositionSamples(master, source);
        }

        /// <summary>Right → J с одним фокусом; возвращает эффект Right и интервал до нажатия J.</summary>
        public static (string PositionAfterStep, double InputMilliseconds) StepForwardThenReverseShuttle()
        {
            DPWrapper.GetMainWindow()!.AsWindow().SetForeground();
            DPWrapper.Require("btnPlay").Focus();
            // Поиск элемента и первое обращение к UIA — до критического интервала между клавишами.
            AutomationElement counter = DPWrapper.Require("txtMasterPosition");
            string before = counter.Name ?? "";
            var input = Stopwatch.StartNew();
            Keyboard.Type(VirtualKeyShort.RIGHT);
            string afterStep = counter.Name ?? "";
            while (afterStep == before && input.ElapsedMilliseconds < 200)
            {
                Thread.Sleep(10);
                afterStep = counter.Name ?? "";
            }
            try
            {
                Keyboard.Press(VirtualKeyShort.KEY_J);
                // J уже отправлен; отпускание клавиши не входит в проверяемый интервал.
                return (afterStep, input.Elapsed.TotalMilliseconds);
            }
            finally { Keyboard.Release(VirtualKeyShort.KEY_J); }
        }

        /// <summary>Выдерживает общий интервал с начала измерения, учитывая время чтения UI и снятия доказательств.</summary>
        public static void WaitForElapsed(Stopwatch timer, int milliseconds)
        {
            TimeSpan remaining = TimeSpan.FromMilliseconds(milliseconds) - timer.Elapsed;
            if (remaining > TimeSpan.Zero) Thread.Sleep(remaining);
        }

        /// <summary>Сохраняет превью с видимым счётчиком и вшитым в тестовое видео номером кадра.</summary>
        public static void SavePlaybackPreview(string fileName, int sourceIndex = 0) =>
            SaveUiCapture(fileName, DPWrapper.Multiview.GetSourceCard(sourceIndex));

        /// <summary>Сохраняет снимок UI-элемента в артефакты текущего теста.</summary>
        public static void SaveUiCapture(string fileName, AutomationElement element)
        {
            using Bitmap capture = DPWrapper.CaptureElement(element);
            capture.Save(Path.Combine(DPTestBase.ArtifactsDirectory, fileName));
        }

        /// <summary>Готовит сохранённую сессию при закрытом DP; настройки пользователя уже защищены DPTestBase.</summary>
        public static void ConfigureSessionForRestore(DPSessionSource[] sources)
        {
            if (DPWrapper.IsRunning)
                throw new InvalidOperationException("Close Direct Play before preparing its saved session.");
            var settings = System.Text.Json.Nodes.JsonNode.Parse(File.ReadAllText(DPWrapper.SettingsFile))!.AsObject();
            settings["RestoreLastSession"] = true;
            settings["SessionSources"] = JsonSerializer.SerializeToNode(sources);
            File.WriteAllText(DPWrapper.SettingsFile, settings.ToJsonString());
        }

        /// <summary>Читает состав сессии с диска и сохраняет точный файл в артефакты.</summary>
        public static DPSessionSource[] ReadSavedSession(string artifactName)
        {
            if (DPWrapper.IsRunning)
                throw new InvalidOperationException("Wait for Direct Play to exit before reading its saved session.");
            File.Copy(DPWrapper.SettingsFile, Path.Combine(DPTestBase.ArtifactsDirectory, artifactName), true);
            using var settings = JsonDocument.Parse(File.ReadAllText(DPWrapper.SettingsFile));
            return settings.RootElement.GetProperty("SessionSources").EnumerateArray()
                .Select(source => new DPSessionSource(source.GetProperty("FilePath").GetString()!,
                    source.GetProperty("IsLinkedToMaster").GetBoolean())).ToArray();
        }

        public static void WaitForSessionRestore(int count) => WaitUntil(() =>
            DPWrapper.Multiview.SourceCount == count &&
            !DPWrapper.GetText("txtStatus").StartsWith("Opening ", StringComparison.Ordinal) &&
            !DPWrapper.GetText("txtStatus").StartsWith("Queued ", StringComparison.Ordinal),
            () => $"Session restore did not finish: expected {count} sources, shown {DPWrapper.Multiview.SourceCount}; " +
                $"status '{DPWrapper.GetText("txtStatus")}'.", 60000);

        /// <summary>Закрывает собственный процесс через кнопку X и проверяет именно завершение PID, а не исчезновение окна.</summary>
        public static void CloseSessionWindowAndWait()
        {
            using Process process = Process.GetProcessById(DPWrapper.LaunchedProcessId
                ?? throw new InvalidOperationException("Direct Play has no owned process."));
            _ = process.Handle;
            DPWrapper.CloseApp();
            WaitForSessionProcessExit(process);
        }

        /// <summary>Возвращает статус непосредственно перед X, либо null, если незавершённое восстановление не застали.</summary>
        public static string? RestartAndCloseDuringSessionRestore()
        {
            if (DPWrapper.LaunchDP() == null)
                throw new InvalidOperationException("Direct Play did not restart for the interrupted restore check.");
            // Обычные 5 секунд поиска диалога лицензии могут пропустить всё окно воспроизведения гонки.
            DPWrapper.ContinueTrial(0);
            using Process process = Process.GetProcessById(DPWrapper.LaunchedProcessId!.Value);
            _ = process.Handle;
            DPWrapper.GetMainWindow()!.AsWindow().SetForeground();
            AutomationElement close = DPWrapper.Require("btnClose");
            Point point = close.GetClickablePoint();
            if (close.IsOffscreen || !close.BoundingRectangle.Contains(point))
                throw new InvalidOperationException("The main Close button is not available for a mouse click.");
            AutomationElement status = DPWrapper.Require("txtStatus");
            Mouse.Position = point;
            var timer = Stopwatch.StartNew();
            string text = "";
            while (timer.ElapsedMilliseconds < 5000)
            {
                if (!close.IsEnabled)
                {
                    DPWrapper.ContinueTrial(0);
                    continue;
                }
                text = status.Name ?? "";
                var pending = System.Text.RegularExpressions.Regex.Match(text, @"^(?:Opening|Queued) (\d+) recording\(s\)");
                if (pending.Success && int.Parse(pending.Groups[1].Value, CultureInfo.InvariantCulture) >= 10)
                {
                    // Между подтверждением pending и кликом не снимаем скриншот и не перечитываем всё дерево UIA.
                    var click = Stopwatch.StartNew();
                    Mouse.Click();
                    double clickMilliseconds = click.Elapsed.TotalMilliseconds;
                    WaitForSessionProcessExit(process);
                    File.WriteAllText(Path.Combine(DPTestBase.ArtifactsDirectory, "session-restore-status-at-close.txt"),
                        $"{text}\nMouse click: {clickMilliseconds:F1} ms.");
                    return text;
                }
                Thread.Sleep(20);
            }
            Console.WriteLine("Could not catch an unfinished session restore; last status: " + text);
            return null;
        }

        static void WaitForSessionProcessExit(Process process)
        {
            if (!process.WaitForExit(15000))
                throw new TimeoutException($"Direct Play PID {process.Id} did not exit 15 s after the Close button.");
            if (process.ExitCode != 0)
                throw new InvalidOperationException($"Direct Play PID {process.Id} crashed during close: 0x{process.ExitCode:X8}.");
        }

        /// <summary>Доля заполненных строк двух аудиошкал; снимок с видимой панелью сохраняется вместе с её областью.</summary>
        public static (double Left, double Right) ReadSourceAudioMeterFill(string captureName, int sourceIndex = 0)
        {
            AutomationElement card = DPWrapper.Multiview.GetSourceCard(sourceIndex);
            DPWrapper.GetMainWindow()!.AsWindow().SetForeground();
            Rectangle bounds = card.BoundingRectangle;
            if (card.IsOffscreen || bounds.Width <= 0 || bounds.Height <= 0)
                throw new InvalidOperationException("Show the source card before measuring its audio meters.");
            Point previousMouse = Mouse.Position;
            try
            {
                Mouse.Position = new Point(bounds.Left + bounds.Width / 2, bounds.Top + bounds.Height / 2);
                AutomationElement stop = DPWrapper.Require("btnSourceStop", card);
                AutomationElement remove = DPWrapper.Require("btnRemoveSource", card);
                // CaptureElement убирает мышь с карточки. Фокус сохраняет IsKeyboardFocusWithin и видимость шкал.
                stop.Focus(); // Только фокус, команда Stop здесь не вызывается.
                WaitUntil(() => stop.Properties.HasKeyboardFocus.ValueOrDefault && !stop.IsOffscreen && !remove.IsOffscreen,
                    "The local transport must remain visible and focused while measuring the audio meters.");
                Rectangle removeBounds = remove.BoundingRectangle;
                Rectangle stopBounds = stop.BoundingRectangle;
                double dpi = removeBounds.Height / 24.0; // В XAML у крестика явно задана высота 24 DIP.
                using Bitmap preview = DPWrapper.CaptureElement(card);
                if (!stop.Properties.HasKeyboardFocus.ValueOrDefault || stop.IsOffscreen || remove.IsOffscreen ||
                    card.BoundingRectangle != bounds)
                    throw new InvalidOperationException("The source card moved or its audio meter overlay became hidden during capture.");
                preview.Save(Path.Combine(DPTestBase.ArtifactsDirectory, captureName + ".png"));
                double sx = preview.Width / (double)bounds.Width, sy = preview.Height / (double)bounds.Height;
                // MainView: ширина панели 28 DIP, справа 6; строка между крестиком и локальным транспортом.
                Rectangle area = Rectangle.FromLTRB(
                    (int)Math.Round((removeBounds.Right - 30 * dpi - bounds.Left) * sx),
                    (int)Math.Round((removeBounds.Bottom + dpi - bounds.Top) * sy),
                    (int)Math.Round((removeBounds.Right - 2 * dpi - bounds.Left) * sx),
                    (int)Math.Round((stopBounds.Top - 3 * dpi - bounds.Top) * sy));
                if (dpi <= 0 || area.Width < 12 || area.Height < 20 || !new Rectangle(Point.Empty, preview.Size).Contains(area))
                    throw new InvalidOperationException($"The audio meter area cannot be measured: {area}, DPI scale {dpi:0.00}.");
                using Bitmap meters = preview.Clone(area, preview.PixelFormat);
                meters.Save(Path.Combine(DPTestBase.ArtifactsDirectory, captureName + "-meters.png"));
                int padding = Math.Max(1, (int)Math.Ceiling(3 * dpi * sy));
                if (meters.Height <= padding * 2)
                    throw new InvalidOperationException("The audio meters are too short to measure their fill.");

                double FilledRows(double center)
                {
                    int x = (int)Math.Round(meters.Width * center / 28.0);
                    int filled = 0;
                    for (int y = padding; y < meters.Height - padding; y++)
                    {
                        Color bar = meters.GetPixel(x, y), gap = meters.GetPixel(meters.Width / 2, y);
                        int brightest = Math.Max(bar.R, Math.Max(bar.G, bar.B));
                        int darkest = Math.Min(bar.R, Math.Min(bar.G, bar.B));
                        if (darkest >= 100 && brightest - darkest <= 30 &&
                            (bar.R + bar.G + bar.B) - (gap.R + gap.G + gap.B) >= 120)
                            filled++;
                    }
                    return filled / (double)(meters.Height - padding * 2);
                }
                // Padding 3 DIP; две колонки по 9.5 DIP с зазором 3 DIP между ними.
                return (FilledRows(7.75), FilledRows(20.25));
            }
            finally { Mouse.Position = previousMouse; }
        }

        /// <summary>Снимок зашитого счётчика QA_A/B 640x360 непосредственно из превью DP, без чтения видеофайла.</summary>
        public static Bitmap CaptureQaFrameCounter(int sourceIndex)
        {
            AutomationElement card = DPWrapper.Multiview.GetSourceCard(sourceIndex);
            AutomationElement image = card.FindFirstDescendant(c => c.ByControlType(FlaUI.Core.Definitions.ControlType.Image))
                ?? throw new InvalidOperationException("The source preview image was not found");
            using Bitmap capture = DPWrapper.CaptureElement(image);
            double scale = Math.Min(capture.Width / 640.0, capture.Height / 360.0);
            float left = (float)((capture.Width - 640 * scale) / 2);
            float top = (float)((capture.Height - 360 * scale) / 2 + 16 * scale);
            if (scale <= 0 || image.BoundingRectangle.Top + top <= DPWrapper.Require("txtSourceName", card).BoundingRectangle.Bottom)
                throw new InvalidOperationException("The QA frame counter is hidden by the preview header; enlarge the Multiview pane");
            var result = new Bitmap(256, 30);
            try
            {
                using Graphics graphics = Graphics.FromImage(result);
                graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBilinear;
                graphics.DrawImage(capture, new RectangleF(0, 0, 256, 30),
                    new RectangleF(left, top, (float)(256 * scale), (float)(30 * scale)), GraphicsUnit.Pixel);
                return result;
            }
            catch { result.Dispose(); throw; }
        }

        /// <summary>Различие белых символов двух снимков счётчика; изменения RGB после Re-encode не требуют равенства пикселей.</summary>
        public static double QaFrameCounterDifference(Bitmap first, Bitmap second)
        {
            int different = 0, union = 0;
            for (int y = 0; y < 30; y++)
                for (int x = 0; x < 256; x++)
                {
                    bool a = White(first.GetPixel(x, y)), b = White(second.GetPixel(x, y));
                    if (a || b) union++;
                    if (a != b) different++;
                }
            if (union < 30) throw new InvalidOperationException("The QA frame counter has no visible text");
            return (double)different / union;

            static bool White(Color pixel) => pixel.R >= 160 && pixel.G >= 160 && pixel.B >= 160 &&
                Math.Max(pixel.R, Math.Max(pixel.G, pixel.B)) - Math.Min(pixel.R, Math.Min(pixel.G, pixel.B)) <= 64;
        }

        /// <summary>Читает значение поля ввода через UIA, включая ещё не завершённое редактирование.</summary>
        public static string ReadTextValue(AutomationElement element) => element.Patterns.Value.Pattern.Value.Value ?? "";

        /// <summary>Ждёт закрытия Settings после Save или сообщения об отказе; не закрывает сообщение до снимка.</summary>
        public static (bool Closed, string Heading, string Message) WaitForSettingsSaveResult(int timeoutMilliseconds = 5000)
        {
            var timer = Stopwatch.StartNew();
            while (timer.ElapsedMilliseconds < timeoutMilliseconds)
            {
                AutomationElement? settings = DPWrapper.WaitForWindow("Settings", 0);
                if (settings == null) return (true, "", "");
                // MessageDialog принадлежит Settings, а не обязательно прямому ребёнку основного окна.
                AutomationElement? heading = DPWrapper.FindById("txtHeading", settings) ?? DPWrapper.FindById("txtHeading");
                if (heading != null)
                {
                    AutomationElement? message = DPWrapper.FindById("txtMessage", settings) ?? DPWrapper.FindById("txtMessage");
                    return (false, heading.Name ?? "", message?.Name ?? "");
                }
                Thread.Sleep(100);
            }
            return (false, "", $"Settings stayed open for {timeoutMilliseconds} ms after Save without a visible message.");
        }

        /// <summary>Закрывает сообщение Save и собственное окно Settings, чтобы модальный диалог не мешал TestCleanup.</summary>
        public static void CloseSettingsAfterTest()
        {
            AutomationElement? settings = DPWrapper.WaitForWindow("Settings", 0);
            if (settings == null) return;
            AutomationElement? ok = DPWrapper.FindById("btnOk", settings) ?? DPWrapper.FindById("btnOk");
            if (ok != null)
            {
                DPWrapper.Invoke(ok);
                WaitUntil(() => DPWrapper.FindById("btnOk") == null,
                    "The Settings validation message did not close after OK.", 5000);
            }
            settings = DPWrapper.WaitForWindow("Settings", 0);
            if (settings == null) return;
            DPWrapper.Invoke(DPWrapper.Require("btnClose", settings));
            WaitUntil(() => DPWrapper.WaitForWindow("Settings", 0) == null,
                "The test Settings window did not close.", 5000);
        }

        public static void AdvanceLinkedFrames(int count, double framesPerSecond)
        {
            if (count < 0) throw new ArgumentOutOfRangeException(nameof(count));
            if (!double.IsFinite(framesPerSecond) || framesPerSecond <= 0)
                throw new ArgumentOutOfRangeException(nameof(framesPerSecond));
            double start = ReadPosition(DPWrapper.Transport.MasterPosition);
            for (int frame = 1; frame <= count; frame++)
            {
                DPWrapper.Transport.StepForward();
                WaitForLinkedPosition(start + frame / framesPerSecond);
            }
        }

        public static void WaitForLinkedPosition(double expected, double tolerance = 0.002, int timeoutMilliseconds = 10000) => WaitUntil(() =>
            Math.Abs(ReadPosition(DPWrapper.Transport.MasterPosition) - expected) <= tolerance &&
            Math.Abs(ReadPosition(DPWrapper.Multiview.GetSourcePosition(0)) - expected) <= tolerance,
            () => $"Мастер и источник не переместились в {expected:0.000} с. " +
                $"Master: {DPWrapper.Transport.MasterPosition}; source: {DPWrapper.Multiview.GetSourcePosition(0)}.",
            timeoutMilliseconds);

        /// <summary>Перемещает Linked через общую линейку; учитывает округление координаты клика до пикселя.</summary>
        public static void SeekLinkedPosition(double seconds)
        {
            DPWrapper.Timeline.ZoomFit();
            double secondsPerPixel = DPWrapper.Timeline.GetView().ViewSeconds /
                DPWrapper.Require("timelineRuler").BoundingRectangle.Width;
            if (!double.IsFinite(secondsPerPixel) || secondsPerPixel <= 0)
                throw new InvalidOperationException("Невозможно определить масштаб общей линейки.");
            DPWrapper.Timeline.ClickRuler(seconds);
            WaitForLinkedPosition(seconds, Math.Max(0.05, 2 * secondsPerPixel));
        }

        /// <summary>Для CFR: клик около нужного времени, затем точная доводка центральными покадровыми кнопками.</summary>
        public static void SeekLinkedFrame(double seconds, double framesPerSecond)
        {
            if (!double.IsFinite(seconds) || seconds < 0)
                throw new ArgumentOutOfRangeException(nameof(seconds));
            if (!double.IsFinite(framesPerSecond) || framesPerSecond <= 0)
                throw new ArgumentOutOfRangeException(nameof(framesPerSecond));
            if (Math.Abs(seconds - Math.Round(seconds * framesPerSecond) / framesPerSecond) > 0.000001)
                throw new ArgumentException("The target must be a whole CFR frame position.", nameof(seconds));

            SeekLinkedPosition(seconds);
            double start = ReadPosition(DPWrapper.Multiview.GetSourcePosition(0));
            int correction = (int)Math.Round((seconds - start) * framesPerSecond);
            int direction = Math.Sign(correction);
            for (int frame = 1; frame <= Math.Abs(correction); frame++)
            {
                if (direction > 0) DPWrapper.Transport.StepForward();
                else DPWrapper.Transport.StepBackward();
                WaitForLinkedPosition(start + direction * frame / framesPerSecond);
            }
            WaitForLinkedPosition(seconds);
        }

        public static void CreateSelectedCut(int frames, double framesPerSecond)
        {
            DPWrapper.CutInspector.MarkIn();
            AdvanceLinkedFrames(frames, framesPerSecond);
            DPWrapper.CutInspector.MarkOut();
        }

        public static double ReadPosition(string text)
        {
            if (!TimecodeValue.TryParse(text, out double value))
                throw new FormatException($"Некорректный счётчик: '{text}'.");
            return value;
        }

        /// <summary>Шаг делений, вычисленный последней отрисовкой линейки; модель ViewSeconds сама по себе не доказывает отрисовку.</summary>
        public static double ReadDrawnRulerMinorStep()
        {
            var status = DPWrapper.Timeline.RulerStatus;
            if (!status.TryGetValue("minorStep", out string? text) ||
                !double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double step) ||
                !double.IsFinite(step) || step < 0)
                throw new InvalidOperationException("The timeline ruler does not report a valid rendered 'minorStep'.");
            return step;
        }

        public static void WaitUntil(Func<bool> condition, string failure, int timeoutMilliseconds = 10000)
            => WaitUntil(condition, () => failure, timeoutMilliseconds);

        public static void WaitUntil(Func<bool> condition, Func<string> failure, int timeoutMilliseconds = 10000)
        {
            var timer = Stopwatch.StartNew();
            while (timer.ElapsedMilliseconds < timeoutMilliseconds)
            {
                if (condition()) return;
                Thread.Sleep(100);
            }
            throw new TimeoutException(failure());
        }

        /// <summary>Ожидает изображение тестовых цветных полос; сохраняет последнее превью и при неудаче.</summary>
        public static bool WaitForColorBarsPreview(int sourceIndex = 0, int timeoutMilliseconds = 10000)
        {
            var timer = Stopwatch.StartNew();
            while (timer.ElapsedMilliseconds < timeoutMilliseconds)
            {
                using Bitmap preview = DPWrapper.CaptureElement(DPWrapper.Multiview.GetSourceCard(sourceIndex));
                preview.Save(Path.Combine(DPTestBase.ArtifactsDirectory, "loaded-video-preview.png"));
                if (HasVideoColorBars(preview)) return true;
                Thread.Sleep(100);
            }
            return false;
        }

        static bool HasVideoColorBars(Bitmap image)
        {
            // Проверяем центр кадра: подписи и синяя рамка карточки не могут заменить видео.
            int red = 0, green = 0, blue = 0;
            for (int y = image.Height / 5; y < image.Height * 4 / 5; y += 5)
                for (int x = image.Width / 5; x < image.Width * 4 / 5; x += 5)
                {
                    Color pixel = image.GetPixel(x, y);
                    if (pixel.R > 180 && pixel.G < 100 && pixel.B < 100) red++;
                    if (pixel.G > 180 && pixel.R < 100 && pixel.B < 100) green++;
                    if (pixel.B > 180 && pixel.R < 100 && pixel.G < 100) blue++;
                }
            return new[] { red, green, blue }.Count(count => count >= 5) >= 2;
        }

        public static HashSet<string> SnapshotFiles(string directory, string pattern) =>
            new(Directory.Exists(directory) ? Directory.GetFiles(directory, pattern) : Array.Empty<string>(),
                StringComparer.OrdinalIgnoreCase);

        static string NetworkTestRoot => Path.Combine(Path.GetDirectoryName(DPTestBase.VideoDirectory)!, "DP_Autotests");

        /// <summary>Прямой Export cut с подтверждением замены только файла в собственной сетевой папке теста.</summary>
        public static void ExportCutOverOwnNetworkSource(string path)
        {
            string fullPath = Path.GetFullPath(path);
            string folder = Path.GetDirectoryName(fullPath)!;
            if (!string.Equals(Path.GetDirectoryName(folder), Path.GetFullPath(NetworkTestRoot), StringComparison.OrdinalIgnoreCase) ||
                File.ReadAllText(Path.Combine(folder, ".dp-test-owner")) != Path.GetFileName(folder) || !File.Exists(fullPath))
                throw new InvalidOperationException($"Refusing to overwrite a file outside this test's network directory: {fullPath}");
            string loadedPath = DPWrapper.Require("btnTrackSelect").Properties.HelpText.ValueOrDefault ?? "";
            if (DPWrapper.Multiview.SourceCount != 1 || string.IsNullOrWhiteSpace(loadedPath) ||
                !string.Equals(Path.GetFullPath(loadedPath), fullPath, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("The only loaded source must be this test's network copy before confirming replacement.");

            DPWrapper.Invoke(DPWrapper.Require("btnExportCut"));
            AutomationElement dialog = DPWrapper.WaitForWindow("Export cut")
                ?? throw new InvalidOperationException("The Export cut save dialog did not open.");
            AutomationElement host = DPWrapper.Require("FileNameControlHost", dialog);
            DPWrapper.SetText(DPWrapper.Require("1001", host), fullPath);
            // Footer Save: прямой ребёнок диалога, без одноимённых ID из списка файлов.
            AutomationElement save = dialog.FindFirstChild(c => c.ByAutomationId("1")
                .And(c.ByControlType(FlaUI.Core.Definitions.ControlType.Button)))
                ?? throw new InvalidOperationException("The Save button of Export cut was not found.");
            DPWrapper.Invoke(save);
            AutomationElement? yes = null;
            WaitUntil(() => (yes = dialog.FindFirstDescendant(c => c.ByAutomationId("6")
                .And(c.ByControlType(FlaUI.Core.Definitions.ControlType.Button)))) != null,
                "The standard Replace / Yes confirmation did not appear.");
            DPWrapper.Invoke(yes!);
            WaitUntil(() => DPWrapper.FindById("FileNameControlHost") == null,
                "The Export cut save dialog did not close after Replace / Yes.");
        }

        /// <summary>Длительность видеопотока, без декодирования; общая длительность может включать сдвиг аудио.</summary>
        public static double ReadVideoDurationSeconds(string path)
        {
            var media = new MediaInfo();
            try
            {
                if (media.Open(path) == 0 || media.Count_Get(StreamKind.Video) != 1)
                    throw new InvalidOperationException($"Expected one readable video stream: {path}");
                string text = media.Get(StreamKind.Video, 0, "Duration");
                if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out double milliseconds) ||
                    !double.IsFinite(milliseconds) || milliseconds <= 0)
                    throw new FormatException($"MediaInfo returned an invalid video duration: '{text}' ({path}).");
                return milliseconds / 1000;
            }
            finally { media.Close(); }
        }

        /// <summary>Число кадров видеопотока из метаданных, без декодирования.</summary>
        public static long ReadVideoFrameCount(string file)
        {
            var media = new MediaInfo();
            try
            {
                if (media.Open(file) == 0 || media.Count_Get(StreamKind.Video) != 1)
                    throw new InvalidOperationException($"Expected one readable video stream: {file}");
                string text = media.Get(StreamKind.Video, 0, "FrameCount");
                if (!long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out long frames) || frames <= 0)
                    throw new FormatException($"MediaInfo returned an invalid video frame count: '{text}' ({file}).");
                return frames;
            }
            finally { media.Close(); }
        }

        /// <summary>Кадр в RGB через FFmpeg с автоматическим выбором матрицы; PNG остаётся в артефактах теста.</summary>
        public static Bitmap DecodeVideoFrame(string file, double seconds, string captureName)
        {
            if (!double.IsFinite(seconds) || seconds < 0)
                throw new ArgumentOutOfRangeException(nameof(seconds));
            string ffmpeg = DeviceConfig.Instance.FfmpegPath;
            if (string.IsNullOrWhiteSpace(ffmpeg))
                throw new InvalidOperationException("Set DeviceSettings.CommonPaths.FfmpegPath before decoding video frames.");
            string capture = Path.Combine(DPTestBase.ArtifactsDirectory, captureName);
            var start = new ProcessStartInfo(ffmpeg)
            {
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardError = true
            };
            // Не задаём in_color_matrix: принудительная BT.709 скрыла бы потерю описания цвета при экспорте.
            foreach (string argument in new[] { "-nostdin", "-hide_banner", "-v", "error", "-ss",
                seconds.ToString("0.###", CultureInfo.InvariantCulture), "-i", file, "-map", "0:v:0",
                "-frames:v", "1", "-pix_fmt", "rgb24", "-update", "1", "-y", capture })
                start.ArgumentList.Add(argument);
            using var process = new Process { StartInfo = start };
            process.Start();
            Task<string> error = process.StandardError.ReadToEndAsync();
            if (!process.WaitForExit(30000))
            {
                process.Kill(entireProcessTree: true);
                process.WaitForExit(5000);
                throw new TimeoutException($"FFmpeg did not decode a frame within 30 s: {file}.");
            }
            string stderr = error.GetAwaiter().GetResult();
            File.WriteAllText(capture + ".ffmpeg.txt",
                $"FFmpeg: {ffmpeg}{Environment.NewLine}Source: {file}{Environment.NewLine}" +
                $"Position: {seconds.ToString(CultureInfo.InvariantCulture)} s; exit code: {process.ExitCode}.{Environment.NewLine}{stderr}");
            if (process.ExitCode != 0 || !File.Exists(capture))
                throw new InvalidOperationException($"FFmpeg could not decode a frame from {file}: {stderr}");
            return new Bitmap(capture);
        }

        /// <summary>Средний RGB участка 9x9; центр выбирают внутри однотонной области, вдали от границ.</summary>
        public static Color ReadMeanPatchColor(Bitmap image, int centerX, int centerY)
        {
            const int radius = 4;
            if (centerX < radius || centerY < radius || centerX + radius >= image.Width || centerY + radius >= image.Height)
                throw new ArgumentOutOfRangeException(nameof(centerX), "The full 9x9 patch must be inside the decoded frame.");
            int red = 0, green = 0, blue = 0, count = 0;
            for (int y = centerY - radius; y <= centerY + radius; y++)
                for (int x = centerX - radius; x <= centerX + radius; x++)
                {
                    Color pixel = image.GetPixel(x, y);
                    red += pixel.R;
                    green += pixel.G;
                    blue += pixel.B;
                    count++;
                }
            return Color.FromArgb((red + count / 2) / count, (green + count / 2) / count, (blue + count / 2) / count);
        }

        /// <summary>Копия проверенного VFR: кадры 0..74 через 40 мс, затем через 20 мс.</summary>
        public static string PrepareVfrTestVideo(string networkFolder)
        {
            string folder = Path.GetFullPath(networkFolder);
            if (!string.Equals(Path.GetDirectoryName(folder), Path.GetFullPath(NetworkTestRoot), StringComparison.OrdinalIgnoreCase) ||
                File.ReadAllText(Path.Combine(folder, ".dp-test-owner")) != Path.GetFileName(folder))
                throw new InvalidOperationException($"Refusing to prepare video outside this test's network directory: {folder}");

            const string name = "QA_VFR_25to50fps.mp4";
            string source = Path.Combine(DPTestBase.VideoDirectory, name);
            string destination = Path.Combine(folder, name);
            File.Copy(source, destination, false);
            // Фиксируем именно материал с известными PTS: frame 25=1.000, 26=1.040, 27=1.080 с.
            using var hash = System.Security.Cryptography.SHA256.Create();
            using var stream = File.OpenRead(destination);
            string actual = Convert.ToHexString(hash.ComputeHash(stream));
            if (actual != "3E0E7D0B4B5BC59612FF2BA0E31CF4116504D08BA1FA6907D3DDE95771A4F19E")
                throw new InvalidOperationException($"The VFR fixture differs from the verified 25-to-50 fps material: {source}; SHA256 {actual}.");
            Console.WriteLine($"VFR test video: {source} -> {destination}");
            return destination;
        }

        /// <summary>Заменяет только собственную сетевую копию; ждёт освобождения reader после Remove source.</summary>
        public static void ReplaceNetworkTestVideo(string source, string destination)
        {
            string folder = Path.GetDirectoryName(Path.GetFullPath(destination))!;
            if (!string.Equals(Path.GetDirectoryName(folder), Path.GetFullPath(NetworkTestRoot), StringComparison.OrdinalIgnoreCase) ||
                File.ReadAllText(Path.Combine(folder, ".dp-test-owner")) != Path.GetFileName(folder))
                throw new InvalidOperationException($"Refusing to replace a file outside this test's directory: {destination}");
            WaitUntil(() =>
            {
                try { File.Copy(source, destination, true); return true; }
                catch (IOException error) when ((error.HResult & 0xFFFF) is 32 or 33) { return false; }
            }, $"Direct Play did not release the test video after Remove source: {destination}", 15000);
        }

        /// <summary>Обнуляет или восстанавливает только собственную MOV-копию, в том числе открытую SDK на чтение.</summary>
        public static void WriteOwnNetworkVideo(string destination, byte[] contents)
        {
            string fullPath = Path.GetFullPath(destination);
            string folder = Path.GetDirectoryName(fullPath)!;
            if (!string.Equals(Path.GetDirectoryName(folder), Path.GetFullPath(NetworkTestRoot), StringComparison.OrdinalIgnoreCase) ||
                File.ReadAllText(Path.Combine(folder, ".dp-test-owner")) != Path.GetFileName(folder) ||
                !string.Equals(Path.GetExtension(fullPath), ".mov", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException($"Refusing to overwrite a video outside this test's network directory: {destination}");
            using var file = new FileStream(fullPath, FileMode.Open, FileAccess.Write, FileShare.ReadWrite | FileShare.Delete);
            file.SetLength(0);
            file.Write(contents, 0, contents.Length);
            file.Flush();
        }

        /// <summary>Доля колонок с цветными пиками в области waveform, без миниатюр и краевых ручек.</summary>
        public static double ReadWaveformCoverage(int sourceIndex, string captureName)
        {
            using Bitmap lane = DPWrapper.Timeline.CaptureLane(sourceIndex);
            lane.Save(Path.Combine(DPTestBase.ArtifactsDirectory, captureName));
            // MainView: Grid Height=38, lane Margin=0,1 -> 36 DIP. Waveform занимает y=24..34 DIP.
            double scale = lane.Height / 36.0;
            int left = (int)Math.Ceiling(lane.Width * 0.1), right = (int)Math.Floor(lane.Width * 0.9);
            int top = (int)Math.Ceiling(25 * scale), bottom = (int)Math.Floor(33 * scale);
            if (right <= left || top >= bottom || bottom >= lane.Height)
                throw new InvalidOperationException("The waveform band is too small or is not visible.");
            int peaks = 0;
            for (int x = left; x < right; x++)
                for (int y = top; y <= bottom; y++)
                {
                    Color pixel = lane.GetPixel(x, y);
                    int maximum = Math.Max(pixel.R, Math.Max(pixel.G, pixel.B));
                    int minimum = Math.Min(pixel.R, Math.Min(pixel.G, pixel.B));
                    // Пики используют цвет источника; фон и центральная линия серые, плейхед белый.
                    if (maximum >= 80 && maximum - minimum >= 24) { peaks++; break; }
                }
            return peaks / (double)(right - left);
        }

        /// <summary>Ждёт устойчивого изображения waveform и сохраняет последнее измерение в снимке.</summary>
        public static double WaitForStableWaveform(int sourceIndex, string captureName)
        {
            double previous = ReadWaveformCoverage(sourceIndex, captureName);
            var timer = Stopwatch.StartNew();
            var stable = Stopwatch.StartNew();
            while (timer.ElapsedMilliseconds < 10000)
            {
                Thread.Sleep(250);
                double current = ReadWaveformCoverage(sourceIndex, captureName);
                if (Math.Abs(current - previous) > 0.01) stable.Restart();
                previous = current;
                if (stable.ElapsedMilliseconds >= 1000) return current;
            }
            throw new TimeoutException($"Waveform of source {sourceIndex} did not settle; last coverage {previous:P1}.");
        }

        /// <summary>Собственная сетевая папка теста; локально сохраняется только ссылка на её содержимое.</summary>
        public static string CreateNetworkTestFolder(string testId)
        {
            string folder = Path.Combine(NetworkTestRoot, testId + "-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
            File.WriteAllText(Path.Combine(folder, ".dp-test-owner"), Path.GetFileName(folder));
            File.WriteAllText(Path.Combine(DPTestBase.ArtifactsDirectory, testId + "-network-files.txt"), folder);
            Console.WriteLine($"{testId}: network test files: {folder}");
            return folder;
        }

        /// <summary>Перемещает только подпапку собственного сетевого каталога; ждёт освобождения thumbnail-reader.</summary>
        public static void MoveNetworkTestSubfolder(string source, string destination)
        {
            string sourcePath = Path.GetFullPath(source);
            string destinationPath = Path.GetFullPath(destination);
            string owner = Path.GetDirectoryName(sourcePath)!;
            if (!string.Equals(Path.GetDirectoryName(owner), Path.GetFullPath(NetworkTestRoot), StringComparison.OrdinalIgnoreCase) ||
                !string.Equals(Path.GetDirectoryName(destinationPath), owner, StringComparison.OrdinalIgnoreCase) ||
                File.ReadAllText(Path.Combine(owner, ".dp-test-owner")) != Path.GetFileName(owner))
                throw new InvalidOperationException($"Refusing to move a directory outside this test's network folder: {source} -> {destination}");

            var timer = Stopwatch.StartNew();
            while (true)
            {
                try
                {
                    Directory.Move(sourcePath, destinationPath);
                    return;
                }
                catch (IOException error) when (((error.HResult & 0xFFFF) is 32 or 33) && timer.ElapsedMilliseconds < 15000)
                {
                    Thread.Sleep(200);
                }
            }
        }

        /// <summary>Создаёт метаданные рядом с QA-копией видео, не изменяя сам видеофайл.</summary>
        public static void WriteArchiveSidecar(string mediaPath, string sourceName, string startTimecode)
        {
            File.WriteAllText(mediaPath + ".directtake.json", JsonSerializer.Serialize(new
            {
                SourceName = sourceName,
                DestinationName = "QA_Target",
                StartTimecode = startTimecode,
                FrameRate = 25,
                FileSize = new FileInfo(mediaPath).Length
            }));
        }

        /// <summary>Вызывать после закрытия DP. При ошибке теста файлы остаются на сети для разбора.</summary>
        public static void CleanupNetworkTestFolder(string folder, bool passed)
        {
            if (!passed)
            {
                Console.WriteLine($"Network test files preserved: {folder}");
                return;
            }
            string fullPath = Path.GetFullPath(folder);
            if (!string.Equals(Path.GetDirectoryName(fullPath), Path.GetFullPath(NetworkTestRoot), StringComparison.OrdinalIgnoreCase) ||
                File.ReadAllText(Path.Combine(fullPath, ".dp-test-owner")) != Path.GetFileName(fullPath))
                throw new InvalidOperationException($"Refusing to delete a directory not owned by this test: {folder}");
            Directory.Delete(fullPath, true);
        }

        /// <summary>Ждёт завершённого поиска с ожидаемым набором имён, а не только прежнего текста статуса.</summary>
        public static void WaitForArchiveResults(params string[] names) => WaitUntil(() =>
            DPWrapper.Require("btnArchiveSearch").IsEnabled &&
            DPWrapper.GetText("txtStatus") == $"Archive search found {names.Length} file(s)" &&
            DPWrapper.Archive.ResultNames.OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
                .SequenceEqual(names.OrderBy(name => name, StringComparer.OrdinalIgnoreCase), StringComparer.OrdinalIgnoreCase),
            () => $"Archive did not finish with [{string.Join(", ", names)}]; " +
                $"shown [{string.Join(", ", DPWrapper.Archive.ResultNames)}], status '{DPWrapper.GetText("txtStatus")}'.", 120000);

        /// <summary>Ждёт завершённый поиск с контрольной записью, не задавая ожидаемое число остальных результатов.</summary>
        /// <remarks>Вызывать после завершённого поиска, в котором контрольной записи нет.</remarks>
        public static (string Name, string Timecode)[] WaitForArchiveSearchContaining(string name, string timecode)
        {
            (string Name, string Timecode)[] results = Array.Empty<(string, string)>();
            WaitUntil(() =>
            {
                try { results = DPWrapper.Archive.Results; }
                catch (InvalidOperationException) { return false; } // Карточки перестраиваются между чтением имени и TC.
                return results.Any(item => item.Name == name && item.Timecode == timecode) &&
                    DPWrapper.Require("btnArchiveSearch").IsEnabled &&
                    DPWrapper.GetText("txtStatus") == $"Archive search found {results.Length} file(s)";
            }, () => $"Archive did not finish with control '{name}' at {timecode}; status '{DPWrapper.GetText("txtStatus")}'.", 30000);
            return results;
        }

        /// <summary>Ждёт завершения поиска после замены файла: прежняя карточка исчезла или получила новый TC.</summary>
        public static void WaitForArchiveRefresh(string fileName, string newTimecode) => WaitUntil(() =>
        {
            (string Name, string Timecode)[] results;
            try { results = DPWrapper.Archive.Results; }
            catch (InvalidOperationException) { return false; } // Список перестраивается между чтением имён и TC.
            return (results.Length == 0 || results.Any(item => item.Name == fileName && item.Timecode == newTimecode)) &&
                DPWrapper.GetText("txtStatus") == $"Archive search found {results.Length} file(s)" &&
                DPWrapper.Require("btnArchiveSearch").IsEnabled;
        }, () => $"Archive did not finish refreshing '{fileName}' to TC {newTimecode}; " +
            $"status '{DPWrapper.GetText("txtStatus")}'.", 30000);

        public static string[] FindNewFiles(string directory, string pattern, HashSet<string> before) =>
            Directory.GetFiles(directory, pattern).Where(path => !before.Contains(path)).ToArray();

        public static void SaveExportArtifact(string file) =>
            File.Copy(file, Path.Combine(DPTestBase.ArtifactsDirectory, Path.GetFileName(file)));

        /// <summary>Геометрия и поворот из метаданных MediaInfo, без декодирования кадров.</summary>
        public static DPVideoOrientation ReadVideoOrientation(string file)
        {
            var media = new MediaInfo();
            try
            {
                if (media.Open(file) == 0 || media.Count_Get(StreamKind.Video) != 1)
                    throw new InvalidOperationException($"Expected one readable video stream: {file}");
                string widthText = media.Get(StreamKind.Video, 0, "Width");
                string heightText = media.Get(StreamKind.Video, 0, "Height");
                string rotationText = media.Get(StreamKind.Video, 0, "Rotation");
                if (!int.TryParse(widthText, NumberStyles.Integer, CultureInfo.InvariantCulture, out int width) || width <= 0 ||
                    !int.TryParse(heightText, NumberStyles.Integer, CultureInfo.InvariantCulture, out int height) || height <= 0)
                    throw new FormatException($"MediaInfo returned invalid video dimensions '{widthText}x{heightText}': {file}");
                double rotation = 0;
                if (!string.IsNullOrWhiteSpace(rotationText) &&
                    (!double.TryParse(rotationText, NumberStyles.Float, CultureInfo.InvariantCulture, out rotation) || !double.IsFinite(rotation)))
                    throw new FormatException($"MediaInfo returned an invalid video rotation '{rotationText}': {file}");
                return new DPVideoOrientation(width, height, (rotation % 360 + 360) % 360);
            }
            finally { media.Close(); }
        }

        public static DPExportMediaInfo ReadExportMediaInfo(string file)
        {
            var media = new MediaInfo();
            try
            {
                if (media.Open(file) == 0)
                    throw new InvalidOperationException($"MediaInfo не смог открыть экспортированный MP4: {file}.");
                string durationText = media.Get(StreamKind.General, 0, "Duration");
                if (!double.TryParse(durationText, NumberStyles.Float, CultureInfo.InvariantCulture, out double milliseconds) ||
                    !double.IsFinite(milliseconds))
                    throw new FormatException($"MediaInfo вернул некорректную длительность: '{durationText}'.");
                return new DPExportMediaInfo(media.Get(StreamKind.General, 0, "Format"),
                    media.Count_Get(StreamKind.Video), media.Count_Get(StreamKind.Audio),
                    media.Get(StreamKind.Video, 0, "Width"), media.Get(StreamKind.Video, 0, "Height"),
                    media.Get(StreamKind.Video, 0, "FrameRate"), milliseconds);
            }
            finally { media.Close(); }
        }
    }

    internal sealed record DPSessionSource(string FilePath, bool IsLinkedToMaster);

    internal sealed record DPPositionSamples(double[] Master, double[] Source)
    {
        public double MasterDrift => Master.Max(value => Math.Abs(value - Master[0]));
        public double SourceDrift => Source.Max(value => Math.Abs(value - Source[0]));
        public override string ToString() =>
            $"Master: [{string.Join(", ", Master.Select(value => value.ToString("0.000", CultureInfo.InvariantCulture)))}]; " +
            $"source: [{string.Join(", ", Source.Select(value => value.ToString("0.000", CultureInfo.InvariantCulture)))}].";
    }

    internal sealed record DPExportMediaInfo(string Format, int VideoStreams, int AudioStreams,
        string Width, string Height, string FrameRate, double DurationMilliseconds);

    internal sealed record DPVideoOrientation(int Width, int Height, double Rotation)
    {
        bool SwapsAxes => Math.Abs(Rotation - 90) <= 0.01 || Math.Abs(Rotation - 270) <= 0.01;
        public int DisplayWidth => SwapsAxes ? Height : Width;
        public int DisplayHeight => SwapsAxes ? Width : Height;
        public override string ToString() => FormattableString.Invariant(
            $"encoded {Width}x{Height}, rotation {Rotation:0.###} deg, display {DisplayWidth}x{DisplayHeight}");
    }
}
