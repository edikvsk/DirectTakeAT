using FlaUI.Core.AutomationElements;
using FlaUI.Core.Capturing;
using FlaUI.Core.Definitions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DTDCWrapperLib
{
    public abstract class DCWrapper : Core
    {
        static Window? MainWindowDC = Core.MainWindow;
        static string DCDefaultPath = @"C:\Program Files (x86)\Medialooks\Direct Convert\Binaries\DirectConvert.exe";
        /// <summary>
        /// Можно задать кастомный путь к экзешнику DC
        /// </summary>
        public static string PathToDC
        {
            get { return DCDefaultPath; }
            set { DCDefaultPath = value; }
        }
        public class MainMenu : Core.MainMenu
        {
            /// <summary>
            /// Выход
            /// </summary>
            public static void Exit()
            {
                Exit("Direct Convert Message");
            }
            /// <summary>
            /// Кнопка Support
            /// </summary>
            public static void Support()
            {
                AutomationElement? Help = Expand("Help");
                InvokeByName(Help, "Support");
            }
            /// <summary>
            /// Кнопка User Guide
            /// </summary>
            public static void UserGuide()
            {
                AutomationElement? Help = Expand("Help");
                InvokeByName(Help, "User Guide");
            }
            /// <summary>
            /// Кнопка Request a License
            /// </summary>
            /// <param name="email">e-mail</param>
            public static void RequestLicense(string email)
            {
                RequestLicense(email, "Direct Convert");
            }  
            public class PreferencesWindow : Core.MainMenu.PreferencesWindow
            {
                /// <summary>
                /// Все четыре чекбокса в разделе System настраиваются одним методом
                /// </summary>
                /// <param name="loadLast">"Load last project on startup"</param>
                /// <param name="checkValid">"Always check input streams are valid"</param>
                /// <param name="sendMultiview">"Send multiview as NDI stream"</param>
                /// <param name="runAtStartup">"Run at the system startup"</param>
                public static void System(bool loadLast, bool checkValid, bool sendMultiview, bool runAtStartup)
                {
                    System(loadLast, checkValid, runAtStartup);

                    // Send multiview as NDI stream
                    AutomationElement? chBox = PrefTab?.FindFirstChild(Condition => Condition.ByName("Send multiview as NDI stream"));
                    ToggleByState(sendMultiview, chBox);
                }
            }
        }
        public class Sources : Core.Sources { }
        public class Conversion : Core.Conversion 
        {
            public KeyingMode KeyingMode;
            public Resolution Resolution;
            public FrameRate Framerate;
            public Interlacing FieldOrder;
            public PixelFormat PixelFormat;
            public SampleRate SampleRate;
            public AudioChannels Channels;
            public Bits Bits;
        }
        public class Destinations : Core.Destinations
        {
            /// <summary>
            /// Настройки дестинейшена
            /// </summary>
            /// <param name="videoDevice">Имя девайса</param>
            /// <param name="destName">Имя дестинейшена</param>
            /// <param name="settings">Настройки аудио и видео конверсии</param>
            public static void DestinationSettings(string videoDevice, string destName = "", Conversion? settings = null)
            {
                AutomationElement? Group = GetCorrectGroup("Destination settings");

                if (!string.IsNullOrEmpty(videoDevice))
                    SetComboboxItem(Group, "cbVideoDevices", videoDevice);

                if (!string.IsNullOrEmpty(destName))
                {
                    var tbName = Group?.FindFirstChild(Condition => Condition.ByAutomationId("tbName"));
                    tbName?.Patterns.Value.Pattern.SetValue(destName);
                }

                var checkBox = Group?.FindFirstChild(Condition => Condition.ByAutomationId("cbIsEnabled"));

                if (settings != null)
                {
                    // Включаем настройки конверсии, если они переданы
                    if (checkBox?.Patterns.Toggle.Pattern.ToggleState == ToggleState.Off)
                        checkBox?.Patterns.Toggle.Pattern.Toggle();

                    if (checkBox?.Patterns.Toggle.Pattern.ToggleState == ToggleState.On)
                    {
                        var comboBoxes = Group?.FindAllChildren(Condition => Condition.ByClassName("ComboBox"))
                            ?? Array.Empty<AutomationElement>();

                        if (comboBoxes.Length < 9) // ожидаем 9 ComboBox'ов
                        {
                            Assert.Fail($"Недостаточно ComboBox'ов: найдено {comboBoxes.Length}, требуется минимум 9.");
                            return;
                        }

                        // Перечисляем нужные поля в порядке, соответствующем UI
                        var fields = new[]
                        {
                    typeof(Conversion).GetField(nameof(settings.KeyingMode))!,
                    typeof(Conversion).GetField(nameof(settings.Resolution))!,
                    typeof(Conversion).GetField(nameof(settings.Framerate))!,
                    typeof(Conversion).GetField(nameof(settings.FieldOrder))!,
                    typeof(Conversion).GetField(nameof(settings.PixelFormat))!,
                    typeof(Conversion).GetField(nameof(settings.SampleRate))!,
                    typeof(Conversion).GetField(nameof(settings.Channels))!,
                    typeof(Conversion).GetField(nameof(settings.Bits))!
                };

                        for (int i = 0; i < fields.Length; i++)
                        {
                            // Получаем значение enum и приводим к int для выбора в ComboBox
                            object? value = fields[i].GetValue(settings);
                            if (value == null)
                            {
                                Assert.Fail($"Значение для параметра {fields[i].Name} не задано.");
                                return;
                            }

                            int index = (int)value;
                            int comboBoxIndex = i + 1; // ComboBox'ы начинаются со второго элемента

                            if (comboBoxIndex >= comboBoxes.Length)
                            {
                                Assert.Fail($"Индекс ComboBox #{comboBoxIndex} выходит за границы массива (всего: {comboBoxes.Length}).");
                                return;
                            }

                            var combobox = comboBoxes[comboBoxIndex];

                            try
                            {
                                combobox?.Patterns.ExpandCollapse.Pattern.Expand();
                                var listItems = combobox?.FindAllChildren(Condition => Condition.ByClassName("ListBoxItem"));

                                if (listItems == null || index < 0 || index >= listItems.Length)
                                {
                                    Assert.Fail($"Не удалось выбрать элемент {index} в ComboBox #{comboBoxIndex}. Доступно: {listItems?.Length ?? 0}");
                                    return;
                                }

                                listItems[index].WaitUntilEnabled();
                                listItems[index].WaitUntilClickable();
                                listItems[index].Patterns.SelectionItem.Pattern.Select();
                                combobox?.Patterns.ExpandCollapse.Pattern.Collapse();
                            }
                            catch (Exception ex)
                            {
                                Assert.Fail($"Ошибка при настройке ComboBox #{comboBoxIndex}: {ex.Message}");
                                return;
                            }
                        }
                    }
                }
                else
                {
                    // Если настроек нет — отключаем конверсию
                    if (checkBox?.Patterns.Toggle.Pattern.ToggleState == ToggleState.On)
                        checkBox?.Patterns.Toggle.Pattern.Toggle();
                }

                // Сохраняем настройки дестинейшена
                InvokeByName(Group, "Save Destination");
            }
        }

        public class Channels : Core.Channels
        {
            /// <summary>
            /// Стартует (или стопает, если уже стартовала) конверсию
            /// </summary>
            /// <param name="chNumber">Номер канала (нумерация с 0, считаем слева направо, сверху вниз)</param>
            public static void StartStopConverting(int chNumber)
            {
                AutomationElement? Group = GetCorrectGroup("Image");
                AutomationElement[]? AllImages = Group?.FindAllChildren(Condition => Condition.ByClassName("Image"));
                AllImages?[chNumber].Click();

                AutomationElement[]? AllButtons = Group?.FindAllChildren(Condition => Condition.ByClassName("Button"));
                List<AutomationElement> StartButtons = new List<AutomationElement>();
                List<AutomationElement> StopButtons = new List<AutomationElement>();
                List<AutomationElement> AudioButtons = new List<AutomationElement>();
                foreach (var button in AllButtons)
                {
                    if (button.HelpText == "Start converting")
                    {
                        StartButtons?.Add(button);
                    }
                    else if (button.HelpText == "Stop converting")
                    {
                        StopButtons?.Add(button);
                    }
                    else if (button.HelpText == "")
                    {
                        AudioButtons?.Add(button);
                    }
                }

                if (StopButtons?.ElementAtOrDefault(chNumber) != null)
                    StopButtons?[chNumber].Patterns.Invoke.Pattern.Invoke();
                else
                {
                    if (StartButtons[chNumber].IsEnabled)
                        StartButtons?[chNumber].Patterns.Invoke.Pattern.Invoke();
                }

            }

        }

        #region Core
        /// <summary>
        /// Запуск DC
        /// </summary>
        public static void RunAndCaptureDC()
        {
            ClearInstances("DirectConvert");
            MainWindowDC = LaunchApp(DCDefaultPath);
        }
        /// <summary>
        /// Нажимает ОК в вылезшем информационном окне
        /// </summary>
        /// <returns>Возвращает текст информационного сообщения</returns>
        public static string OkForMessageWindow()
        {
            return OkForMessageWindow("Direct Convert");
        }
        /// <summary>
        /// Нажимает Continue Trial в триальном окне
        /// </summary>
        public static void ContinueTrial()
        {
            ContinueTrial(MainWindowDC, "Direct Convert License");
        }
        /// <summary>
        /// Нажимает Purchase License в триальном окне
        /// </summary>
        public static void PurchaseLicense()
        {
            PurchaseLicense(MainWindowDC, "Direct Convert License");
        }
        /// <summary>
        /// Нажимает Contact Sales в триальном окне
        /// </summary>
        public static void ContactSales()
        {
            ContactSales(MainWindowDC, "Direct Convert License");
        }
        /// <summary>
        /// Закрыть (через крестик)
        /// </summary>
        /// <param name="confirm">Да/Нет</param>
        public static void CloseApp(bool confirm = true)
        {
            CloseApp(MainWindowDC, "Direct Convert Message", confirm);
        }
        /// <summary>
        /// Развернуть
        /// </summary>
        public static void RestoreApp()
        {
            RestoreApp(MainWindowDC);
        }
        /// <summary>
        /// Свернуть
        /// </summary>
        public static void MinimizeApp()
        {
            MinimizeApp(MainWindowDC);
        }
        /// <summary>
        /// Полный экран (скрывает сорсы и дестинейшены)
        /// </summary>
        public static void ToggleFullScreen()
        {
            ToggleFullScreen(MainWindowDC);
        }

        /// <summary>
        /// Выбрать кол-во отображаемых каналов в приложении
        /// </summary>
        /// <param name="view">0 - один, 1 - четыре, 2 - девять, 3 - шестнадцать</param>
        public static void SetViewMode(int view = 0)
        {
            SetViewMode(MainWindowDC, view);
        }
        /// <summary>
        /// Возвращает информацию с нижней панели (CPU usage и т.п.)
        /// </summary>
        /// <returns></returns>
        public static string GetInfoFromBottom()
        {
            return GetInfoFromBottom(MainWindowDC);
        }
        #endregion

        #region DС_specifics

        #endregion
    }
}
