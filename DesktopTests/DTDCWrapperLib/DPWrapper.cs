using FlaUI.Core.AutomationElements;
using FlaUI.Core.Capturing;
using FlaUI.Core.Definitions;
using FlaUI.Core.Input;
using FlaUI.Core.WindowsAPI;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;

namespace DTDCWrapperLib
{
    /// <summary>
    /// Обёртка Direct Play. Все элементы ищутся по AutomationId (AutomationProperties.AutomationId в XAML Direct Play),
    /// поэтому методы не зависят от текста кнопок и порядка панелей.
    /// </summary>
    public abstract class DPWrapper : Core
    {
        /// <summary>Имя процесса Direct Play</summary>
        public const string ProcessName = "DirectPlay";

        static string DPDefaultPath = @"C:\Program Files\Medialooks\Direct Play\DirectPlay.exe";

        /// <summary>
        /// Можно задать кастомный путь к экзешнику DP
        /// </summary>
        public static string PathToDP
        {
            get { return DPDefaultPath; }
            set { DPDefaultPath = value; }
        }

        /// <summary>Папка пользовательских данных DP (настройки, логи, кэш миниатюр)</summary>
        public static string SettingsFolder =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Medialooks", "Direct Play");

        /// <summary>Файл пользовательских настроек DP</summary>
        public static string SettingsFile => Path.Combine(SettingsFolder, "settings.json");

        /// <summary>Таймаут (мс) ожидания элементов, которые появляются не сразу (окна, источники)</summary>
        public static int ElementTimeout { get; set; } = 10000;

        /// <summary>PID последнего процесса, запущенного этой обёрткой (не присоединённого пользовательского экземпляра).</summary>
        public static int? LaunchedProcessId { get; private set; }
        static FlaUI.Core.Application? launchedApplication;
        static DateTime? launchedStartTimeUtc;

        #region Core
        /// <summary>
        /// Запуск DP: закрывает старые экземпляры, запускает и ждёт главное окно (сплэш-скрин пропускается)
        /// </summary>
        public static void RunAndCaptureDP(int timeoutMilliseconds = 60000)
        {
            CloseRunningInstancesGracefully(CloseTimeout);
            LaunchDP(timeoutMilliseconds);
        }

        /// <summary>
        /// Запуск DP без закрытия уже запущенных экземпляров (например, проверка повторного запуска)
        /// </summary>
        /// <returns>Главное окно или null, если оно не появилось за отведённое время</returns>
        public static Window? LaunchDP(int timeoutMilliseconds = 60000)
        {
            ValidateTimeout(timeoutMilliseconds);
            MainWindow = null;
            App = FlaUI.Core.Application.Launch(PathToDP);
            LaunchedProcessId = App.ProcessId;
            launchedApplication = App;
            launchedStartTimeUtc = null;
            try
            {
                using Process process = Process.GetProcessById(App.ProcessId);
                launchedStartTimeUtc = process.StartTime.ToUniversalTime();
            }
            catch (ArgumentException) when (App.HasExited)
            {
                // WaitForMainWindow выдаст исходную диагностику раннего завершения, без повторного запуска.
            }
            Console.WriteLine($"Direct Play launched PID {App.ProcessId}.");
            MainWindow = WaitForMainWindow(timeoutMilliseconds);
            return MainWindow;
        }

        // Меню File отличает главное окно от сплэша, диалогов и плавающей панели Timeline.
        // Enabled здесь не ждём: модальный диалог лицензии отключает основное окно до ContinueTrial.
        static Window? WaitForMainWindow(int timeoutMilliseconds)
        {
            return WaitFor(() =>
            {
                if (App == null)
                    throw new InvalidOperationException("Direct Play: no application is attached or launched.");
                if (App.HasExited)
                    throw new InvalidOperationException($"Direct Play PID {App.ProcessId} exited before its main window appeared.");
                return App.GetAllTopLevelWindows(Automation_UIA3)
                    .FirstOrDefault(w => w.FindFirstDescendant(c => c.ByAutomationId("miFile")) != null);
            }, timeoutMilliseconds, "the main window");
        }

        /// <summary>Ждёт доступности основного окна после закрытия стартовых модальных диалогов.</summary>
        public static void WaitForReady(int timeoutMilliseconds = -1)
        {
            int timeout = ResolveTimeout(timeoutMilliseconds);
            if (WaitFor(() =>
            {
                if (App == null || App.HasExited)
                    throw new InvalidOperationException("Direct Play exited before its main window became available.");
                return SearchRoot(null).IsEnabled ? MainWindow : null;
            }, timeout, "the main window to become enabled") == null)
            {
                throw new TimeoutException($"Direct Play: the main window is still disabled after {timeout} ms. " +
                    "A modal dialog may still be open; close it before continuing the test.");
            }
        }

        /// <summary>
        /// Штатно закрывает уже запущенные DP. При незавершённом процессе или отсутствии окна бросает ошибку,
        /// сохраняя процесс для диагностики; пользовательский экземпляр не убивается.
        /// </summary>
        public static void CloseRunningInstancesGracefully(int timeoutMilliseconds = 15000)
        {
            ValidateTimeout(timeoutMilliseconds);
            LaunchedProcessId = null;
            launchedApplication = null;
            launchedStartTimeUtc = null;
            var stopwatch = Stopwatch.StartNew();
            foreach (Process process in Process.GetProcessesByName(ProcessName))
            {
                using (process)
                {
                    if (process.HasExited)
                        continue;
                    int remaining = RemainingTimeout(stopwatch, timeoutMilliseconds);
                    if (remaining == 0)
                        throw new TimeoutException($"Direct Play: there is no time left to close existing PID {process.Id}; it was not killed.");
                    App = FlaUI.Core.Application.Attach(process.Id);
                    MainWindow = WaitForMainWindow(remaining);
                    if (MainWindow == null)
                        throw new TimeoutException($"Direct Play PID {process.Id} has no accessible main window. " +
                            "The existing process was not killed; collect its diagnostics before starting tests.");
                    if (!MainWindow.IsEnabled)
                        ContinueTrial(0, RemainingTimeout(stopwatch, timeoutMilliseconds));
                    CloseApp(RemainingTimeout(stopwatch, timeoutMilliseconds));
                    if (!process.WaitForExit(RemainingTimeout(stopwatch, timeoutMilliseconds)))
                        throw new TimeoutException($"Direct Play PID {process.Id} is still running after a graceful close ({timeoutMilliseconds} ms). It was not killed.");
                    App.Dispose();
                    App = null;
                    MainWindow = null;
                }
            }
        }

        /// <summary>
        /// Нажимает Continue trial в окне лицензии (если окно появилось)
        /// </summary>
        /// <returns>true, если окно лицензии было и закрыто</returns>
        public static bool ContinueTrial(int timeoutMilliseconds = 5000, int readyTimeoutMilliseconds = -1)
        {
            AutomationElement? license = WaitForWindow("Direct Play License", timeoutMilliseconds);
            if (license == null)
            {
                WaitForReady(readyTimeoutMilliseconds);
                return false;
            }
            int readyTimeout = ResolveTimeout(readyTimeoutMilliseconds);
            // Лицензия с близким сроком окончания использует тот же заголовок и кнопку Continue.
            AutomationElement button = WaitFor(() => FindById("btnContinueTrial", license) ?? FindById("btnContinue", license),
                readyTimeout, "the startup license Continue button")
                ?? throw new TimeoutException($"Direct Play: no startup license Continue button appeared after {readyTimeout} ms.");
            Invoke(button, readyTimeout);
            if (WaitFor(() => FindWindowNow("Direct Play License") == null ? license : null,
                readyTimeout, "the startup license dialog to close") == null)
                throw new TimeoutException($"Direct Play: the startup license dialog did not close after {readyTimeout} ms.");
            WaitForReady(readyTimeout);
            return true;
        }

        /// <summary>
        /// Закрыть DP крестиком в заголовке окна (подтверждения в DP нет)
        /// </summary>
        public static void CloseApp(int timeoutMilliseconds = -1)
        {
            int timeout = ResolveTimeout(timeoutMilliseconds);
            Invoke(Require("btnClose", timeoutMilliseconds: timeout), timeout);
        }

        /// <summary>
        /// Ждёт завершения всех процессов DP
        /// </summary>
        /// <returns>true, если процессов не осталось</returns>
        public static bool WaitForExit(int timeoutMilliseconds = 15000)
        {
            var stopwatch = Stopwatch.StartNew();
            while (stopwatch.ElapsedMilliseconds < timeoutMilliseconds)
            {
                if (!IsRunning)
                    return true;
                Thread.Sleep(200);
            }
            return !IsRunning;
        }

        /// <summary>Запущен ли хотя бы один процесс DP</summary>
        public static bool IsRunning => Process.GetProcessesByName(ProcessName).Length > 0;

        /// <summary>Принудительно завершает все процессы DP</summary>
        public static void KillAll()
        {
            ClearInstances(ProcessName);
        }

        /// <summary>Принудительно завершает только процесс, запущенный текущей обёрткой; чужие PID не затрагиваются.</summary>
        public static void KillLaunchedProcess()
        {
            int? pid = LaunchedProcessId;
            if (pid == null)
                return;
            if (launchedApplication == null || !ReferenceEquals(App, launchedApplication) || launchedApplication.ProcessId != pid.Value)
                throw new InvalidOperationException($"Direct Play: ownership of launched PID {pid.Value} changed; refusing to kill another application.");
            if (launchedApplication.HasExited)
                return;
            using Process process = Process.GetProcessById(pid.Value);
            if (launchedStartTimeUtc == null || process.StartTime.ToUniversalTime() != launchedStartTimeUtc.Value)
                throw new InvalidOperationException($"Direct Play: PID {pid.Value} no longer matches the launched process start time; refusing to kill it.");
            if (process.HasExited)
                return;
            ValidateTimeout(CloseTimeout);
            process.Kill();
            if (!process.WaitForExit(CloseTimeout))
                throw new TimeoutException($"Direct Play: owned PID {pid.Value} is still running {CloseTimeout} ms after Kill.");
        }

        /// <summary>Свернуть</summary>
        public static void MinimizeApp()
        {
            MinimizeApp(MainWindow);
        }

        /// <summary>Развернуть / восстановить</summary>
        public static void RestoreApp()
        {
            RestoreApp(MainWindow);
        }

        /// <summary>
        /// Нажимает OK в окне сообщения DP
        /// </summary>
        /// <returns>Заголовок и текст сообщения или пустая строка, если окна нет</returns>
        public static string OkForMessageWindow(int timeoutMilliseconds = -1)
        {
            // Окно сообщения DP - дочернее окно главного с кнопкой btnOk
            AutomationElement? window = WaitFor(() => MainWindow?.FindAllChildren(c => c.ByControlType(ControlType.Window))
                .FirstOrDefault(w => w.FindFirstDescendant(c => c.ByAutomationId("btnOk")) != null),
                timeoutMilliseconds >= 0 ? timeoutMilliseconds : DefaultTimeout);
            if (window == null)
                return "";
            string heading = window.FindFirstDescendant(c => c.ByAutomationId("txtHeading"))?.Name ?? "";
            string message = window.FindFirstDescendant(c => c.ByAutomationId("txtMessage"))?.Name ?? "";
            Invoke(Require("btnOk", window));
            return (heading + " " + message).Trim();
        }
        #endregion

        #region Helpers
        /// <summary>
        /// Первый элемент с AutomationId (null, если нет). Поиск идёт в главном окне или в переданном элементе
        /// </summary>
        public static AutomationElement? FindById(string automationId, AutomationElement? root = null)
        {
            return SearchRoot(root).FindFirstDescendant(c => c.ByAutomationId(automationId));
        }

