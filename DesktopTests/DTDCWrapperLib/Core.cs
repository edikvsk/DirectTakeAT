using FlaUI.Core.AutomationElements;
using FlaUI.Core.Capturing;
using FlaUI.Core.Definitions;
using FlaUI.Core.Tools;
using FlaUI.UIA3;
using System.Diagnostics;
using System.Drawing.Imaging;
using System.Drawing;
using System.Windows.Forms;


namespace DTDCWrapperLib
{

    public abstract class Core
    {

        #region General

        // Таймаут
        /// <summary>
        /// Глобальный таймаут (в мс) для всех методов, ждущих появления всплывающего окна. По умолчанию - 1000 мс
        /// </summary>
        public static int DefaultTimeout { get; set; } = 1000;

        // Названия кодеков в UI были изменены, но часть regression-матриц всё ещё
        // использует прежние пользовательские названия. Явные алиасы позволяют
        // выбирать тот же кодек, не ослабляя проверку до неоднозначного совпадения.
        private static readonly IReadOnlyDictionary<string, string> ComboboxItemAliases =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["Cisco OpenH264 Encoder"] = "H.264 AVC (Cisco OpenH264, SW)",
                ["Intel QuickSync SW H.264 Encoder"] = "H.264 AVC (Intel QuickSync, SW)",
                ["Intel QuickSync HW H.264 Encoder"] = "H.264 AVC (Intel QuickSync, HW)",
                ["Intel QuickSync HEVC Encoder"] = "H.265 HEVC (Intel QuickSync, HW)",
                ["NVIDIA NVEnc H.264 Encoder"] = "H.264 AVC (NVIDIA NVENC, HW)",
                ["NVIDIA NVEnc H.264 Lossless Encoder"] = "H.264 AVC (NVIDIA NVENC Lossless, HW)",
                ["NVIDIA NVEnc H.265 (HEVC) Encoder"] = "H.265 HEVC (NVIDIA NVENC, HW)",
                ["NVIDIA NVEnc H.265 (HEVC) Lossless Encoder"] = "H.265 HEVC (NVIDIA NVENC Lossless, HW)",
                ["FFmpeg VPl/MSDK H.264 Encoder"] = "H.264 AVC (FFmpeg VPL-MSDK, HW)",
                ["FFmpeg VPl/MSDK HEVC Encoder"] = "H.265 HEVC (FFmpeg VPL-MSDK, HW)",
                ["libvvenc H.266/VVC Encoder"] = "H.266 VVC (Fraunhofer VVenC, SW)",
                ["MJPEG (Motion JPEG)"] = "MJPEG (Motion JPEG, SW)",
                ["DV Video / DVCPRO-HD"] = "DV / DVCPRO HD (SW)",
                ["Vidvox Hap"] = "Hap (Vidvox, SW)",
                ["NVIDIA NVEnc H.264 Encoder Lossless Encoder"] = "H.264 AVC (NVIDIA NVENC Lossless, HW)"
            };

        // Приложение 
        protected static FlaUI.Core.Application? App;

        // Окно
        protected static Window? MainWindow;

        // Варианты автоматизации. UIA2Automation - для WinForm элементов, UIA3Automation - для WPF элементов
        protected static UIA3Automation Automation_UIA3 = new UIA3Automation();

        /// <summary>
        /// Таймаут (мс) запуска приложения: ожидание готовности и появления главного окна
        /// </summary>
        public static int LaunchTimeout { get; set; } = 45000;

        /// <summary>
        /// Таймаут (мс) на завершение процессов после Kill
        /// </summary>
        public static int CloseTimeout { get; set; } = 10000;

        /// <summary>
        /// Сколько (мс) ждать, пока оставшийся с прошлого теста процесс закроется сам, прежде чем его убить
        /// </summary>
        public static int CloseGracePeriod { get; set; } = 10000;

        // Гасим все предыдущие инстансы:
        protected static void ClearInstances(string name)
        {
            EnsureProcessesClosed(name, 0);
        }

        /// <summary>
        /// Гарантирует, что процессов name не осталось: ждёт gracePeriodMilliseconds, пока они закроются сами,
        /// затем убивает их вместе с дочерними процессами и ждёт CloseTimeout. Если процесс так и не завершился
        /// (например, завис в драйвере устройства), бросает исключение - тест падает сразу с понятной причиной,
        /// а не висит до своего таймаута.
        /// </summary>
        protected static void EnsureProcessesClosed(string name, int gracePeriodMilliseconds)
        {
            if (Process.GetProcessesByName(name).Length == 0)
                return;

            if (gracePeriodMilliseconds > 0)
            {
                Console.WriteLine($"EnsureProcessesClosed: {name} is still running ({DescribeProcesses(name)}), waiting {gracePeriodMilliseconds / 1000} s for it to exit");
                if (WaitForNoProcesses(name, gracePeriodMilliseconds))
                    return;
            }

            foreach (Process proc in Process.GetProcessesByName(name))
            {
                try
                {
                    Console.WriteLine($"EnsureProcessesClosed: killing {name} PID {proc.Id}");
                    proc.Kill(true);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"EnsureProcessesClosed: could not kill {name} PID {proc.Id}: {ex.Message}");
                }
            }

