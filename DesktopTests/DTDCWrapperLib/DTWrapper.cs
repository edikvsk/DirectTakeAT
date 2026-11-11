using FlaUI.Core.AutomationElements;
using FlaUI.Core.Capturing;
using FlaUI.Core.Definitions;
using FlaUI.UIA3.Patterns;
using FlaUI.Core.Conditions;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DTDCWrapperLib
{
    public abstract class DTWrapper : Core
    {
        static Window? MainWindowDT = Core.MainWindow;
        static string DTDefaultPath = @"C:\Program Files (x86)\Medialooks\Direct Take\Binaries\DirectTake.exe";
        /// <summary>
        /// Можно задать кастомный путь к экзешнику DT
        /// </summary>
        public static string PathToDT
        {
            get { return DTDefaultPath; }
            set { DTDefaultPath = value; }
        }
        public class MainMenu : Core.MainMenu
        {
            /// <summary>
            /// Выход
            /// </summary>
            public static void Exit()
            {
                Exit("Direct Take Message");
            }
            /// <summary>
            /// Восстановить файлы
            /// </summary>
            /// <param name="path_to_folder">Путь к папке с файлами</param>
            public static void FileRecovery(string path_to_folder)
            {
                AutomationElement? File = Expand("File");
                InvokeByName(File, "File Recovery");

                AutomationElement? FileRecovery = WaitUntilChildAppears(MainWindowDT, "File Recovery");

                InvokeByAutomationId(FileRecovery, "browseButton");
                AutomationElement? SelectFolder = WaitUntilChildAppears(FileRecovery, "Select Folder");

                AutomationElement? EditFolder = SelectFolder?.FindFirstChild(Condition => Condition.ByAutomationId("1152"));
                EditFolder?.Patterns.Value.Pattern.SetValue(path_to_folder);
                InvokeByName(SelectFolder, "Select Folder");

                InvokeByName(FileRecovery, "Check and Restore");

                AutomationElement? DTMessage = WaitUntilChildAppears(MainWindowDT, "Direct Take Message");
                InvokeByName(DTMessage, "OK");
            }
            /// <summary>
            /// Кнопка Contact Support
            /// </summary>
            public static void ContactSupport()
            {
                AutomationElement? Help = Expand("Help");
                InvokeByName(Help, "Contact Support");
            }
            /// <summary>
            /// Кнопка Request a License
            /// </summary>
            /// <param name="email">e-mail</param>
            public static void RequestLicense(string email)
            {
                RequestLicense(email, "Direct Take");
            }

            /// <summary>
            /// Кнопка About
            /// </summary>
            public static void About()
            {
                AutomationElement? Help = Expand("Help");
                InvokeByName(Help, "About");
            }
        }
        public class Sources : Core.Sources { }
        public class Conversion 
        {
            public Resolution resolution;
            public FrameRate frameRate;
            public Interlacing interlacing;
            public SampleRate sampleRate;
            public AudioChannels audioChannels;
            public Bits bits;
        }
        public class Destinations : Core.Destinations
        {
            /// <summary>
            /// Сетевой стриминг
            /// </summary>
            /// <param name="preset">Имя пресета</param>
            /// <param name="url">URL дестинейшена</param>
            /// <param name="key">Ключ</param>
            /// <param name="destName">Имя дестинейшена</param>
            public static void NetworkStreaming(string preset, string url, string key = "", string destName = "")
            {
                AutomationElement? Group = GetCorrectGroup("Destination settings");
                // Select network streaming
                AutomationElement? cbDestType = Group?.FindFirstChild(Condition => Condition.ByClassName("ComboBox"));
                cbDestType?.Patterns.ExpandCollapse.Pattern.Expand();
                AutomationElement[]? cbDestTypeItems = cbDestType?.FindAllChildren(Condition => Condition.ByClassName("ListBoxItem"));
                cbDestTypeItems?[1].Patterns.SelectionItem.Pattern.Select();
                cbDestType?.Patterns.ExpandCollapse.Pattern.Collapse();

                // cbPresets
                if (preset != "")
                {
                    SetComboboxItem(Group, "cbPresets", preset);
                }

                // tbUrl
                if (url != "")
                {
                    AutomationElement? tbUrl = Group?.FindFirstChild(Condition => Condition.ByAutomationId("tbUrl"));
                    tbUrl?.Patterns.Value.Pattern.SetValue(url);
                }

                // Stream Key 
                if (key != "")
                {
                    AutomationElement? tbKey = Group?.FindAllChildren(Condition => Condition.ByClassName("TextBox")).Where(Item => Item.AutomationId == "").First();
                    tbKey?.Patterns.Value.Pattern.SetValue(key);
                }

                // Destination name
                if (destName != "")
                {
                    AutomationElement? tbName = Group?.FindFirstChild(Condition => Condition.ByAutomationId("tbName"));
                    tbName?.Patterns.Value.Pattern.SetValue(destName);
                }

                // Save 
                InvokeByName(Group, "Save Destination");
            }

            /// <summary>
            /// Проверить настройки видео и аудио конверсии в UI
            /// </summary>
            /// <param name="settings">Ожидаемые настройки конверсии</param>
            public static void VerifyConversionSettings(Conversion settings)
            {
                AutomationElement? Group = GetCorrectGroup("Destinations");
                AutomationElement? lvDest = Group?.FindFirstChild(Condition => Condition.ByClassName("ListView"));
                AutomationElement[]? Dest = lvDest?.FindAllChildren(Condition => Condition.ByClassName("ListBoxItem"));

                // Добавляем определение индекса (например, 0 для первого элемента)
                int index = 0;
                Dest?[index].Click();

                AutomationElement? ButtonEdit = Dest?[index].FindFirstChild(Condition => Condition.ByHelpText("Edit destination"));
                ButtonEdit?.Patterns.Invoke.Pattern.Invoke();

                AutomationElement? ButtonAdd = Group?.FindFirstChild(Condition => Condition.ByHelpText("Edit destination"));
                ButtonAdd?.Patterns.Invoke.Pattern.Invoke();

                AutomationElement? destinationGroup = GetCorrectGroup("Destination settings");

                // Открываем окно редактирования конверсии
                AutomationElement? editButton = destinationGroup?.FindFirstChild(c => c.ByHelpText("Edit destination conversion"));
                editButton?.Patterns.Invoke.Pattern.Invoke();

                // Получаем группу с настройками конверсии
                AutomationElement? conversionGroup = GetCorrectGroup("Enable converting settings");

                try
                {
                    // Проверяем, что конверсия включена
                    AutomationElement? checkBox = conversionGroup?.FindFirstChild(c => c.ByAutomationId("cbIsEnabled"));
                    Assert.AreEqual(ToggleState.On, checkBox?.Patterns.Toggle.Pattern.ToggleState,
                        "Конверсия должна быть включена");

                    // Получаем все комбобоксы с настройками
                    AutomationElement[]? comboBoxes = conversionGroup?.FindAllChildren(c => c.ByClassName("ComboBox"));
                    FieldInfo[] fields = settings.GetType().GetFields();

                    for (int i = 0; i < fields.Length && comboBoxes != null && i < comboBoxes.Length; i++)
                    {
                        int expectedValue = Convert.ToInt32(fields[i].GetValue(settings));
                        AutomationElement comboBox = comboBoxes[i];

                        // Раскрываем комбобокс для получения текущего значения
                        comboBox.Patterns.ExpandCollapse.Pattern.Expand();

                        // Получаем выбранный элемент
                        AutomationElement[]? items = comboBox.FindAllChildren(c => c.ByClassName("ListBoxItem"));
                        AutomationElement? selectedItem = items?.FirstOrDefault(item =>
                            item.Patterns.SelectionItem.Pattern.IsSelected == true);

                        // Закрываем комбобокс
                        comboBox.Patterns.ExpandCollapse.Pattern.Collapse();

                        // Проверяем, что выбранный элемент соответствует ожидаемому
                        if (selectedItem != null && items != null)
                        {
                            int actualIndex = Array.IndexOf(items, selectedItem);
                            Assert.AreEqual(expectedValue, actualIndex,
                                $"Неверное значение для {fields[i].Name}. Ожидалось: {expectedValue}, получено: {actualIndex}");
                        }
                        else
                        {
                            Assert.Fail($"Не удалось найти выбранный элемент в комбобоксе {fields[i].Name}");
                        }
                    }
                }
                finally
                {
                    // Закрываем окно настроек (без сохранения)
                    InvokeByName(conversionGroup, "Cancel");
                }
            }
            /// <summary>
            /// Включить (выключить, если уже была включена) видео и аудио конверсию
            /// </summary>
            /// <param name="settings">Настройки видео и аудио конверсии</param>
            public static void OnOffConversion(Conversion? settings)
            {
                AutomationElement? Group = GetCorrectGroup("Destination settings");
                if (settings != null)
                {
                    // Edit destination conversion
                    AutomationElement? Button = Group?.FindFirstChild(Condition => Condition.ByHelpText("Edit destination conversion"));
                    Button?.Patterns.Invoke.Pattern.Invoke();
                        
                    //Conversion Settings
                    AutomationElement? ConversionGroup = GetCorrectGroup("Enable converting settings");
                    // Checkbox
                    AutomationElement? CheckBox = ConversionGroup?.FindFirstChild(Condition => Condition.ByAutomationId("cbIsEnabled"));
                    CheckBox?.Patterns.Toggle.Pattern.Toggle();

                    // Set if enabled
                    if (CheckBox?.Patterns.Toggle.Pattern.ToggleState == ToggleState.On)
                    {
                        AutomationElement[]? ComboBoxes = ConversionGroup?.FindAllChildren(Condition => Condition.ByClassName("ComboBox"));
                        FieldInfo[] finfos = settings.GetType().GetFields();
                        int i = 0;
                        foreach (var fieldname in finfos)
                        {
                            int index = Convert.ToInt32(fieldname.GetValue(settings));
                            AutomationElement? Combobox = ComboBoxes?[i];
                            Combobox?.Patterns.ExpandCollapse.Pattern.Expand();
                            AutomationElement[]? ListItems = Combobox?.FindAllChildren(Condition => Condition.ByClassName("ListBoxItem"));
                            ListItems?[index].WaitUntilEnabled();
                            ListItems?[index].WaitUntilClickable();
                            ListItems?[index].Patterns.SelectionItem.Pattern.Select();
                            Combobox?.Patterns.ExpandCollapse.Pattern.Collapse();
                            i++;
                        }
                    }
                    // Save conversion
                    InvokeByName(ConversionGroup, "Save");
                }
            }
            /// <summary>
            /// Запись локального файла
            /// </summary>
            /// <param name="preset">Имя пресета</param>
            /// <param name="locationFolder">Папка для записи</param>
            /// <param name="destName">Имя дестинейшена</param>
            /// <param name="postCapturing">Пост-капчуринг (Не реализовано!!!)</param>
            /// <param name="overWrite">Перезаписывать существующие файлы</param>
            /// <param name="autoSplit">Сплитить запись каждые (в формате 00:00:00)</param>
            /// <param name="namingTemplate">Кликает по кнопочкам шаблона</param>
            public static void FileRecording(string preset, string locationFolder = "", string destName = "", string postCapturing = "", bool overWrite = false, string autoSplit = "", string namingTemplate = "")
            {
                AutomationElement? Group = GetCorrectGroup("Destination settings");
                // Select file recording
                AutomationElement? cbDestType = Group?.FindFirstChild(Condition => Condition.ByClassName("ComboBox"));
                cbDestType?.Patterns.ExpandCollapse.Pattern.Expand();
                AutomationElement[]? cbDestTypeItems = cbDestType?.FindAllChildren(Condition => Condition.ByClassName("ListBoxItem"));
                cbDestTypeItems?[0].Patterns.SelectionItem.Pattern.Select();
                cbDestType?.Patterns.ExpandCollapse.Pattern.Collapse();

                // cbPresets
                if (preset != "")
                {
                    SetComboboxItem(Group, "cbPresets", preset);
                }

                // browseButton
                if (locationFolder != "")
                {
                    InvokeByAutomationId(Group, "browseButton");
                    AutomationElement? SelectFolder = WaitUntilChildAppears(MainWindowDT, "Select Folder");
                    AutomationElement? EditFolder = SelectFolder?.FindFirstChild(Condition => Condition.ByAutomationId("1152"));
                    EditFolder?.Patterns.Value.Pattern.SetValue(locationFolder);
                    InvokeByName(SelectFolder, "Select Folder");
                }

                // postCapturing
                if (postCapturing != "")
                {
                    SetComboboxItem(Group, "cbPostCapturingActions", postCapturing);
                }

                // Overwrite existing files
                if (overWrite != false)
                {
                    AutomationElement? CheckBox = Group?.FindFirstChild(Condition => Condition.ByName("Overwrite existing files"));
                    CheckBox?.Patterns.Toggle.Pattern.Toggle();
                }

                //tbSplit
                if (autoSplit != "")
                {
                    AutomationElement? tbName = Group?.FindFirstChild(Condition => Condition.ByAutomationId("tbSplit"));
                    tbName?.Patterns.Value.Pattern.SetValue(autoSplit);
                }

                // Destination name
                if (destName != "")
                {
                    AutomationElement? tbName = Group?.FindFirstChild(Condition => Condition.ByAutomationId("tbName"));
                    tbName?.Patterns.Value.Pattern.SetValue(destName);
                }

                // namingTemplate          
                if (namingTemplate != "")
                {
                    AutomationElement? crtl = Group?.FindFirstChild(Condition => Condition.ByAutomationId("crtlNamingTemplate"));
                    AutomationElement[]? buttons = crtl?.FindAllChildren(Condition => Condition.ByClassName("Button"));
                    string[] templates = namingTemplate.Split(',');
                    foreach (string temp in templates)
                    {
                        foreach (var but in buttons)
                        {
                            if (but.Name.ToLower().Contains(temp.ToLower()))
                            {
                                but.Patterns.Invoke.Pattern.Invoke();
                                break;
                            }
                        }
                    }
                }
                
                // Save 
                InvokeByName(Group, "Save Destination");
            }

            /// <summary>
            /// Получить список доступных форматов в пресетах для Local File Recorder
            /// </summary>
            /// <returns>List строк, представляющих доступные форматы</returns>
            public static List<string> GetAvailableFormats()
            {
                var Group = GetCorrectGroup("Destination settings");

                // Убедиться, что выбран Local File Recorder (первый элемент в списке)
                var cbDestType = Group?.FindFirstChild(c => c.ByControlType(FlaUI.Core.Definitions.ControlType.ComboBox));
                cbDestType?.AsComboBox().Expand();
                var cbDestTypeItems = cbDestType?.AsComboBox().Items;
                cbDestTypeItems?[0].Select(); // Выбираем "Local File Recorder"
                cbDestType?.AsComboBox().Collapse();

                // Находим комбобокс с форматами
                var presetGroup = GetCorrectGroup("Preset settings");
                var cbFormats = presetGroup?.FindFirstChild(c => c.ByAutomationId("cbFormats"));

                cbFormats?.AsComboBox().Expand();

                // Получаем все элементы списка
                var formatItems = cbFormats?.AsComboBox().Items;

                var formats = new List<string>();
                if (formatItems != null)
                {
                    foreach (var item in formatItems)
                    {
                        formats.Add(item.Name); // ✅ В FlaUI — это просто .Name
                    }
                }

                cbFormats?.AsComboBox().Collapse();

                return formats;
            }

            /// <summary>
            /// Добавить новый пресет
            /// </summary>
            /// <param name="name">Имя пресета</param>
            /// <param name="container">Видео контейнер (выбор из списка по первому совпадению имени)</param>
            /// <param name="videoCodec">Видео кодек (выбор из списка по первому совпадению имени)</param>
            /// <param name="videoBitrate">Видео битрейт, например 5М</param>
            /// <param name="keyFrameInt">GOP (фреймов)</param>
            /// <param name="audioCodec">Аудио кодек (выбор из списка по первому совпадению имени)</param>
            /// <param name="audioBitrate">Аудио битрейт, например 192k</param>
            /// <param name="startTimecode">Стартовый таймкод (выбор из списка, например embedded или system time)</param>
            /// <param name="config">Конфига райтера</param>
            /// <returns>Возвращает строку конфиги райтера</returns>
            public static string AddPreset(string name, string container, string videoCodec, string videoBitrate = "", string keyFrameInt = "", string audioCodec = "", string audioBitrate = "", string startTimecode = "", string config = "", bool requireSaved = true)
            {
                AutomationElement? Group = GetCorrectGroup("Destination settings");

                // If network streaming
                string[] listOfStrings = { "streaming", "srt", "rtp", "rtmp", "udp", "rist", "icecast", "rtsp", "live", "apple", "dash", "http" };
                if (listOfStrings.Any(s => container.ToLower().Contains(s.ToLower())))
                {
                    // Select network streaming
                    AutomationElement? cbDestType = Group?.FindFirstChild(Condition => Condition.ByClassName("ComboBox"));
                    cbDestType?.Patterns.ExpandCollapse.Pattern.Expand();
                    AutomationElement[]? cbDestTypeItems = cbDestType?.FindAllChildren(Condition => Condition.ByClassName("ListBoxItem"));
                    cbDestTypeItems?[1].Patterns.SelectionItem.Pattern.Select();
                    cbDestType?.Patterns.ExpandCollapse.Pattern.Collapse();
                }

                // Add new preset
                AutomationElement? AddButton = Group?.FindFirstChild(Condition => Condition.ByHelpText("Add a new preset"));
                AddButton?.Patterns.Invoke.Pattern.Invoke();

                // Get preset group
                AutomationElement? PresetGroup = GetCorrectGroup("Preset settings");

                // tbPresetName
                if (name != "")
                {
                    AutomationElement? tbPresetName = PresetGroup?.FindFirstChild(Condition => Condition.ByAutomationId("tbPresetName"));
                    tbPresetName?.Patterns.Value.Pattern.SetValue(name);
                }

                // cbFormats
                if (container != "")
                {
                    SetComboboxItem(PresetGroup, "cbFormats", container);
                }

                // cbVideoCodec
                if (videoCodec != "")
                {
                    SetComboboxItem(PresetGroup, "cbVideoCodec", videoCodec);
                }

                // tbVideoBitrate
                if (videoBitrate != "")
                {
                    AutomationElement? tbVideoBitrate = PresetGroup?.FindFirstChild(Condition => Condition.ByAutomationId("tbVideoBitrate"));
                    tbVideoBitrate?.Patterns.Value.Pattern.SetValue(videoBitrate);
                }

                // tbVideoKeyFrameInterval
                if (keyFrameInt != "")
                {
                    AutomationElement? tbVideoKeyFrameInterval = PresetGroup?.FindFirstChild(Condition => Condition.ByAutomationId("tbVideoKeyFrameInterval"));
                    tbVideoKeyFrameInterval?.Patterns.Value.Pattern.SetValue(keyFrameInt);
                }

                // cbAudioCodec
                if (audioCodec != "")
                {
                    SetComboboxItem(PresetGroup, "cbAudioCodec", audioCodec);
                }

                // tbAudioBitrate
                if (audioBitrate != "")
                {
                    AutomationElement? tbAudioBitrate = PresetGroup?.FindFirstChild(Condition => Condition.ByAutomationId("tbAudioBitrate"));
                    if (tbAudioBitrate != null)
                    {
                        tbAudioBitrate.Patterns.Value.Pattern.SetValue(audioBitrate);
                    }
                }

                // cbTimecode
                if (startTimecode != "")
                {
                    if (startTimecode.Contains(":"))
                    {
                        SetComboboxItem(PresetGroup, "cbTimecode", "manual");
                        AutomationElement? tbManualTimecode = PresetGroup?.FindFirstChild(Condition => Condition.ByAutomationId("tbManualTimecode"));
                        tbManualTimecode?.Patterns.Value.Pattern.SetValue(startTimecode);
                    }
                    else
                    {
                        SetComboboxItem(PresetGroup, "cbTimecode", startTimecode);
                    }
                }

                // config   
                AutomationElement? tbConfig = PresetGroup?.FindAllChildren(Condition => Condition.ByClassName("TextBox")).Where(Item => Item.AutomationId == "").First();
                if (config != "")
                {
                    tbConfig?.Patterns.Value.Pattern.SetValue(tbConfig?.Patterns.Value.Pattern.Value + " " + config);
                }
                else
                {
                    config = tbConfig?.Patterns.Value.Pattern.Value;
                }

                InvokeByName(PresetGroup, "Save Preset");

                // A validation popup (for example, for a duplicate name) is short-lived.
                // Return control to the negative test immediately so that it can read the
                // popup instead of spending five seconds waiting for the editor to close.
                if (!requireSaved)
                {
                    Console.WriteLine($"Save was invoked for preset '{name}'; validation is expected.");
                    return config;
                }

                // Saving is asynchronous. Do not open the destination preset list until
                // the editor has closed and Direct Take has published the new preset.
                DateTime saveDeadline = DateTime.UtcNow.AddSeconds(5);
                while (GetCorrectGroup("Preset settings") != null && DateTime.UtcNow < saveDeadline)
                {
                    System.Threading.Thread.Sleep(100);
                }

                if (GetCorrectGroup("Preset settings") != null)
                {
                    throw new TimeoutException($"Preset '{name}' was not saved within 5000 ms.");
                }

                return config;
            }

        }
        public class Channels : Core.Channels
        {
            /// <summary>
            /// Старт записи
            /// </summary>
            /// <param name="chNumber">Номер канала (нумерация с 0, слева направо, сверху вниз)</param>
            public static void StartRecording(int chNumber, int timeoutMilliseconds = 10000, bool requireRecordingState = true)
            {
                AutomationElement? Group = GetCorrectGroup("Image");
                AutomationElement[]? AllImages = Group?.FindAllChildren(Condition => Condition.ByClassName("Image"));
                AutomationElement? channelImage = AllImages?.ElementAtOrDefault(chNumber);
                if (channelImage == null)
                    throw new InvalidOperationException($"Channel image {chNumber} was not found.");

                channelImage.Click();

                DateTime deadline = DateTime.UtcNow.AddMilliseconds(timeoutMilliseconds);
                AutomationElement? startButton = null;
                do
                {
                    AutomationElement[] buttons = Group?.FindAllChildren(Condition => Condition.ByClassName("Button"))
                        ?? Array.Empty<AutomationElement>();
                    startButton = buttons
                        .Where(button => button.HelpText == "Start recording")
                        .ElementAtOrDefault(chNumber);

                    if (startButton?.IsEnabled == true)
                        break;

                    System.Threading.Thread.Sleep(200);
                }
                while (DateTime.UtcNow < deadline);

                if (startButton?.IsEnabled != true)
                    throw new TimeoutException($"Start recording button for channel {chNumber} was not enabled within {timeoutMilliseconds} ms.");

                startButton.Patterns.Invoke.Pattern.Invoke();

                // Negative validation tests deliberately expect Direct Take to reject
                // the start request and display a message instead of entering Recording.
                if (!requireRecordingState)
                {
                    Console.WriteLine($"Start recording invoked for channel {chNumber}; recording-state check is disabled.");
                    return;
                }

                // A successful start replaces the Start button with the Stop button.
                // Without this check encoder initialization errors look like output-file timeouts.
                deadline = DateTime.UtcNow.AddMilliseconds(timeoutMilliseconds);
                do
                {
                    AutomationElement[] buttons = Group?.FindAllChildren(Condition => Condition.ByClassName("Button"))
                        ?? Array.Empty<AutomationElement>();
                    AutomationElement? stopButton = buttons
                        .Where(button => button.HelpText == "Stop recording")
                        .ElementAtOrDefault(chNumber);

                    if (stopButton?.IsEnabled == true)
                    {
                        Console.WriteLine($"Recording started for channel {chNumber}.");
                        return;
                    }

                    System.Threading.Thread.Sleep(200);
                }
                while (DateTime.UtcNow < deadline);

                string popupText = DTWrapper.GetPopupText();
                string details = string.IsNullOrWhiteSpace(popupText) ? "No error popup was detected." : $"Popup: {popupText}";
                throw new TimeoutException($"Channel {chNumber} did not enter recording state within {timeoutMilliseconds} ms. {details}");
            }
            /// <summary>
            /// Единый метод для трех действий
            /// </summary>
            /// <param name="chNumber">Номер канала (нумерация с 0, слева направо, сверху вниз)</param>
            /// <param name="mode">Действие (pause, stop или split)</param>
            public static void PauseStopSplit(int chNumber, string mode = "")
            {
                AutomationElement? Group = GetCorrectGroup("Image");
                AutomationElement[]? AllImages = Group?.FindAllChildren(Condition => Condition.ByClassName("Image"));
                AllImages?[chNumber].Click();

                AutomationElement[]? AllButtons = Group?.FindAllChildren(Condition => Condition.ByClassName("Button"));
                List<AutomationElement> StopButtons = new List<AutomationElement>();
                List<AutomationElement> PauseButtons = new List<AutomationElement>();
                List<AutomationElement> SplitButtons = new List<AutomationElement>();

                foreach (var button in AllButtons)
                {
                    if (button.HelpText == "Stop recording")
                    {
                        StopButtons?.Add(button);
                    }
                    else if (button.HelpText == "Pause recording")
                    {
                        PauseButtons?.Add(button);
                    }
                    else if (button.HelpText == "Split recording")
                    {
                        SplitButtons?.Add(button);
                    }
                }

                if (mode.ToLower() == "stop")
                {
                    if (StopButtons?.ElementAtOrDefault(chNumber) != null)
                        StopButtons?[chNumber].Patterns.Invoke.Pattern.Invoke();
                }
                else if (mode.ToLower() == "pause")
                {
                    if (PauseButtons?.ElementAtOrDefault(chNumber) != null)
                        PauseButtons?[chNumber].Patterns.Invoke.Pattern.Invoke();
                }
                else if (mode.ToLower() == "split")
                {
                    if (SplitButtons?.ElementAtOrDefault(chNumber) != null)
                        SplitButtons?[chNumber].Patterns.Invoke.Pattern.Invoke();
                }
            }
        }

        #region Core
        /// <summary>
        /// Запуск DT
        /// </summary>
        public static void RunAndCaptureDT()
        {
            ClearInstances("DirectTake");
            // Переменная окружения DIRECTTAKE_EXE задаёт другую сборку
            string? custom = Environment.GetEnvironmentVariable("DIRECTTAKE_EXE");
            if (!string.IsNullOrWhiteSpace(custom))
                DTDefaultPath = custom;
            MainWindowDT = LaunchApp(DTDefaultPath);
        }
        /// <summary>
        /// Нажимает ОК в вылезшем информационном окне
        /// </summary>
        /// <returns>Возвращает текст информационного сообщения</returns>
        public static string OkForMessageWindow(int timeoutMilliseconds = -1)
        {
            return OkForMessageWindow("Direct Take", timeoutMilliseconds);
        }
        /// <summary>
        /// Нажимает Continue Trial в триальном окне
        /// </summary>
        public static void ContinueTrial()
        {
            ContinueTrial(MainWindowDT, "Direct Take License");
        }
        /// <summary>
        /// Нажимает Purchase License в триальном окне
        /// </summary>
        public static void PurchaseLicense()
        {
            PurchaseLicense(MainWindowDT, "Direct Take License");
        }
        /// <summary>
        /// Нажимает Contact Sales в триальном окне
        /// </summary>
        public static void ContactSales()
        {
            ContactSales(MainWindowDT, "Direct Take License");
        }
        /// <summary>
        /// Закрыть (через крестик)
        /// </summary>
        /// <param name="confirm">Да/Нет</param>
        public static void CloseApp(bool confirm = true)
        {
            CloseApp(MainWindowDT, "Direct Take Message", confirm);
        }
        /// <summary>
        /// Развернуть
        /// </summary>
        public static void RestoreApp()
        {
            RestoreApp(MainWindowDT);
        }
        /// <summary>
        /// Свернуть
        /// </summary>
        public static void MinimizeApp()
        {
            MinimizeApp(MainWindowDT);
        }
        /// <summary>
        /// Полный экран (скрывает сорсы и дестинейшены)
        /// </summary>
        public static void ToggleFullScreen()
        {
            ToggleFullScreen(MainWindowDT);
        }

        /// <summary>
        /// Выбрать кол-во отображаемых каналов в приложении
        /// </summary>
        /// <param name="view">0 - один, 1 - четыре, 2 - девять, 3 - шестнадцать</param>
        public static void SetViewMode(int view = 0)
        {
            SetViewMode(MainWindowDT, view);
        }
        /// <summary>
        /// Возвращает информацию с нижней панели (CPU usage и т.п.)
        /// </summary>
        /// <returns></returns>
        public static string GetInfoFromBottom()
        {
            return GetInfoFromBottom(MainWindowDT);
        }
        #endregion

        #region DT_specifics

        /// <summary>
        /// Выбор каналов для синхронной записи
        /// </summary>
        /// <param name="channels">Массив выбранных каналов (нумерация с 0), -1 для выбора всех каналов</param>
        public static void SyncChannels(params int[] channels)
        {
            ToggleByAutomationId(MainWindowDT, "SyncListButton");
            AutomationElement? PopupWindow = GetOnePopupWindow(MainWindowDT);

            if (channels[0] == -1)
            {
                InvokeByName(PopupWindow, "Enable All");
            }
            else
            {
                AutomationElement? List = PopupWindow?.FindFirstChild(Condition => Condition.ByClassName("ListView"));
                AutomationElement[]? ListItems = List?.FindAllChildren(Condition => Condition.ByClassName("ListBoxItem"));

                AutomationElement? CheckBox = null;
                for (int i = 0; i < channels.Length; i++)
                {
                    AutomationElement? item = ListItems?[channels[i]];
                    CheckBox = item?.FindFirstChild(Condition => Condition.ByClassName("CheckBox"));
                    try
                    {
                        CheckBox?.WaitUntilEnabled(TimeSpan.FromSeconds(5));
                        CheckBox?.Patterns?.Toggle.Pattern.Toggle();
                    }
                    catch { }
                }
            }
        }
        /// <summary>
        /// Старт/продолжение синхронной записи
        /// </summary>
        public static void SyncStart()
        {
            InvokeByAutomationId(MainWindowDT, "btnSyncStart");
        }

        /// <summary>
        /// Единый метод для трех действий (пауза, стоп, сплит) для синхронной записи
        /// </summary>
        /// <param name="mode">Действие (pause, stop или split)</param>
        public static void SyncPauseStopSplit(string mode = "")
        {
            AutomationElement[]? AllButtons = MainWindowDT?.FindAllChildren(Condition => Condition.ByClassName("Button"));
            AutomationElement? StopButton = null;
            AutomationElement? PauseButton = null;
            AutomationElement? SplitButton = null;

            foreach (var button in AllButtons ?? Array.Empty<AutomationElement>())
            {
                if (button.HelpText == "Stop synchronous recording")
                {
                    StopButton = button;
                }
                else if (button.HelpText == "Pause synchronous recording")
                {
                    PauseButton = button;
                }
                else if (button.HelpText == "Split synchronous recording")
                {
                    SplitButton = button;
                }
            }

            if (mode.ToLower() == "stop")
            {
                StopButton?.Patterns.Invoke.Pattern.Invoke();
            }
            else if (mode.ToLower() == "pause")
            {
                PauseButton?.Patterns.Invoke.Pattern.Invoke();
            }
            else if (mode.ToLower() == "split")
            {
                SplitButton?.Patterns.Invoke.Pattern.Invoke();
            }
        }

        /// <summary>
        /// Кнопка Schedule. Отменяет шедулинг, если уже был включен
        /// </summary>
        /// <param name="startTime">Стартовое время в "HH:MM" формате, "-1" для сброса (крестик)</param>
        /// <param name="stopTime">Время остановки в "HH:MM" формате, "-1" для сброса (крестик)</param>
        /// <param name="channels">Режим: 0 - In Sync only, 1 - All Channels</param>
        public static void Schedule(string startTime, string stopTime, int channels = 0)
        {
            // Open Popup
            InvokeByAutomationId(MainWindowDT, "btnSchedule");
            AutomationElement? PopupWindow = GetOnePopupWindow(MainWindowDT);

            // Cancel
            AutomationElement? Cancel = PopupWindow?.FindFirstChild(Condition => Condition.ByName("Cancel"));
            if (Cancel != null)
            {
                InvokeByName(PopupWindow, "Cancel");
            }
            else
            {
                // Channels        
                AutomationElement? List = PopupWindow?.FindFirstChild(Condition => Condition.ByClassName("ComboBox"));
                List.WaitUntilEnabled();
                List.WaitUntilClickable();
                List?.Patterns.ExpandCollapse.Pattern.Expand();
                AutomationElement[]? ListItems = List?.FindAllChildren(Condition => Condition.ByClassName("ListBoxItem"));
                ListItems?[channels].WaitUntilEnabled();
                ListItems?[channels].WaitUntilClickable();
                ListItems?[channels].Patterns.SelectionItem.Pattern.Select();
                List?.Patterns.ExpandCollapse.Pattern.Collapse();

                //// Cross Buttons
                AutomationElement[]? Buttons = PopupWindow?.FindAllChildren(Condition => Condition.ByClassName("Button"));

                // Start time
                AutomationElement? TimePicker = PopupWindow?.FindFirstChild(Condition => Condition.ByClassName("TimePicker"));
                TimePicker.WaitUntilEnabled();
                AutomationElement? StartHour = TimePicker?.FindFirstChild(Condition => Condition.ByAutomationId("Hour"));
                AutomationElement? StartMinute = TimePicker?.FindFirstChild(Condition => Condition.ByAutomationId("Minute"));

                if (!String.IsNullOrEmpty(startTime))
                {
                    if (startTime == "-1")
                    {
                        Buttons?[0].WaitUntilClickable();
                        Buttons?[0].Patterns.Invoke.Pattern.Invoke();
                    }
                    else
                    {
                        StartHour.WaitUntilEnabled();
                        StartMinute.WaitUntilEnabled();
                        StartHour?.Patterns.Value.Pattern.SetValue(startTime.Split(':')[0]);
                        StartMinute?.Patterns.Value.Pattern.SetValue(startTime.Split(':')[1]);

                        StartHour?.Focus();
                        StartMinute?.Focus();
                    }
                }

                //Stop time
                AutomationElement? StopTimePicker = PopupWindow?.FindFirstChild(Condition => Condition.ByAutomationId("stopTimePicker"));
                StopTimePicker.WaitUntilEnabled();
                AutomationElement? StopHour = StopTimePicker?.FindFirstChild(Condition => Condition.ByAutomationId("Hour"));
                AutomationElement? StopMinute = StopTimePicker?.FindFirstChild(Condition => Condition.ByAutomationId("Minute"));

                if (!String.IsNullOrEmpty(stopTime))
                {
                    if (stopTime == "-1")
                    {
                        Buttons?[1].WaitUntilClickable();
                        Buttons?[1].Patterns.Invoke.Pattern.Invoke();
                    }
                    else
                    {
                        StopHour.WaitUntilEnabled();
                        StopMinute.WaitUntilEnabled();

                        StopHour?.Patterns.Value.Pattern.SetValue(stopTime.Split(':')[0]);
                        StopMinute?.Patterns.Value.Pattern.SetValue(stopTime.Split(':')[1]);

                        StopHour?.Focus();
                        StopMinute?.Focus();
                    }
                }

                // Schedule
                InvokeByName(PopupWindow, "Schedule");
            }
        }

        /// <summary>
        /// Глобальная конверсия
        /// </summary>
        /// <param name="settings">Настройки глобальной конверсии видео и аудио</param>
        public static void ConversionSettings(Conversion settings)
        {
            // Open Popup
            InvokeByAutomationId(MainWindowDT, "btnSettings");
            AutomationElement? PopupWindow = GetOnePopupWindow(MainWindowDT);

            // Enable checkbox
            AutomationElement? CheckBox = PopupWindow?.FindFirstChild(Condition => Condition.ByAutomationId("cbIsEnabled"));
            CheckBox?.Patterns.Toggle.Pattern.Toggle();

            // Set if enabled
            if (CheckBox?.Patterns.Toggle.Pattern.ToggleState == ToggleState.On)
            {
                AutomationElement[]? ComboBoxes = PopupWindow?.FindAllChildren(Condition => Condition.ByClassName("ComboBox"));
                FieldInfo[] finfos = settings.GetType().GetFields();
                int i = 0;
                foreach (var fieldname in finfos)
                {
                    int index = Convert.ToInt32(fieldname.GetValue(settings));
                    AutomationElement? Combobox = ComboBoxes?[i];
                    Combobox?.Patterns.ExpandCollapse.Pattern.Expand();
                    AutomationElement[]? ListItems = Combobox?.FindAllChildren(Condition => Condition.ByClassName("ListBoxItem"));
                    ListItems?[index].WaitUntilEnabled();
                    ListItems?[index].WaitUntilClickable();
                    ListItems?[index].Patterns.SelectionItem.Pattern.Select();
                    Combobox?.Patterns.ExpandCollapse.Pattern.Collapse();
                    i++;
                }
            }

            // Save anyway
            InvokeByAutomationId(PopupWindow, "btnSave");
        }

        /// <summary>
        /// Открывает глобальную конверсию и измеряет её комбобоксы: ширину, редактируемость и ширину самого длинного значения
        /// </summary>
        public static List<(string Longest, double Width, bool Editable, double TextWidth)> MeasureConversionComboBoxes()
        {
            InvokeByAutomationId(MainWindowDT, "btnSettings");
            AutomationElement? PopupWindow = GetOnePopupWindow(MainWindowDT);

            AutomationElement? CheckBox = PopupWindow?.FindFirstChild(Condition => Condition.ByAutomationId("cbIsEnabled"));
            if (CheckBox?.Patterns.Toggle.Pattern.ToggleState != ToggleState.On)
                CheckBox?.Patterns.Toggle.Pattern.Toggle();

            var result = new List<(string, double, bool, double)>();
            foreach (AutomationElement Combobox in PopupWindow?.FindAllChildren(Condition => Condition.ByClassName("ComboBox")) ?? Array.Empty<AutomationElement>())
            {
                bool editable = Combobox.FindFirstDescendant(Condition => Condition.ByControlType(ControlType.Edit)) != null;
                Combobox.Patterns.ExpandCollapse.Pattern.Expand();
                Thread.Sleep(500);
                // Список шире комбобокса, только если значение в нём не помещается: тогда текст имеет свою полную ширину, иначе растянут по списку
                var texts = Combobox.FindAllChildren(Condition => Condition.ByClassName("ListBoxItem"))
                    .Select(item => (item.Name, item.FindFirstDescendant(Condition => Condition.ByControlType(ControlType.Text))?.BoundingRectangle.Width ?? 0))
                    .ToList();
                Combobox.Patterns.ExpandCollapse.Pattern.Collapse();
                var longest = texts.OrderByDescending(text => text.Item2).First();
                result.Add((longest.Name, Combobox.BoundingRectangle.Width, editable, longest.Item2));
            }
            return result;
        }

        #endregion

    }
}