        /// <summary>
        /// Все элементы с AutomationId в порядке отображения (например, счётчики всех источников мультивью)
        /// </summary>
        public static AutomationElement[] FindAllById(string automationId, AutomationElement? root = null)
        {
            return SearchRoot(root).FindAllDescendants(c => c.ByAutomationId(automationId));
        }

        /// <summary>
        /// Элемент с AutomationId; ждёт его появления и бросает исключение с понятным текстом, если элемента нет
        /// </summary>
        public static AutomationElement Require(string automationId, AutomationElement? root = null, int timeoutMilliseconds = -1)
        {
            int timeout = ResolveTimeout(timeoutMilliseconds);
            AutomationElement? element = WaitFor(() => FindById(automationId, root),
                timeout, $"element '{automationId}'");
            return element ?? throw new TimeoutException($"Direct Play: element '{automationId}' was not found after {timeout} ms.");
        }

        /// <summary>
        /// Текст элемента (для TextBlock - его Name, для полей ввода - значение)
        /// </summary>
        public static string GetText(string automationId, AutomationElement? root = null)
        {
            AutomationElement element = Require(automationId, root);
            if (element.Patterns.Value.IsSupported)
                return element.Patterns.Value.Pattern.Value.Value ?? "";
            return element.Name ?? "";
        }

        /// <summary>
        /// Ввести текст в поле
        /// </summary>
        public static void SetText(AutomationElement textBox, string text)
        {
            textBox.Patterns.Value.Pattern.SetValue(text);
        }

        /// <summary>
        /// Нажать кнопку / пункт меню / переключатель
        /// </summary>
        public static void Invoke(AutomationElement element, int timeoutMilliseconds = -1)
        {
            int timeout = ResolveTimeout(timeoutMilliseconds);
            if (WaitFor(() => element.IsEnabled ? element : null, timeout,
                $"element '{element.AutomationId}' to become enabled") == null)
                throw new TimeoutException($"Direct Play: element '{element.AutomationId}' stayed disabled for {timeout} ms.");
            if (element.Patterns.Invoke.IsSupported)
                element.Patterns.Invoke.Pattern.Invoke();
            else if (element.Patterns.Toggle.IsSupported)
                element.Patterns.Toggle.Pattern.Toggle();
            else if (element.Patterns.SelectionItem.IsSupported)
                element.Patterns.SelectionItem.Pattern.Select();
            else
            {
                Mouse.Position = element.GetClickablePoint();
                Mouse.Click();
            }
        }

        /// <summary>
        /// Установить состояние чекбокса
        /// </summary>
        public static void SetChecked(AutomationElement checkBox, bool isChecked)
        {
            if (!checkBox.Patterns.Toggle.IsSupported)
                throw new InvalidOperationException($"Direct Play: '{checkBox.AutomationId}' does not support the Toggle pattern.");
            if (WaitFor(() => checkBox.IsEnabled ? checkBox : null, ElementTimeout,
                $"checkbox '{checkBox.AutomationId}' to become enabled") == null)
                throw new TimeoutException($"Direct Play: checkbox '{checkBox.AutomationId}' stayed disabled for {ElementTimeout} ms.");
            var toggle = checkBox.Patterns.Toggle.Pattern;
            ToggleState expected = isChecked ? ToggleState.On : ToggleState.Off;
            if (toggle.ToggleState.Value != expected)
                toggle.Toggle();
            if (WaitFor(() => toggle.ToggleState.Value == expected ? checkBox : null, ElementTimeout,
                $"checkbox '{checkBox.AutomationId}' to become {expected}") == null)
                throw new TimeoutException($"Direct Play: checkbox '{checkBox.AutomationId}' did not become {expected} after {ElementTimeout} ms.");
        }

        /// <summary>
        /// Отмечен ли чекбокс / нажат ли переключатель
        /// </summary>
        public static bool IsChecked(AutomationElement element)
        {
            if (element.Patterns.Toggle.IsSupported)
                return element.Patterns.Toggle.Pattern.ToggleState.Value == ToggleState.On;
            return element.Patterns.SelectionItem.IsSupported && element.Patterns.SelectionItem.Pattern.IsSelected.Value;
        }

        /// <summary>
        /// Состояние нарисованного элемента (дорожка, линейка, шаттл), которое DP публикует в ItemStatus: "ключ=значение; ..."
        /// </summary>
        public static Dictionary<string, string> GetStatus(AutomationElement element)
        {
            var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            string status = element.Properties.ItemStatus.ValueOrDefault ?? "";
            foreach (string part in status.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                int equals = part.IndexOf('=');
                if (equals > 0)
                    result[part[..equals].Trim()] = part[(equals + 1)..].Trim();
                else
                    result[part] = part;
            }
            return result;
        }

        static double StatusNumber(Dictionary<string, string> status, string key)
        {
            return status.TryGetValue(key, out string? value) && double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out double number)
                ? number
                : double.NaN;
        }

        /// <summary>
        /// Прямоугольник текста внутри поля ввода (экранные пиксели) по TextPattern; null, если текста нет
        /// </summary>
        public static Rectangle? GetTextBounds(AutomationElement textBox)
        {
            if (!textBox.Patterns.Text.IsSupported)
                return null;
            Rectangle[] lines = textBox.Patterns.Text.Pattern.DocumentRange.GetBoundingRectangles();
            if (lines.Length == 0)
                return null;
            Rectangle union = lines[0];
            foreach (Rectangle line in lines.Skip(1))
                union = Rectangle.Union(union, line);
            return union;
        }

        /// <summary>
        /// Снимок элемента с экрана (главное окно выводится на передний план)
        /// </summary>
        public static Bitmap CaptureElement(AutomationElement element)
        {
            Window window = OwningWindow(element);
            window.SetForeground();
            Rectangle bounds = element.BoundingRectangle;
            Rectangle windowBounds = window.BoundingRectangle;
            if (bounds.Width <= 0 || bounds.Height <= 0 || element.IsOffscreen)
                throw new InvalidOperationException($"Direct Play: element '{element.AutomationId}' is not visible for capture.");
            Point previousMouse = Mouse.Position;
            try
            {
                if (element.ControlType == ControlType.Window)
                {
                    // У развёрнутого окна может не быть доступной области экрана вне его прямоугольника.
                    // Нейтральная часть заголовка убирает hover с содержимого, не требуя выйти за весь Window.
                    Mouse.Position = new Point(windowBounds.Left + windowBounds.Width / 2,
                        windowBounds.Top + Math.Min(12, Math.Max(1, windowBounds.Height / 2)));
                }
                else
                {
                    Point[] candidates =
                    {
                        new(windowBounds.Left + 4, windowBounds.Top + 4),
                        new(windowBounds.Right - 4, windowBounds.Top + 4),
                        new(windowBounds.Left + 4, windowBounds.Bottom - 4),
                        new(windowBounds.Right - 4, windowBounds.Bottom - 4),
                        new(bounds.Left - 10, bounds.Top - 10),
                    };
                    Point outside = candidates.First(point => !bounds.Contains(point));
                    Mouse.Position = outside;
                    if (bounds.Contains(Mouse.Position))
                        throw new InvalidOperationException("Direct Play: the mouse could not leave the captured element; hover would distort the image.");
                }
                Thread.Sleep(200);
                using CaptureImage image = Capture.Element(element);
                return new Bitmap(image.Bitmap);
            }
            finally
            {
                Mouse.Position = previousMouse;
            }
        }

        /// <summary>
        /// Ждёт дочернее окно DP с заголовком (диалоги DP - дочерние окна главного)
        /// </summary>
        public static AutomationElement? WaitForWindow(string title, int timeoutMilliseconds = -1)
        {
            return WaitFor(() => FindWindowNow(title), ResolveTimeout(timeoutMilliseconds), $"window '{title}'");
        }

        static AutomationElement SearchRoot(AutomationElement? root) => root ?? MainWindow
            ?? throw new InvalidOperationException("Direct Play: the main window is unavailable. Launch or attach to the application first.");

        // Тонкие части ScrollBar и содержимое плавающей панели могут отсутствовать в Control View.
        // Анонимные Raw-узлы не обязаны поддерживать AutomationId: предикаты читают его через ValueOrDefault.
        static AutomationElement? FindRawDescendant(AutomationElement root, Func<AutomationElement, bool> matches)
        {
            var walker = root.Automation.TreeWalkerFactory.GetRawViewWalker();
            AutomationElement? Find(AutomationElement parent)
            {
                for (AutomationElement? child = walker.GetFirstChild(parent); child != null; child = walker.GetNextSibling(child))
                {
                    if (matches(child)) return child;
                    AutomationElement? found = Find(child);
                    if (found != null) return found;
                }
                return null;
            }
            return Find(root);
        }

        static Window OwningWindow(AutomationElement element)
        {
            AutomationElement? ancestor = element;
            while (ancestor != null && ancestor.ControlType != ControlType.Window)
                ancestor = ancestor.Parent;
            return ancestor?.AsWindow() ?? MainWindow
                ?? throw new InvalidOperationException("Direct Play: the element has no available owning window.");
        }

        static AutomationElement? FindWindowNow(string title) => SearchRoot(null)
            .FindFirstChild(c => c.ByName(title).And(c.ByControlType(ControlType.Window)));

        static bool IsTransientAutomationError(Exception error) => error is COMException ||
            error.GetType().Name == "ElementNotAvailableException";

        static void ValidateTimeout(int timeoutMilliseconds)
        {
            if (timeoutMilliseconds < 0)
                throw new ArgumentOutOfRangeException(nameof(timeoutMilliseconds), "Timeout must not be negative.");
        }

        static int ResolveTimeout(int timeoutMilliseconds)
        {
            int timeout = timeoutMilliseconds == -1 ? ElementTimeout : timeoutMilliseconds;
            ValidateTimeout(timeout);
            return timeout;
        }

        static int RemainingTimeout(Stopwatch stopwatch, int timeoutMilliseconds) =>
            (int)Math.Max(0, timeoutMilliseconds - stopwatch.ElapsedMilliseconds);

        static T? WaitFor<T>(Func<T?> find, int timeoutMilliseconds, string description = "a UI element") where T : class
        {
            ValidateTimeout(timeoutMilliseconds);
            var stopwatch = Stopwatch.StartNew();
            Exception? lastError = null;
            do
            {
                try
                {
                    T? found = find();
                    if (found != null)
                        return found;
                }
                catch (Exception ex) when (IsTransientAutomationError(ex))
                {
                    lastError = ex;
                }
                int remaining = RemainingTimeout(stopwatch, timeoutMilliseconds);
                if (remaining == 0)
                    break;
                Thread.Sleep(Math.Min(200, remaining));
            }
            while (stopwatch.ElapsedMilliseconds < timeoutMilliseconds);
            if (lastError != null)
                throw new TimeoutException($"Direct Play: timed out after {timeoutMilliseconds} ms waiting for {description}. " +
                    $"Last automation error: {lastError.Message}", lastError);
            return null;
        }

        static AutomationElement IndexedElement(string automationId, int index)
        {
            if (index < 0)
                throw new ArgumentOutOfRangeException(nameof(index));
            AutomationElement[] elements = FindAllById(automationId);
            if (index >= elements.Length)
                throw new InvalidOperationException($"Direct Play: item {index} of '{automationId}' is unavailable; found {elements.Length} item(s).");
            return elements[index];
        }