            if (!WaitForNoProcesses(name, CloseTimeout))
            {
                throw new InvalidOperationException(
                    $"{name} could not be closed within {CloseTimeout / 1000} s after Kill: {DescribeProcesses(name)}. " +
                    "The process is probably stuck (for example in a device driver); restart the test machine.");
            }
        }

        static bool WaitForNoProcesses(string name, int timeoutMilliseconds)
        {
            var stopwatch = Stopwatch.StartNew();
            while (Process.GetProcessesByName(name).Length > 0)
            {
                if (stopwatch.ElapsedMilliseconds >= timeoutMilliseconds)
                    return false;
                Thread.Sleep(100);
            }
            return true;
        }

        // PID, время старта и состояние процессов - для сообщений об ошибке
        static string DescribeProcesses(string name)
        {
            var parts = new List<string>();
            foreach (Process proc in Process.GetProcessesByName(name))
            {
                string started = "", responding = "";
                try { started = proc.StartTime.ToString("yyyy-MM-dd HH:mm:ss"); } catch { }
                try { responding = proc.Responding ? "responding" : "not responding"; } catch { }
                parts.Add($"PID {proc.Id} started {started} {responding}".Trim());
            }
            return parts.Count == 0 ? "no process" : string.Join("; ", parts);
        }

        // Тут пока под вопросом этот подход с массивом
        protected static Window? LaunchApp(string name)
        {
            // Предыдущий экземпляр должен быть закрыт: иначе новый не запустится (приложение однокопийное)
            string processName = Path.GetFileNameWithoutExtension(name);
            EnsureProcessesClosed(processName, CloseGracePeriod);

            // Процесс запускается здесь (как Application.Launch), чтобы был доступен код выхода, если он закроется сразу
            Process process = Process.Start(new ProcessStartInfo(name) { WorkingDirectory = ".", UseShellExecute = false })
                ?? throw new InvalidOperationException($"{processName} could not be started.");
            var stopwatch = Stopwatch.StartNew();
            bool idle = false, hasWindow = false;
            try
            {
                idle = process.WaitForInputIdle(LaunchTimeout);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"LaunchApp: {processName} is not ready: {ex.Message}");
            }
            // Ждём главное окно, но не дольше LaunchTimeout и не дольше, чем живёт процесс
            while (stopwatch.ElapsedMilliseconds < LaunchTimeout)
            {
                process.Refresh();
                if (process.HasExited)
                    break;
                if (process.MainWindowHandle != IntPtr.Zero)
                {
                    hasWindow = true;
                    break;
                }
                Thread.Sleep(200);
            }
            if (process.HasExited || !hasWindow)
                throw new InvalidOperationException(DescribeLaunchFailure(processName, process, idle, stopwatch.Elapsed));
            // FlaUI подключается к уже открытому окну (сразу после старта процесс ещё не готов к Attach)
            App = FlaUI.Core.Application.Attach(process.Id);
            Console.WriteLine($"LaunchApp: {processName} main window after {stopwatch.Elapsed.TotalSeconds:0.0} s");
            Thread.Sleep(50);
            Window?[] MainWindows = App.GetAllTopLevelWindows(Automation_UIA3);
            if (MainWindows.Length == 1)
            {
                MainWindows[0]?.WaitUntilEnabled();
                MainWindows[0]?.WaitUntilClickable();
                Thread.Sleep(100);
                MainWindow = MainWindows[0];
                return MainWindow;
            }
            else
            {
                Console.WriteLine("null main window!");
                return null;
            }
        }

        // Почему приложение не открылось: состояние процесса и снимок экрана. Зависший процесс закрывается,
        // чтобы следующий тест начал с чистого состояния.
        static string DescribeLaunchFailure(string processName, Process process, bool idle, TimeSpan elapsed)
        {
            string state;
            if (process.HasExited)
                state = $"the process exited with code {process.ExitCode} (0x{process.ExitCode:X8})";
            else
            {
                string responding = "";
                try { responding = process.Responding ? "responding" : "not responding"; } catch { }
                state = $"the process PID {process.Id} is running, {(idle ? "idle" : "busy")}, {responding}, no main window";
            }

            string screenshot = "";
            try
            {
                screenshot = Path.Combine(Path.GetTempPath(), $"LaunchFailure_{processName}_{DateTime.Now:yyyyMMdd_HHmmss}.png");
                Capture.Screen().ToFile(screenshot);
            }
            catch (Exception ex)
            {
                screenshot = $"not saved ({ex.Message})";
            }

            try
            {
                EnsureProcessesClosed(processName, 0);
            }
            catch (Exception ex)
            {
                state += $"; {ex.Message}";
            }

            string message = $"{processName} did not open its main window within {elapsed.TotalSeconds:0} s: {state}. Screenshot: {screenshot}";
            Console.WriteLine("LaunchApp: " + message);
            return message;
        }

        // Message Window
        protected static string OkForMessageWindow(string product, int timeoutMilliseconds = -1)
        {
            AutomationElement? MessageWindow = WaitUntilChildAppears(MainWindow, product + " Message", timeoutMilliseconds);
            var te = MessageWindow?.FindFirstChild(Condition => Condition.ByClassName("TextBlock"));
            string message = te?.Name ?? "";
            InvokeByName(MessageWindow, "OK");
            return message;
        }

        // btnClose
        protected static void CloseApp(Window? window, string name, bool confirm)
        {
            try
            {
                InvokeByAutomationId(window, "btnClose");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"CloseApp: Failed to click btnClose: {ex.Message}. Attempting to reacquire main window...");
                Window? refreshed = RefreshMainWindow();
                if (refreshed != null)
                {
                    window = refreshed;
                    InvokeByAutomationId(window, "btnClose");
                }
                else
                {
                    Console.WriteLine("CloseApp: Could not reacquire main window, skipping UI close.");
                    return;
                }
            }

            AutomationElement? MessageWindow = WaitUntilChildAppears(window, name);

            string btnName = "No";
            if (confirm)
                btnName = "Yes";

            InvokeByName(MessageWindow, btnName);
        }

        protected static Window? RefreshMainWindow()
        {
            try
            {
                if (App == null)
                {
                    Console.WriteLine("RefreshMainWindow: App is null, cannot refresh.");
                    return null;
                }

                var windows = App.GetAllTopLevelWindows(Automation_UIA3);
                if (windows.Length > 0)
                {
                    var fresh = windows[0];
                    fresh?.WaitUntilEnabled();
                    fresh?.WaitUntilClickable();
                    MainWindow = fresh;
                    Console.WriteLine("RefreshMainWindow: Successfully reacquired main window.");
                    return fresh;
                }
                else
                {
                    Console.WriteLine("RefreshMainWindow: No top-level windows found.");
                    return null;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"RefreshMainWindow: Failed to reacquire window: {ex.Message}");
                return null;
            }
        }

        // btnRestore
        protected static void RestoreApp(Window? window)
        {
            InvokeByAutomationId(window, "btnRestore");
        }

        // btnMinimize
        protected static void MinimizeApp(Window? window)
        {
            InvokeByAutomationId(window, "btnMinimize");
        }

        #endregion

        #region Getters
        /// <summary>
        /// Получить объект главного окна программы
        /// </summary>
        /// <returns></returns>
        public static AutomationElement? GetMainWindow ()
        {
            return MainWindow;
        }

        /// <summary>
        /// Получить инфу о сорсе (имя и тип)
        /// </summary>
        /// <param name="index">Индекс сорса, нумерация с 0</param>
        /// <returns></returns>
        public static string GetSourceInfo(int index)
        {
            string res = "";
            AutomationElement? Group = GetCorrectGroup("Sources");
            AutomationElement? lvSources = Group?.FindFirstChild(Condition => Condition.ByAutomationId("lvSources"));
            AutomationElement[]? Sources = lvSources?.FindAllChildren(Condition => Condition.ByClassName("ListBoxItem"));

            AutomationElement[]? info = Sources?.ElementAtOrDefault(index)?.FindAllChildren();
            if (info != null)
            {
                foreach (var i in info)
                {
                    res += i.Name.ToString() + " ";
                }
            }

            return res;
        }

        /// <summary>
        /// Получить инфу о дестинейшене (имя и тип)
        /// </summary>
        /// <param name="index">Индекс дестинейшена, нумерация с 0</param>
        /// <returns></returns>
        public static string GetDestinationInfo(int index)
        {
            string res = "";
            AutomationElement? Group = GetCorrectGroup("Destinations");
            AutomationElement? lvSources = Group?.FindFirstChild(Condition => Condition.ByClassName("ListView"));
            AutomationElement[]? Sources = lvSources?.FindAllChildren(Condition => Condition.ByClassName("ListBoxItem"));

            AutomationElement[]? info = Sources?.ElementAtOrDefault(index)?.FindAllChildren();
            if (info != null)
            {
                foreach (var i in info)
                {
                    res += i.Name.ToString() + " ";
                }
            }

            return res;
        }

        /// <summary>
        /// Возвращает битмапу с превью
        /// </summary>
        /// <param name="channel">Номер канала, считается слева направо и сверху вниз</param>
        /// <returns></returns>
        public static Bitmap? GetPreviewBitmap(int channel)
        {
            AutomationElement? Group = GetCorrectGroup("Image");
            AutomationElement[]? AllImages = Group?.FindAllChildren(Condition => Condition.ByClassName("Image"));
            var res = AllImages?.ElementAtOrDefault(channel)?.Capture();
            if (res != null)
                return res; 
            else
                return null;
        }

        /// <summary>
        /// Получить текст с вылезшего попапа (тултипа)
        /// </summary>
        /// <returns></returns>
        public static string GetPopupText(int timeoutMilliseconds = -1)
        {
            int timeout = timeoutMilliseconds >= 0 ? timeoutMilliseconds : DefaultTimeout;
            DateTime deadline = DateTime.UtcNow.AddMilliseconds(timeout);

            do
            {
                AutomationElement[] popupWindows = MainWindow?.FindAllChildren(
                    Condition => Condition.ByClassName("Popup")) ?? Array.Empty<AutomationElement>();

                // There can temporarily be more than one Popup in the visual tree.
                // The previous implementation waited for exactly one and could miss
                // a short-lived validation tooltip entirely.
                foreach (AutomationElement popup in popupWindows)
                {
                    AutomationElement? textElement = popup.FindFirstChild(
                        Condition => Condition.ByClassName("TextBlock"));
                    string text = textElement?.Name ?? "";
                    if (!string.IsNullOrWhiteSpace(text))
                    {
                        Console.WriteLine($"GetPopupText: '{text}'");
                        return text;
                    }
                }

                Thread.Sleep(100);
            }
            while (DateTime.UtcNow < deadline);

            Console.WriteLine($"GetPopupText: no popup text found within {timeout}ms");
            return "";
        }

        /// <summary>
        /// Получить инфу о запущенном канале (fps, breaks, drops)
        /// </summary>
        /// <param name="chNumber">Номер канала, считается слева направо и сверху вниз</param>
        /// <returns>Строка, где через пробел есть вся инфа</returns>
        public static string GetChannelInfo(int chNumber)
        {
            AutomationElement? Group = GetCorrectGroup("Image");
            AutomationElement[]? AllImages = Group?.FindAllChildren(Condition => Condition.ByClassName("Image"));
            AllImages?[chNumber].Click();

            AutomationElement[]? AllTextBlocks = Group?.FindAllChildren(Condition => Condition.ByClassName("TextBlock"));
            List<string> TextBlocks = new List<string>();

            foreach (var tb in AllTextBlocks)
            {
                if (tb.AutomationId == "")
                {
                    TextBlocks?.Add(tb.Name);
                }
            }
            return String.Join(" ", TextBlocks.GetRange(chNumber * 9, 9).ToArray());                 
        }

        #endregion

        #region Helpers    
        protected static void InvokeByName(AutomationElement? ae, string name)
        {
            if (ae == null) return;
            AutomationElement? Button = ae.FindFirstChild(Condition => Condition.ByName(name));
            Button?.WaitUntilEnabled();
            Button?.WaitUntilClickable();
            Button?.Patterns.Invoke.Pattern.Invoke();
        }

        protected static void InvokeByAutomationId(AutomationElement? ae, string id)
        {
            if (ae == null) return;
            AutomationElement? Button = ae.FindFirstChild(Condition => Condition.ByAutomationId(id));
            Button?.WaitUntilEnabled();
            Button?.WaitUntilClickable();
            Button?.Patterns.Invoke.Pattern.Invoke();
        }

        protected static void ToggleByAutomationId(AutomationElement? ae, string id)
        {
            AutomationElement? Button = ae?.FindFirstChild(Condition => Condition.ByAutomationId(id));
            Button?.WaitUntilEnabled();
            Button?.WaitUntilClickable();
            Button?.Patterns.Toggle.Pattern.Toggle();
        }

        protected static AutomationElement? GetOnePopupWindow(Window? window)
        {
            AutomationElement[]? PopupWindows = window?.FindAllChildren(Condition => Condition.ByClassName("Popup"));
            int elapsed = 0;
            while ((PopupWindows?.Length != 1) && (elapsed < DefaultTimeout))
            {
                PopupWindows = window?.FindAllChildren(Condition => Condition.ByClassName("Popup"));
                Thread.Sleep(100);
                elapsed += 100;
            }
            AutomationElement? PopupWindow = PopupWindows?.FirstOrDefault();
            return PopupWindow;
        }

        protected static AutomationElement? WaitUntilChildAppears(AutomationElement? ae, string name, int timeoutMilliseconds = -1)
        {
            AutomationElement? res = null;
            int elapsed = 0;
            int retryCount = 0;
            const int maxRetries = 3;
            int timeout = timeoutMilliseconds >= 0 ? timeoutMilliseconds : DefaultTimeout;
            
            do
            {
                try
                {
                    // Проверяем валидность родительского элемента
                    if (ae == null)
                    {
                        Console.WriteLine($"WaitUntilChildAppears: Parent element is null for '{name}'");
                        break;
                    }
                    
                    // Проверяем, что элемент еще доступен
                    try
                    {
                        var testPattern = ae.Name;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"WaitUntilChildAppears: Parent element is no longer valid for '{name}': {ex.Message}");
                        break;
                    }
                    
                    res = ae?.FindFirstChild(Condition => Condition.ByName(name));
                    
                    if (res != null)
                    {
                        // Дополнительная проверка валидности найденного элемента
                        try
                        {
                            var testValue = res.Name;
                            if (!string.IsNullOrEmpty(testValue))
                            {
                                Console.WriteLine($"WaitUntilChildAppears: Found '{name}' after {elapsed}ms");
                                break;
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"WaitUntilChildAppears: Found element '{name}' but it's invalid: {ex.Message}");
                            res = null;
                        }
                    }
                }
                catch (System.Runtime.InteropServices.COMException comEx)
                {
                    retryCount++;
                    Console.WriteLine($"WaitUntilChildAppears: COM exception {retryCount}/{maxRetries} for '{name}': {comEx.Message}");
                    
                    if (retryCount >= maxRetries)
                    {
                        Console.WriteLine($"WaitUntilChildAppears: Max retries exceeded for '{name}'");
                        break;
                    }
                    
                    // Даем дополнительное время на восстановление COM
                    Thread.Sleep(500);
                    continue;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"WaitUntilChildAppears: Unexpected error for '{name}': {ex.Message}");
                    break;
                }
                
                Thread.Sleep(100);
                elapsed += 100;
            }
            while ((res == null) && (elapsed < timeout));
            
            if (res == null)
            {
                Console.WriteLine($"WaitUntilChildAppears: Failed to find '{name}' after {elapsed}ms");
            }
            
            return res;
        }
        protected static AutomationElement? GetCorrectGroup(string type)
        {
            AutomationElement[]? Groups = MainWindow?.FindAllChildren(Condition => Condition.ByClassName("GroupBox"));
            AutomationElement? Group = null;
            foreach (var group in Groups)
            {    
                if (group?.FindFirstChild(Condition => Condition.ByName(type).Or(Condition.ByClassName(type))) != null)
                {
                    Group = group;
                    break;
                }
            }
            return Group;
        }

        protected static void SetComboboxItem(AutomationElement? Group, string aID, string param)
        {
            string searchParam = ComboboxItemAliases.TryGetValue(param, out string? alias)
                ? alias
                : param;
            if (!searchParam.Equals(param, StringComparison.Ordinal))
                Console.WriteLine($"SetComboboxItem: mapping legacy item '{param}' to '{searchParam}'.");

            AutomationElement? cb = Group?.FindFirstChild(Condition => Condition.ByAutomationId(aID));
            if (cb == null)
            {
                throw new InvalidOperationException($"SetComboboxItem: combobox '{aID}' was not found in the requested group.");
            }

            DateTime deadline = DateTime.UtcNow.AddSeconds(5);
            AutomationElement? selectedItem = null;
            AutomationElement[] items = Array.Empty<AutomationElement>();

            do
            {
                cb.Patterns.ExpandCollapse.Pattern.Expand();
                Thread.Sleep(200);
                items = cb.FindAllChildren(Condition => Condition.ByClassName("ListBoxItem"))
                    ?? Array.Empty<AutomationElement>();

                // Prefer an exact name. Contains is retained for existing calls such as
                // "h264" and "huddle", where the test intentionally supplies a fragment.
                selectedItem = items.FirstOrDefault(item =>
                {
                    string childName = item.FindFirstChild()?.Name ?? "";
                    string itemName = item.Name ?? "";
                    return childName.Equals(searchParam, StringComparison.OrdinalIgnoreCase)
                        || itemName.Equals(searchParam, StringComparison.OrdinalIgnoreCase);
                }) ?? items.FirstOrDefault(item =>
                {
                    string childName = item.FindFirstChild()?.Name ?? "";
                    string itemName = item.Name ?? "";
                    return childName.Contains(searchParam, StringComparison.OrdinalIgnoreCase)
                        || itemName.Contains(searchParam, StringComparison.OrdinalIgnoreCase);
                });

                if (selectedItem != null)
                {
                    selectedItem.WaitUntilEnabled();
                    selectedItem.Patterns.SelectionItem.Pattern.Select();
                    if (selectedItem.Patterns.SelectionItem.Pattern.IsSelected)
                        break;
                }

                cb.Patterns.ExpandCollapse.Pattern.Collapse();
                Thread.Sleep(200);
            }
            while (DateTime.UtcNow < deadline);

            Console.WriteLine($"SetComboboxItem: '{aID}' — searching '{param}', found {items.Length} items:");
            foreach (AutomationElement item in items)
            {
                Console.WriteLine($"  item: ae.Name='{item.FindFirstChild()?.Name ?? ""}', line.Name='{item.Name ?? ""}'");
            }

            if (selectedItem == null || !selectedItem.Patterns.SelectionItem.Pattern.IsSelected)
            {
                cb.Patterns.ExpandCollapse.Pattern.Collapse();
                throw new InvalidOperationException(
                    $"SetComboboxItem: item '{param}' was not found or selected in '{aID}' within 5000 ms.");
            }

            Console.WriteLine($"SetComboboxItem: '{param}' selected=True");
            cb.Patterns.ExpandCollapse.Pattern.Collapse();
        }

        #endregion

        #region TrialWindow

        // Continue trial
        protected static void ContinueTrial(Window? window, string name)
        {
            try
            {
                Console.WriteLine($"ContinueTrial: Looking for license window '{name}'");
                
                if (window == null)
                {
                    Console.WriteLine("ContinueTrial: Window is null");
                    return;
                }
                
                Thread.Sleep(1000);
                
                AutomationElement? LicenseWindow = WaitUntilChildAppears(window, name);
                
                if (LicenseWindow == null)
                {
                    Console.WriteLine($"ContinueTrial: License window '{name}' not found");
                    return;
                }

                AutomationElement? continueBtn = LicenseWindow.FindFirstChild(Condition => Condition.ByName("Continue trial"));
                if (continueBtn != null)
                {
                    Console.WriteLine($"ContinueTrial: Found license window, clicking 'Continue trial'");
                    continueBtn.WaitUntilEnabled();
                    continueBtn.WaitUntilClickable();
                    continueBtn.Patterns.Invoke.Pattern.Invoke();
                }
                else
                {
                    Console.WriteLine($"ContinueTrial: 'Continue trial' button not found, clicking 'Close'");
                    InvokeByName(LicenseWindow, "Close");
                }
                
                Thread.Sleep(500);
                
                Console.WriteLine("ContinueTrial: Completed successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ContinueTrial: Error - {ex.Message}");
                throw;
            }
        }

        // Purchase a license
        protected static void PurchaseLicense(Window? window, string name)
        {
            AutomationElement? LicenseWindow = WaitUntilChildAppears(window, name);
            InvokeByName(LicenseWindow, "Purchase a license");
        }

        // contact our sales team
        protected static void ContactSales(Window? window, string name)
        {
            AutomationElement? LicenseWindow = WaitUntilChildAppears(window, name);
            AutomationElement[]? TextItems = LicenseWindow?.FindAllChildren(Condition => Condition.ByClassName("TextBlock"));

            AutomationElement? Button = null;
            for (int i = 0; i < TextItems?.Length; i++)
            {
                AutomationElement? item = TextItems[i];
                Button = item.FindFirstChild(Condition => Condition.ByName("contact our sales team"));
            }

            Button?.WaitUntilEnabled();
            Button?.Patterns.Invoke.Pattern.Invoke();
        }

        #endregion

        #region Menu
        public abstract class MainMenu
        {
            protected static AutomationElement? PrefWindow;
            protected static AutomationElement? PrefTab;

            protected static AutomationElement? Expand(string name)
            {
                AutomationElement? Menu = MainWindow?.FindFirstChild(Condition => Condition.ByAutomationId("Menu"));
                AutomationElement? ae = Menu?.FindFirstChild(Condition => Condition.ByName(name));
                ae?.Patterns.ExpandCollapse.Pattern.Expand();
                return ae;
            }

            #region File
            /// <summary>
            /// Создать новый проект
            /// </summary>
            public static void NewProject()
            {
                AutomationElement? File = Expand("File");
                InvokeByName(File, "New project");
            }
            /// <summary>
            /// Загрузить проект
            /// </summary>
            /// <param name="path_to_proj_file">Путь к файлу проекта</param>
            public static void LoadProject(string path_to_proj_file)
            {
                AutomationElement? File = Expand("File");
                InvokeByName(File, "Load project");

                // window Load Project
                AutomationElement? LoadProject = WaitUntilChildAppears(MainWindow, "Load Project");
                AutomationElement? ComboBox = LoadProject?.FindFirstChild(Condition => Condition.ByAutomationId("1148"));
                AutomationElement? FileName = ComboBox?.FindFirstChild(Condition => Condition.ByAutomationId("1148"));
                FileName?.Patterns.Value.Pattern.SetValue(path_to_proj_file);

                InvokeByName(LoadProject, "Open");
            }
            /// <summary>
            /// Сохранить проект
            /// </summary>
            /// <param name="path_to_proj_file">Путь к файлу проекта</param>
            public static void SaveProject(string path_to_proj_file)
            {
                AutomationElement? File = Expand("File");
                InvokeByName(File, "Save project");

                // window Save Project
                AutomationElement? SaveProject = WaitUntilChildAppears(MainWindow, "Save Project");

                //DUIViewWndClassName
                AutomationElement? Pane = SaveProject?.FindFirstChild(Condition => Condition.ByClassName("DUIViewWndClassName"));
                AutomationElement? ComboBox = Pane?.FindFirstChild(Condition => Condition.ByAutomationId("FileNameControlHost"));
                AutomationElement? FileName = ComboBox?.FindFirstChild(Condition => Condition.ByAutomationId("1001"));
                FileName?.Patterns.Value.Pattern.SetValue(path_to_proj_file);

                InvokeByName(SaveProject, "Save");

            }
            /// <summary>
            /// Открыть недавний проект
            /// </summary>
            /// <param name="index">Индекс в списке недавних, нумерация с 0</param>
            public static void OpenRecent(int index)
            {
                AutomationElement? File = Expand("File");
                AutomationElement? OpenRecent = File?.FindFirstChild(Condition => Condition.ByName("Open Recent"));
                OpenRecent?.Patterns.ExpandCollapse.Pattern.Expand();
                AutomationElement[]? ListItems = OpenRecent?.FindAllChildren(Condition => Condition.ByClassName("MenuItem"));
                ListItems?[index].Patterns.Invoke.Pattern.Invoke();
            }
            /// <summary>
            /// Открыть окно настроек, дальше необходимо работать с подклассом PreferencesWindow
            /// </summary>
            /// <returns></returns>
            public static AutomationElement? Preferences()
            {
                AutomationElement? File = Expand("File");
                InvokeByName(File, "Preferences");
                PrefWindow = WaitUntilChildAppears(MainWindow, "Preferences");
                PrefTab = PrefWindow?.FindFirstChild(Condition => Condition.ByClassName("TabControl")).FindFirstChild(Condition => Condition.ByName("Preferences"));
                return PrefWindow;
            }
            public abstract class PreferencesWindow
            {
                // Helper
                protected static void ToggleByState(bool state, AutomationElement? chBox)
                {
                    if (state == true)
                    {
                        if (chBox?.Patterns.Toggle.Pattern.ToggleState == ToggleState.Off)
                            chBox?.Patterns.Toggle.Pattern.Toggle();
                    }
                    else
                    {
                        if (chBox?.Patterns.Toggle.Pattern.ToggleState == ToggleState.On)
                            chBox?.Patterns.Toggle.Pattern.Toggle();
                    }
                }
                /// <summary>
                /// Сохранить настройки
                /// </summary>
                public static void Save()
                {
                    InvokeByName(PrefWindow, "Save preferences");
                }
                /// <summary>
                /// Закрыть окно настроек (без сохранения)
                /// </summary>
                public static void Close()
                {
                    AutomationElement? Button = PrefWindow?.FindFirstChild(Condition => Condition.ByHelpText("Close"));
                    Button?.Patterns.Invoke.Pattern.Invoke();
                }
                /// <summary>
                /// Частота обновления превью
                /// </summary>
                /// <param name="auto">Чекбокс "Control preview rate automatically"</param>
                /// <param name="updateRate">В случае, если чекбокс false, можно выбрать частоту обновления вручную</param>
                public static void RefreshRate(bool auto, int updateRate = 0)
                {
                    // cbAdjustPreview
                    AutomationElement? chBox = PrefTab?.FindFirstChild(Condition => Condition.ByAutomationId("cbAdjustPreview"));
                    ToggleByState(auto, chBox);
                    if (updateRate != 0)
                    {
                        // viewSlider
                        AutomationElement? viewSlider = PrefTab?.FindFirstChild(Condition => Condition.ByAutomationId("viewSlider"));
                        viewSlider?.Patterns.RangeValue.Pattern.SetValue(updateRate);
                    }
                }
                /// <summary>
                /// Все три чекбокса в разделе Interface настраиваются одним методом
                /// </summary>
                /// <param name="stretch">"Stretch preview video"</param>
                /// <param name="showStat">"Always show statistics"</param>
                /// <param name="showAudioMeters">"Always display audio meters"</param>
                public static void Interface(bool stretch, bool showStat, bool showAudioMeters)
                {
                    // Stretch preview video
                    AutomationElement? chBox1 = PrefTab?.FindFirstChild(Condition => Condition.ByName("Stretch preview video"));
                    ToggleByState(stretch, chBox1);

                    // Always show statistics
                    AutomationElement? chBox2 = PrefTab?.FindFirstChild(Condition => Condition.ByName("Always show recording statistics"));
                    ToggleByState(showStat, chBox2);

                    // Always display audio meters
                    AutomationElement? chBox3 = PrefTab?.FindFirstChild(Condition => Condition.ByName("Always display audio meters"));
                    ToggleByState(showAudioMeters, chBox3);
                }
                /// <summary>
                /// Все три чекбокса в разделе System настраиваются одним методом
                /// </summary>
                /// <param name="loadLast">"Load last project on startup"</param>
                /// <param name="checkValid">"Always check input streams are valid"</param>
                /// <param name="runAtStartup">"Run at the system startup"</param>
                public static void System(bool loadLast, bool checkValid, bool runAtStartup)
                {
                    // Load last project on startup
                    AutomationElement? chBox1 = PrefTab?.FindFirstChild(Condition => Condition.ByName("Load last project on startup"));
                    ToggleByState(loadLast, chBox1);

                    // Always check input streams are valid
                    AutomationElement? chBox2 = PrefTab?.FindFirstChild(Condition => Condition.ByName("Always check input streams are valid"));
                    ToggleByState(checkValid, chBox2);

                    // Run at the system startup
                    AutomationElement? chBox3 = PrefTab?.FindFirstChild(Condition => Condition.ByName("Run at the system startup"));
                    ToggleByState(runAtStartup, chBox3);
                }
                /// <summary>
                /// Указать папку для сборка логов
                /// </summary>
                /// <param name="logPath"></param>
                public static void LogFiles(string logPath)
                {
                    // browseButton
                    InvokeByAutomationId(PrefTab, "browseButton");
                    AutomationElement? SelectFolder = WaitUntilChildAppears(PrefWindow, "Select Folder");
                    AutomationElement? EditFolder = SelectFolder?.FindFirstChild(Condition => Condition.ByAutomationId("1152"));
                    EditFolder?.Patterns.Value.Pattern.SetValue(logPath);
                    InvokeByName(SelectFolder, "Select Folder");
                }
                /// <summary>
                /// Включить REST API
                /// </summary>
                /// <param name="prefix">REST API Prefix</param>
                public static void RESTAPI(string prefix)
                {
                    AutomationElement? RestTab = PrefWindow?.FindFirstChild(Condition => Condition.ByClassName("TabControl")).FindFirstChild(Condition => Condition.ByName("REST API"));
                    // cbEnableRest
                    AutomationElement? chBox = RestTab?.FindFirstChild(Condition => Condition.ByAutomationId("cbEnableRest"));
                    if (prefix != "")
                    {
                        if (chBox?.Patterns.Toggle.Pattern.ToggleState == ToggleState.Off)
                            chBox?.Patterns.Toggle.Pattern.Toggle();
                        AutomationElement? tb = RestTab?.FindFirstChild(Condition => Condition.ByClassName("TextBox"));
                        tb?.Patterns.Value.Pattern.SetValue(prefix);
                    }
                    else
                    {
                        if (chBox?.Patterns.Toggle.Pattern.ToggleState == ToggleState.On)
                            chBox?.Patterns.Toggle.Pattern.Toggle();
                    }
                }
            }

            protected static void Exit(string name)
            {
                AutomationElement? File = Expand("File");
                InvokeByName(File, "Exit");
                AutomationElement? MessageWindow = WaitUntilChildAppears(MainWindow, name);
                InvokeByName(MessageWindow, "Yes");
            }

            #endregion

            #region Help
            protected static void RequestLicense(string email, string product)
            {
                AutomationElement? Help = Expand("Help");
                InvokeByName(Help, "Request a license");

                AutomationElement? LicenseWindow = WaitUntilChildAppears(MainWindow, product + " License");
                AutomationElement? tbEmail = LicenseWindow?.FindFirstChild(Condition => Condition.ByAutomationId("tbEmail"));
                tbEmail?.Patterns.Value.Pattern.SetValue(email);
                InvokeByName(LicenseWindow, "Send a request");

                AutomationElement? MessageWindow = WaitUntilChildAppears(MainWindow, product + " Message");
                InvokeByName(MessageWindow, "OK");
            }
            /// <summary>
            /// Проверить наличие обновлений
            /// </summary>
            public static void CheckForUpdates()
            {
                AutomationElement? Help = Expand("Help");
                InvokeByName(Help, "Check for updates");
            }
            /// <summary>
            /// О продукте
            /// </summary>
            /// <returns>Возвращает весь текст с окна About</returns>
            public static string About()
            {
                AutomationElement? Help = Expand("Help");
                InvokeByName(Help, "About");

                AutomationElement? AboutWindow = WaitUntilChildAppears(MainWindow, "About");

                AutomationElement[]? TextItems = AboutWindow?.FindAllChildren(Condition => Condition.ByClassName("TextBlock"));
                string res = "";

                for (int i = 1; i < TextItems?.Length; i++)
                {
                    res += TextItems[i].Name;
                    res += " ";
                }

                // Крестик
                AutomationElement? Button = AboutWindow?.FindFirstChild(Condition => Condition.ByHelpText("Close"));
                Button?.Patterns.Invoke.Pattern.Invoke();

                return res;
            }

            #endregion
        }
        #endregion

        #region TopPanel

        // FullViewToggleButton
        protected static void ToggleFullScreen(Window? window)
        {
            ToggleByAutomationId(window, "FullViewToggleButton");
        }

        // tbView
        protected static void SetViewMode(Window? window, int view)
        {
            ToggleByAutomationId(window, "tbView");
            AutomationElement? PopupWindow = GetOnePopupWindow(window);
            AutomationElement[]? RBItems = PopupWindow?.FindAllChildren(Condition => Condition.ByClassName("RadioButton"));
            AutomationElement? Button = RBItems?[view];
            
            Button?.WaitUntilEnabled();
            Button?.Patterns?.SelectionItem.Pattern.Select();
        }

        #endregion

        #region LeftPanel
        public abstract class Sources
        {
            protected static void SetSourceType(SourceType sourceType)
            {
                AutomationElement? Group = GetCorrectGroup("Source settings");
                // sourceType
                AutomationElement? cbSourceType = Group?.FindFirstChild(Condition => Condition.ByClassName("ComboBox"));
                cbSourceType?.Patterns.ExpandCollapse.Pattern.Expand();
                AutomationElement[]? cbSourceTypeItems = cbSourceType?.FindAllChildren(Condition => Condition.ByClassName("ListBoxItem"));
                cbSourceTypeItems?[sourceType.ToInt()].Patterns.SelectionItem.Pattern.Select();
                cbSourceType?.Patterns.ExpandCollapse.Pattern.Collapse();
            }

            protected static void OtherSettings(string sourceName, string timecodeSource, string audioDevice, int audioGain, double audioShift, AutomationElement? Group)
            {
                // sourceName
                if (sourceName != "")
                {
                    AutomationElement? tbName = Group?.FindFirstChild(Condition => Condition.ByAutomationId("tbName"));
                    tbName?.Patterns.Value.Pattern.SetValue(sourceName);
                }

                // timecodeSource
                if (timecodeSource != "")
                {
                    // cbLTCTimecode
                    SetComboboxItem(Group, "cbLTCTimecode", timecodeSource);
                }

                // audioDevice
                if (audioDevice != "")
                {
                    SetComboboxItem(Group, "cbAudioDevice", audioDevice);
                }

                // audioGain
                if (audioGain != 0)
                {
                    AutomationElement? slAudioGain = Group?.FindFirstChild(Condition => Condition.ByAutomationId("slAudioGain"));
                    slAudioGain?.Patterns.RangeValue.Pattern.SetValue(audioGain);
                }

                // audioShift
                if (audioShift != 0)
                {
                    AutomationElement? slAudioShift = Group?.FindFirstChild(Condition => Condition.ByAutomationId("slAudioShift"));
                    slAudioShift?.Patterns.RangeValue.Pattern.SetValue(audioShift);
                }

                InvokeByName(Group, "Save Source");
            }

            /// <summary>
            /// Устанавливает изображение "Нет сигнала" по указанному пути.
            /// </summary>
            /// <param name="imagePath">Путь к изображению</param>
            /// <exception cref="InvalidOperationException">
            /// Выбрасывается при невозможности найти необходимые элементы интерфейса
            /// </exception>
            public static void SetNoSignalImage(string imagePath)
            {
                AutomationElement? sourcesGroup = null;
                for (int attempt = 0; attempt < 10; attempt++)
                {
                    sourcesGroup = GetCorrectGroup("Source settings");
                    if (sourcesGroup != null) break;
                    Thread.Sleep(1000);
                }
                if (sourcesGroup == null)
                    throw new InvalidOperationException("Группа 'Source settings' не найдена");

                AutomationElement? browseButton = sourcesGroup.FindFirstChild(
                    Condition => Condition.ByAutomationId("browseButton"));

                if (browseButton == null)
                    throw new InvalidOperationException("Кнопка Browse не найдена (AutomationId='browseButton')");

                browseButton.Patterns.Invoke.Pattern.Invoke();

                AutomationElement? selectImageDialog = WaitUntilChildAppears(MainWindow, "Open");
                if (selectImageDialog == null)
                    throw new InvalidOperationException("Диалоговое окно выбора изображения не появилось");

                AutomationElement? fileNameInput = selectImageDialog.FindFirstChild(
                    Condition => Condition.ByAutomationId("FileNameControlHost"));

                if (fileNameInput == null)
                {
                    AutomationElement? comboBox = selectImageDialog.FindFirstChild(
                        Condition => Condition.ByAutomationId("1148"));
                    fileNameInput = comboBox?.FindFirstChild(Condition => Condition.ByAutomationId("1148"));
                }

                if (fileNameInput == null)
                    throw new InvalidOperationException("Не найдено поле ввода имени файла");

                fileNameInput.Patterns.Value.Pattern.SetValue(imagePath);

                InvokeByName(selectImageDialog, "Open");

                Thread.Sleep(1000);
            }

            /// <summary>
            /// Добавить (если без параметров) или редактировать сорс
            /// </summary>
            /// <param name="index">Индекс сорса для редактирования (нумерация с 0)</param>
            /// <param name="remove">Флаг для удаления</param>
            public static void AddEdit(int index = -1, bool remove = false)
            {
                AutomationElement? Group = GetCorrectGroup("Sources");
                if (index == -1)
                {
                    AutomationElement? ButtonAdd = Group?.FindFirstChild(Condition => Condition.ByHelpText("Add a new source"));
                    ButtonAdd?.Patterns.Invoke.Pattern.Invoke();
                }
                else
                {
                    AutomationElement? lvSources = Group?.FindFirstChild(Condition => Condition.ByAutomationId("lvSources"));
                    AutomationElement[]? Sources = lvSources?.FindAllChildren(Condition => Condition.ByClassName("ListBoxItem"));
                    Sources?[index].Click();
                    AutomationElement? ButtonEdit = Sources?[index].FindFirstChild(Condition => Condition.ByHelpText("Edit source"));             
                    ButtonEdit?.Patterns.Invoke.Pattern.Invoke();

                    // btnRemove
                    if (remove)
                        InvokeByAutomationId(Group, "btnRemove");
                }
            }
            /// <summary>
            /// Добавить/изменить HW сорс
            /// </summary>
            /// <param name="videoDevice">Имя девайса (ищет по первому совпадению, регистронезависимое)</param>
            /// <param name="sourceName">Имя сорса</param>
            /// <param name="videoFormat">Формат сорса</param>
            /// <param name="inputLine">Линия</param>
            /// <param name="timecodeSource">Девайс для LTC таймкода (DT only)</param>
            /// <param name="audioDevice">Аудио девайс</param>
            /// <param name="audioGain">Усиление аудио (допустимые значения от -10 до 60 дБ)</param>
            /// <param name="audioShift">Сдвиг аудио относительно видео (допустимые значения от -1 до 2 сек)</param>
            public static void HWSource(string videoDevice, string sourceName = "", string videoFormat = "", string inputLine = "", string timecodeSource = "", string audioDevice = "", int audioGain = 0, double audioShift = 0)
            {
                SetSourceType(SourceType.Hardware);

                AutomationElement? Group = null;
                for (int attempt = 0; attempt < 10; attempt++)
                {
                    Group = GetCorrectGroup("Source settings");
                    if (Group != null) break;
                    Thread.Sleep(1000);
                }

                if (Group == null)
                    throw new InvalidOperationException("Группа 'Source settings' не найдена для Hardware source");

                // videoDevice
                if (videoDevice != "")
                {
                    SetComboboxItem(Group, "cbVideoDevices", videoDevice);
                }

                // videoFormat
                if (videoFormat != "")
                {
                    SetComboboxItem(Group, "cbVideoFormats", videoFormat);
                }

                // inputLine
                if (inputLine != "")
                {
                    SetComboboxItem(Group, "cbVideoLines2", inputLine);
                }

                // Other
                OtherSettings(sourceName, timecodeSource, audioDevice, audioGain, audioShift, Group);
            }

            /// <summary>
            /// Добавить/изменить NDI сорс
            /// </summary>
            /// <param name="videoLine">Имя NDI стрима</param>
            /// <param name="sourceName">Имя сорса</param>
            /// <param name="timecodeSource">Девайс для LTC таймкода (DT only)</param>
            /// <param name="audioDevice">Аудио девайс</param>
            /// <param name="audioGain">Усиление аудио (допустимые значения от -10 до 60 дБ)</param>
            /// <param name="audioShift">Сдвиг аудио относительно видео (допустимые значения от -1 до 2 сек)</param>
            public static void NDISource(string videoLine, string sourceName = "", string timecodeSource = "", string audioDevice = "", int audioGain = 0, double audioShift = 0)
            {          
                SetSourceType(SourceType.NDI);
                AutomationElement? Group = GetCorrectGroup("Source settings");
                Thread.Sleep(1000);
                // videoLine
                if (videoLine != "")
                {
                    SetComboboxItem(Group, "cbVideoLines", videoLine);
                }

                // Other
                OtherSettings(sourceName, timecodeSource, audioDevice, audioGain, audioShift, Group);
            }
            /// <summary>
            /// Добавить/изменить VT сорс (mp-link)
            /// </summary>
            /// <param name="videoDevice">Имя Mp-link</param>
            /// <param name="sourceName">Имя сорса</param>
            /// <param name="timecodeSource">Девайс для LTC таймкода (DT only)</param>
            /// <param name="audioDevice">Аудио девайс</param>
            /// <param name="audioGain">Усиление аудио (допустимые значения от -10 до 60 дБ)</param>
            /// <param name="audioShift">Сдвиг аудио относительно видео (допустимые значения от -1 до 2 сек)</param>
            public static void VTSource(string videoDevice, string sourceName = "", string timecodeSource = "", string audioDevice = "", int audioGain = 0, double audioShift = 0)
            {
                SetSourceType(SourceType.VideoTransport);
                AutomationElement? Group = GetCorrectGroup("Source settings");

                // videoDevice
                if (videoDevice != "")
                {
                    SetComboboxItem(Group, "cbVideoDevices", videoDevice);
                }

                // Other
                OtherSettings(sourceName, timecodeSource, audioDevice, audioGain, audioShift, Group);
            }
            /// <summary>
            /// Добавить/изменить сетевой сорс (стрим)
            /// </summary>
            /// <param name="url">URL стрима</param>
            /// <param name="sourceName">Имя сорса</param>
            /// <param name="minBuffer">Размер минимального сетевого буфера (в сек)</param>
            /// <param name="audioDevice">Аудио девайс</param>
            /// <param name="audioGain">Усиление аудио (допустимые значения от -10 до 60 дБ)</param>
            /// <param name="audioShift">Сдвиг аудио относительно видео (допустимые значения от -1 до 2 сек)</param>
            public static void NetworkSource(string url, string sourceName = "", double minBuffer = 0, string audioDevice = "", int audioGain = 0, double audioShift = 0)
            {
                SetSourceType(SourceType.NetworkStream);
                AutomationElement? Group = GetCorrectGroup("Source settings");

                // url tbPathToStream
                if (url != "")
                {
                    AutomationElement? tbPathToStream = Group?.FindFirstChild(Condition => Condition.ByAutomationId("tbPathToStream"));
                    tbPathToStream?.Patterns.Value.Pattern.SetValue(url);
                }

                // minBuffer slNetworkBuffer
                if (minBuffer != 0)
                {
                    AutomationElement? slNetworkBuffer = Group?.FindFirstChild(Condition => Condition.ByAutomationId("slNetworkBuffer"));
                    slNetworkBuffer?.Patterns.RangeValue.Pattern.SetValue(minBuffer);
                }

                // Other
                OtherSettings(sourceName, "", audioDevice, audioGain, audioShift, Group);
            }

        }

        #endregion

        #region CenterPanel
        public abstract class Channels
        {
            /// <summary>
            /// Настроить канал
            /// </summary>
            /// <param name="chNumber">Номер канала (нумерация с 0, считается слева направо и сверху вниз)</param>
            /// <param name="sourceIndex">Индекс сорса (нумерация с 0)</param>
            /// <param name="destIndexes">Массив индексов дестинейшенов (нумерация дестинейшенов с 0). Массив позволят выбрать несколько дестинейшенов</param>
            public static void SetChannel(int chNumber, int sourceIndex, int[] destIndexes)
            {
                AutomationElement? Group = GetCorrectGroup("Image");
                //cbPreviewSource
                if (sourceIndex == -1)
                {
                    AutomationElement[]? AllButtons = Group?.FindAllChildren(Condition => Condition.ByClassName("Button"));
                    List<AutomationElement> ResetButtons = new List<AutomationElement>();
                    foreach (var button in AllButtons)
                    {
                        if (button.HelpText == "Reset the source")
                        {
                            ResetButtons?.Add(button);
                        }
                    }
                    if (ResetButtons?.ElementAtOrDefault(chNumber) != null)
                        ResetButtons?[chNumber].Patterns.Invoke.Pattern.Invoke();
                }
                else
                {
                    AutomationElement[]? AllSources = Group?.FindAllChildren(Condition => Condition.ByAutomationId("cbPreviewSource"));
                    if (AllSources[chNumber].IsEnabled)
                    {
                        AllSources?[chNumber].Patterns.ExpandCollapse.Pattern.Expand();
                        AutomationElement[]? Sources = AllSources?[chNumber].FindAllChildren(Condition => Condition.ByClassName("ListBoxItem"));
                        Sources?[sourceIndex].Patterns.SelectionItem.Pattern.Select();
                        AllSources?[chNumber].Patterns.ExpandCollapse.Pattern.Collapse();
                    }
                }

                //cbDestinations
                AutomationElement[]? AllDestinations = Group?.FindAllChildren(Condition => Condition.ByAutomationId("cbDestinations"));
                AllDestinations?[chNumber].Patterns.ExpandCollapse.Pattern.Expand();
                AutomationElement? PopupWindow = GetOnePopupWindow(MainWindow);
                AutomationElement? lbDestinations = PopupWindow?.FindFirstChild(Condition => Condition.ByAutomationId("lbDestinations"));
                AutomationElement[]? Destinations = lbDestinations?.FindAllChildren(Condition => Condition.ByClassName("ListBoxItem"));
                foreach (int i in destIndexes)
                {
                    Destinations?[i].FindFirstChild().Patterns.Toggle.Pattern.Toggle();
                }
                AllDestinations?[chNumber].Patterns.ExpandCollapse.Pattern.Collapse();

            }

            /// <summary>
            /// Переключить аудио на превью (выключит, если включено и наоборот)
            /// </summary>
            /// <param name="chNumber">Номер канала (нумерация с 0, считается слева направо и сверху вниз)</param>
            public static void SwitchAudioPreview(int chNumber)
            {
                AutomationElement? Group = GetCorrectGroup("Image");
                AutomationElement[]? AllImages = Group?.FindAllChildren(Condition => Condition.ByClassName("Image"));
                AllImages?[chNumber].Click();

                AutomationElement[]? AllButtons = Group?.FindAllChildren(Condition => Condition.ByClassName("Button"));
                List<AutomationElement> AudioButtons = new List<AutomationElement>();

                foreach (var button in AllButtons)
                {
                    if (button.HelpText == "")
                    {
                        AudioButtons?.Add(button);
                    }
                }
                if (AudioButtons?.ElementAtOrDefault(chNumber) != null)
                    AudioButtons?[chNumber].Patterns.Invoke.Pattern.Invoke();   
            }

            /// <summary>
            /// Переключить аудио рендерер
            /// </summary>
            /// <param name="chNumber">Номер канала (нумерация с 0, считается слева направо и сверху вниз)</param>
            /// <param name="name">Имя аудио рендерера</param>
            public static void SwitchAudioRenderer(int chNumber, string name)
            {
                AutomationElement? Group = GetCorrectGroup("Image");
                AutomationElement[]? AllImages = Group?.FindAllChildren(Condition => Condition.ByClassName("Image"));
                AllImages?[chNumber].Click();

                AutomationElement[]? AllButtons = Group?.FindAllChildren(Condition => Condition.ByClassName("Button"));
                List<AutomationElement> AudioButtons = new List<AutomationElement>();

                foreach (var button in AllButtons)
                {
                    if (button.HelpText == "")
                    {
                        AudioButtons?.Add(button);
                    }
                }
                if (AudioButtons?.ElementAtOrDefault(chNumber) != null)
                {
                    AudioButtons?[chNumber].RightClick();
                    AudioButtons?[chNumber].RightClick();
                    AutomationElement? PopupWindow = GetOnePopupWindow(MainWindow);
                    AutomationElement? menu = PopupWindow?.FindFirstChild(Condition => Condition.ByClassName("ContextMenu"));
                    AutomationElement? menuItem = menu?.FindFirstChild(Condition => Condition.ByName(name, PropertyConditionFlags.MatchSubstring));
                    menuItem?.Patterns.Invoke.Pattern.Invoke();
                }
            }
        }
        #endregion

        #region RightPanel
        public abstract class Destinations
        {
            /// <summary>
            /// Добавить (если без параметров) или редактировать дестинейшен
            /// </summary>
            /// <param name="index">Номер дестинейшена (нумерация с 0) для редактирования</param>
            /// <param name="remove">Флаг для удаления</param>
            public static void AddEdit(int index = -1, bool remove = false)
            {
                AutomationElement? Group = GetCorrectGroup("Destinations");
                if (index == -1)
                {
                    AutomationElement? ButtonAdd = Group?.FindFirstChild(Condition => Condition.ByHelpText("Add a new destination"));
                    ButtonAdd?.Patterns.Invoke.Pattern.Invoke();
                }
                else
                {
                    AutomationElement? lvDest = Group?.FindFirstChild(Condition => Condition.ByClassName("ListView"));
                    AutomationElement[]? Dest = lvDest?.FindAllChildren(Condition => Condition.ByClassName("ListBoxItem"));
                    Dest?[index].Click();

                    AutomationElement? ButtonEdit = Dest?[index].FindFirstChild(Condition => Condition.ByHelpText("Edit destination"));
                    ButtonEdit?.Patterns.Invoke.Pattern.Invoke();

                    // btnRemove
                    if (remove)
                        InvokeByAutomationId(Group, "btnRemove");
                }
            }
        }
        #endregion

        #region BottomPanel

        protected static string GetInfoFromBottom(Window? window)
        {
            AutomationElement[]? TextItems = window?.FindAllChildren(Condition => Condition.ByClassName("TextBlock"));
            string res = "";

            for (int i = 1; i < TextItems?.Length; i++)
            {
                res += TextItems[i].Name;
                res += " ";
            }

            return res;
        }

        #endregion

        #region Enums
        public enum SourceType
        {
            Hardware = 0,
            NDI = 1,
            VideoTransport = 2,
            NetworkStream = 3
        }

        public enum KeyingMode
        {
            DisableKeying = 0,
            Fill = 1,
            Key = 2
        }

        public class Conversion
        {
            public Resolution resolution;
            public FrameRate frameRate;
            public Interlacing interlacing;
            public PixelFormat pixelFormat;
            public SampleRate sampleRate;
            public AudioChannels audioChannels;
            public Bits bits;

        }
        public enum Resolution
        {
            Original = 0,
            PAL = 1,
            NTSC = 2,
            HD720 = 3,
            FullHD = 4,
            UHD = 5
        }
        public enum FrameRate
        {
            Original = 0,
            _2398 = 1,
            _24 = 2,
            _25 = 3,
            _2997 = 4,
            _30 = 5,
            _50 = 6,
            _5994 = 7,
            _60 = 8
        }
        public enum Interlacing
        {
            Original = 0,
            Progressive = 1,
            TFF = 2,
            BFF = 3,
            Inverse = 4,
        }
        public enum PixelFormat
        {
            Default = 0,
            r210 = 1,
            v210 = 2,
            l420 = 3,
            nv12 = 4,
            yv12 = 5,
            l422 = 6,
            yuy2 = 7,
            yv16 = 8,
            hdyc = 9,
            mjpg = 10,
            yvyu = 11,
            uyvy = 12,
            argb32 = 13,
            rgb8 = 14,
            rgb24 = 15,
            rgb32 = 16
        }
        public enum SampleRate
        {
            Original = 0,
            _48000 = 1,
            _44100 = 2,
        }
        public enum AudioChannels
        {
            Original = 0,
            _1 = 1,
            _2 = 2,
            _4 = 3,
            _6 = 4,
            _8 = 5,
            _16 = 6,
        }
        public enum Bits
        {
            Original = 0,
            _16 = 1,
            _32 = 2,
        }
        #endregion

    }


}