        static AutomationElement? FindFileDialogOpenButton(AutomationElement dialog)
        {
            AutomationElement[] buttons = dialog.FindAllDescendants(c => c.ByAutomationId("1")
                .And(c.ByControlType(ControlType.Button).Or(c.ByControlType(ControlType.SplitButton))));
            var candidates = new List<AutomationElement>();
            foreach (AutomationElement button in buttons)
            {
                // Shell file-list items may repeat ID 1. Their nested buttons are not the dialog's Open command.
                AutomationElement? ancestor = button.Parent;
                bool insideFileList = false;
                while (ancestor != null && ancestor.ControlType != ControlType.Window)
                {
                    if (ancestor.ControlType is ControlType.List or ControlType.ListItem or ControlType.DataGrid
                        or ControlType.DataItem or ControlType.Tree or ControlType.TreeItem or ControlType.ComboBox)
                    {
                        insideFileList = true;
                        break;
                    }
                    ancestor = ancestor.Parent;
                }
                if (!insideFileList)
                    candidates.Add(button);
            }
            if (candidates.Count > 1)
                throw new InvalidOperationException($"Direct Play: the file dialog exposes {candidates.Count} possible Open buttons (ID 1); refusing an ambiguous click.");
            return candidates.SingleOrDefault();
        }

        static string DescribeFileDialogIdOne(AutomationElement dialog)
        {
            try
            {
                AutomationElement[] elements = dialog.FindAllDescendants(c => c.ByAutomationId("1"));
                return elements.Length == 0 ? "none" : string.Join("; ", elements.Select(element =>
                    $"type={element.ControlType}, name='{element.Name}', id='{element.AutomationId}'"));
            }
            catch (Exception ex)
            {
                return $"diagnostic read failed: {ex.GetType().Name}: {ex.Message}";
            }
        }

        // Стандартное окно выбора файлов Windows: поле "File name" (1148) и кнопка "Open" (1)
        static void ChooseFileInDialog(string dialogTitle, string path)
        {
            AutomationElement dialog = WaitForWindow(dialogTitle)
                ?? throw new InvalidOperationException($"Direct Play: the '{dialogTitle}' dialog did not open.");
            AutomationElement fileName = WaitFor(() => dialog.FindFirstDescendant(c => c.ByAutomationId("1148").And(c.ByControlType(ControlType.Edit))), ElementTimeout)
                ?? throw new InvalidOperationException("Direct Play: the file name field of the dialog was not found.");
            fileName.Patterns.Value.Pattern.SetValue(path);
            // Footer может быть вложенным Pane. Ищем внутри этого диалога и исключаем ID 1 из file-list.
            AutomationElement? openButton;
            try
            {
                openButton = WaitFor(() => FindFileDialogOpenButton(dialog), ElementTimeout,
                    $"the Open button of file dialog '{dialogTitle}'");
            }
            catch (TimeoutException ex)
            {
                throw new TimeoutException($"Direct Play: could not read the Open button of '{dialogTitle}'. " +
                    $"ID 1 elements: {DescribeFileDialogIdOne(dialog)}", ex);
            }
            if (openButton == null)
                throw new TimeoutException($"Direct Play: the Open button (ID 1, Button/SplitButton, outside the file-list) of '{dialogTitle}' " +
                    $"was not found after {ElementTimeout} ms. ID 1 elements: {DescribeFileDialogIdOne(dialog)}");
            Invoke(openButton);
            if (WaitFor(() => FindWindowNow(dialogTitle) == null ? dialog : null, ElementTimeout,
                $"file dialog '{dialogTitle}' to close") == null)
                throw new InvalidOperationException($"Direct Play: the '{dialogTitle}' dialog did not close after choosing {path}.");
        }
        // Окно выбора папки Windows (FolderBrowserDialog): поле "Folder:" (1152, класс Edit) и кнопка "Select Folder" (1, класс Button).
        // UIA показывает их как Pane, поэтому поиск идёт по ID и классу окна, а не по ControlType.
        static void ChooseFolderInDialog(string dialogTitle, string folder)
        {
            AutomationElement dialog = WaitForWindow(dialogTitle)
                ?? throw new InvalidOperationException($"Direct Play: the '{dialogTitle}' dialog did not open.");
            AutomationElement folderBox = WaitFor(() => dialog.FindFirstDescendant(c => c.ByAutomationId("1152").And(c.ByClassName("Edit"))), ElementTimeout)
                ?? throw new InvalidOperationException($"Direct Play: the Folder field of '{dialogTitle}' was not found.");
            AutomationElement select = WaitFor(() => dialog.FindFirstDescendant(c => c.ByAutomationId("1").And(c.ByClassName("Button"))), ElementTimeout)
                ?? throw new InvalidOperationException($"Direct Play: the Select Folder button of '{dialogTitle}' was not found.");
            if (folderBox.Patterns.Value.IsSupported)
                folderBox.Patterns.Value.Pattern.SetValue(folder);
            else
            {
                folderBox.Focus();
                Keyboard.TypeSimultaneously(VirtualKeyShort.CONTROL, VirtualKeyShort.KEY_A);
                Keyboard.Type(folder);
            }
            Invoke(select);
            if (WaitFor(() => FindWindowNow(dialogTitle) == null ? dialog : null, ElementTimeout,
                $"folder dialog '{dialogTitle}' to close") == null)
                throw new InvalidOperationException($"Direct Play: the '{dialogTitle}' dialog did not close after choosing {folder}.");
        }
        #endregion

        #region Menu
        /// <summary>Панели рабочей области (меню View)</summary>
        public enum Pane { Archive, Multiview, CutInspector, Timeline, ExportList }

        // Панель AvalonDock - TabItem, внутри которого лежат её кнопки (PART_HidePin) и содержимое
        static AutomationElement? FindPaneTab(Pane pane)
        {
            string marker = pane switch
            {
                Pane.CutInspector => "txtSelectedSourceName",
                Pane.Timeline => "btnPlay",
                Pane.ExportList => "btnExportAll",
                Pane.Multiview => "itemsMultiview",
                _ => "tbArchiveSearch",
            };
            AutomationElement? element = FindById(marker);
            while (element != null && element.ControlType != ControlType.TabItem)
                element = element.Parent;
            return element;
        }

        /// <summary>
        /// Скрыть панель крестиком в её заголовке (Cut inspector, Timeline, Export List)
        /// </summary>
        public static void HidePane(Pane pane)
        {
            AutomationElement tab = FindPaneTab(pane) ?? throw new InvalidOperationException($"Direct Play: the {pane} pane is not shown.");
            AutomationElement hide = tab.FindFirstChild(c => c.ByAutomationId("PART_HidePin"))
                ?? throw new InvalidOperationException($"Direct Play: the {pane} pane has no close button.");
            Invoke(hide);
        }

        /// <summary>
        /// Показана ли панель (её содержимое есть в окне)
        /// </summary>
        public static bool IsPaneVisible(Pane pane) => FindPaneTab(pane) != null;

        public new class MainMenu
        {
            /// <summary>Раскрыто ли верхнее меню; чтение не меняет фокус.</summary>
            public static bool IsTopMenuExpanded(string automationId) =>
                Require(automationId).Patterns.ExpandCollapse.Pattern.ExpandCollapseState.Value == ExpandCollapseState.Expanded;

            /// <summary>Открыть верхнее меню обычным кликом для последующей навигации с клавиатуры.</summary>
            public static void OpenTopMenuForKeyboard(string automationId)
            {
                AutomationElement top = Require(automationId);
                OwningWindow(top).SetForeground();
                if (!IsTopMenuExpanded(automationId))
                {
                    Rectangle bounds = top.BoundingRectangle;
                    if (top.IsOffscreen || bounds.Width <= 0 || bounds.Height <= 0)
                        throw new InvalidOperationException($"Direct Play: menu '{automationId}' is not visible.");
                    Mouse.Position = new Point(bounds.Left + bounds.Width / 2, bounds.Top + bounds.Height / 2);
                    Mouse.Click();
                }
                if (WaitFor(() => IsTopMenuExpanded(automationId) ? top : null, ElementTimeout,
                    $"menu '{automationId}' to open") == null)
                    throw new TimeoutException($"Direct Play: menu '{automationId}' did not open.");
            }

            /// <summary>Ждёт открытия меню и, если указан, фокуса его пункта; false позволяет тесту сообщить сбой навигации.</summary>
            public static bool WaitForKeyboardNavigation(string topMenuId, string? focusedItemId = null, int timeoutMilliseconds = 2000) =>
                WaitFor(() => IsTopMenuExpanded(topMenuId) &&
                    (focusedItemId == null || FindById(focusedItemId) is { IsOffscreen: false } item && item.Properties.HasKeyboardFocus.ValueOrDefault)
                        ? "ready" : null, timeoutMilliseconds, $"keyboard state of menu '{topMenuId}'") != null;

            static void Open(string topItemId, string itemId)
            {
                AutomationElement top = Require(topItemId);
                top.Patterns.ExpandCollapse.Pattern.Expand();
                AutomationElement item = WaitFor(() => FindById(itemId, top) ?? FindById(itemId), ElementTimeout)
                    ?? throw new InvalidOperationException($"Direct Play: menu item '{itemId}' was not found.");
                Invoke(item);
            }

            /// <summary>File / Add files: добавляет файлы в мультивью</summary>
            public static void AddFiles(params string[] paths)
            {
                ArgumentNullException.ThrowIfNull(paths);
                int expected = Multiview.SourceCount + paths.Length;
                foreach (string path in paths)
                {
                    Open("miFile", "miAddFiles");
                    ChooseFileInDialog("Add Direct Take recordings", path);
                }
                if (!Multiview.WaitForSources(expected))
                    throw new TimeoutException($"Direct Play: expected {expected} sources after File / Add files, but found {Multiview.SourceCount} after 30000 ms.");
            }

            /// <summary>File / Exit</summary>
            public static void Exit()
            {
                Open("miFile", "miExit");
            }

            /// <summary>Playback / Sync play</summary>
            public static void SyncPlay()
            {
                Open("miPlayback", "miSyncPlay");
            }

            /// <summary>Playback / Sync stop</summary>
            public static void SyncStop()
            {
                Open("miPlayback", "miSyncStop");
            }

            /// <summary>View: показать панель</summary>
            public static void ShowPane(Pane pane)
            {
                string itemId = pane switch
                {
                    Pane.Archive => "miViewArchive",
                    Pane.Multiview => "miViewMultiview",
                    Pane.CutInspector => "miViewCutInspector",
                    Pane.Timeline => "miViewTimeline",
                    _ => "miViewExportList",
                };
                Open("miView", itemId);
            }

            /// <summary>View / Reset workspace</summary>
            public static void ResetWorkspace()
            {
                Open("miView", "miResetWorkspace");
            }

            /// <summary>View / Appearance: возвращает окно Appearance</summary>
            public static AutomationElement OpenAppearance()
            {
                Open("miView", "miAppearance");
                return WaitForWindow("Appearance") ?? throw new InvalidOperationException("Direct Play: the Appearance window did not open.");
            }

            // Все пункты меню Settings открывают одно окно Settings на своей вкладке (DT-566)
            static AutomationElement OpenSettings(string menuItem, string tab)
            {
                Open("miSettings", menuItem);
                return WaitForWindow("Settings") ?? throw new InvalidOperationException($"Direct Play: the Settings window did not open on the {tab} tab.");
            }

            /// <summary>Settings / REST API: возвращает окно Settings на вкладке REST API</summary>
            public static AutomationElement OpenRestSettings() => OpenSettings("miRestApi", "REST API");

            /// <summary>Settings / AI Search: возвращает окно Settings на вкладке AI Search</summary>
            public static AutomationElement OpenAiSettings() => OpenSettings("miAiSearch", "AI Search");

            /// <summary>Settings / Preview Audio: возвращает окно Settings на вкладке Preview Audio</summary>
            public static AutomationElement OpenPreviewAudioSettings() => OpenSettings("miPreviewAudio", "Preview Audio");

            /// <summary>Settings / Decoding: возвращает окно Settings на вкладке Decoding</summary>
            public static AutomationElement OpenDecodingSettings() => OpenSettings("miDecoding", "Decoding");

            /// <summary>Help / About: возвращает окно About Direct Play</summary>
            public static AutomationElement OpenAbout()
            {
                Open("miHelp", "miAbout");
                return WaitForWindow("About Direct Play") ?? throw new InvalidOperationException("Direct Play: the About window did not open.");
            }

            /// <summary>Help / Request license: возвращает окно запроса лицензии</summary>
            public static AutomationElement OpenRequestLicense()
            {
                Open("miHelp", "miRequestLicense");
                return WaitForWindow("Direct Play License Request") ?? throw new InvalidOperationException("Direct Play: the license request window did not open.");
            }
        }
        #endregion

        #region Multiview
        public class Multiview
        {
            /// <summary>
            /// Добавить файлы кнопкой "Add files to multiview" (по одному через окно выбора файлов) и дождаться их появления
            /// </summary>
            public static void AddFiles(params string[] paths)
            {
                ArgumentNullException.ThrowIfNull(paths);
                int expected = SourceCount + paths.Length;
                foreach (string path in paths)
                {
                    Invoke(Require("btnAddFiles"));
                    ChooseFileInDialog("Add Direct Take recordings", path);
                }
                if (!WaitForSources(expected))
                    throw new TimeoutException($"Direct Play: expected {expected} multiview sources after adding files, but found {SourceCount} after 30000 ms.");
            }

            /// <summary>Количество источников в мультивью</summary>
            public static int SourceCount => FindAllById("txtSourceName").Length;

            /// <summary>Имена источников в мультивью</summary>
            public static string[] SourceNames => FindAllById("txtSourceName").Select(e => e.Name ?? "").ToArray();

            /// <summary>Ждёт, пока в мультивью будет не меньше count источников</summary>
            public static bool WaitForSources(int count, int timeoutMilliseconds = 30000)
            {
                if (count < 0)
                    throw new ArgumentOutOfRangeException(nameof(count));
                return WaitFor(() => SourceCount >= count ? "ok" : null, timeoutMilliseconds,
                    $"at least {count} multiview sources") != null;
            }

            /// <summary>Счётчик (позиция) источника на его превью, например 00:00:02.920</summary>
            public static string GetSourcePosition(int index)
            {
                return IndexedElement("txtSourcePosition", index).Name ?? "";
            }

            /// <summary>Состояние источника: SELECTED или SOURCE</summary>
            public static string GetSourceSelection(int index)
            {
                return IndexedElement("txtSourceSelection", index).Name ?? "";
            }

            /// <summary>Выбрать источник (кнопка с именем дорожки на таймлайне)</summary>
            public static void SelectSource(int index)
            {
                AutomationElement button = IndexedElement("btnTrackSelect", index);
                Invoke(button);
                if (WaitFor(() => string.Equals(GetSourceSelection(index), "SELECTED", StringComparison.OrdinalIgnoreCase)
                    ? button : null, ElementTimeout, $"source {index} to become selected") == null)
                    throw new TimeoutException($"Direct Play: source {index} was not selected after {ElementTimeout} ms.");
            }

            /// <summary>Индекс единственного выбранного источника; отсутствие/неоднозначность выбора — ошибка.</summary>
            public static int SelectedSourceIndex
            {
                get
                {
                    int[] selected = FindAllById("txtSourceSelection")
                        .Select((element, index) => (element, index))
                        .Where(item => string.Equals(item.element.Name?.Trim(), "SELECTED", StringComparison.OrdinalIgnoreCase))
                        .Select(item => item.index).ToArray();
                    if (selected.Length != 1)
                        throw new InvalidOperationException($"Direct Play: expected one selected source, found {selected.Length}.");
                    return selected[0];
                }
            }

            /// <summary>Карточка конкретного источника, определённая по постоянному заголовку, а не hover-кнопкам.</summary>
            public static AutomationElement GetSourceCard(int index)
            {
                AutomationElement? ancestor = IndexedElement("txtSourceName", index).Parent;
                AutomationElement? card = null;
                while (ancestor != null && ancestor.ControlType != ControlType.Window && ancestor.AutomationId != "itemsMultiview")
                {
                    if (ancestor.FindAllDescendants(c => c.ByAutomationId("txtSourceName")).Length != 1)
                        break;
                    card = ancestor;
                    ancestor = ancestor.Parent;
                }
                return card ?? throw new InvalidOperationException($"Direct Play: the card container for source {index} was not found.");
            }

            static void InvokeSourceTransport(int index, string automationId)
            {
                AutomationElement card = GetSourceCard(index);
                OwningWindow(card).SetForeground();
                Rectangle bounds = card.BoundingRectangle;
                if (card.IsOffscreen || bounds.Width <= 0 || bounds.Height <= 0)
                    throw new InvalidOperationException($"Direct Play: source {index} is not visible; show its multiview card before using local transport.");
                Point previousMouse = Mouse.Position;
                try
                {
                    // TransportOverlay создаётся в UIA только при наведении на выбранную карточку.
                    Mouse.Position = new Point(bounds.Left + bounds.Width / 2, bounds.Top + bounds.Height / 2);
                    if (!bounds.Contains(Mouse.Position))
                        throw new InvalidOperationException($"Direct Play: the mouse could not reach source {index}.");
                    Invoke(Require(automationId, card));
                }
                finally
                {
                    Mouse.Position = previousMouse;
                }
            }

            /// <summary>Локальный транспорт карточки; не вызывает центральные команды Linked.</summary>
            public static void PlaySource(int index) => InvokeSourceTransport(index, "btnSourcePlay");
            public static void PauseSource(int index) => InvokeSourceTransport(index, "btnSourcePause");
            public static void StopSource(int index) => InvokeSourceTransport(index, "btnSourceStop");
            public static void StepSourceForward(int index) => InvokeSourceTransport(index, "btnSourceStepForward");
            public static void StepSourceBackward(int index) => InvokeSourceTransport(index, "btnSourceStepBackward");
            public static void PlaySelectedSource() => PlaySource(SelectedSourceIndex);
            public static void PauseSelectedSource() => PauseSource(SelectedSourceIndex);
            public static void StepSelectedSourceForward() => StepSourceForward(SelectedSourceIndex);
            public static void StepSelectedSourceBackward() => StepSourceBackward(SelectedSourceIndex);

            /// <summary>Выгрузить источник крестиком на его карточке (кнопка появляется при наведении).</summary>
            public static void RemoveSource(int index) => InvokeSourceTransport(index, "btnRemoveSource");

            /// <summary>Двойной клик по картинке источника: увеличенное превью этого источника.</summary>
            public static void FocusSource(int index)
            {
                AutomationElement card = GetSourceCard(index);
                OwningWindow(card).SetForeground();
                Rectangle bounds = card.BoundingRectangle;
                Mouse.Position = new Point(bounds.Left + bounds.Width / 2, bounds.Top + bounds.Height / 3);
                Mouse.DoubleClick();
                if (WaitFor(() => FindById("txtFocusedSourceName") is { IsOffscreen: false } name ? name : null, ElementTimeout,
                    "the enlarged preview") == null)
                    throw new TimeoutException($"Direct Play: the enlarged preview of source {index} did not open.");
            }

            /// <summary>Имя источника в увеличенном превью; "" если оно закрыто.</summary>
            public static string FocusedSourceName => FindById("txtFocusedSourceName") is { IsOffscreen: false } name ? name.Name ?? "" : "";

            /// <summary>Строка AI-поиска над обычным и увеличенным превью Multiview.</summary>
            public static AutomationElement AiSearchBox => Require("tbMultiviewAiQuery");

            /// <summary>Ждёт возврата к видимой сетке Multiview; false позволяет тесту сообщить дефект закрытия.</summary>
            public static bool WaitForFocusedPreviewClosed(int timeoutMilliseconds = 2000) =>
                WaitFor(() => FocusedSourceName.Length == 0 &&
                    FindById("itemsMultiview") is { IsOffscreen: false } grid ? grid : null,
                    timeoutMilliseconds, "the enlarged preview to close") != null;

            /// <summary>
            /// Один клик в картинку увеличенного превью: между его заголовком (имя, счётчик) и нижней строкой IN/OUT.
            /// Карточки мультивью в это время скрыты и в UIA отсутствуют.
            /// </summary>
            public static void ClickFocusedPreview()
            {
                Rectangle name = Require("txtFocusedSourceName").BoundingRectangle;
                Rectangle markIn = Require("txtFocusedMarkIn").BoundingRectangle;
                Rectangle markOut = Require("txtFocusedMarkOut").BoundingRectangle;
                OwningWindow(Require("txtFocusedSourceName")).SetForeground();
                Mouse.Position = new Point((markIn.Left + markOut.Right) / 2, (name.Bottom + markIn.Top) / 2);
                Mouse.Click();
                Thread.Sleep(200);
            }
        }
        #endregion

        #region Transport
        public class Transport
        {
            /// <summary>Play (связанные дорожки)</summary>
            public static void Play() => Invoke(Require("btnPlay"));

            /// <summary>Pause</summary>
            public static void Pause() => Invoke(Require("btnPause"));

            /// <summary>Stop</summary>
            public static void Stop() => Invoke(Require("btnStop"));

            /// <summary>Шаг вперёд на кадр</summary>
            public static void StepForward() => Invoke(Require("btnStepForward"));

            /// <summary>Шаг назад на кадр</summary>
            public static void StepBackward() => Invoke(Require("btnStepBackward"));

            /// <summary>Set in для связанных источников</summary>
            public static void SetIn() => Invoke(Require("btnSetIn"));

            /// <summary>Set out для связанных источников</summary>
            public static void SetOut() => Invoke(Require("btnSetOut"));

            /// <summary>Главный счётчик таймлайна (справа от таймлайна), например 00:00:00.000</summary>
            public static string MasterPosition => GetText("txtMasterPosition");

            /// <summary>Скорость шаттла (STOP, 1x, ...)</summary>
            public static string ShuttleState => Require("shuttleWheel").Properties.ItemStatus.ValueOrDefault ?? "";

            /// <summary>
            /// Клавиша редактирования таймлайна (J/K/L, I/O, стрелки) в главном окне.
            /// Фокус переносится на кнопку Play, чтобы клавишу не забрало поле ввода.
            /// </summary>
            public static void PressKey(VirtualKeyShort key)
            {
                Window main = GetMainWindow()?.AsWindow() ?? throw new InvalidOperationException("Direct Play has no main window.");
                main.SetForeground();
                Require("btnPlay").Focus();
                Keyboard.Type(key);
                Thread.Sleep(100);
            }
        }
        #endregion

        #region CutInspector
        public class CutInspector
        {
            /// <summary>Имя выбранного источника</summary>
            public static string SelectedSourceName => GetText("txtSelectedSourceName");

            /// <summary>Счётчик выбранного источника (большой синий таймкод)</summary>
            public static string SelectedSourcePosition => GetText("txtSelectedSourcePosition");

            /// <summary>IN выбранного источника</summary>
            public static string MarkInText => GetText("txtMarkIn");

            /// <summary>OUT выбранного источника</summary>
            public static string MarkOutText => GetText("txtMarkOut");

            /// <summary>Длительность выреза</summary>
            public static string CutDuration => GetText("txtCutDuration");

            /// <summary>Mark in</summary>
            public static void MarkIn() => Invoke(Require("btnMarkIn"));

            /// <summary>Mark out</summary>
            public static void MarkOut() => Invoke(Require("btnMarkOut"));

            /// <summary>Clear: сбросить IN и OUT выбранного источника</summary>
            public static void ClearMarks() => Invoke(Require("btnClearMarks"));

            /// <summary>Add selected cut (в Export List)</summary>
            public static void AddSelectedCut() => Invoke(Require("btnAddSelectedCut"));

            /// <summary>Add linked cut (в Export List)</summary>
            public static void AddLinkedCut() => Invoke(Require("btnAddLinkedCut"));

            /// <summary>Поле Timeline marks</summary>
            public static AutomationElement TimelineMarkTextBox => Require("tbTimelineMarkText");

            /// <summary>Добавить метку на таймлайн</summary>
            public static void AddTimelineMark(string text)
            {
                SetText(TimelineMarkTextBox, text);
                Invoke(Require("btnAddTimelineMark"));
            }

            /// <summary>Тексты меток таймлайна</summary>
            public static string[] TimelineMarks => FindAllById("txtTimelineMarkText").Select(e => e.Name ?? "").ToArray();

            /// <summary>Сохранённая позиция метки таймлайна по индексу в списке Cut inspector.</summary>
            public static string GetTimelineMarkPosition(int index) => IndexedElement("txtTimelineMarkPosition", index).Name ?? "";

            /// <summary>Seek to mark: перейти к метке, не останавливая транспорт отдельной командой перед нажатием.</summary>
            public static void SeekTimelineMark(int index) => Invoke(IndexedElement("btnSeekTimelineMark", index));
        }
        #endregion

        #region Timeline
        public class Timeline
        {
            /// <summary>Zoom in ("+")</summary>
            public static void ZoomIn() => Invoke(Require("btnZoomIn"));

            /// <summary>Zoom out ("−")</summary>
            public static void ZoomOut() => Invoke(Require("btnZoomOut"));

            /// <summary>Fit (вся запись)</summary>
            public static void ZoomFit() => Invoke(Require("btnZoomFit"));

            /// <summary>Режим следования за плейхедом ("Follow: page" и т.п.)</summary>
            public static string FollowMode => Require("btnFollowMode").Name ?? "";

            /// <summary>Переключить режим следования (page / centred / off)</summary>
            public static void CycleFollowMode() => Invoke(Require("btnFollowMode"));

            /// <summary>Режим выравнивания источников ("Align: timecode" / "Align: off")</summary>
            public static string SyncMode => Require("btnSyncMode").Name ?? "";

            /// <summary>Переключить режим выравнивания</summary>
            public static void ToggleSyncMode() => Invoke(Require("btnSyncMode"));

            /// <summary>Видимый диапазон таймлайна и позиция плейхеда (секунды)</summary>
            public static (double ViewStart, double ViewSeconds, double Position) GetView()
            {
                Dictionary<string, string> status = GetStatus(Require("timelineRuler"));
                return (StatusNumber(status, "viewStart"), StatusNumber(status, "viewSeconds"), StatusNumber(status, "position"));
            }

            // Геометрия ClassicTimelineRuler в DIP: высота 92, ряд IN/OUT с 38 по 68 (без меток и ручек по краям).
            const double RulerHeightDip = 92, RangeRowMiddleDip = 53;

            /// <summary>Экранная точка ряда IN/OUT линейки для времени seconds (по текущему видимому диапазону)</summary>
            public static Point RulerPoint(double seconds)
            {
                AutomationElement ruler = Require("timelineRuler");
                var (viewStart, viewSeconds, _) = GetView();
                Rectangle bounds = ruler.BoundingRectangle;
                if (!(viewSeconds > 0) || seconds < viewStart || seconds > viewStart + viewSeconds)
                    throw new InvalidOperationException($"Direct Play: {seconds:0.###} s is outside the visible ruler range " +
                        $"{viewStart:0.###}..{viewStart + viewSeconds:0.###} s.");
                double scale = bounds.Height / RulerHeightDip;
                return new Point((int)Math.Round(bounds.Left + (seconds - viewStart) / viewSeconds * bounds.Width),
                    (int)Math.Round(bounds.Top + RangeRowMiddleDip * scale));
            }

            /// <summary>Клик мышью по линейке: переводит плейхед в seconds</summary>
            public static void ClickRuler(double seconds)
            {
                Point point = RulerPoint(seconds);
                OwningWindow(Require("timelineRuler")).SetForeground();
                Mouse.Position = point;
                Mouse.Click();
                Thread.Sleep(200);
            }

            /// <summary>Перетащить мышью точку линейки из fromSeconds в toSeconds (ручку IN/OUT или плейхед)</summary>
            public static void DragRuler(double fromSeconds, double toSeconds)
            {
                Point from = RulerPoint(fromSeconds);
                Point to = RulerPoint(toSeconds);
                OwningWindow(Require("timelineRuler")).SetForeground();
                Mouse.Position = from;
                Mouse.Down(MouseButton.Left);
                try
                {
                    const int steps = 20;
                    for (int step = 1; step <= steps; step++)
                    {
                        Mouse.Position = new Point(from.X + (to.X - from.X) * step / steps, from.Y + (to.Y - from.Y) * step / steps);
                        Thread.Sleep(15);
                    }
                }
                finally
                {
                    Mouse.Up(MouseButton.Left);
                }
                Thread.Sleep(200);
            }

            /// <summary>
            /// Состояние общей линейки из ItemStatus: viewStart, viewSeconds, position, markIn, markOut, frameRate, timecode
            /// (нарисованный над плейхедом таймкод). Ключей нет в сборках DP, которые их ещё не публикуют.
            /// </summary>
            public static Dictionary<string, string> RulerStatus => GetStatus(Require("timelineRuler"));

            /// <summary>Количество дорожек</summary>
            public static int TrackCount => FindAllById("laneTrack").Length;

            /// <summary>Дорожка (полоса с миниатюрами и waveform)</summary>
            public static AutomationElement GetLane(int index)
            {
                return IndexedElement("laneTrack", index);
            }

            /// <summary>Клик по дорожке в позиции видимой шкалы Timeline.</summary>
            public static void ClickLane(int index, double seconds)
            {
                AutomationElement lane = GetLane(index);
                Rectangle bounds = lane.BoundingRectangle;
                var (viewStart, viewSeconds, _) = GetView();
                if (lane.IsOffscreen || bounds.Width <= 0 || bounds.Height <= 0 ||
                    !double.IsFinite(seconds) || !double.IsFinite(viewStart) || !double.IsFinite(viewSeconds) ||
                    viewSeconds <= 0 || seconds <= viewStart || seconds >= viewStart + viewSeconds)
                    throw new InvalidOperationException("Direct Play: the requested position must be inside a visible timeline track.");
                OwningWindow(lane).SetForeground();
                Mouse.Position = new Point((int)Math.Round(bounds.Left + (seconds - viewStart) / viewSeconds * bounds.Width),
                    bounds.Top + bounds.Height / 2);
                Mouse.Click();
            }

            /// <summary>Сколько миниатюр загружено на дорожке, длительность и позиция источника</summary>
            public static (int Thumbnails, double Duration, double Position) GetLaneState(int index)
            {
                Dictionary<string, string> status = GetStatus(GetLane(index));
                return ((int)StatusNumber(status, "thumbnails"), StatusNumber(status, "duration"), StatusNumber(status, "position"));
            }

            /// <summary>Перетащить ручку IN/OUT или плейхед на дорожке; время задано по общей видимой шкале Timeline.</summary>
            public static void DragLane(int index, double fromTimelineSeconds, double toTimelineSeconds)
            {
                AutomationElement lane = GetLane(index);
                Rectangle bounds = lane.BoundingRectangle;
                var (viewStart, viewSeconds, _) = GetView();
                if (lane.IsOffscreen || bounds.Width <= 0 || bounds.Height <= 0 ||
                    !double.IsFinite(viewStart) || !double.IsFinite(viewSeconds) || viewSeconds <= 0)
                    throw new InvalidOperationException("Direct Play: show the track and a valid timeline view before dragging.");

                Point LanePoint(double seconds)
                {
                    if (!double.IsFinite(seconds) || seconds < viewStart || seconds > viewStart + viewSeconds)
                        throw new ArgumentOutOfRangeException(nameof(seconds), "The drag point is outside the visible timeline.");
                    int x = (int)Math.Round(bounds.Left + (seconds - viewStart) / viewSeconds * bounds.Width);
                    return new Point(x, bounds.Top + bounds.Height / 2);
                }

                Point from = LanePoint(fromTimelineSeconds);
                Point to = LanePoint(toTimelineSeconds);
                // При захваченной мыши выходим на 1 px за левый край: округление DPI не оставит OUT чуть правее нуля.
                if (toTimelineSeconds == 0 && viewStart == 0) to.X = bounds.Left - 1;
                OwningWindow(lane).SetForeground();
                Mouse.Position = from;
                Mouse.Down(MouseButton.Left);
                try
                {
                    const int steps = 20;
                    for (int step = 1; step <= steps; step++)
                    {
                        Mouse.Position = new Point(from.X + (to.X - from.X) * step / steps, from.Y + (to.Y - from.Y) * step / steps);
                        Thread.Sleep(15);
                    }
                }
                finally { Mouse.Up(MouseButton.Left); }
                Thread.Sleep(200);
            }

            /// <summary>
            /// Ждёт, пока на дорожке будет не меньше minimum миниатюр и их число перестанет меняться
            /// </summary>
            /// <returns>Число миниатюр</returns>
            public static int WaitForThumbnails(int index, int minimum = 1, int timeoutMilliseconds = 60000, int stableMilliseconds = 3000)
            {
                if (index < 0)
                    throw new ArgumentOutOfRangeException(nameof(index));
                if (minimum < 0)
                    throw new ArgumentOutOfRangeException(nameof(minimum));
                if (stableMilliseconds < 0)
                    throw new ArgumentOutOfRangeException(nameof(stableMilliseconds));
                ValidateTimeout(timeoutMilliseconds);
                var stopwatch = Stopwatch.StartNew();
                int last = -1;
                var stableSince = Stopwatch.StartNew();
                Exception? lastError = null;
                do
                {
                    try
                    {
                        AutomationElement[] lanes = FindAllById("laneTrack");
                        if (index < lanes.Length)
                        {
                            Dictionary<string, string> status = GetStatus(lanes[index]);
                            double number = StatusNumber(status, "thumbnails");
                            if (!double.IsFinite(number) || number < 0 || number > int.MaxValue || number != Math.Truncate(number))
                                throw new InvalidOperationException($"Direct Play: track {index} has no valid integer 'thumbnails' state.");
                            int count = (int)number;
                            if (count != last)
                            {
                                last = count;
                                stableSince.Restart();
                            }
                            if (count >= minimum && stableSince.ElapsedMilliseconds >= stableMilliseconds)
                                return count;
                        }
                        else
                        {
                            last = -1;
                            stableSince.Restart();
                        }
                    }
                    catch (Exception ex) when (IsTransientAutomationError(ex))
                    {
                        lastError = ex;
                        stableSince.Restart();
                    }
                    int remaining = RemainingTimeout(stopwatch, timeoutMilliseconds);
                    if (remaining == 0)
                        break;
                    Thread.Sleep(Math.Min(250, remaining));
                }
                while (stopwatch.ElapsedMilliseconds < timeoutMilliseconds);
                throw new TimeoutException($"Direct Play: track {index} did not reach {minimum} thumbnails stable for {stableMilliseconds} ms " +
                    $"within {timeoutMilliseconds} ms. Last count: {last}; observed stability: {stableSince.ElapsedMilliseconds} ms.", lastError);
            }

            /// <summary>Снимок дорожки</summary>
            public static Bitmap CaptureLane(int index) => CaptureElement(GetLane(index));

            /// <summary>IN дорожки</summary>
            public static void TrackIn(int index) => Invoke(IndexedElement("btnTrackIn", index));

            /// <summary>OUT дорожки</summary>
            public static void TrackOut(int index) => Invoke(IndexedElement("btnTrackOut", index));

            /// <summary>Связь дорожки с мастер-таймлайном (кнопка-скрепка)</summary>
            public static AutomationElement GetLinkToggle(int index) => IndexedElement("tglTrackLink", index);
        }
        #endregion

        #region ExportList
        public class ExportList
        {
            /// <summary>Показать панель Export List</summary>
            public static void Show() => MainMenu.ShowPane(Pane.ExportList);

            /// <summary>Живые UIA-ссылки на единственное задание: AvalonDock сохраняет содержимое панели при Float.</summary>
            public sealed record FloatingPanel(Window Window, AutomationElement JobName, AutomationElement RemoveButton,
                AutomationElement Viewport, AutomationElement JobCount);

            /// <summary>Window Position → Float; сохраняет ссылки на содержимое до переноса в новое окно.</summary>
            public static FloatingPanel Float()
            {
                Show();
                Window main = SearchRoot(null).AsWindow();
                main.SetForeground();
                AutomationElement tab = FindPaneTab(Pane.ExportList)
                    ?? throw new InvalidOperationException("Direct Play: Export List is not shown.");
                // В плавающем окне AvalonDock UIA-дерево может содержать только заголовок.
                // Сохраняем сами элементы, а их Name/BoundingRectangle читаем заново после переноса.
                AutomationElement jobName = Require("txtExportJobName", tab);
                AutomationElement remove = Require("btnRemoveExportJob", tab);
                AutomationElement jobs = Require("itemsExportJobs", tab);
                AutomationElement? viewport = jobs.Parent;
                while (viewport != null && viewport.Properties.ControlType.ValueOrDefault != ControlType.Window && !viewport.Patterns.Scroll.IsSupported)
                    viewport = viewport.Parent;
                if (viewport == null || !viewport.Patterns.Scroll.IsSupported)
                    throw new InvalidOperationException("Direct Play: the Export List job viewport was not found before Float.");
                AutomationElement count = Require("txtExportJobCount", tab);
                AutomationElement menuButton = Require("MenuDropDownButton", tab);
                Mouse.Position = menuButton.GetClickablePoint();
                Mouse.Click();
                int processId = main.Properties.ProcessId.Value;
                // WPF Popup может быть отдельным дочерним элементом desktop. Не используем
                // проблемный getter ContextMenu в FlaUI 4: ждём видимый пункт напрямую в UIA этого PID.
                AutomationElement floatItem = WaitFor(() => Automation_UIA3.GetDesktop()
                    .FindAllChildren(c => c.ByProcessId(processId))
                    .SelectMany(root => root.FindAllDescendants(c => c.ByControlType(ControlType.MenuItem)))
                    .FirstOrDefault(item => !item.IsOffscreen && item.IsEnabled && item.Name.Replace("_", "") == "Float"),
                    ElementTimeout, "Export List Float menu item")
                    ?? throw new TimeoutException("Direct Play: the Export List Window Position menu did not expose an enabled Float command.");
                Invoke(floatItem);
                Window floatingWindow = WaitFor(() => main.FindAllChildren(c => c.ByControlType(ControlType.Window)).Select(window => window.AsWindow())
                    .Concat(App!.GetAllTopLevelWindows(Automation_UIA3))
                    .FirstOrDefault(window => window.Properties.NativeWindowHandle.ValueOrDefault != main.Properties.NativeWindowHandle.ValueOrDefault &&
                        FindRawDescendant(window, element => element.Properties.AutomationId.ValueOrDefault == "SinglePaneContextMenu") != null),
                    ElementTimeout, "floating Export List window")
                    ?? throw new TimeoutException("Direct Play: Export List did not float.");
                return new FloatingPanel(floatingWindow, jobName, remove, viewport, count);
            }

            /// <summary>Изменить размер окна через оконный UIA Transform; приложение вправе ограничить минимальную ширину.</summary>
            public static void ResizeFloating(Window window, int width, int height)
            {
                window.SetForeground();
                var transform = window.Patterns.Transform.Pattern;
                if (!transform.CanResize.Value)
                    throw new InvalidOperationException("Direct Play: the floating window does not expose resizing; the narrow-window scenario cannot be exercised.");
                transform.Resize(width, height);
                Thread.Sleep(300);
            }

            static Rectangle VisibleFloatingBounds(AutomationElement? element, FloatingPanel panel)
            {
                if (element == null || !element.Properties.IsOffscreen.TryGetValue(out bool offscreen) || offscreen ||
                    !element.Properties.BoundingRectangle.TryGetValue(out Rectangle elementBounds)) return Rectangle.Empty;
                if (!panel.Viewport.Properties.BoundingRectangle.TryGetValue(out Rectangle viewportBounds) ||
                    !panel.Viewport.Properties.IsOffscreen.TryGetValue(out bool viewportOffscreen) || viewportOffscreen) return Rectangle.Empty;
                Rectangle visible = Rectangle.Intersect(Rectangle.Intersect(elementBounds, panel.Window.BoundingRectangle), viewportBounds);
                bool reachedViewport = false;
                for (AutomationElement? parent = element.Parent; parent != null && parent.Properties.ControlType.ValueOrDefault != ControlType.Window; parent = parent.Parent)
                {
                    // Старые предки docked-панели вне её содержимого не определяют clipping после Float.
                    if (element.Automation.Compare(parent, panel.Viewport))
                    {
                        reachedViewport = true;
                        break;
                    }
                    if (!parent.Properties.BoundingRectangle.TryGetValue(out Rectangle bounds) ||
                        !parent.Properties.IsOffscreen.TryGetValue(out bool parentOffscreen) || parentOffscreen) return Rectangle.Empty;
                    visible = Rectangle.Intersect(visible, bounds);
                    if (visible.Width <= 0 || visible.Height <= 0) return Rectangle.Empty;
                }
                return reachedViewport ? visible : Rectangle.Empty;
            }

            /// <summary>Видимость единственного задания внутри окна и его viewport; один UIA Name не доказывает видимость текста.</summary>
            public static (string Name, bool NameVisible, bool RemoveVisible, Rectangle NameBounds, Rectangle RemoveBounds)
                GetFloatingJobVisibility(FloatingPanel panel)
            {
                AutomationElement name = panel.JobName;
                AutomationElement remove = panel.RemoveButton;
                if (!name.IsAvailable || !remove.IsAvailable)
                    throw new InvalidOperationException("Direct Play: the retained Export List controls are no longer available after Float; the layout cannot be checked.");
                Rectangle nameVisible = VisibleFloatingBounds(name, panel);
                Rectangle removeVisible = VisibleFloatingBounds(remove, panel);
                Rectangle removeBounds = remove.Properties.BoundingRectangle.ValueOrDefault;
                string nameText = name.Properties.Name.ValueOrDefault ?? "";
                return (nameText, !string.IsNullOrWhiteSpace(nameText) && nameVisible.Width >= 40 && nameVisible.Height >= 8,
                    remove.Properties.IsEnabled.ValueOrDefault && removeBounds.Width > 0 && removeBounds.Height > 0 &&
                    removeVisible.Width >= removeBounds.Width - 1 && removeVisible.Height >= removeBounds.Height - 1,
                    nameVisible, removeVisible);
            }

            /// <summary>Прокрутить строку только при наличии доступной горизонтальной полосы; поддерживает исправление через ScrollViewer.</summary>
            public static bool ScrollFloatingJobs(FloatingPanel panel, bool toEnd)
            {
                var scroll = panel.Viewport.Patterns.Scroll.Pattern;
                if (!scroll.HorizontallyScrollable.Value) return false;
                AutomationElement? bar = FindRawDescendant(panel.Viewport, element => element.Properties.AutomationId.ValueOrDefault == "PART_HorizontalScrollBar" &&
                    element.Properties.IsOffscreen.TryGetValue(out bool offscreen) && !offscreen);
                Rectangle barBounds = VisibleFloatingBounds(bar, panel);
                if (barBounds.Width < 20 || barBounds.Height < 4 || bar?.Properties.IsEnabled.ValueOrDefault != true) return false;
                scroll.SetScrollPercent(toEnd ? 100 : 0, -1);
                Thread.Sleep(200);
                return true;
            }

            /// <summary>Нажать Remove мышью, только если точка клика действительно внутри видимой части кнопки.</summary>
            public static void RemoveFloatingJobByMouse(FloatingPanel panel)
            {
                AutomationElement remove = panel.RemoveButton;
                panel.Window.SetForeground();
                if (!remove.Properties.IsEnabled.ValueOrDefault || !remove.TryGetClickablePoint(out Point point) || !VisibleFloatingBounds(remove, panel).Contains(point))
                    throw new InvalidOperationException("Direct Play: the floating Remove button has no visible click point.");
                Mouse.Position = point;
                Mouse.Click();
            }

            /// <summary>Надпись о количестве заданий в плавающем окне.</summary>
            public static string FloatingJobCountLabel(FloatingPanel panel) => panel.JobCount.Properties.Name.ValueOrDefault ?? "";

            /// <summary>Выбрать существующую папку экспорта через Destination и стандартный диалог Windows.</summary>
            public static void SetDestination(string folder)
            {
                if (!Directory.Exists(folder)) throw new DirectoryNotFoundException(folder);
                Invoke(Require("btnExportDestination"));
                ChooseFolderInDialog("Select Direct Play export destination", folder);
                if (!string.Equals(GetText("txtExportDestination"), folder, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException($"Direct Play did not select export destination '{folder}'.");
            }

            /// <summary>Количество заданий</summary>
            public static int JobCount => FindAllById("txtExportJobName").Length;

            /// <summary>Чекбокс выбора задания</summary>
            public static AutomationElement GetJobCheckBox(int index) => Require("chkExportJobSelected", GetJobRoot(index));

            /// <summary>Чекбокс Re-encode задания</summary>
            public static AutomationElement GetReencodeCheckBox(int index) => Require("chkReencode", GetJobRoot(index));

            static AutomationElement? FindJobRootNow(int index)
            {
                if (index < 0)
                    throw new ArgumentOutOfRangeException(nameof(index));
                AutomationElement[] names = FindAllById("txtExportJobName");
                if (index >= names.Length)
                    return null;
                AutomationElement? row = names[index].Parent;
                while (row != null && row.ControlType != ControlType.Window)
                {
                    // Не принимаем общий контейнер списка за строку: иначе job 1 читался бы как job 0.
                    if (row.FindFirstChild(c => c.ByAutomationId("chkExportJobSelected")) != null &&
                        row.FindAllDescendants(c => c.ByAutomationId("txtExportJobName")).Length == 1)
                        return row;
                    row = row.Parent;
                }
                throw new InvalidOperationException($"Direct Play: the container for export job {index} was not found.");
            }

            static AutomationElement GetJobRoot(int index) =>
                WaitFor(() => FindJobRootNow(index), ElementTimeout, $"export job {index}")
                ?? throw new TimeoutException($"Direct Play: export job {index} did not appear after {ElementTimeout} ms.");

            /// <summary>Снимок состояния и неизменного диапазона задания, поиск ограничен строкой этого задания.</summary>
            public static (string Status, string Error, string In, string Out, string Duration) GetJobState(int index)
            {
                AutomationElement row = GetJobRoot(index);
                return (GetText("txtExportJobStatus", row), FindById("txtExportJobError", row)?.Name ?? "",
                    GetText("txtExportJobIn", row), GetText("txtExportJobOut", row), GetText("txtExportJobDuration", row));
            }

            public static (string In, string Out, string Duration) GetJobRange(int index)
            {
                AutomationElement row = GetJobRoot(index);
                return (GetText("txtExportJobIn", row), GetText("txtExportJobOut", row), GetText("txtExportJobDuration", row));
            }

            /// <summary>Экспорт отмеченных заданий; выбор текущего источника на него не влияет.</summary>
            public static void ExportSelectedJobs() => Invoke(Require("btnExportSelectedJobs"));

            /// <summary>Ждёт Done; Failed, текст ошибки и истечение срока не трактуются как завершённый экспорт.</summary>
            public static void WaitForDone(int index, int timeoutMilliseconds = 60000)
            {
                if (index < 0)
                    throw new ArgumentOutOfRangeException(nameof(index));
                string lastStatus = "not observed";
                if (WaitFor(() =>
                {
                    AutomationElement? row = FindJobRootNow(index);
                    if (row == null)
                        return null;
                    lastStatus = FindById("txtExportJobStatus", row)?.Name ?? "status not yet available";
                    string error = FindById("txtExportJobError", row)?.Name ?? "";
                    if (string.Equals(lastStatus, "Failed", StringComparison.OrdinalIgnoreCase) || !string.IsNullOrWhiteSpace(error))
                        throw new InvalidOperationException($"Direct Play: export job {index} failed ({lastStatus}): " +
                            (string.IsNullOrWhiteSpace(error) ? "no error text was exposed" : error));
                    return string.Equals(lastStatus, "Done", StringComparison.OrdinalIgnoreCase) ? row : null;
                }, timeoutMilliseconds, $"export job {index} to finish") == null)
                    throw new TimeoutException($"Direct Play: export job {index} did not finish after {timeoutMilliseconds} ms. Last status: {lastStatus}.");
            }

            /// <summary>Все видимые надписи строки задания (имя, тип, состав, источники, IN/OUT...).</summary>
            public static string[] GetJobTexts(int index) => GetJobRoot(index)
                .FindAllDescendants(c => c.ByControlType(ControlType.Text))
                .Where(text => !text.IsOffscreen)
                .Select(text => text.Name ?? "").ToArray();

            /// <summary>Состав задания: имя источника или "N linked sources".</summary>
            public static string GetJobSources(int index) => GetText("txtExportJobSources", GetJobRoot(index));

            /// <summary>Export all</summary>
            public static void ExportAll() => Invoke(Require("btnExportAll"));

            /// <summary>Удалить задание</summary>
            public static void Remove(int index) => Invoke(Require("btnRemoveExportJob", GetJobRoot(index)));
        }
        #endregion

        #region Archive
        public class Archive
        {
            /// <summary>Открыть поиск по архиву (вкладка Archive в центре)</summary>
            public static void OpenSearch() => Invoke(Require("btnOpenArchiveSearch"));

            static AutomationElement Navigator => Require("lstArchive");

            /// <summary>Число выбранных карточек компактного Archive; чтение не меняет выделение и фокус.</summary>
            public static int GetNavigatorSelectionCount() =>
                Navigator.Patterns.Selection.Pattern.Selection.Value.Length;

            /// <summary>Load selected именно компактного Archive слева, без повторного выбора карточек.</summary>
            public static void LoadNavigatorSelected() => Invoke(Require("btnLoadSelected"));

            static AutomationElement NavigatorScrollProvider()
            {
                AutomationElement list = Navigator;
                return list.Patterns.Scroll.IsSupported ? list :
                    FindRawDescendant(list, element => element.Patterns.Scroll.IsSupported)
                    ?? throw new InvalidOperationException("Direct Play: the compact Archive does not expose its scroll state.");
            }

            /// <summary>Прокрутка и количество выбранных карточек именно компактного Archive слева.</summary>
            public static (bool Scrollable, double Percent, int SelectedCount) GetNavigatorScrollState()
            {
                var scroll = NavigatorScrollProvider().Patterns.Scroll.Pattern;
                return (scroll.VerticallyScrollable.Value, scroll.VerticalScrollPercent.Value,
                    Navigator.Patterns.Selection.Pattern.Selection.Value.Length);
            }

            /// <summary>Подготовить список наверху без выбора или с первой выбранной карточкой; ничего не загружает.</summary>
            public static void PrepareNavigatorScroll(bool selectFirst)
            {
                AutomationElement list = Navigator;
                foreach (AutomationElement selected in list.Patterns.Selection.Pattern.Selection.Value)
                    selected.Patterns.SelectionItem.Pattern.RemoveFromSelection();
                var scroll = NavigatorScrollProvider().Patterns.Scroll.Pattern;
                if (!scroll.VerticallyScrollable.Value)
                    throw new InvalidOperationException("Direct Play: add enough Archive recordings to require vertical scrolling.");
                scroll.SetScrollPercent(-1, 0);
                if (WaitFor(() => scroll.VerticalScrollPercent.Value is >= 0 and <= 0.1 ? list : null,
                    ElementTimeout, "compact Archive scrolled back to the top") == null)
                    throw new TimeoutException("Direct Play: the compact Archive did not return to the top.");
                if (selectFirst)
                {
                    AutomationElement first = Navigator.FindFirstChild(c => c.ByControlType(ControlType.ListItem))
                        ?? throw new InvalidOperationException("Direct Play: the compact Archive has no recording cards.");
                    first.Patterns.SelectionItem.Pattern.Select();
                }
                if (WaitFor(() =>
                {
                    var state = GetNavigatorScrollState();
                    return state.Percent >= 0 && state.Percent <= 0.1 && state.SelectedCount == (selectFirst ? 1 : 0) ? list : null;
                }, ElementTimeout, "compact Archive at the top with the requested selection") == null)
                    throw new TimeoutException("Direct Play: the compact Archive scroll/selection preparation did not settle.");
            }

            // ListBox может отдавать через UIA только карточки, без ScrollBar даже в Raw View.
            // Ищем видимую полосу справа; её высоту и положение сверяем с метриками ScrollPattern.
            static Point RenderedNavigatorThumbPoint(AutomationElement list, string? capturePath)
            {
                var scroll = NavigatorScrollProvider().Patterns.Scroll.Pattern;
                double view = scroll.VerticalViewSize.Value / 100;
                double position = scroll.VerticalScrollPercent.Value / 100;
                Rectangle bounds = list.BoundingRectangle;
                if (!scroll.VerticallyScrollable.Value || !double.IsFinite(view) || view <= 0 || view >= 1 ||
                    !double.IsFinite(position) || position < 0 || position > 1)
                    throw new InvalidOperationException("Direct Play: the compact Archive has no valid vertical scroll metrics.");
                using Bitmap image = CaptureElement(list);
                if (list.BoundingRectangle != bounds)
                    throw new InvalidOperationException("Direct Play: the compact Archive moved while locating its scrollbar thumb.");
                if (capturePath != null) image.Save(capturePath);
                double expectedHeight = image.Height * view;
                double expectedTop = (image.Height - expectedHeight) * position;
                int backgroundY = image.Height - expectedTop - expectedHeight >= expectedTop ? image.Height - 2 : 1;
                for (int x = image.Width - 1; x >= Math.Max(0, image.Width - 32); x--)
                {
                    Color background = image.GetPixel(x, backgroundY);
                    int start = -1;
                    for (int y = 0; y <= image.Height; y++)
                    {
                        bool painted = false;
                        if (y < image.Height)
                        {
                            Color pixel = image.GetPixel(x, y);
                            int spread = Math.Max(pixel.R, Math.Max(pixel.G, pixel.B)) - Math.Min(pixel.R, Math.Min(pixel.G, pixel.B));
                            int contrast = Math.Max(Math.Abs(pixel.R - background.R),
                                Math.Max(Math.Abs(pixel.G - background.G), Math.Abs(pixel.B - background.B)));
                            painted = spread <= 24 && contrast >= 12;
                        }
                        if (painted && start < 0) start = y;
                        if (painted || start < 0) continue;
                        int height = y - start;
                        if (height >= 8 && Math.Abs(height - expectedHeight) <= Math.Max(4, expectedHeight * 0.2) &&
                            Math.Abs(start - expectedTop) <= Math.Max(4, image.Height * 0.03))
                            return new Point(bounds.Left + (int)((x + 0.5) * bounds.Width / image.Width),
                                bounds.Top + (int)((start + height / 2.0) * bounds.Height / image.Height));
                        start = -1;
                    }
                }
                throw new InvalidOperationException($"Direct Play: no rendered Archive thumb matches the scroll metrics " +
                    $"(view {view:P1}, position {position:P1}, bounds {bounds}, capture '{capturePath}').");
            }

            /// <summary>Перетаскивает настоящий ползунок мышью; ScrollPattern используется только для чтения метрик.</summary>
            public static void DragNavigatorScrollThumbDown(string? capturePath = null)
            {
                AutomationElement list = Navigator;
                OwningWindow(list).SetForeground();
                AutomationElement? bar = FindRawDescendant(list, element => element.Properties.AutomationId.ValueOrDefault == "PART_VerticalScrollBar" &&
                    element.Properties.IsOffscreen.TryGetValue(out bool offscreen) && !offscreen);
                AutomationElement? thumb = bar == null ? null : FindRawDescendant(bar, element =>
                    element.Properties.ControlType.ValueOrDefault == ControlType.Thumb &&
                    element.Properties.IsOffscreen.TryGetValue(out bool offscreen) && !offscreen);
                Rectangle barBounds = thumb == null ? list.BoundingRectangle : bar!.BoundingRectangle;
                Point from;
                if (thumb == null)
                    from = RenderedNavigatorThumbPoint(list, capturePath);
                else
                {
                    Rectangle thumbBounds = thumb.BoundingRectangle;
                    if (thumbBounds.Width <= 0 || thumbBounds.Height <= 0)
                        throw new InvalidOperationException("Direct Play: the compact Archive scrollbar thumb has empty bounds.");
                    from = new Point(thumbBounds.Left + thumbBounds.Width / 2, thumbBounds.Top + thumbBounds.Height / 2);
                }
                int distance = Math.Min(barBounds.Height / 3, barBounds.Bottom - from.Y - 2);
                if (distance < 10 || !barBounds.Contains(from))
                    throw new InvalidOperationException("Direct Play: the compact Archive thumb has no usable drag geometry.");
                Point to = new Point(from.X, from.Y + distance);
                Console.WriteLine($"Direct Play: compact Archive thumb via {(thumb == null ? "rendered image" : "Raw View")}; " +
                    $"mouse drag {from} -> {to}; track {barBounds}.");
                Mouse.Position = from;
                Mouse.Down(MouseButton.Left);
                try
                {
                    const int steps = 20;
                    for (int step = 1; step <= steps; step++)
                    {
                        Mouse.Position = new Point(from.X, from.Y + (to.Y - from.Y) * step / steps);
                        Thread.Sleep(15);
                    }
                }
                finally { Mouse.Up(MouseButton.Left); }
                Thread.Sleep(200);
            }

            /// <summary>Поле SEARCH</summary>
            public static AutomationElement SearchBox => Require("tbArchiveSearch");

            /// <summary>Поле TIMECODE</summary>
            public static AutomationElement TimecodeBox => Require("TimecodeTextBox", Require("ucArchiveTimecode"));

            /// <summary>Поле RECORDED DATE</summary>
            public static AutomationElement DateBox => Require("DateTextBox", Require("ucArchiveRecordedDate"));

            static AutomationElement? FindRecordedDateCalendar()
            {
                int processId = SearchRoot(null).Properties.ProcessId.Value;
                return Automation_UIA3.GetDesktop().FindAllChildren(c => c.ByProcessId(processId))
                    .SelectMany(root => root.FindAllDescendants(c => c.ByControlType(ControlType.Calendar)).Prepend(root))
                    .FirstOrDefault(element => element.Properties.ControlType.ValueOrDefault == ControlType.Calendar &&
                        element.Properties.IsOffscreen.TryGetValue(out bool offscreen) && !offscreen &&
                        element.Properties.BoundingRectangle.TryGetValue(out Rectangle bounds) && bounds.Width > 0 && bounds.Height > 0);
            }

            /// <summary>Виден ли календарь Recorded Date, включая отдельное WPF popup-окно этого процесса.</summary>
            public static bool RecordedDateCalendarIsOpen => FindRecordedDateCalendar() != null;

            /// <summary>Открыть календарь кнопкой мыши и дождаться видимого popup, не выбирая дату.</summary>
            public static void OpenRecordedDateCalendar()
            {
                AutomationElement button = Require("btnCalendar", Require("ucArchiveRecordedDate"));
                OwningWindow(button).SetForeground();
                Mouse.Position = button.GetClickablePoint();
                Mouse.Click();
                if (WaitFor(FindRecordedDateCalendar, ElementTimeout, "Recorded Date calendar to open") == null)
                    throw new TimeoutException("Direct Play: clicking Recorded Date did not open a visible calendar.");
            }

            /// <summary>Реальный клик в SEARCH за пределами открытого календаря.</summary>
            public static void ClickSearchOutsideRecordedDateCalendar()
            {
                AutomationElement calendar = FindRecordedDateCalendar()
                    ?? throw new InvalidOperationException("Direct Play: the Recorded Date calendar must be open before clicking outside.");
                AutomationElement search = SearchBox;
                Point point = search.GetClickablePoint();
                if (calendar.BoundingRectangle.Contains(point))
                    throw new InvalidOperationException("Direct Play: the SEARCH click point is covered by the Recorded Date calendar.");
                Mouse.Position = point;
                Mouse.Click();
                // Popup вправе поглотить первый внешний клик при закрытии; иначе SEARCH должен получить фокус.
                if (WaitFor(() => search.Properties.HasKeyboardFocus.ValueOrDefault || !RecordedDateCalendarIsOpen ? search : null,
                    ElementTimeout, "SEARCH focused or Recorded Date calendar dismissed by outside click") == null)
                    throw new TimeoutException("Direct Play: the outside click neither focused SEARCH nor dismissed the calendar.");
            }

            /// <summary>Escape с текущим фокусом после открытия календаря, без перехода на другие контролы.</summary>
            public static void PressRecordedDateCalendarEscape() => Keyboard.Type(VirtualKeyShort.ESCAPE);

            /// <summary>Дождаться закрытия календаря; false позволяет тесту сообщить дефект, а не ошибку подготовки.</summary>
            public static bool WaitForRecordedDateCalendarClosed(int timeoutMilliseconds = 2000) =>
                WaitFor(() => !RecordedDateCalendarIsOpen ? "closed" : null, timeoutMilliseconds,
                    "Recorded Date calendar to close") != null;

            /// <summary>Поле RECORDED TIME, часы</summary>
            public static AutomationElement HoursBox => Require("HoursTextBox", Require("ucArchiveRecordedTime"));

            /// <summary>Поле RECORDED TIME, минуты</summary>
            public static AutomationElement MinutesBox => Require("MinutesTextBox", Require("ucArchiveRecordedTime"));

            /// <summary>Clear (сбросить фильтры)</summary>
            public static void Clear() => Invoke(Require("btnArchiveClear"));

            /// <summary>Search</summary>
            public static void Search() => Invoke(Require("btnArchiveSearch"));

            /// <summary>Добавить корневую папку архива (кнопка добавления папки и окно выбора папки)</summary>
            public static void AddRoot(string folder)
            {
                Invoke(Require("btnAddArchiveRoot"));
                ChooseFolderInDialog("Select a Direct Take archive folder", folder);
            }

            /// <summary>Выбрать карточку результата по имени файла.</summary>
            public static void SelectResult(string name)
            {
                AutomationElement list = Require("lstArchiveResults");
                AutomationElement item = WaitFor(() => list.FindAllChildren().FirstOrDefault(child =>
                        child.FindFirstDescendant(c => c.ByAutomationId("txtArchiveItemName"))?.Name == name), ElementTimeout, $"archive card '{name}'")
                    ?? throw new InvalidOperationException($"Direct Play: the archive has no card '{name}'.");
                item.Patterns.SelectionItem.Pattern.Select();
            }

            /// <summary>Количество карточек и выбранных записей центрального Archive, без компактного списка слева.</summary>
            public static (int Total, int Selected) GetResultSelectionState()
            {
                AutomationElement list = Require("lstArchiveResults");
                return (list.FindAllChildren(c => c.ByControlType(ControlType.ListItem)).Length,
                    list.Patterns.Selection.Pattern.Selection.Value.Length);
            }

            /// <summary>Один клик по первой карточке центрального Archive с проверкой клавиатурного фокуса.</summary>
            public static void ClickFirstResult()
            {
                AutomationElement list = Require("lstArchiveResults");
                AutomationElement item = WaitFor(() => list.FindFirstChild(c => c.ByControlType(ControlType.ListItem)),
                    ElementTimeout, "the first central Archive card")
                    ?? throw new InvalidOperationException("Direct Play: the central Archive has no recording cards.");
                OwningWindow(list).SetForeground();
                item.Patterns.ScrollItem.PatternOrDefault?.ScrollIntoView();
                AutomationElement title = Require("txtArchiveItemName", item);
                Mouse.Position = title.GetClickablePoint();
                Mouse.Click();
                if (WaitFor(() => item.Properties.HasKeyboardFocus.ValueOrDefault &&
                    item.Patterns.SelectionItem.Pattern.IsSelected.Value &&
                    list.Patterns.Selection.Pattern.Selection.Value.Length == 1 ? item : null,
                    ElementTimeout, "the first Archive card selected and keyboard-focused") == null)
                    throw new TimeoutException("Direct Play: clicking the first Archive card did not select and focus it.");
            }

            /// <summary>Двойной клик мышью по карточке результата с этим именем файла.</summary>
            public static void DoubleClickResult(string name)
            {
                AutomationElement list = Require("lstArchiveResults");
                AutomationElement title = WaitFor(() => list.FindAllDescendants(c => c.ByAutomationId("txtArchiveItemName"))
                        .FirstOrDefault(element => element.Name == name), ElementTimeout, $"archive card '{name}'")
                    ?? throw new InvalidOperationException($"Direct Play: the archive has no card '{name}'.");
                OwningWindow(list).SetForeground();
                title.Patterns.ScrollItem.PatternOrDefault?.ScrollIntoView();
                Rectangle bounds = title.BoundingRectangle;
                Mouse.Position = new Point(bounds.Left + bounds.Width / 2, bounds.Top + bounds.Height / 2);
                Mouse.DoubleClick();
                Thread.Sleep(300);
            }

            /// <summary>Добавить карточку к выбранным (как Ctrl+клик).</summary>
            public static void AddResultToSelection(string name)
            {
                AutomationElement list = Require("lstArchiveResults");
                AutomationElement item = WaitFor(() => list.FindAllChildren().FirstOrDefault(child =>
                        child.FindFirstDescendant(c => c.ByAutomationId("txtArchiveItemName"))?.Name == name), ElementTimeout, $"archive card '{name}'")
                    ?? throw new InvalidOperationException($"Direct Play: the archive has no card '{name}'.");
                item.Patterns.SelectionItem.Pattern.AddToSelection();
            }

            /// <summary>Load selected recording: открыть выбранный файл в мультивью.</summary>
            public static void LoadSelected() => Invoke(Require("btnLoadSelectedRecording"));

            /// <summary>Имена файлов на карточках результатов</summary>
            public static string[] ResultNames => FindAllById("txtArchiveItemName").Select(e => e.Name ?? "").ToArray();

            /// <summary>Дата на карточке результата Archive.</summary>
            public static string GetResultDate(string name)
            {
                AutomationElement list = Require("lstArchiveResults");
                AutomationElement item = list.FindAllChildren().FirstOrDefault(child =>
                    child.FindFirstDescendant(c => c.ByAutomationId("txtArchiveItemName"))?.Name == name)
                    ?? throw new InvalidOperationException($"Direct Play: the archive has no card '{name}'.");
                return item.FindAllDescendants(c => c.ByControlType(ControlType.Text))
                    .Select(element => element.Name ?? "")
                    .FirstOrDefault(text => System.Text.RegularExpressions.Regex.IsMatch(text, @"^\d{4}-\d{2}-\d{2} \d{2}:\d{2}:\d{2}$"))
                    ?? throw new InvalidOperationException($"Direct Play: the archive card '{name}' has no visible date.");
            }

            /// <summary>Пары имя/стартовый таймкод карточек результатов (в порядке карточек)</summary>
            public static (string Name, string Timecode)[] Results
            {
                get
                {
                    AutomationElement[] names = FindAllById("txtArchiveItemName");
                    AutomationElement[] timecodes = FindAllById("txtArchiveItemTimecode");
                    if (names.Length != timecodes.Length)
                        throw new InvalidOperationException($"Direct Play: {names.Length} archive cards have {timecodes.Length} timecodes.");
                    return names.Zip(timecodes, (name, timecode) => (name.Name ?? "", timecode.Name ?? "")).ToArray();
                }
            }

            /// <summary>Сообщение на месте пустого списка результатов (нет файлов, ошибка фильтра); "" если его нет</summary>
            public static string EmptyMessage => FindById("txtArchiveEmptyMessage")?.Name ?? "";
        }
        #endregion

        #region Settings windows
        public class Appearance
        {
            /// <summary>Открыть окно Appearance (кнопка на панели)</summary>
            public static AutomationElement Open()
            {
                Invoke(Require("btnAppearance"));
                return WaitForWindow("Appearance") ?? throw new InvalidOperationException("Direct Play: the Appearance window did not open.");
            }

            /// <summary>Тема: true - светлая, false - тёмная</summary>
            public static void SetLightTheme(AutomationElement window, bool light) => Invoke(Require(light ? "rbThemeLight" : "rbThemeDark", window));

            /// <summary>Выбрана ли светлая тема</summary>
            public static bool IsLightTheme(AutomationElement window) => IsChecked(Require("rbThemeLight", window));

            /// <summary>Размер текста (11-13 px)</summary>
            public static void SetTextSize(AutomationElement window, int size) => Require("sldTextSize", window).Patterns.RangeValue.Pattern.SetValue(size);

            /// <summary>Размер текста</summary>
            public static int GetTextSize(AutomationElement window) => (int)Math.Round(Require("sldTextSize", window).Patterns.RangeValue.Pattern.Value.Value);

            /// <summary>Закрыть окно</summary>
            public static void Close(AutomationElement window) => Invoke(Require("btnClose", window));
        }

        public class RestSettings
        {
            /// <summary>Открыть окно Settings на вкладке REST API</summary>
            public static AutomationElement Open() => MainMenu.OpenRestSettings();

            /// <summary>Поле REST prefix</summary>
            public static AutomationElement PrefixBox(AutomationElement window) => Require("tbRestPrefix", window);

            /// <summary>Поле REST token</summary>
            public static AutomationElement TokenBox(AutomationElement window) => Require("tbRestToken", window);

            /// <summary>Чекбокс Enable REST API</summary>
            public static AutomationElement EnableCheckBox(AutomationElement window) => Require("chkEnableRest", window);

            /// <summary>Закрыть без сохранения</summary>
            public static void Close(AutomationElement window) => Invoke(Require("btnClose", window));
        }

        public class LicenseRequest
        {
            /// <summary>Открыть окно запроса лицензии (Help / Request license)</summary>
            public static AutomationElement Open() => MainMenu.OpenRequestLicense();

            /// <summary>Поле Email</summary>
            public static AutomationElement EmailBox(AutomationElement window) => Require("tbEmail", window);

            /// <summary>Закрыть окно</summary>
            public static void Close(AutomationElement window) => Invoke(Require("btnClose", window));
        }
        #endregion
    }
}
