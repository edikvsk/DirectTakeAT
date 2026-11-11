using MFORMATSLib;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.IO;
using MediaInfoLib;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Diagnostics;
using System.Management;
using System.Text.RegularExpressions;
using System.Text;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using System.Net;
using System.Globalization;
using MPLATFORMLib;
using DTDCWrapperLib;
using static DTDCTests.Helpers;


namespace DTDCTests
{
    public static class Helpers
    {
        private static readonly object _lockObject = new object();
        private static int _ndiDestinationCounter = 0;

        /// <summary>
        /// Создает NDI destination с улучшенным механизмом очистки
        /// </summary>
        /// <param name="baseDestName">Базовое имя NDI destination</param>
        /// <param name="settings">Настройки конверсии (опционально)</param>
        /// <returns>Имя созданного NDI destination</returns>
        public static string CreateNDIDestinationWithCleanup(string baseDestName, DTDCWrapperLib.DCWrapper.Conversion? settings = null)
        {
            try
            {
                // Принудительная очистка NDI сети перед созданием нового destination
                ForceCleanupNDINetwork();
                
                // Генерируем уникальное имя для предотвращения коллизий между тестами
                string destName = GenerateUniqueNDIDestinationName(baseDestName);
                
                DTDCWrapperLib.DCWrapper.Destinations.DestinationSettings(videoDevice: "NDI", destName: destName, settings: settings);
                Console.WriteLine($"Создан NDI destination с именем: {destName}");
                return destName;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при создании NDI destination: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Принудительно очищает NDI сеть от остаточных соединений
        /// </summary>
        private static void ForceCleanupNDINetwork()
        {
            try
            {
                Console.WriteLine("Выполнение принудительной очистки NDI сети...");
                
                // Даем время на завершение предыдущих NDI операций
                System.Threading.Thread.Sleep(2000);
                
                // Принудительно собираем мусор для очистки NDI и BMD ресурсов
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
                
                // Дополнительная очистка BMD ресурсов
                CleanupBMDResources();
                
                // Дополнительная пауза для стабилизации сети
                System.Threading.Thread.Sleep(1000);
                
                Console.WriteLine("Принудительная очистка NDI сети завершена");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при принудительной очистке NDI сети: {ex.Message}");
            }
        }

        /// <summary>
        /// Очищает NDI ресурсы и ждет завершения всех NDI операций
        /// </summary>
        public static async Task CleanupNDIResources()
        {
            try
            {
                // Уменьшаем время ожидания с 5 до 2 секунд
                await Task.Delay(2000);
                
                // Дополнительная очистка BMD ресурсов
                CleanupBMDResources();
                
                Console.WriteLine("Выполнена очистка NDI и BMD ресурсов");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при очистке NDI и BMD ресурсов: {ex.Message}");
            }
        }

        /// <summary>
        /// Принудительно очищает BMD ресурсы между тестами
        /// </summary>
        private static void CleanupBMDResources()
        {
            try
            {
                Console.WriteLine("Выполнение очистки BMD ресурсов...");
                
                // Принудительно собираем мусор для очистки BMD ресурсов
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
                
                // Уменьшаем паузу для освобождения BMD устройств с 2 до 1 секунды
                System.Threading.Thread.Sleep(1000);
                
                Console.WriteLine("Очистка BMD ресурсов завершена");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при очистке BMD ресурсов: {ex.Message}");
            }
        }

        /// <summary>
        /// Генерирует уникальное имя для NDI destination, добавляя счетчик к базовому имени
        /// </summary>
        /// <param name="baseName">Базовое имя NDI destination</param>
        /// <returns>Уникальное имя NDI destination</returns>
        private static string GenerateUniqueNDIDestinationName(string baseName)
        {
            lock (_lockObject)
            {
                _ndiDestinationCounter++;
                return $"{baseName}_{_ndiDestinationCounter}_{DateTime.Now:yyyyMMdd_HHmmss}";
            }
        }

        private static string GetLocalIPv4(NetworkInterfaceType _type)
        {
            string output = "";
            foreach (NetworkInterface item in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (item.NetworkInterfaceType == _type && item.OperationalStatus == OperationalStatus.Up)
                {
                    foreach (UnicastIPAddressInformation ip in item.GetIPProperties().UnicastAddresses)
                    {
                        if (ip.Address.AddressFamily == AddressFamily.InterNetwork && ip.Address.ToString().Contains("192.168."))
                        {
                            output = ip.Address.ToString();
                        }
                    }
                }
            }
            return output;
        }

        public static string getLocalIP()
        {
            return GetLocalIPv4(NetworkInterfaceType.Ethernet);
        }

        public static bool TryToOpenFile(string fileName, string openProps = "")
        {
            MFReaderClass reader = new MFReaderClass();
            try
            {
                reader.ReaderOpen(fileName, openProps);
                Thread.Sleep(100);
                return true;

            }
            catch (Exception)
            {
                return false;
            }
            finally
            {
                reader.ReaderClose();
            }
        }

        public static string GetTempFolder()
        {
            var tempdir = Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "tempfiles");
            Directory.CreateDirectory(tempdir);
            return tempdir;
        }
        public static void CleanTempFolder()
        {
            var tempdir = Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "tempfiles");
            if (Directory.Exists(tempdir))
            {
                try
                {
                    Directory.Delete(tempdir, true);
                }
                catch (Exception ex)
                {
                    Directory.Delete(tempdir, true);
                }
            }
        }
        public static void DeletePresets()
        {
            var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);

            var dtPresets = Path.Combine(appData, "Direct Take\\EncodingPresets.xml");
            if (File.Exists(dtPresets))
                File.Delete(dtPresets);

            var dtProject = Path.Combine(appData, "Direct Take\\last_project.dtproj");
            if (File.Exists(dtProject))
                File.Delete(dtProject);

            var dcProject = Path.Combine(appData, "Direct Convert\\last_project.dcproj");
            if (File.Exists(dcProject))
                File.Delete(dcProject);
        }

        public static bool AreDifferent(Bitmap bitmap1, Bitmap bitmap2)
        {
            // Проверка на null
            if (bitmap1 == null || bitmap2 == null)
                throw new ArgumentNullException(bitmap1 == null ? nameof(bitmap1) : nameof(bitmap2));

            // Проверка размеров изображений
            if (bitmap1.Size != bitmap2.Size)
                return true;

            // Сравнение пикселей
            for (int y = 0; y < bitmap1.Height; y++)
            {
                for (int x = 0; x < bitmap1.Width; x++)
                {
                    Color pixel1 = bitmap1.GetPixel(x, y);
                    Color pixel2 = bitmap2.GetPixel(x, y);

                    if (pixel1.R != pixel2.R || pixel1.G != pixel2.G || pixel1.B != pixel2.B || pixel1.A != pixel2.A)
                        return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Получает цвет пикселя из изображения по относительным координатам (x, y) в диапазоне [0, 1].
        /// </summary>
        public static Color GetPixelColor(Bitmap bitmap, double relativeX, double relativeY)
        {
            ArgumentNullException.ThrowIfNull(bitmap);

            if (relativeX < 0 || relativeX > 1 || double.IsNaN(relativeX))
                throw new ArgumentOutOfRangeException(nameof(relativeX), "Coordinate must be in the range [0, 1].");
            if (relativeY < 0 || relativeY > 1 || double.IsNaN(relativeY))
                throw new ArgumentOutOfRangeException(nameof(relativeY), "Coordinate must be in the range [0, 1].");

            // A relative coordinate of 1 refers to the last pixel, not to Width/Height,
            // which are already outside Bitmap bounds.
            int x = Math.Min((int)(relativeX * bitmap.Width), bitmap.Width - 1);
            int y = Math.Min((int)(relativeY * bitmap.Height), bitmap.Height - 1);
            Color color = bitmap.GetPixel(x, y);

            // Отладочная информация
            Console.WriteLine($"Capturing pixel at absolute coordinates ({x}, {y}) with color: {color}");

            return color;
        }

        /// <summary>
        /// Проверяет, видны ли аудиометры на изображении превью.
        /// </summary>
        /// <param name="bitmap">Изображение превью</param>
        /// <returns>True, если аудиометры видны; иначе False.</returns>

        private readonly struct ColumnStats
        {
            public ColumnStats(double grayRatio, double colorRatio, double panelRatio)
            {
                GrayRatio = grayRatio;
                ColorRatio = colorRatio;
                PanelRatio = panelRatio;
            }

            public double GrayRatio { get; }
            public double ColorRatio { get; }
            public double PanelRatio { get; }
        }

        public sealed class AudioMetersAnalysis
        {
            public bool IsVisible { get; init; }
            public double GrayRatio { get; init; }
            public double ColoredRatio { get; init; }
            public double PanelRatio { get; init; }
            public int StrongColumns { get; init; }
            public int ColoredColumns { get; init; }
            public double PanelCoverage { get; init; }
            public Rectangle Area { get; init; }
            public string AreaName { get; init; } = "";
            public double VisibilityScore { get; init; }
        }

        public static bool IsAudioMetersVisible(Bitmap bitmap)
        {
            return AnalyzeAudioMeters(bitmap).IsVisible;
        }

        public static AudioMetersAnalysis AnalyzeAudioMeters(Bitmap bitmap)
        {
            if (bitmap == null)
            {
                return new AudioMetersAnalysis
                {
                    IsVisible = false,
                    AreaName = "None"
                };
            }

            int areaWidth = Math.Clamp((int)Math.Round(bitmap.Width * 0.12), 60, 220);
            if (areaWidth > bitmap.Width)
            {
                areaWidth = bitmap.Width;
            }

            Rectangle leftArea = new Rectangle(0, 0, areaWidth, bitmap.Height);
            Rectangle rightArea = new Rectangle(Math.Max(0, bitmap.Width - areaWidth), 0, areaWidth, bitmap.Height);

            var leftAnalysis = AnalyzeMetersArea(bitmap, leftArea, "Left");
            var rightAnalysis = AnalyzeMetersArea(bitmap, rightArea, "Right");

            return leftAnalysis.VisibilityScore >= rightAnalysis.VisibilityScore ? leftAnalysis : rightAnalysis;
        }

        private static AudioMetersAnalysis AnalyzeMetersArea(Bitmap bitmap, Rectangle area, string areaName)
        {
            bool IsMeterGray(Color c)
            {
                int max = Math.Max(c.R, Math.Max(c.G, c.B));
                int min = Math.Min(c.R, Math.Min(c.G, c.B));
                int diff = max - min;
                int avg = (c.R + c.G + c.B) / 3;
                return diff <= 26 && avg >= 45 && avg <= 185;
            }

            bool IsMeterColored(Color c)
            {
                bool isGreen = c.G >= 90 && c.G - Math.Max(c.R, c.B) >= 18;
                bool isYellow = c.R >= 110 && c.G >= 110 && Math.Abs(c.R - c.G) <= 40 && c.B <= 100;
                bool isRed = c.R >= 150 && c.G <= 135 && c.B <= 135;
                return isGreen || isYellow || isRed;
            }

            bool IsPanelPixel(Color c)
            {
                int max = Math.Max(c.R, Math.Max(c.G, c.B));
                int min = Math.Min(c.R, Math.Min(c.G, c.B));
                int diff = max - min;
                int avg = (c.R + c.G + c.B) / 3;
                return avg >= 20 && avg <= 160 && diff <= 80;
            }

            int stepX = Math.Max(1, area.Width / 24);
            int stepY = Math.Max(1, area.Height / 48);

            int totalSamples = 0;
            int grayMatches = 0;
            int coloredMatches = 0;

            int strongColumns = 0;
            int coloredColumns = 0;
            int columnWithPanel = 0;
            int panelMatches = 0;
            List<ColumnStats> columnStats = new List<ColumnStats>();

            for (int x = area.Left; x < area.Right; x += stepX)
            {
                int columnSamples = 0;
                int columnGray = 0;
                int columnColored = 0;
                int columnPanel = 0;

                for (int y = area.Top; y < area.Bottom; y += stepY)
                {
                    Color px = bitmap.GetPixel(x, y);
                    totalSamples++;
                    columnSamples++;

                    if (IsPanelPixel(px))
                    {
                        panelMatches++;
                        columnPanel++;
                    }

                    if (IsMeterGray(px))
                    {
                        grayMatches++;
                        columnGray++;
                    }

                    if (IsMeterColored(px))
                    {
                        coloredMatches++;
                        columnColored++;
                    }
                }

                if (columnSamples > 0)
                {
                    double grayRatioColumn = (double)columnGray / columnSamples;
                    double colorRatioColumn = (double)columnColored / columnSamples;
                    double panelRatioColumn = (double)columnPanel / columnSamples;
                    columnStats.Add(new ColumnStats(grayRatioColumn, colorRatioColumn, panelRatioColumn));

                    if (grayRatioColumn >= 0.45 || (grayRatioColumn + colorRatioColumn) >= 0.55)
                    {
                        strongColumns++;
                    }

                    if (colorRatioColumn >= 0.20)
                    {
                        coloredColumns++;
                    }

                    if (panelRatioColumn >= 0.45)
                    {
                        columnWithPanel++;
                    }
                }
            }

            if (totalSamples == 0)
            {
                return new AudioMetersAnalysis
                {
                    Area = area,
                    AreaName = areaName,
                    VisibilityScore = 0
                };
            }

            double grayRatio = (double)grayMatches / totalSamples;
            double coloredRatio = (double)coloredMatches / totalSamples;
            double panelRatio = (double)panelMatches / totalSamples;

            (double panelCoverage, Rectangle panelRect) = CalculatePanelCoverage(area, columnStats, stepX);

            bool isVisible =
                (grayRatio >= 0.05 && strongColumns >= 2) ||
                (coloredRatio >= 0.04 && coloredColumns >= 1) ||
                ((grayRatio + coloredRatio) >= 0.16 && (strongColumns + coloredColumns) >= 2) ||
                (panelRatio >= 0.08 && (grayRatio >= 0.04 || coloredRatio >= 0.01)) ||
                (panelRatio >= 0.25 && columnWithPanel >= 2 && (grayRatio >= 0.02 || coloredRatio >= 0.01)) ||
                (panelCoverage >= 0.03 && (grayRatio >= 0.03 || coloredRatio >= 0.01));

            double score = (grayRatio + coloredRatio + panelRatio * 0.4 + panelCoverage * 0.6)
                + strongColumns * 0.015 + coloredColumns * 0.03 + columnWithPanel * 0.02;

            return new AudioMetersAnalysis
            {
                IsVisible = isVisible,
                GrayRatio = grayRatio,
                ColoredRatio = coloredRatio,
                PanelRatio = panelRatio,
                PanelCoverage = panelCoverage,
                StrongColumns = strongColumns,
                ColoredColumns = coloredColumns,
                Area = panelRect == Rectangle.Empty ? area : panelRect,
                AreaName = areaName,
                VisibilityScore = score
            };
        }

        private static (double coverage, Rectangle rect) CalculatePanelCoverage(Rectangle area, List<ColumnStats> columns, int stepX)
        {
            if (columns.Count == 0 || stepX <= 0)
            {
                return (0, Rectangle.Empty);
            }

            const double threshold = 0.25;
            int bestStreak = 0;
            int bestStart = -1;
            int currentStreak = 0;
            int currentStart = 0;

            for (int i = 0; i < columns.Count; i++)
            {
                if (columns[i].PanelRatio >= threshold)
                {
                    if (currentStreak == 0)
                    {
                        currentStart = i;
                    }
                    currentStreak++;
                    if (currentStreak > bestStreak)
                    {
                        bestStreak = currentStreak;
                        bestStart = currentStart;
                    }
                }
                else
                {
                    currentStreak = 0;
                }
            }

            if (bestStreak == 0 || bestStart < 0)
            {
                return (0, Rectangle.Empty);
            }

            int widthPx = bestStreak * stepX;
            double coverage = (double)widthPx / Math.Max(1, area.Width);
            int rectLeft = area.Left + (bestStart * stepX);
            Rectangle rect = new Rectangle(rectLeft, area.Top, Math.Min(widthPx, area.Right - rectLeft), area.Height);
            return (coverage, rect);
        }

        /// <summary>
        /// Ожидает появления или исчезновения аудиометров с повторными попытками.
        /// </summary>
        /// <param name="getPreviewBitmap">Функция для получения изображения превью</param>
        /// <param name="expectedVisible">Ожидаемое состояние: true - аудиометры должны быть видны, false - не видны</param>
        /// <param name="maxAttempts">Максимальное количество попыток (по умолчанию 10)</param>
        /// <param name="delayMs">Задержка между попытками в миллисекундах (по умолчанию 500)</param>
        /// <returns>True, если ожидаемое состояние достигнуто; иначе False.</returns>
        public static async Task<bool> WaitForAudioMetersState(
            Func<Bitmap?> getPreviewBitmap,
            bool expectedVisible,
            int maxAttempts = 10,
            int delayMs = 500)
        {
            for (int attempt = 0; attempt < maxAttempts; attempt++)
            {
                await Task.Delay(delayMs);
                
                var bitmap = getPreviewBitmap();
                if (bitmap == null)
                {
                    Console.WriteLine($"Попытка {attempt + 1}/{maxAttempts}: Изображение превью не получено");
                    continue;
                }

                var analysis = AnalyzeAudioMeters(bitmap);
                bool isVisible = analysis.IsVisible;
                string stats = $"gray={analysis.GrayRatio:P1}, color={analysis.ColoredRatio:P1}, panel={analysis.PanelRatio:P1}, panelCover={analysis.PanelCoverage:P1}, strongCols={analysis.StrongColumns}, coloredCols={analysis.ColoredColumns}, area={analysis.AreaName}";

                if (isVisible == expectedVisible)
                {
                    Console.WriteLine($"Попытка {attempt + 1}/{maxAttempts}: Аудиометры в ожидаемом состоянии (видимы: {isVisible}, {stats})");
                    return true;
                }
                
                Console.WriteLine($"Попытка {attempt + 1}/{maxAttempts}: Аудиометры не в ожидаемом состоянии (ожидается: {expectedVisible}, фактически: {isVisible}, {stats})");
            }

            Console.WriteLine($"Не удалось достичь ожидаемого состояния аудиометров после {maxAttempts} попыток");
            return false;
        }

        /// <summary>
        /// Проверяет, являются ли два цвета похожими с учетом допуска.
        /// </summary>
        /// <param name="color1">Первый цвет</param>
        /// <param name="color2">Второй цвет</param>
        /// <returns>True, если цвета похожи; иначе False.</returns>
        public static bool AreColorsSimilar(Color color1, Color color2, int tolerance = 10)
        {
            // Проверяем разницу между компонентами R, G, B
            int rDiff = Math.Abs(color1.R - color2.R);
            int gDiff = Math.Abs(color1.G - color2.G);
            int bDiff = Math.Abs(color1.B - color2.B);

            // Если разница во всех компонентах меньше допуска, цвета считаются похожими
            return rDiff <= tolerance && gDiff <= tolerance && bDiff <= tolerance;
        }

        public static string GetStat(string objName, string propName)
        {
            string res = "";
            MFORMATSLib.IMSenders fact = (MFORMATSLib.IMSenders)new MFORMATSLib.MFFactory();
            fact.SendersGetCount(out var nCount);
            for (int i = 0; i < nCount; i++)
            {
                fact.SendersGetByIndex(i, out var strName, out _, out _);
                if (strName.ToLower().Contains(objName.ToLower()))
                {
                    try
                    {
                        fact.SendersGet(strName, out var sender);
                        if (sender != null)
                        {
                            (sender as MFORMATSLib.IMFProps).PropsGet(propName, out res);
                            break;
                        }
                    }
                    catch { }
                }
            }
            return res;
        }

        public static async Task<double> GetMedianStatAsync(
            string objName,
            string propName,
            int sampleCount = 5,
            int warmupMilliseconds = 1500,
            int sampleIntervalMilliseconds = 400)
        {
            if (sampleCount <= 0)
                throw new ArgumentOutOfRangeException(nameof(sampleCount));

            await Task.Delay(warmupMilliseconds);
            var samples = new List<double>(sampleCount);
            int maxAttempts = sampleCount * 3;

            for (int attempt = 1; attempt <= maxAttempts && samples.Count < sampleCount; attempt++)
            {
                string rawValue = GetStat(objName, propName);
                if (double.TryParse(
                        rawValue,
                        System.Globalization.NumberStyles.Float,
                        System.Globalization.CultureInfo.InvariantCulture,
                        out double value)
                    && value > 0
                    && double.IsFinite(value))
                {
                    samples.Add(value);
                    Console.WriteLine($"{propName} sample {samples.Count}/{sampleCount}: {value:F3}");
                }
                else
                {
                    Console.WriteLine($"Invalid {propName} sample on attempt {attempt}/{maxAttempts}: '{rawValue}'.");
                }

                if (samples.Count < sampleCount)
                    await Task.Delay(sampleIntervalMilliseconds);
            }

            if (samples.Count < sampleCount)
            {
                throw new InvalidOperationException(
                    $"Could not collect {sampleCount} valid samples for '{objName}'/'{propName}'. Collected: {samples.Count}.");
            }

            samples.Sort();
            double median = samples[samples.Count / 2];
            Console.WriteLine($"Median {propName}: {median:F3}; samples: {string.Join(", ", samples.Select(value => value.ToString("F3", System.Globalization.CultureInfo.InvariantCulture)))}");
            return median;
        }

        // Словарь для преобразования видеокодеков
        private static readonly Dictionary<string, string> VideoCodecReplacements = new(StringComparer.OrdinalIgnoreCase)
    {
        { "avc1", "NVIDIA NVEnc H.264 Encoder" },
        { "2", "MPEG-2 Video" },
        { "V_MPEG2", "MPEG-2 Video" },
        { "hev1", "NVIDIA NVEnc H.265 (HEVC) Encoder"},
        { "mp4v-20", "MPEG-4 part 2 Video"},
        { "0D01030102106001-0401020201314001", "NVIDIA NVEnc H.264 Encoder"},
        { "H264", "NVIDIA NVEnc H.264 Encoder" },
        { "HEVC", "NVIDIA NVEnc H.265 (HEVC) Encoder" }
    };

        // Словарь для преобразования аудиокодеков
        private static readonly Dictionary<string, string> AudioCodecReplacements = new(StringComparer.OrdinalIgnoreCase)
    {
        { "MPEG Audio", "MP3" },
        { "Layer 3", "MP3" }
    };

        public static (string format, string duration, string frameRate, string videoCodec, string videoHeight,
    string videoScanType, string audioCodec, string audioChannels, string audioSamplingRate, string audioBitRate)
    GetMediaInfo(string filePath)
        {
            // Инициализация значений по умолчанию
            string format = "Unknown";
            string duration = "Unknown";
            string frameRate = "Unknown";
            string videoCodec = "Unknown";
            string videoHeight = "Unknown";
            string videoScanType = "Unknown";
            string audioCodec = "Unknown";
            string audioChannels = "Unknown";
            string audioSamplingRate = "Unknown";
            string audioBitRate = "Unknown"; // Добавлено новое поле для битрейта

            FileInfo fileInfo = new FileInfo(filePath);
            if (fileInfo.Exists)
            {
                Console.WriteLine($"File found: {filePath}");
                MediaInfo mediainfo = new MediaInfo();
                try
                {
                    mediainfo.Open(filePath);
                    Console.WriteLine("MediaInfo opened successfully.");

                    // Общая информация (General)
                    format = mediainfo.Get(StreamKind.General, 0, "Format");
                    duration = mediainfo.Get(StreamKind.General, 0, "Duration");
                    frameRate = mediainfo.Get(StreamKind.General, 0, "FrameRate");
                    Console.WriteLine($"Container: {format}, Duration: {duration}, Frame Rate: {frameRate}");

                    // Видеопоток
                    int videoStreamCount = mediainfo.Count_Get(StreamKind.Video);
                    if (videoStreamCount > 0)
                    {
                        videoCodec = mediainfo.Get(StreamKind.Video, 0, "CodecID");
                        videoHeight = mediainfo.Get(StreamKind.Video, 0, "Height");
                        videoScanType = mediainfo.Get(StreamKind.Video, 0, "ScanType");

                        // Замена кодека по словарю
                        if (VideoCodecReplacements.TryGetValue(videoCodec, out string replacementVideoCodec))
                        {
                            videoCodec = replacementVideoCodec;
                        }

                        Console.WriteLine($"Video - Codec: {videoCodec}, Height: {videoHeight}, Scan Type: {videoScanType}");
                    }
                    else
                    {
                        Console.WriteLine("No video stream found.");
                    }

                    // Аудиопоток
                    int audioStreamCount = mediainfo.Count_Get(StreamKind.Audio);
                    if (audioStreamCount > 0)
                    {
                        audioCodec = mediainfo.Get(StreamKind.Audio, 0, "Format");
                        audioChannels = mediainfo.Get(StreamKind.Audio, 0, "Channels");
                        audioSamplingRate = mediainfo.Get(StreamKind.Audio, 0, "SamplingRate");
                        audioBitRate = mediainfo.Get(StreamKind.Audio, 0, "BitRate"); // Получаем битрейт

                        // Замена кодека по словарю
                        if (AudioCodecReplacements.TryGetValue(audioCodec, out string replacementAudioCodec))
                        {
                            audioCodec = replacementAudioCodec;
                        }

                        Console.WriteLine($"Audio - Codec: {audioCodec}, Channels: {audioChannels}, " +
                            $"Sampling Rate: {audioSamplingRate}, Bit Rate: {audioBitRate}");
                    }
                    else
                    {
                        Console.WriteLine("No audio stream found.");
                    }
                }
                finally
                {
                    mediainfo.Close();
                    Console.WriteLine("MediaInfo closed.");
                }
            }
            else
            {
                Console.WriteLine($"File not found: {filePath}");
            }

            return (
                format,
                duration,
                frameRate,
                videoCodec,
                videoHeight,
                videoScanType,
                audioCodec,
                audioChannels,
                audioSamplingRate,
                audioBitRate
            );
        }

        // Проверяет Disabled Timecode, возвращает true если timecode отсутствует
        public static bool CheckDisabledTimecode(string filePath)
        {
            string timecodeFF = "";
            string timecodeLF = "";
            bool isTimecodesDisabled = false;
            FileInfo fileInfo = new FileInfo(filePath);

            if (fileInfo.Exists)
            {
                MediaInfo mediainfo = new MediaInfo();
                try
                {
                    mediainfo.Open(filePath);

                    // Проверяем наличие потока "Other"
                    int otherStreamCount = mediainfo.Count_Get(StreamKind.Other);
                    if (otherStreamCount == 0)
                    {
                        Console.WriteLine("No 'Other' stream found in the file.");
                        isTimecodesDisabled = true;
                    }
                    else
                    {
                        timecodeFF = mediainfo.Get(StreamKind.Other, 0, "TimeCode_FirstFrame");
                        timecodeLF = mediainfo.Get(StreamKind.Other, 0, "TimeCode_LastFrame");

                        // Логирование для отладки
                        Console.WriteLine($"TimeCode_FirstFrame: '{timecodeFF}'");
                        Console.WriteLine($"TimeCode_LastFrame: '{timecodeLF}'");

                        if (string.IsNullOrWhiteSpace(timecodeFF) && string.IsNullOrWhiteSpace(timecodeLF))
                        {
                            isTimecodesDisabled = true;
                        }
                    }
                }
                finally
                {
                    mediainfo.Close(); // Закрываем медиаинформацию
                }
            }

            return !isTimecodesDisabled;
        }

        public static bool CheckManualTimecodes(string filePath, string expectedFirstTimecode)
        {
            string timecodeFF = "";
            string timecodeLF = "";
            FileInfo fileInfo = new FileInfo(filePath);
            if (!fileInfo.Exists)
            {
                Console.WriteLine($"File does not exist: {filePath}");
                return false;
            }

            MediaInfo mediainfo = new MediaInfo();
            try
            {
                mediainfo.Open(filePath);
                // Проверяем наличие потока "Other"
                int otherStreamCount = mediainfo.Count_Get(StreamKind.Other);
                if (otherStreamCount == 0)
                {
                    Console.WriteLine("No 'Other' stream found in the file.");
                    return false;
                }

                timecodeFF = mediainfo.Get(StreamKind.Other, 0, "TimeCode_FirstFrame");
                timecodeLF = mediainfo.Get(StreamKind.Other, 0, "TimeCode_LastFrame");

                // Логирование для отладки
                Console.WriteLine($"TimeCode_FirstFrame: '{timecodeFF}'");
                Console.WriteLine($"TimeCode_LastFrame: '{timecodeLF}'");

                // Сравниваем TimeCode_FirstFrame с ожидаемым значением
                if (timecodeFF != expectedFirstTimecode)
                {
                    Console.WriteLine($"Expected first timecode: '{expectedFirstTimecode}', but found: '{timecodeFF}'");
                    return false;
                }

                // Проверяем, что TimeCode_LastFrame существует и не пустой
                if (string.IsNullOrWhiteSpace(timecodeLF))
                {
                    Console.WriteLine("TimeCode_LastFrame is missing or empty.");
                    return false;
                }

                // Если TimeCode_FirstFrame и TimeCode_LastFrame корректны
                return true;
            }
            finally
            {
                mediainfo.Close(); // Закрываем медиаинформацию
            }
        }

        // Метод для получения списка файлов в папке
        public static HashSet<string> GetFilesInFolder(string folderPath)
        {
            if (!Directory.Exists(folderPath))
            {
                throw new DirectoryNotFoundException($"Directory not found: {folderPath}");
            }
            return new HashSet<string>(Directory.GetFiles(folderPath));
        }

        // Метод для получения новых файлов, созданных после начала теста
        public static List<string> GetNewFilesInFolder(string folderPath, HashSet<string> initialFiles)
        {
            if (!Directory.Exists(folderPath))
            {
                throw new DirectoryNotFoundException($"Directory not found: {folderPath}");
            }

            var currentFiles = Directory.GetFiles(folderPath);
            return currentFiles.Where(file => !initialFiles.Contains(file)).ToList();
        }

        public static async Task<string?> WaitForNewFileAsync(
            string folderPath,
            HashSet<string> initialFiles,
            int timeoutMilliseconds = 10000)
        {
            DateTime deadline = DateTime.UtcNow.AddMilliseconds(timeoutMilliseconds);
            do
            {
                string? newFile = GetNewFilesInFolder(folderPath, initialFiles)
                    .OrderByDescending(File.GetLastWriteTimeUtc)
                    .FirstOrDefault();
                if (newFile != null)
                    return newFile;

                await Task.Delay(200);
            }
            while (DateTime.UtcNow < deadline);

            return null;
        }

        public static async Task WaitForFileFinalizedAsync(string filePath, int timeoutMilliseconds = 10000)
        {
            DateTime deadline = DateTime.UtcNow.AddMilliseconds(timeoutMilliseconds);
            Exception? lastError = null;

            do
            {
                try
                {
                    if (File.Exists(filePath) && new FileInfo(filePath).Length > 0)
                    {
                        // The muxer releases its write handle only after the container
                        // header/index and timecode streams have been finalized.
                        using FileStream stream = new FileStream(
                            filePath,
                            FileMode.Open,
                            FileAccess.Read,
                            FileShare.None);
                        return;
                    }
                }
                catch (IOException ex)
                {
                    lastError = ex;
                }
                catch (UnauthorizedAccessException ex)
                {
                    lastError = ex;
                }

                await Task.Delay(200);
            }
            while (DateTime.UtcNow < deadline);

            throw new TimeoutException(
                $"File '{filePath}' was not finalized within {timeoutMilliseconds} ms. Last error: {lastError?.Message}");
        }

        /// <summary>
        /// Возвращает путь к самому последнему файлу в указанной директории по времени последнего изменения.
        /// </summary>
        /// <param name="folderPath">Путь к директории, в которой выполняется поиск файла.</param>
        /// <returns>
        /// Путь к последнему измененному файлу в директории или null, если директория пуста.
        /// </returns>
        /// <exception cref="System.IO.DirectoryNotFoundException">
        /// Выбрасывается, если указанная директория не существует.
        /// </exception>
        public static string? GetLatestFileInFolder(string folderPath)
        {
            if (!Directory.Exists(folderPath))
            {
                throw new DirectoryNotFoundException($"Directory not found: {folderPath}");
            }

            var files = Directory.GetFiles(folderPath);
            if (files.Length == 0)
            {
                return null;
            }

            string latestFile = files
                .OrderByDescending(f => File.GetLastWriteTime(f))
                .FirstOrDefault();

            return latestFile;
        }

        /// <summary>
        /// Возвращает пути к двум последним файлам в указанной директории по времени последнего изменения.
        /// </summary>
        /// <param name="folderPath">Путь к директории, в которой выполняется поиск файлов.</param>
        /// <returns>
        /// Список путей к двум последним измененным файлам в директории. 
        /// Если в директории меньше двух файлов, возвращаются все доступные файлы.
        /// Если директория пуста, возвращается пустой список.
        /// </returns>
        /// <exception cref="System.IO.DirectoryNotFoundException">
        /// Выбрасывается, если указанная директория не существует.
        /// </exception>
        public static List<string> GetTwoLatestFilesInFolder(string folderPath)
        {
            if (!Directory.Exists(folderPath))
            {
                throw new DirectoryNotFoundException($"Directory not found: {folderPath}");
            }

            return Directory.GetFiles(folderPath)
                            .Select(f => new { Path = f, Time = File.GetLastWriteTime(f) })
                            .OrderByDescending(f => f.Time)
                            .Take(2)
                            .Select(f => f.Path)
                            .ToList();
        }



        /// <summary>
        /// Простой HTTP-сервер, поддерживающий GET и PUT запросы.
        /// </summary>
        public class HttpServer : IDisposable
        {
            private readonly HttpListener _listener;
            private readonly string _baseFolder;
            private bool _disposed;

            /// <summary>
            /// Инициализирует новый экземпляр класса <see cref="HttpServer"/>.
            /// </summary>
            /// <param name="urlPrefix">URL-префикс для прослушивания (например, "http://127.0.0.1:8080/").</param>
            /// <param name="baseFolder">Базовая папка для хранения файлов.</param>
            public HttpServer(string urlPrefix, string baseFolder)
            {
                if (!Directory.Exists(baseFolder))
                {
                    Directory.CreateDirectory(baseFolder);
                }

                _listener = new HttpListener();
                _listener.Prefixes.Add(urlPrefix);
                _baseFolder = baseFolder;
            }

            /// <summary>
            /// Запускает HTTP сервер.
            /// </summary>
            public void Start()
            {
                try
                {
                    _listener.Start();
                    Console.WriteLine("HTTP Server started at " + string.Join(", ", _listener.Prefixes));
                    Task.Run(() => ListenForRequests());
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to start HTTP server: {ex.Message}");
                    throw;
                }
            }

            /// <summary>
            /// Прослушивает входящие HTTP-запросы.
            /// </summary>
            private async Task ListenForRequests()
            {
                while (_listener.IsListening)
                {
                    try
                    {
                        var context = await _listener.GetContextAsync();
                        ProcessRequest(context);
                    }
                    catch (HttpListenerException) when (!_listener.IsListening)
                    {
                        break;
                    }
                    catch (ObjectDisposedException)
                    {
                        break;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error processing request: {ex.Message}");
                    }
                }
            }

            /// <summary>
            /// Обрабатывает входящий HTTP запрос.
            /// </summary>
            /// <param name="context">Контекст HTTP-запроса.</param>
            private void ProcessRequest(HttpListenerContext context)
            {
                var request = context.Request;
                var response = context.Response;
                Console.WriteLine($"HTTP {request.HttpMethod} {request.Url?.AbsolutePath}");

                try
                {
                    if (request.HttpMethod.Equals("GET", StringComparison.OrdinalIgnoreCase))
                    {
                        HandleGetRequest(request, response);
                    }
                    else if (request.HttpMethod.Equals("PUT", StringComparison.OrdinalIgnoreCase) ||
                             request.HttpMethod.Equals("POST", StringComparison.OrdinalIgnoreCase))
                    {
                        HandlePutRequest(request, response);
                    }
                    else
                    {
                        response.StatusCode = (int)HttpStatusCode.MethodNotAllowed;
                        response.Close();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error handling request: {ex.Message}");
                    response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    response.Close();
                }
            }

            /// <summary>
            /// Обрабатывает GET-запрос, возвращая запрошенный файл.
            /// </summary>
            /// <param name="request">HTTP-запрос.</param>
            /// <param name="response">HTTP-ответ.</param>
            private void HandleGetRequest(HttpListenerRequest request, HttpListenerResponse response)
            {
                var filePath = Path.Combine(_baseFolder, request.Url.AbsolutePath.TrimStart('/'));

                if (File.Exists(filePath))
                {
                    response.ContentType = "application/octet-stream";
                    response.ContentLength64 = new FileInfo(filePath).Length;

                    using (var fileStream = File.OpenRead(filePath))
                    {
                        fileStream.CopyTo(response.OutputStream);
                    }
                }
                else
                {
                    response.StatusCode = (int)HttpStatusCode.NotFound;
                }

                response.Close();
            }

            /// <summary>
            /// Обрабатывает PUT запрос, сохраняя загруженный файл.
            /// </summary>
            /// <param name="request">HTTP-запрос.</param>
            /// <param name="response">HTTP-ответ.</param>
            private void HandlePutRequest(HttpListenerRequest request, HttpListenerResponse response)
            {
                var filePath = Path.Combine(_baseFolder, request.Url.AbsolutePath.TrimStart('/'));

                // Проверка корректности пути
                if (string.IsNullOrEmpty(request.Url.AbsolutePath) || !request.Url.AbsolutePath.StartsWith("/"))
                {
                    response.StatusCode = (int)HttpStatusCode.BadRequest;
                    response.Close();
                    return;
                }

                // Создаем папку, если она не существует
                Directory.CreateDirectory(Path.GetDirectoryName(filePath));

                // Сохраняем файл
                using (var fileStream = File.Create(filePath))
                {
                    request.InputStream.CopyTo(fileStream);
                }

                Console.WriteLine($"HTTP PUT {request.Url.AbsolutePath} -> {filePath} ({new FileInfo(filePath).Length} bytes)");

                response.StatusCode = (int)HttpStatusCode.OK;
                response.Close();
            }

            /// <summary>
            /// Останавливает HTTP сервер.
            /// </summary>
            public void Stop()
            {
                if (_disposed)
                    return;

                _disposed = true;
                _listener.Stop();
                _listener.Close();
                Console.WriteLine("HTTP Server stopped.");
            }

            /// <summary>
            /// Освобождает ресурсы HTTP сервера.
            /// </summary>
            public void Dispose()
            {
                Stop();
            }
        }

        public static void StopHttpServerIfRunning(int port)
        {
            try
            {
                var url = $"http://127.0.0.1:{port}/";
                using (var listener = new HttpListener())
                {
                    listener.Prefixes.Add(url);
                    listener.Start();
                    listener.Stop();
                    Console.WriteLine($"Port {port} was occupied and now is released.");
                }
            }
            catch (HttpListenerException ex) when (ex.ErrorCode == 5 || ex.Message.Contains("access is denied"))
            {
                Console.WriteLine($"Port {port} is already in use by another process. Attempting to stop it...");
                // Здесь можно добавить Kill процесса по порту, если нужно
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error releasing port {port}: {ex.Message}");
            }
        }

        /// <summary>
        /// Очищает указанную папку, удаляя все файлы.
        /// </summary>
        /// <param name="folderPath">Путь к папке.</param>
        public static void ClearOutputFolder(string folderPath)
        {
            if (Directory.Exists(folderPath))
            {
                try
                {
                    foreach (var file in Directory.GetFiles(folderPath))
                    {
                        File.Delete(file);
                        Console.WriteLine($"Deleted file: {file}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Failed to clear output folder. Error: {ex.Message}");
                    throw;
                }
            }
            else
            {
                Console.WriteLine($"Output folder does not exist: {folderPath}");
            }
        }

        public static void DeleteFile(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                return;
            }

            for (int attempt = 0; attempt < 10; attempt++)
            {
                try
                {
                    if (File.Exists(filePath))
                    {
                        File.Delete(filePath);
                    }
                    return;
                }
                catch (IOException)
                {
                    if (attempt < 9)
                    {
                        Thread.Sleep(1000);
                    }
                    else
                    {
                        Console.WriteLine($"Не удалось удалить файл {filePath} после 10 попыток");
                    }
                }
            }
        }

        /// <summary>
        /// Безопасно проверяет пиксель в изображении на определенный цвет
        /// </summary>
        /// <param name="image">Bitmap изображение</param>
        /// <param name="x">Координата X</param>
        /// <param name="y">Координата Y</param>
        /// <param name="expectedColor">Ожидаемый цвет</param>
        /// <param name="context">Контекст для логирования</param>
        /// <returns>True если пиксель имеет ожидаемый цвет</returns>
        public static bool IsPixelColor(Bitmap? image, int x, int y, string expectedColor, string context = "")
        {
            if (image == null)
            {
                Console.WriteLine($"{context}: Image is null");
                return false;
            }
            
            if (x < 0 || y < 0 || image.Width <= x || image.Height <= y)
            {
                Console.WriteLine($"{context}: Image too small ({image.Width}x{image.Height}) for pixel ({x},{y})");
                return false;
            }
            
            try
            {
                string actualColor = image.GetPixel(x, y).Name;
                bool matches = actualColor == expectedColor;
                Console.WriteLine($"{context}: Pixel ({x},{y}) color = {actualColor}, expected = {expectedColor}, matches = {matches}");
                return matches;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{context}: Error getting pixel ({x},{y}): {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Проверяет, что изображение содержит реальный контент (а не только фоновый цвет).
        /// Сэмплирует несколько точек по всему изображению и считает, что превью пустое,
        /// только если ВСЕ сэмплированные точки совпадают с фоновым цветом.
        /// </summary>
        /// <param name="image">Bitmap изображение</param>
        /// <param name="expectedBackgroundColor">Ожидаемый цвет фона (формат AARRGGBB)</param>
        /// <param name="context">Контекст для логирования</param>
        /// <returns>True если все сэмплированные точки совпадают с фоном (нет контента)</returns>
        public static bool IsBackgroundOnly(Bitmap? image, string expectedBackgroundColor, string context = "")
        {
            if (image == null)
            {
                Console.WriteLine($"{context}: Image is null");
                return true;
            }

            int w = image.Width;
            int h = image.Height;

            (int x, int y)[] samplePoints = new (int, int)[]
            {
                (w * 1 / 10, h * 1 / 10),
                (w * 5 / 10, h * 1 / 10),
                (w * 9 / 10, h * 1 / 10),
                (w * 1 / 10, h * 5 / 10),
                (w * 5 / 10, h * 5 / 10),
                (w * 9 / 10, h * 5 / 10),
                (w * 1 / 10, h * 9 / 10),
                (w * 5 / 10, h * 9 / 10),
                (w * 9 / 10, h * 9 / 10),
            };

            int backgroundCount = 0;
            int totalValid = 0;

            foreach (var (x, y) in samplePoints)
            {
                if (x >= w || y >= h) continue;
                totalValid++;

                try
                {
                    string actualColor = image.GetPixel(x, y).Name;
                    if (actualColor == expectedBackgroundColor)
                    {
                        backgroundCount++;
                    }
                }
                catch
                {
                    // Skip invalid pixels
                }
            }

            bool allBackground = totalValid > 0 && backgroundCount == totalValid;
            Console.WriteLine($"{context}: Multi-pixel check: {backgroundCount}/{totalValid} points match background '{expectedBackgroundColor}' => isBackground={allBackground}");
            return allBackground;
        }

        /// <summary>
        /// Выполняет полную очистку памяти и ресурсов между тестами
        /// </summary>
        public static void ForceMemoryCleanup()
        {
            try
            {
                Console.WriteLine("Выполнение принудительной очистки памяти...");
                
                // Принудительная сборка мусора несколько раз
                for (int i = 0; i < 3; i++)
                {
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                    GC.Collect();
                }
                
                // Даем время на завершение финализаторов
                System.Threading.Thread.Sleep(1000);
                
                Console.WriteLine("Принудительная очистка памяти завершена");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при очистке памяти: {ex.Message}");
            }
        }

        /// <summary>
        /// Безопасно освобождает Bitmap ресурс
        /// </summary>
        /// <param name="bitmap">Bitmap объект для освобождения</param>
        public static void SafeDisposeBitmap(Bitmap? bitmap)
        {
            if (bitmap != null)
            {
                bitmap.Dispose();
                bitmap = null;
            }
        }

        /// <summary>
        /// Безопасно освобождает массив Bitmap ресурсов
        /// </summary>
        /// <param name="bitmaps">Массив Bitmap объектов для освобождения</param>
        public static void SafeDisposeBitmaps(params Bitmap?[] bitmaps)
        {
            foreach (var bitmap in bitmaps)
            {
                SafeDisposeBitmap(bitmap);
            }
        }

        public static class ApplicationCloser
        {
            /// <summary>
            /// Сначала просит оконное приложение завершиться штатно и только
            /// после таймаута применяет принудительное завершение.
            /// </summary>
            public static bool CloseProcessesGracefully(string processName, int gracefulTimeoutMs = 10000)
            {
                bool processWasKilled = false;
                var processes = Process.GetProcessesByName(processName);

                foreach (var process in processes)
                {
                    try
                    {
                        if (process.HasExited)
                            continue;

                        bool closeRequested = process.CloseMainWindow();
                        if (closeRequested && process.WaitForExit(gracefulTimeoutMs))
                            continue;

                        Console.WriteLine($"'{processName}' PID={process.Id} не завершился штатно; выполняется принудительное завершение.");
                        process.Kill(entireProcessTree: true);
                        processWasKilled = true;
                        process.WaitForExit(5000);
                    }
                    catch (InvalidOperationException)
                    {
                        // Процесс завершился между проверками.
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ошибка при завершении '{processName}' PID={process.Id}: {ex.Message}");
                    }
                    finally
                    {
                        process.Dispose();
                    }
                }

                return processWasKilled;
            }

            /// <summary>
            /// Проверяет, что приложение закрыто, и при необходимости завершает его процессы принудительно.
            /// </summary>
            /// <param name="processName">Имя процесса приложения (без расширения).</param>
            /// <returns>True, если процессы были завершены принудительно; иначе False.</returns>
            public static async Task<bool> EnsureApplicationIsClosedAsync(string processName)
            {
                bool processWasKilled = false;

                await Task.Delay(3000); // Уменьшили с 7 до 3 секунд

                // Процесс иногда успевает породить/заменить дочерний процесс во время
                // завершения. Повторно получаем актуальный список и завершаем всё дерево.
                for (int attempt = 1; attempt <= 3; attempt++)
                {
                    var currentProcesses = Process.GetProcessesByName(processName);
                    if (currentProcesses.Length == 0)
                        break;

                    foreach (var proc in currentProcesses)
                    {
                        try
                        {
                            Console.WriteLine($"Завершение процесса '{processName}' PID={proc.Id}, попытка {attempt}/3.");
                            proc.Kill(entireProcessTree: true);
                            processWasKilled = true;
                            Task exitTask = proc.WaitForExitAsync();
                            if (await Task.WhenAny(exitTask, Task.Delay(5000)) == exitTask)
                            {
                                await exitTask;
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Ошибка при завершении процесса {proc.Id}: {ex.Message}");
                        }
                        finally
                        {
                            proc.Dispose();
                        }
                    }

                    await Task.Delay(500);
                }

                // Повторная проверка
                var processes = Process.GetProcessesByName(processName);
                if (processes.Length > 0)
                {
                    string processIds = string.Join(", ", processes.Select(process => process.Id));
                    foreach (Process process in processes)
                        process.Dispose();
                    throw new InvalidOperationException($"Процесс '{processName}' остался запущенным после трех попыток завершения. PID: {processIds}.");
                }

                return processWasKilled;
            }
        }

        /// <summary>
        /// Запускает ffmpeg для трансляции видеофайла в указанный поток с возможностью настройки кодеков и формата.
        /// </summary>
        /// <param name="ffmpegPath">Путь к исполняемому файлу ffmpeg.</param>
        /// <param name="videoPath">Путь к исходному видеофайлу.</param>
        /// <param name="streamUrl">URL потока (например, UDP, RTSP или SRT).</param>
        /// <param name="streamMode">Режим потока (например, "listener" или "caller").</param>
        /// <param name="videoCodec">Видео кодек (например, "mpeg2video", null для использования значения по умолчанию - copy).</param>
        /// <param name="audioCodec">Аудио кодек (например, "aac", null для использования значения по умолчанию - copy).</param>
        /// <param name="outputFormat">Формат вывода (например, "rtp_mpegts", null для автоматического определения).</param>
        /// <returns>Объект Process, представляющий запущенный процесс ffmpeg.</returns>
        public static Process StartFFmpegStream(
            string ffmpegPath,
            string videoPath,
            string streamUrl,
            string streamMode = null,
            string videoCodec = null,
            string audioCodec = null,
            string outputFormat = null)
        {
            Process process = new Process();
            process.StartInfo.FileName = ffmpegPath;

            // Добавляем параметр режима потока, если он указан
            if (!string.IsNullOrEmpty(streamMode))
            {
                streamUrl += $"?mode={streamMode}";
            }

            // Если outputFormat не задан — определяем по URL
            string format = !string.IsNullOrEmpty(outputFormat)
                ? outputFormat
                : GetOutputFormatFromUrl(streamUrl);

            // Устанавливаем кодеки по умолчанию, если не заданы
            videoCodec ??= "copy";
            audioCodec ??= "copy";

            // Формируем аргументы для ffmpeg
            process.StartInfo.Arguments = $"-re -stream_loop -1 -i \"{videoPath}\" " +
                                          $"-c:v {videoCodec} -c:a {audioCodec} " +
                                          $"-f {format} \"{streamUrl}\"";

            process.StartInfo.UseShellExecute = false;
            process.StartInfo.CreateNoWindow = true;
            process.Start();

            return process;
        }

        /// <summary>
        /// Определяет формат вывода на основе протокола из URL потока.
        /// </summary>
        /// <param name="streamUrl">URL потока.</param>
        /// <returns>Формат вывода для ffmpeg (-f).</returns>
        private static string GetOutputFormatFromUrl(string streamUrl)
        {
            if (streamUrl.StartsWith("rtmp", StringComparison.OrdinalIgnoreCase))
            {
                return "flv"; // RTMP
            }
            else if (streamUrl.StartsWith("udp", StringComparison.OrdinalIgnoreCase))
            {
                return "mpegts"; // UDP
            }
            else if (streamUrl.StartsWith("srt", StringComparison.OrdinalIgnoreCase))
            {
                return "mpegts"; // SRT
            }
            else if (streamUrl.StartsWith("rtsp", StringComparison.OrdinalIgnoreCase))
            {
                return "rtsp"; // RTSP
            }
            else if (streamUrl.StartsWith("rtp", StringComparison.OrdinalIgnoreCase))
            {
                return "rtp"; // RTP
            }
            else
            {
                throw new ArgumentException("Unsupported protocol in stream URL.");
            }
        }

        /// <summary>
        /// Запускает ffmpeg для ретрансляции потока.
        /// </summary>
        /// <param name="ffmpegPath">Путь к исполняемому файлу ffmpeg.</param>
        /// <param name="inputStreamUrl">URL входящего потока.</param>
        /// <param name="outputStreamUrl">URL исходящего потока.</param>
        /// <returns>Объект Process, представляющий запущенный процесс ffmpeg.</returns>
        public static Process StartFFmpegRelay(string ffmpegPath, string inputStreamUrl, string outputStreamUrl)
        {
            Process process = new Process();
            process.StartInfo.FileName = ffmpegPath;

            // Формируем аргументы для ffmpeg
            process.StartInfo.Arguments = $"-f flv -listen 1 -i {inputStreamUrl} -c copy -f flv -listen 1 {outputStreamUrl}";
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.CreateNoWindow = true;
            process.Start();

            return process;
        }

        /// <summary>
        /// Останавливает процесс FFmpeg, если он еще работает.
        /// </summary>
        /// <param name="ffmpegProcess">Объект Process, представляющий запущенный процесс FFmpeg.</param>
        public static void StopFFmpegStream(Process ffmpegProcess)
        {
            try
            {
                if (ffmpegProcess?.HasExited == false)
                {
                    Console.WriteLine("Stopping FFmpeg process...");
                    ffmpegProcess.Kill();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error stopping FFmpeg: {ex.Message}");
            }
            finally
            {
                ffmpegProcess?.Dispose();
                Console.WriteLine("FFmpeg process has been disposed.");
            }
        }

        /// <summary>
        /// Запускает ffmpeg для создания HLS-стрима и отправляет файлы через HTTP PUT.
        /// </summary>
        /// <param name="ffmpegPath">Путь к исполняемому файлу ffmpeg.</param>
        /// <param name="inputFilePath">Путь к входному видеофайлу.</param>
        /// <param name="outputBaseUrl">Базовый URL для HLS-файлов (например, "http://127.0.0.1:8080/upload/").</param>
        /// <param name="outputFileName">Имя выходного файла (например, "out.m3u8").</param>
        /// <returns>Объект Process, представляющий запущенный процесс ffmpeg.</returns>
        public static Process StartFFmpegHLSStream(string ffmpegPath, string inputFilePath, string outputBaseUrl, string outputFileName)
        {
            // Проверяем, что базовый URL заканчивается слешем
            if (!outputBaseUrl.EndsWith("/"))
            {
                outputBaseUrl += "/";
            }

            // Формируем полный URL для выходного файла
            string outputUrl = $"{outputBaseUrl}{outputFileName}";

            Process process = new Process();
            process.StartInfo.FileName = ffmpegPath;

            // Формируем аргументы для ffmpeg
            process.StartInfo.Arguments = $"-stream_loop -1 -i {inputFilePath} " +
                                          "-c:v libx264 -c:a aac " +
                                          "-f hls " +
                                          "-hls_time 10 " +
                                          "-hls_list_size 5 " +
                                          "-hls_flags delete_segments " +
                                          $"-method PUT " + // Указываем метод PUT
                                          $"{outputUrl}";

            process.StartInfo.UseShellExecute = false;
            process.StartInfo.CreateNoWindow = true;
            process.Start();

            return process;
        }

        /// <summary>
        /// Запускает FFmpeg для анализа входящего потока.
        /// </summary>
        /// <param name="ffmpegPath">Путь к исполняемому файлу FFmpeg.</param>
        /// <param name="streamUrl">URL входящего потока.</param>
        /// <returns>Объект Process, представляющий запущенный процесс FFmpeg.</returns>
        public static Process StartFFmpegStreamAnalysis(string ffmpegPath, string streamUrl)
        {
            if (!File.Exists(ffmpegPath))
            {
                throw new FileNotFoundException("FFmpeg executable not found at the specified path.", ffmpegPath);
            }

            Process process = new Process();
            process.StartInfo.FileName = ffmpegPath;
            process.StartInfo.Arguments = $"-i {streamUrl} -f null - -loglevel debug";
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.CreateNoWindow = true;
            process.StartInfo.RedirectStandardOutput = true;
            process.StartInfo.RedirectStandardError = true;
            process.StartInfo.StandardOutputEncoding = Encoding.UTF8;
            process.StartInfo.StandardErrorEncoding = Encoding.UTF8;

            try
            {
                process.Start();

                // Таймаут для завершения процесса
                Task.Delay(20000).ContinueWith(_ =>
                {
                    if (!process.HasExited)
                    {
                        Console.WriteLine("FFmpeg did not exit within the timeout. Killing process...");
                        try
                        {
                            process.Kill();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error killing FFmpeg: {ex.Message}");
                        }
                    }
                });

                return process;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error starting FFmpeg: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// Извлекает метаданные потока с использованием ffprobe.
        /// </summary>
        /// <param name="ffprobePath">Путь к исполняемому файлу ffprobe.</param>
        /// <param name="streamUrl">URL входящего потока.</param>
        /// <param name="logFullOutput">Флаг для логирования полного JSON-вывода (по умолчанию false).</param>
        /// <returns>Словарь с метаданными потока.</returns>
        public static async Task<Dictionary<string, string>> ExtractStreamMetadataUsingFFprobe(
            string ffprobePath,
            string streamUrl,
            bool logFullOutput = false,
            int timeoutMilliseconds = 15000)
        {
            var metadata = new Dictionary<string, string>();

            if (timeoutMilliseconds <= 0)
                throw new ArgumentOutOfRangeException(nameof(timeoutMilliseconds), "FFprobe timeout must be positive.");

            using Process process = new Process();
            process.StartInfo.FileName = ffprobePath;
            process.StartInfo.ArgumentList.Add("-v");
            process.StartInfo.ArgumentList.Add("error");
            process.StartInfo.ArgumentList.Add("-rw_timeout");
            process.StartInfo.ArgumentList.Add((timeoutMilliseconds * 1000L).ToString());
            process.StartInfo.ArgumentList.Add("-analyzeduration");
            process.StartInfo.ArgumentList.Add("5000000");
            process.StartInfo.ArgumentList.Add("-probesize");
            process.StartInfo.ArgumentList.Add("5000000");
            process.StartInfo.ArgumentList.Add("-show_error");
            process.StartInfo.ArgumentList.Add("-show_streams");
            process.StartInfo.ArgumentList.Add("-print_format");
            process.StartInfo.ArgumentList.Add("json");
            process.StartInfo.ArgumentList.Add("-i");
            process.StartInfo.ArgumentList.Add(streamUrl);
            process.StartInfo.UseShellExecute = false;
            process.StartInfo.CreateNoWindow = true;
            process.StartInfo.RedirectStandardOutput = true;
            process.StartInfo.RedirectStandardError = true;
            process.StartInfo.StandardOutputEncoding = Encoding.UTF8;
            process.StartInfo.StandardErrorEncoding = Encoding.UTF8;

            try
            {
                process.Start();
                Task<string> outputTask = process.StandardOutput.ReadToEndAsync();
                Task<string> errorTask = process.StandardError.ReadToEndAsync();
                Task exitTask = process.WaitForExitAsync();

                if (await Task.WhenAny(exitTask, Task.Delay(timeoutMilliseconds)) != exitTask)
                {
                    try
                    {
                        process.Kill(entireProcessTree: true);
                        await process.WaitForExitAsync();
                    }
                    catch (Exception killException)
                    {
                        Console.WriteLine($"Failed to terminate timed-out FFprobe: {killException.Message}");
                    }

                    string timeoutError = errorTask.IsCompletedSuccessfully
                        ? await errorTask
                        : "FFprobe stderr was not available before termination.";
                    throw new TimeoutException(
                        $"FFprobe did not finish within {timeoutMilliseconds} ms for '{streamUrl}'. Error: {timeoutError}");
                }

                await exitTask;
                string output = await outputTask;
                string error = await errorTask;

                if (string.IsNullOrEmpty(output))
                {
                    throw new InvalidOperationException($"FFprobe output is empty (exit code {process.ExitCode}). Error: {error}");
                }

                // Логирование полного JSON-вывода (если флаг установлен)
                if (logFullOutput)
                {
                    Console.WriteLine("FFprobe Output:");
                    Console.WriteLine(output);
                    Console.WriteLine("FFprobe Error Output:");
                    Console.WriteLine(error);
                }

                // Парсинг JSON-вывода
                var json = JObject.Parse(output);
                var streams = json["streams"] as JArray;
                if (streams == null || streams.Count == 0)
                {
                    string probeError = json["error"]?.ToString(Formatting.None) ?? error;
                    throw new InvalidOperationException(
                        $"FFprobe returned no streams (exit code {process.ExitCode}) for '{streamUrl}'. Error: {probeError}. Output: {output}");
                }

                // Поиск видеопотока
                var videoStream = streams
                    .FirstOrDefault(s => s["codec_type"]?.ToString() == "video");

                if (videoStream != null)
                {
                    int width = videoStream["width"]?.Value<int>() ?? 0;
                    int height = videoStream["height"]?.Value<int>() ?? 0;
                    if (width > 0 && height > 0)
                    {
                        metadata["Resolution"] = $"{width}x{height}";
                    }

                    string codecName = videoStream["codec_name"]?.ToString();
                    if (!string.IsNullOrEmpty(codecName))
                    {
                        metadata["Codec"] = codecName;
                    }

                    string frameRate = videoStream["r_frame_rate"]?.ToString();
                    if (!string.IsNullOrEmpty(frameRate))
                    {
                        metadata["FrameRate"] = frameRate;
                    }

                    // Interlacing (field_order)
                    string fieldOrder = videoStream["field_order"]?.ToString();
                    if (!string.IsNullOrEmpty(fieldOrder))
                    {
                        metadata["Interlacing"] = fieldOrder.ToLower() switch
                        {
                            "progressive" => "Progressive",
                            "tt" or "tb" or "bt" or "bb" => "Interlaced",
                            _ => "Unknown"
                        };
                    }
                }
                else
                {
                    Console.WriteLine("Video stream not found in FFprobe output.");
                }

                // Поиск аудиопотока
                var audioStream = streams
                    .FirstOrDefault(s => s["codec_type"]?.ToString() == "audio");

                if (audioStream != null)
                {
                    string audioCodecName = audioStream["codec_name"]?.ToString();
                    if (!string.IsNullOrEmpty(audioCodecName))
                    {
                        metadata["AudioCodec"] = audioCodecName;
                    }

                    // Sample Rate
                    int sampleRate = audioStream["sample_rate"]?.Value<int>() ?? 0;
                    if (sampleRate > 0)
                    {
                        metadata["SampleRate"] = sampleRate.ToString();
                    }

                    // Audio Channels
                    int channels = audioStream["channels"]?.Value<int>() ?? 0;
                    if (channels > 0)
                    {
                        metadata["AudioChannels"] = channels.ToString();
                    }

                    // Bits per sample (для аудио)
                    int bitsPerSample = audioStream["bits_per_raw_sample"]?.Value<int>() ?? 0;
                    if (bitsPerSample > 0)
                    {
                        metadata["Bits"] = bitsPerSample.ToString();
                    }
                }
                else
                {
                    Console.WriteLine("Audio stream not found in FFprobe output.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error parsing FFprobe output: {ex.Message}");
                throw;
            }

            return metadata;
        }

        /// <summary>
        /// Настраивает BMD рендер для тестирования: инициализирует видеофайл и настраивает вывод на устройство
        /// </summary>
        /// <param name="videoPath">Путь к видеофайлу для воспроизведения</param>
        /// <param name="SDI_OUT">Имя источника Blackmagic Design для вывода</param>
        /// <returns>Кортеж с экземплярами MFileClass (воспроизводимый файл) и MRendererClass (рендерер BMD)</returns>
        public static (MFileClass, MRendererClass) SetupBMDRenderer(string videoPath, string SDI_OUT)
        {
            // Инициализация BMD рендера
            MFileClass mFile = new MFileClass();
            mFile.FileNameSet(videoPath, "");

            MPLATFORMLib.M_VID_PROPS vidProps = new MPLATFORMLib.M_VID_PROPS();
            vidProps.eVideoFormat = MPLATFORMLib.eMVideoFormat.eMVF_HD1080_30p;
            mFile.FormatVideoSet(MPLATFORMLib.eMFormatType.eMFT_Convert, ref vidProps);

            Thread.Sleep(2000);
            mFile.FilePlayStart();
            mFile.PropsSet("loop", "true");

            // Create an instance of MRenderer object
            MRendererClass pRender = new MRendererClass();

            // Ретрай выбора устройства рендера (на случай короткого lock)
            const int maxAttemptsDevice = 10;
            const int delayMs = 200;
            for (int attempt = 1; attempt <= maxAttemptsDevice; attempt++)
            {
                try
                {
                    pRender.DeviceSet("renderer", SDI_OUT, "");
                    break;
                }
                catch (System.Runtime.InteropServices.COMException comEx) when ((uint)comEx.HResult == 0x800700AA || (uint)comEx.HResult == 0x80004005)
                {
                    if (attempt == maxAttemptsDevice) throw;
                    Thread.Sleep(delayMs);
                }
            }

            // Set output line
            int dCount = 0;
            try
            {
                pRender.DeviceGetCount(0, "renderer::line-out", out dCount);
            }
            catch { }

            List<string> myLinesList = new List<string>();
            if (dCount > 0)
            {
                for (int i = 0; i < dCount; i++)
                {
                    string strName;
                    string strDesc;
                    pRender.DeviceGetByIndex(0, "renderer::line-out", i, out strName, out strDesc);
                    myLinesList.Add(strName);
                }
            }

            // Set the desired line
            pRender.DeviceSet("renderer::line-out", myLinesList[0], "");

            // Start output (ретрай на случай E_FAIL сразу после предыдущего теста)
            const int maxAttemptsStart = 10;
            for (int attempt = 1; attempt <= maxAttemptsStart; attempt++)
            {
                try
                {
                    (pRender as IMObject).ObjectStart(mFile);
                    break;
                }
                catch (System.Runtime.InteropServices.COMException comEx) when ((uint)comEx.HResult == 0x80004005 || (uint)comEx.HResult == 0x800700AA)
                {
                    if (attempt == maxAttemptsStart) throw;
                    Thread.Sleep(delayMs);
                }
            }
            Thread.Sleep(2000);

            return (mFile, pRender);
        }

        /// <summary>
        /// Освобождает ресурсы BMD рендера после завершения теста
        /// </summary>
        /// <param name="mFile">Экземпляр MFileClass для закрытия (может быть null)</param>
        /// <param name="pRender">Экземпляр MRendererClass для закрытия (может быть null)</param>
        public static void CleanupBMDRenderer(MFileClass mFile, MRendererClass pRender)
        {
            try
            {
                if (pRender != null)
                {
                    (pRender as IMObject).ObjectClose();
                    try { pRender.DeviceSet("renderer", "", ""); } catch { }
                    try { Marshal.ReleaseComObject(pRender); } catch { }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error closing MRenderer: {ex.Message}");
            }

            try
            {
                if (mFile != null)
                {
                    mFile.ObjectClose();
                    try { Marshal.ReleaseComObject(mFile); } catch { }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error closing MFile: {ex.Message}");
            }

            // Небольшая пауза, чтобы драйвер освободил устройство перед следующим тестом
            Thread.Sleep(200);
        }

        /// <summary>
        /// Проверяет метаданные медиапотока на соответствие ожидаемым значениям.
        /// </summary>
        /// <param name="streamMetadata">Словарь с извлеченными метаданными потока.</param>
        /// <param name="expectedResolution">Ожидаемое разрешение видео (например, "1920x1080").</param>
        /// <param name="expectedCodec">Ожидаемый видеокодек (например, "h264").</param>
        /// <param name="expectedFrameRate">Ожидаемая частота кадров (например, "25/1").</param>
        /// <param name="expectedAudioCodec">Ожидаемый аудиокодек (например, "aac").</param>
        /// <param name="expectedInterlacing">Ожидаемый тип интерлейсинга (например, "Progressive").</param>
        /// <param name="expectedSampleRate">Ожидаемая частота дискретизации аудио (например, "48000").</param>
        /// <param name="expectedAudioChannels">Ожидаемое количество аудиоканалов (например, "2").</param>
        /// <remarks>
        /// Метод выполняет проверку наличия и корректности ключевых метаданных потока,
        /// таких как разрешение, кодек, частота кадров, аудиокодек, интерлейсинг,
        /// частота дискретизации и количество аудиоканалов. В случае несоответствия
        /// ожидаемым значениям генерируется исключение Assert.
        /// </remarks>
        public static void ValidateStreamMetadata(
            Dictionary<string, string> streamMetadata,
            string expectedResolution,
            string expectedCodec,
            string expectedFrameRate,
            string expectedAudioCodec,
            string expectedInterlacing,
            string expectedSampleRate,
            string expectedAudioChannels)
        {
            // Проверка разрешения
            Assert.IsTrue(streamMetadata.ContainsKey("Resolution"), "Resolution metadata is missing");
            Assert.AreEqual(expectedResolution, streamMetadata["Resolution"], $"Unexpected resolution. Expected: {expectedResolution}, Actual: {streamMetadata["Resolution"]}");

            // Проверка кодека
            Assert.IsTrue(streamMetadata.ContainsKey("Codec"), "Codec metadata is missing");
            Assert.AreEqual(expectedCodec, streamMetadata["Codec"], $"Unexpected codec. Expected: {expectedCodec}, Actual: {streamMetadata["Codec"]}");

            // Проверка фреймрейта
            Assert.IsTrue(streamMetadata.ContainsKey("FrameRate"), "FrameRate metadata is missing");
            Assert.AreEqual(expectedFrameRate, streamMetadata["FrameRate"], $"Unexpected frame rate. Expected: {expectedFrameRate}, Actual: {streamMetadata["FrameRate"]}");

            // Проверка аудиокодека
            Assert.IsTrue(streamMetadata.ContainsKey("AudioCodec"), "AudioCodec metadata is missing");
            Assert.AreEqual(expectedAudioCodec, streamMetadata["AudioCodec"], $"Unexpected audio codec. Expected: {expectedAudioCodec}, Actual: {streamMetadata["AudioCodec"]}");

            // Проверка интерлейсинга
            Assert.IsTrue(streamMetadata.ContainsKey("Interlacing"), "Interlacing metadata is missing");
            Assert.AreEqual(expectedInterlacing, streamMetadata["Interlacing"], $"Unexpected interlacing. Expected: {expectedInterlacing}, Actual: {streamMetadata["Interlacing"]}");

            // Проверка частоты дискретизации
            Assert.IsTrue(streamMetadata.ContainsKey("SampleRate"), "SampleRate metadata is missing");
            Assert.AreEqual(expectedSampleRate, streamMetadata["SampleRate"], $"Unexpected sample rate. Expected: {expectedSampleRate}, Actual: {streamMetadata["SampleRate"]}");

            // Проверка количества аудиоканалов
            Assert.IsTrue(streamMetadata.ContainsKey("AudioChannels"), "AudioChannels metadata is missing");
            Assert.AreEqual(expectedAudioChannels, streamMetadata["AudioChannels"], $"Unexpected audio channels. Expected: {expectedAudioChannels}, Actual: {streamMetadata["AudioChannels"]}");
        }

        public static ColorShade DominantShade(this Color ColorToCheck)
        {
            Byte R = ColorToCheck.R;
            Byte G = ColorToCheck.G;
            Byte B = ColorToCheck.B;

            Double[] DistanceToShade = new Double[9];
            Color[] Colors = new Color[9] { Color.Red, Color.Lime, Color.Blue, Color.Yellow, Color.Cyan, Color.Magenta, Color.White, Color.Black, Color.Gray };

            for (Int32 i = 0; i < DistanceToShade.Length; i++)
            {
                DistanceToShade[i] = Math.Sqrt((IntSqr(R - Colors[i].R)) + (IntSqr(G - Colors[i].G)) + (IntSqr(B - Colors[i].B)));
            }

            Int32 MinIndex = Array.IndexOf(DistanceToShade, DistanceToShade.Min());

            switch (MinIndex)
            {
                case 0:
                    return ColorShade.RED;
                case 1:
                    return ColorShade.GREEN;
                case 2:
                    return ColorShade.BLUE;
                case 3:
                    return ColorShade.YELLOW;
                case 4:
                    return ColorShade.CYAN;
                case 5:
                    return ColorShade.MAGENTA;
                case 6:
                    return ColorShade.WHITE;
                case 7:
                    return ColorShade.BLACK;
                default:
                    return ColorShade.GREY;
            }
        }
        public enum ColorShade
        {
            RED,
            GREEN,
            BLUE,
            YELLOW,
            CYAN,
            MAGENTA,
            WHITE,
            GREY,
            BLACK
        }
        private static Int64 IntSqr(Int32 Number)
        {
            return Number * Number;
        }



        /// <summary>
        /// Настроить инстанс MRenderer (MFormats)
        /// </summary>
        /// <param name="m_objRenderer">Объект класса MRenderer</param>
        /// <param name="DeviceName">Имя устройства (Можно не полное, поиск происходит по совпадению подстроки)</param>
        /// <param name="Successed">Удалось ли сконфигурировать лайв</param>
        private static void SetupMFRenderer(ref MFORMATSLib.MFRendererClass m_objRenderer, String DeviceName, out Boolean Successed)
        {
            Successed = false;

            String DeviceFullName = String.Empty;
            Boolean DeviceIsSelected = false;

            m_objRenderer.DeviceGetCount(MFORMATSLib.eMFDeviceType.eMFDT_Video, out Int32 Device_Quantity);

            for (Int32 i = 0; i < Device_Quantity; i++)
            {
                m_objRenderer.DeviceGetByIndex(MFORMATSLib.eMFDeviceType.eMFDT_Video, i, out DeviceFullName, out Int32 nBusy);

                if (DeviceFullName.ToUpper().Contains(DeviceName.ToUpper()))
                {
                    if (nBusy == -1 || nBusy == 0)
                    {
                        m_objRenderer.DeviceSet(MFORMATSLib.eMFDeviceType.eMFDT_Video, i, "");
                        DeviceIsSelected = true;
                        break;
                    }
                    else
                    {
                        return;
                    }
                }
            }

            if (String.IsNullOrEmpty(DeviceFullName) || !DeviceIsSelected)
            {
                return;
            }

            Successed = true;
        }

        /// <summary>
        /// Настроить инстанс MFLive (MFormats)
        /// </summary>
        /// <param name="m_objLive">Объект класса MFLive</param>
        /// <param name="DeviceName">Имя устройства (Можно не полное, поиск происходит по совпадению подстроки)</param>
        /// <param name="DeviceLine">Имя линии (Можно не полное, поиск происходит по совпадению подстроки)</param>
        /// <param name="Successed">Удалось ли сконфигурировать лайв</param>
        private static void SetupMFLive(ref MFORMATSLib.MFLiveClass m_objLive, String DeviceName, String DeviceLine, out Boolean Successed)
        {
            Successed = false;

            String FullDeviceName = String.Empty;
            Int32 ExtraRefresh = 4;

            // Установка девайса (NDI Receiver):
            for (Int32 i = 0; i < 80; i++)
            {
                m_objLive.DeviceGetCount(MFORMATSLib.eMFDeviceType.eMFDT_Video, out Int32 Device_Quantity);

                if (Device_Quantity == 0)
                {
                    Thread.Sleep(50);
                }
                else
                {
                    if (ExtraRefresh > 0)
                    {
                        Thread.Sleep(50);
                        ExtraRefresh -= 1;
                        continue;
                    }

                    for (Int32 j = 0; j < Device_Quantity; j++)
                    {
                        m_objLive.DeviceGetByIndex(MFORMATSLib.eMFDeviceType.eMFDT_Video, j, out String strName, out Int32 _pbBusy);

                        if (strName.ToUpper().Contains(DeviceName.ToUpper()))
                        {
                            FullDeviceName = strName;
                            m_objLive.DeviceSet(MFORMATSLib.eMFDeviceType.eMFDT_Video, j, "");
                            i = 80;
                            break;
                        }
                    }
                    Thread.Sleep(50);
                }
            }

            if (String.IsNullOrEmpty(FullDeviceName))
            {
                return;
            }


            // Проверка наличия линий:
            for (Int32 i = 0; i < 80; i++)
            {
                m_objLive.PropsOptionGetCount("line-in", out Int32 LineCount);
                if (LineCount == 0)
                {
                    Thread.Sleep(50);
                }
                else
                {
                    for (Int32 j = 0; j < LineCount; j++)
                    {
                        m_objLive.PropsOptionGetByIndex("line-in", j, out String Line, out _);

                        if (Line.ToUpper().Contains(DeviceLine.ToUpper()))
                        {
                            m_objLive.PropsOptionSetByIndex("line-in", j);
                            i = 80;
                            break;
                        }
                    }
                }
                Thread.Sleep(50);
            }

            Successed = true;

        }

        /// <summary>
        /// Создает и настраивает MLiveClass для работы с указанным BMD-устройством
        /// </summary>
        /// <param name="bmdDeviceName">Имя BMD-устройства в системе</param>
        public static MLiveClass InitializeAndSetupMLiveForBMD(string bmdDeviceName)
        {
            var m_objLive = new MLiveClass();

            // Ретрай на случай временной занятости устройства (0x800700AA)
            const int maxAttempts = 10;
            const int delayMs = 300;
            for (int attempt = 1; attempt <= maxAttempts; attempt++)
            {
                try
                {
                    m_objLive.DeviceSet("video", bmdDeviceName, "");
                    return m_objLive;
                }
                catch (System.Runtime.InteropServices.COMException comEx) when ((uint)comEx.HResult == 0x800700AA)
                {
                    if (attempt == maxAttempts) throw;
                    Thread.Sleep(delayMs);
                }
            }

            return m_objLive;
        }

        /// <summary>
        /// Настраивает BMD-устройство как видео источник для MLiveClass
        /// </summary>
        /// <param name="m_objLive">Экземпляр MLiveClass</param>
        /// <param name="bmdDeviceName">Имя BMD-устройства в системе</param>
        public static void SetupBMDInput(MLiveClass m_objLive, string bmdDeviceName)
        {
            m_objLive.DeviceSet("video", bmdDeviceName, "");
            Console.WriteLine($"Установлено BMD устройство: {bmdDeviceName}");
        }

        /// <summary>
        /// Инициализирует и настраивает объект MLiveClass для работы с NDI
        /// </summary>
        /// <param name="expectedNDIDestinationName">Имя NDI destination, которое ожидается для подключения</param>
        /// <returns>Инициализированный объект MLiveClass</returns>
        public static MLiveClass InitializeAndSetupMLive(string expectedNDIDestinationName)
        {
            // Инициализируем MLiveClass для получения NDI
            var m_objLive = new MLiveClass();

            // Получаем список доступных видеоустройств
            int nCount = 0;
            m_objLive.DeviceGetCount(0, "video", out nCount);
            string[] deviceArray = new string[nCount];

            for (int i = 0; i < nCount; i++)
            {
                m_objLive.DeviceGetByIndex(0, "video", i, out string strName, out _);
                deviceArray[i] = strName;
            }

            // Шаг 9: Устанавливаем NDI как видеоустройство
            m_objLive.DeviceSet("video", "NDI Receiver", "");

            return m_objLive;
        }

        /// <summary>
        /// Настраивает NDI output для объекта MLiveClass
        /// </summary>
        /// <param name="m_objLive">Объект MLiveClass, который нужно настроить</param>
        /// <param name="expectedNDIDestinationName">Имя NDI destination, которое нужно найти и подключить</param>
        /// <exception cref="InvalidOperationException">Выбрасывается, если не удалось найти указанный NDI destination</exception>
        public static void SetupNDIInput(MLiveClass m_objLive, string expectedNDIDestinationName)
        {
            int maxRetries = 20;
            int retryDelay = 1500; // 1.5 секунды
            
            for (int attempt = 0; attempt < maxRetries; attempt++)
            {
                // Даем дополнительное время на обновление NDI сети
                if (attempt > 0)
                {
                    System.Threading.Thread.Sleep(1000);
                }
                
                // Получаем список входов (line-in) после установки NDI
                int mCount = 0;
                m_objLive.DeviceGetCount(0, "video::line-in", out mCount);
                string[] inputLinesArray = new string[mCount];

                for (int i = 0; i < mCount; i++)
                {
                    m_objLive.DeviceGetByIndex(0, "video::line-in", i, out string strName, out _);
                    inputLinesArray[i] = strName;
                }

                Console.WriteLine($"Попытка {attempt + 1}: Найдено {mCount} NDI источников");
                foreach (var line in inputLinesArray)
                {
                    Console.WriteLine($"  - {line}");
                }

                // Выбираем нужный NDI output по точному совпадению имени
                bool found = false;
                foreach (var line in inputLinesArray)
                {
                    if (line.Contains(expectedNDIDestinationName))
                    {
                        m_objLive.DeviceSet("video::line-in", line, "");
                        Console.WriteLine($"Подключено к NDI output: {line}");
                        found = true;
                        break;
                    }
                }

                if (found)
                {
                    return; // Успешно подключились
                }

                // Если не нашли, ждем и пробуем снова
                if (attempt < maxRetries - 1)
                {
                    Console.WriteLine($"NDI destination с именем '{expectedNDIDestinationName}' не найден, повторная попытка через {retryDelay}мс...");
                    System.Threading.Thread.Sleep(retryDelay);
                }
            }

            throw new InvalidOperationException($"Не удалось найти NDI destination с именем, содержащим: {expectedNDIDestinationName} после {maxRetries} попыток");
        }

        /// <summary>
        /// Запускает работу объекта MLiveClass
        /// </summary>
        /// <param name="m_objLive">Объект MLiveClass для запуска</param>
        public static void StartMLive(MLiveClass m_objLive)
        {
            // Запускаем объект MLive
            (m_objLive as IMObject).ObjectStart(null);
        }

        /// <summary>
        /// Безопасно останавливает и освобождает объект MLiveClass
        /// </summary>
        /// <param name="m_objLive">Объект MLiveClass для освобождения</param>
        public static void SafeCleanupMLive(ref MLiveClass m_objLive)
        {
            if (m_objLive != null)
            {
                try
                {
                    (m_objLive as IMObject).ObjectClose();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"SafeCleanupMLive: ObjectClose failed: {ex.Message}");
                }
                try
                {
                    Marshal.ReleaseComObject(m_objLive);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"SafeCleanupMLive: ReleaseComObject failed: {ex.Message}");
                }
                m_objLive = null;
            }
        }

        /// <summary>
        /// Ожидает и получает статистику видео/аудио с повторными попытками.
        /// Возвращает (videoFormat, audioFormat).
        /// </summary>
        public static (string videoFormat, string audioFormat) WaitForStreamStats(
            MLiveClass m_objLive,
            int maxAttempts = 10,
            int delayMs = 2000)
        {
            string videoFormat = null;
            string audioFormat = null;

            for (int attempt = 1; attempt <= maxAttempts; attempt++)
            {
                m_objLive.PropsGet("stat::video", out videoFormat);
                m_objLive.PropsGet("stat::audio", out audioFormat);

                Console.WriteLine($"Попытка {attempt}/{maxAttempts}: Видео формат: {videoFormat ?? "(null)"}, Аудио формат: {audioFormat ?? "(null)"}");

                if (!string.IsNullOrEmpty(videoFormat) && !string.IsNullOrEmpty(audioFormat))
                {
                    return (videoFormat, audioFormat);
                }

                if (attempt < maxAttempts)
                {
                    Thread.Sleep(delayMs);
                }
            }

            Console.WriteLine($"Видео формат: {videoFormat ?? "(null)"}");
            Console.WriteLine($"Аудио формат: {audioFormat ?? "(null)"}");
            return (videoFormat, audioFormat);
        }

        public static class MediaFormatHelper
        {
            /// <summary>
            /// Проверяет параметры видеоформата
            /// </summary>
            /// <param name="videoFormat">Строка с описанием видеоформата (например: "1280(2560)x720(HDYC)@30.000p")</param>
            /// <param name="expectedResolution">Ожидаемое разрешение (например: "1280x720")</param>
            /// <param name="expectedFramerate">Ожидаемая частота кадров (например: 30.0)</param>
            /// <param name="expectedPixelFormat">Ожидаемый формат пикселей (например: "HDYC")</param>
            /// <param name="expectedInterlaced">Ожидаемый тип развертки (true - чересстрочная, false - прогрессивная, null - не проверять)</param>
            /// <exception cref="AssertFailedException">Выбрасывается, если какой-либо параметр не соответствует ожидаемому</exception>
            public static void AssertVideoFormat(string videoFormat,
                string expectedResolution,
                double expectedFramerate,
                string expectedPixelFormat,
                bool? expectedInterlaced = null)
            {
                // Пример формата: "1280(2560)x720(HDYC)@30.000p (16:9)"

                Assert.IsFalse(string.IsNullOrEmpty(videoFormat),
                    "Видео формат пуст или null. NDI поток мог не успеть запуститься.");

                // 1. Проверка разрешения
                var resolutionMatch = Regex.Match(videoFormat, @"^(\d+)\(?\d*\)?x(\d+)\(?\w*\)?");
                Assert.IsTrue(resolutionMatch.Success, $"Не удалось распознать разрешение в формате: {videoFormat}");

                var actualResolution = $"{resolutionMatch.Groups[1].Value}x{resolutionMatch.Groups[2].Value}";
                Assert.AreEqual(expectedResolution, actualResolution,
                    $"Ожидаемое разрешение: {expectedResolution}, фактическое: {actualResolution}");

                // 2. Проверка частоты кадров
                var framerateMatch = Regex.Match(videoFormat, @"@([\d.]+)([pi])");
                Assert.IsTrue(framerateMatch.Success, $"Не удалось распознать частоту кадров в формате: {videoFormat}");

                var actualFramerate = double.Parse(framerateMatch.Groups[1].Value, CultureInfo.InvariantCulture);
                Assert.AreEqual(expectedFramerate, actualFramerate, 0.5,
                    $"Ожидаемая частота кадров: {expectedFramerate}, фактическая: {actualFramerate}");

                // 3. Проверка прогрессивной/чересстрочной развертки
                if (expectedInterlaced.HasValue)
                {
                    var scanType = framerateMatch.Groups[2].Value;
                    bool isInterlaced = scanType == "i";
                    Assert.AreEqual(expectedInterlaced.Value, isInterlaced,
                        $"Ожидаемый тип развертки: {(expectedInterlaced.Value ? "чересстрочная" : "прогрессивная")}, " +
                        $"фактический: {(isInterlaced ? "чересстрочная" : "прогрессивная")}");
                }

                // 4. Проверка формата пикселей
                var pixelFormatMatch = Regex.Match(videoFormat, @"x\d+\(([^)]+)\)");
                if (!pixelFormatMatch.Success)
                {
                    // Альтернативный вариант, если формат другой
                    pixelFormatMatch = Regex.Match(videoFormat, @"\d+x\d+\(([^)]+)\)");
                }

                Assert.IsTrue(pixelFormatMatch.Success, $"Не удалось распознать формат пикселей в формате: {videoFormat}");

                var actualPixelFormat = pixelFormatMatch.Groups[1].Value;
                Assert.AreEqual(expectedPixelFormat, actualPixelFormat,
                    $"Ожидаемый формат пикселей: {expectedPixelFormat}, фактический: {actualPixelFormat}");
            }

            /// <summary>
            /// Проверяет параметры аудиоформата
            /// </summary>
            /// <param name="audioFormat">Строка с описанием аудиоформата (например: "2,16000,32f:0000000000000000000000000000001")</param>
            /// <param name="expectedChannels">Ожидаемое количество каналов</param>
            /// <param name="expectedSampleRate">Ожидаемая частота дискретизации (в Hz)</param>
            /// <param name="expectedBits">Ожидаемая битность</param>
            /// <exception cref="AssertFailedException">Выбрасывается, если какой-либо параметр не соответствует ожидаемому</exception>
            public static void AssertAudioFormat(string audioFormat,
                int expectedChannels,
                int expectedSampleRate,
                int expectedBits)
            {
                Assert.IsFalse(string.IsNullOrEmpty(audioFormat),
                    "Аудио формат пуст или null. NDI поток мог не успеть запуститься.");

                // Примеры поддерживаемых форматов:
                // "2,16000,32f:0000000000000000000000000000001"
                // "16,48000,32i:00000000000000001"

                // Разбиваем строку, учитывая все возможные разделители
                var parts = audioFormat.Split(new[] { ',', 'f', 'i', ':' }, StringSplitOptions.RemoveEmptyEntries);

                Assert.IsTrue(parts.Length >= 3, $"Не удалось распознать аудио формат: {audioFormat}");

                // Проверка количества каналов
                if (!int.TryParse(parts[0], out var actualChannels))
                {
                    Assert.Fail($"Не удалось распознать количество каналов: {parts[0]}");
                }
                Assert.AreEqual(expectedChannels, actualChannels,
                    $"Ожидаемое количество каналов: {expectedChannels}, фактическое: {actualChannels}");

                // Проверка частоты дискретизации
                if (!int.TryParse(parts[1], out var actualSampleRate))
                {
                    Assert.Fail($"Не удалось распознать частоту дискретизации: {parts[1]}");
                }
                Assert.AreEqual(expectedSampleRate, actualSampleRate,
                    $"Ожидаемая частота дискретизации: {expectedSampleRate}, фактическая: {actualSampleRate}");

                // Проверка битности (убираем любые нечисловые символы)
                var bitsStr = new string(parts[2].Where(char.IsDigit).ToArray());
                if (!int.TryParse(bitsStr, out var actualBits))
                {
                    Assert.Fail($"Не удалось распознать битность: {parts[2]}");
                }
                Assert.AreEqual(expectedBits, actualBits,
                    $"Ожидаемая битность: {expectedBits}, фактическая: {actualBits}");
            }
        }

            /// <summary>
            /// Отдать видео на выход рендерера в отдельном потоке.
            /// </summary>
            /// <param name="DeviceName">Имя устройства (Можно не полное, поиск происходит по ПЕРВОМУ совпадению подстроки).</param>
            /// <param name="TimeToWork_S">Время вывода видео на рендерер (По окончанию теста, закрывается автоматически).</param>
            /// <param name="OutputFormat">Конверсия для рендерера.</param>
            /// <param name="PathToVideoToOutput">Путь до видео, которые нужно выводить на рендерер.</param>
            public static void OutputVideoToRenderer(String DeviceName, Double TimeToWork_S, MFORMATSLib.M_AV_PROPS? OutputFormat = null, String? PathToVideoToOutput = null)
        {
            
            if (string.IsNullOrEmpty(PathToVideoToOutput))
            {
                PathToVideoToOutput = DeviceConfig.Instance.VideoPath;
            }

            Task.Run(() => { 

                MFORMATSLib.MFReaderClass m_objReader = new MFReaderClass();
                MFORMATSLib.MFRendererClass m_objRenderer = new MFRendererClass();

                SetupMFRenderer(ref m_objRenderer, DeviceName, out Boolean Successed);

                if (!Successed)
                {
                    Assert.Fail(Environment.NewLine + "Can't Setup MFRenderer Instance!");
                }

                try
                {
                    // 1 минутное видео:
                    m_objReader.ReaderOpen(PathToVideoToOutput, @"loop=true");
                }
                catch (Exception ex)
                {
                    Assert.Fail(@"Can't open the file " + ex.Message);
                }

                if (DeviceName.ToUpper().Contains("NDI"))
                {
                    m_objRenderer.PropsSet("ndi_name", "DT_DC_NDI");
                }


                MFORMATSLib.M_AV_PROPS m_AV_PROPS = new MFORMATSLib.M_AV_PROPS();

                if (OutputFormat == null)
                {
                    m_AV_PROPS.vidProps.eVideoFormat = MFORMATSLib.eMVideoFormat.eMVF_HD1080_25p;
                    m_AV_PROPS.audProps.nBitsPerSample = 16;
                    m_AV_PROPS.audProps.nChannels = 2;
                    m_AV_PROPS.audProps.nSamplesPerSec = 48000;
                }
                else
                {
                    m_AV_PROPS = (MFORMATSLib.M_AV_PROPS)OutputFormat;
                }

                DateTime StartTime = DateTime.Now;

                while (DateTime.Now.Subtract(StartTime).TotalSeconds < TimeToWork_S)
                {
                    m_objReader.SourceFrameConvertedGet(ref m_AV_PROPS, 0, out MFFrame pFrame, "");
                    m_objRenderer.ReceiverFramePut(pFrame, -1, "");

                    Marshal.ReleaseComObject(pFrame);
                }

                m_objReader.ReaderClose();
                m_objRenderer.DeviceClose();

                GC.Collect();
            });
        }

        public enum Tone
        {
            Beep,
            Pop,
            Fill,
            No_Audio
        };

        public struct NDI_props
        {
            public string Name;
            public int Width;
            public int Height;
            public int AspectX;
            public int AspectY;
            public double FrameRate;
            public Tone Tone;
            public double DurationInSeconds;
            public NDI_props()
            {
                this.Name = "NDI Test Source";
                this.Width = 1920;
                this.Height = 1080;
                this.AspectX = 16;
                this.AspectY = 9;
                this.FrameRate = 25;
                this.Tone = Tone.Beep;
                this.DurationInSeconds = 3600;
            }
        }

        public static string StartNDISource()
        {
            NDI_props ndi_props = new();
            return StartNDISource(ndi_props);
        }

        public static string StartNDISource(string NDI_Name)
        {
            NDI_props ndi_props = new();
            ndi_props.Name = NDI_Name;
            return StartNDISource(ndi_props);
        }

        public static string StartNDISource(NDI_props properties)
        {
            Task.Run(() =>
            {
                // this will show up as a source named "Example" with all other settings at their defaults
                using (NewTek.NDI.Sender sendInstance = new NewTek.NDI.Sender(properties.Name, true, false, null, null))
                {
                    int Numerator = (int)Math.Round(properties.FrameRate) * 1000;
                    int Denominator = 1000;

                    if (Math.Round(properties.FrameRate) - properties.FrameRate > 0 && Math.Round(properties.FrameRate) - properties.FrameRate < 0.07)
                        Denominator = 1001;

                    using (NewTek.NDI.VideoFrame videoFrame = new NewTek.NDI.VideoFrame(properties.Width, properties.Height, ((float)properties.AspectX / (float)properties.AspectY), Numerator, Denominator))
                    using (NewTek.NDI.AudioFrame audioFrame = new NewTek.NDI.AudioFrame((int)(48000 / properties.FrameRate), 48000, 1))
                    {
                        // get a compatible bitmap and graphics context from our video frame.
                        // also sharing a using scope.
                        using (Bitmap bmp = new Bitmap(videoFrame.Width, videoFrame.Height, videoFrame.Stride, System.Drawing.Imaging.PixelFormat.Format32bppPArgb, videoFrame.BufferPtr))
                        using (Graphics graphics = Graphics.FromImage(bmp))
                        {
                            graphics.SmoothingMode = SmoothingMode.AntiAlias;

                            // We'll use these later inside the loop
                            StringFormat textFormat = new StringFormat();
                            textFormat.Alignment = StringAlignment.Center;
                            textFormat.LineAlignment = StringAlignment.Center;

                            FontFamily fontFamily = new FontFamily("Arial");
                            Pen outlinePen = new Pen(Color.Black, 2.0f);
                            Pen thinOutlinePen = new Pen(Color.Black, 1.0f);

                            for (int frameNumber = 0; frameNumber < (properties.DurationInSeconds * properties.FrameRate); frameNumber++)
                            {
                                audioFrame.NumSamples = (int)(48000 / properties.FrameRate);
                                audioFrame.ChannelStride = audioFrame.NumSamples * sizeof(float);

                                if (properties.Tone == Tone.Fill)
                                {
                                    bool doTone = true;
                                    // should never happen
                                    if (audioFrame.AudioBuffer == IntPtr.Zero)
                                        return;

                                    // temp space for floats
                                    float[] floatBuffer = new float[audioFrame.NumSamples];

                                    // make the tone or silence
                                    double cycleLength = (double)audioFrame.SampleRate / 1000.0;
                                    int sampleNumber = 0;
                                    for (int i = 0; i < audioFrame.NumSamples; i++)
                                    {
                                        double time = sampleNumber++ / cycleLength;
                                        floatBuffer[i] = doTone ? (float)(Math.Sin(2.0f * Math.PI * time) * 0.1) : 0.0f;
                                    }

                                    // fill each channel with our floats...
                                    for (int ch = 0; ch < audioFrame.NumChannels; ch++)
                                    {
                                        // scary pointer math ahead...
                                        // where does this channel start in the unmanaged buffer?
                                        IntPtr destStart = new IntPtr(audioFrame.AudioBuffer.ToInt64() + (ch * audioFrame.ChannelStride));

                                        // copy the float array into the channel
                                        Marshal.Copy(floatBuffer, 0, destStart, audioFrame.NumSamples);
                                    }
                                }
                                else if (properties.Tone == Tone.Pop)
                                {
                                    bool doTone = (frameNumber - 1) % properties.FrameRate != 0; // (frameNumber - 1) - звук вставляется на 1 кадр раньше, из-за бага NDI с рассинхроном в 1 кадр. 

                                    // should never happen
                                    if (audioFrame.AudioBuffer == IntPtr.Zero)
                                        break;

                                    // temp space for floats
                                    float[] floatBuffer = new float[audioFrame.NumSamples];

                                    // make the tone or silence
                                    double cycleLength = (double)audioFrame.SampleRate / 1000.0;
                                    int sampleNumber = 0;
                                    for (int i = 0; i < audioFrame.NumSamples; i++)
                                    {
                                        double time = sampleNumber++ / cycleLength;
                                        floatBuffer[i] = doTone ? (float)(Math.Sin(2.0f * Math.PI * time) * 0.1) : 0.0f;
                                    }

                                    // fill each channel with our floats...
                                    for (int ch = 0; ch < audioFrame.NumChannels; ch++)
                                    {
                                        // scary pointer math ahead...
                                        // where does this channel start in the unmanaged buffer?
                                        IntPtr destStart = new IntPtr(audioFrame.AudioBuffer.ToInt64() + (ch * audioFrame.ChannelStride));

                                        // copy the float array into the channel
                                        Marshal.Copy(floatBuffer, 0, destStart, audioFrame.NumSamples);
                                    }
                                }
                                else if (properties.Tone == Tone.Beep)
                                {
                                    bool doTone = (frameNumber - 1) % properties.FrameRate == 0; // (frameNumber - 1) - звук вставляется на 1 кадр раньше, из-за бага NDI с рассинхроном в 1 кадр. 

                                    // should never happen
                                    if (audioFrame.AudioBuffer == IntPtr.Zero)
                                        break;

                                    // temp space for floats
                                    float[] floatBuffer = new float[audioFrame.NumSamples];

                                    // make the tone or silence
                                    double cycleLength = (double)audioFrame.SampleRate / 1000.0;
                                    int sampleNumber = 0;
                                    for (int i = 0; i < audioFrame.NumSamples; i++)
                                    {
                                        double time = sampleNumber++ / cycleLength;
                                        floatBuffer[i] = doTone ? (float)(Math.Sin(2.0f * Math.PI * time) * 0.1) : 0.0f;
                                    }

                                    // fill each channel with our floats...
                                    for (int ch = 0; ch < audioFrame.NumChannels; ch++)
                                    {
                                        // scary pointer math ahead...
                                        // where does this channel start in the unmanaged buffer?
                                        IntPtr destStart = new IntPtr(audioFrame.AudioBuffer.ToInt64() + (ch * audioFrame.ChannelStride));

                                        // copy the float array into the channel
                                        Marshal.Copy(floatBuffer, 0, destStart, audioFrame.NumSamples);
                                    }
                                }

                                if (properties.Tone != Tone.No_Audio)
                                    sendInstance.Send(audioFrame);

                                // fill it with a lovely color
                                if (frameNumber % properties.FrameRate == 0 && (properties.Tone == Tone.Beep || properties.Tone == Tone.Pop))
                                    graphics.Clear(System.Drawing.Color.Lime); // Color.Lime = 0x00FF00 (RGB)
                                else
                                    graphics.Clear(System.Drawing.Color.Red);

                                GraphicsPath path;

                                // make a text path
                                path = new GraphicsPath();
                                path.AddString(String.Format("Frame {0}", frameNumber.ToString()), fontFamily, 0, 96.0f, new System.Drawing.Point((int)properties.Width / 2, (int)properties.Height / 4), textFormat);

                                // Draw the pretty text
                                graphics.FillPath(Brushes.White, path);
                                graphics.DrawPath(outlinePen, path);

                                // show current time
                                //DrawPrettyText(graphics, System.DateTime.Now.ToString(), 96.0f, fontFamily, new Point(960, 900), textFormat, Brushes.White, outlinePen);

                                // We now submit the frame. Note that this call will be clocked so that we end up submitting
                                sendInstance.Send(videoFrame);

                            } // for loop - frameNumber

                        } // using bmp and graphics

                    } // using audioFrame and videoFrame

                } // using sendInstance

            });
            return Environment.MachineName + " (" + properties.Name + ")";
        }

        internal static string? GetFileBySourceName(string outputFolder, string sourceName, string fileExtension)
        {
            if (string.IsNullOrEmpty(outputFolder) || string.IsNullOrEmpty(sourceName) || string.IsNullOrEmpty(fileExtension))
            {
                throw new ArgumentException("Параметры не могут быть null или пустыми.");
            }

            // Проверяем, существует ли папка
            if (!Directory.Exists(outputFolder))
            {
                throw new DirectoryNotFoundException($"Папка не найдена: {outputFolder}");
            }

            // Ищем файлы с указанным расширением
            var files = Directory.GetFiles(outputFolder, $"*.{fileExtension}", SearchOption.TopDirectoryOnly);

            // Фильтруем файлы по имени источника
            foreach (var file in files)
            {
                var fileName = Path.GetFileNameWithoutExtension(file);
                if (fileName.Contains(sourceName, StringComparison.OrdinalIgnoreCase))
                {
                    return file; // Возвращаем первый подходящий файл
                }
            }

            // Если файл не найден, возвращаем null
            return null;
        }

        /// <summary>
        /// Возвращает количество используемой оперативной памяти выбранным процессом (в МБ)
        /// </summary>
        /// <param name="process">Возможные значения "testhost", "MServer", "DirectTake", "DirectConvert"</param>
        public static float GetRAMUsage(ProcessName process)
        {
            PerformanceCounter ramCounter;
            ramCounter = new PerformanceCounter("Process", "Working Set", process.ToString());
            float firstValue = ramCounter.NextValue();
            return (float)(firstValue / 1024.0 / 1024);
        }

        /// <summary>
        /// Замеряет среднее потребление памяти за указанный период
        /// </summary>
        /// <param name="process">Процесс для мониторинга</param>
        /// <param name="durationMs">Время замера (мс)</param>
        /// <param name="intervalMs">Интервал между замерами (мс)</param>
        /// <returns>Среднее значение памяти (МБ)</returns>
        public static async Task<float> MeasureAverageMemoryUsage(ProcessName process, int durationMs, int intervalMs)
        {
            var measurements = new List<float>();
            var stopwatch = Stopwatch.StartNew();

            try
            {
                // Проверяем, что процесс существует
                var processes = Process.GetProcessesByName(process.ToString());
                if (processes.Length == 0)
                {
                    Console.WriteLine($"Process '{process}' not found for memory measurement");
                    return 0;
                }

                // Первый вызов для инициализации счетчика
                using var ramCounter = new PerformanceCounter("Process", "Working Set", process.ToString());
                _ = ramCounter.NextValue();

                // Даем время на инициализацию счетчика
                await Task.Delay(500);

                while (stopwatch.ElapsedMilliseconds < durationMs)
                {
                    await Task.Delay(Math.Max(100, intervalMs)); // Минимальный интервал 100мс
                    try
                    {
                        // Второй вызов получает актуальное значение
                        float memoryMB = ramCounter.NextValue() / 1024f / 1024f;
                        
                        // Игнорируем нулевые значения (ошибка счетчика)
                        if (memoryMB > 0)
                        {
                            measurements.Add(memoryMB);
                        }
                        else
                        {
                            Console.WriteLine($"Warning: Got zero memory reading for process '{process}'");
                        }
                    }
                    catch (Exception ex) when (ex is InvalidOperationException || ex is System.ComponentModel.Win32Exception)
                    {
                        Console.WriteLine($"Memory measurement error for process '{process}': {ex.Message}");
                        continue;
                    }
                }

                float averageMemory = measurements.Count > 0 ? measurements.Average() : 0;
                Console.WriteLine($"Memory measurement for '{process}': {measurements.Count} valid readings, average: {averageMemory:F2} MB");
                
                return averageMemory;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to measure memory for process '{process}': {ex.Message}");
                return 0;
            }
        }

        public enum ProcessName
        {
            testhost,
            MServer,
            DirectTake,
            DirectConvert
        }

        /// <summary>
        /// Получает имя текущей машины
        /// </summary>
        /// <returns>Имя машины</returns>
        public static string GetMachineName()
        {
            return Environment.MachineName;
        }

        /// <summary>
        /// Загружает конфигурацию из сетевой папки и автоматически выбирает environment на основе имени машины
        /// </summary>
        /// <param name="configPath">Путь к конфигурационному файлу</param>
        /// <returns>Загруженная конфигурация с выбранным environment</returns>
        public static JObject LoadConfigWithAutoEnvironment(string configPath = @"\\192.168.10.100\web\DTWrapper_config\appconfig.json")
        {
            // Загружаем JSON конфигурацию
            string configContent = File.ReadAllText(configPath);
            JObject config = JObject.Parse(configContent);

            // Получаем имя текущей машины
            string machineName = GetMachineName();
            Console.WriteLine($"Текущая машина: {machineName}");

            // Получаем маппинг машин на environment
            var machineMapping = config["DeviceSettings"]["MachineMapping"];
            string selectedEnvironment = "DEFAULT"; // По умолчанию

            if (machineMapping != null)
            {
                // Ищем точное совпадение имени машины
                var exactMatch = machineMapping[machineName];
                if (exactMatch != null)
                {
                    selectedEnvironment = exactMatch.ToString();
                    Console.WriteLine($"Найдено совпадение для машины '{machineName}': {selectedEnvironment}");
                }
                else
                {
                    Console.WriteLine($"Совпадение для машины '{machineName}' не найдено. Используется DEFAULT");
                }
            }

            // Устанавливаем выбранный environment
            config["DeviceSettings"]["Environment"] = selectedEnvironment;
            Console.WriteLine($"Выбран environment: {selectedEnvironment}");

            return config;
        }

        /// <summary>
        /// Получает настройки для текущей машины из конфигурации
        /// </summary>
        /// <param name="configPath">Путь к конфигурационному файлу</param>
        /// <returns>Настройки environment для текущей машины</returns>
        public static JObject GetMachineEnvironmentSettings(string configPath = @"\\192.168.10.100\web\DTWrapper_config\appconfig.json")
        {
            var config = LoadConfigWithAutoEnvironment(configPath);
            string selectedEnvironment = config["DeviceSettings"]["Environment"].ToString();
            return (JObject)config["DeviceSettings"]["Environments"][selectedEnvironment];
        }

        public readonly struct ChromeUrlDetectionResult
        {
            public ChromeUrlDetectionResult(bool isExpected, string? detectedUrl, int? processId)
            {
                IsExpected = isExpected;
                DetectedUrl = detectedUrl;
                ProcessId = processId;
            }

            public bool IsExpected { get; }
            public string? DetectedUrl { get; }
            public int? ProcessId { get; }
        }

        public static ChromeUrlDetectionResult WaitForChromeUrl(string expectedUrl, TimeSpan timeout)
        {
            if (string.IsNullOrWhiteSpace(expectedUrl))
            {
                throw new ArgumentException("URL must be provided", nameof(expectedUrl));
            }

            Thread.Sleep(1500);
            var deadline = DateTime.UtcNow + timeout;
            string? lastDetectedUrl = null;
            int? detectedProcessId = null;
            var processNames = new[] { "chrome", "msedge" };

            Uri? expectedUri = null;
            Uri.TryCreate(expectedUrl, UriKind.Absolute, out expectedUri);

            while (DateTime.UtcNow < deadline)
            {
                foreach (var processName in processNames)
                {
                    foreach (var process in Process.GetProcessesByName(processName))
                    {
                        try
                        {
                            var commandLine = GetProcessCommandLine(process.Id);
                            var detectedUrl = ExtractUrlFromCommandLine(commandLine);

                            if (string.IsNullOrEmpty(detectedUrl))
                            {
                                continue;
                            }

                            lastDetectedUrl = detectedUrl;
                            detectedProcessId = process.Id;

                            if (IsUrlMatch(detectedUrl, expectedUrl, expectedUri))
                            {
                                return new ChromeUrlDetectionResult(true, detectedUrl, detectedProcessId);
                            }
                        }
                        catch (InvalidOperationException)
                        {
                            // Процесс завершился — игнорируем.
                        }
                        finally
                        {
                            process.Dispose();
                        }
                    }
                }

                Thread.Sleep(500);
            }

            return new ChromeUrlDetectionResult(false, lastDetectedUrl, detectedProcessId);
        }

        /// <summary>
        /// Завершает все процессы Chrome и Edge, чтобы гарантировать чистый запуск браузера.
        /// Это необходимо потому, что GetProcessCommandLine возвращает командную строку процесса,
        /// заданную при его запуске — она НЕ обновляется при открытии новых вкладок.
        /// Если браузер уже запущен, новый URL откроется в новой вкладке существующего окна,
        /// и тест увидит старый URL из командной строки.
        /// </summary>
        public static void CloseAllBrowsers()
        {
            var processNames = new[] { "chrome", "msedge" };
            foreach (var processName in processNames)
            {
                foreach (var proc in Process.GetProcessesByName(processName))
                {
                    try
                    {
                        proc.Kill(entireProcessTree: true);
                    }
                    catch (InvalidOperationException)
                    {
                        // Процесс уже завершился.
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"[Helpers] Не удалось завершить процесс {processName} (PID {proc.Id}): {ex.Message}");
                    }
                    finally
                    {
                        proc.Dispose();
                    }
                }
            }

            // Даём процессам время завершиться, чтобы не было zombie-процессов
            Thread.Sleep(500);
        }

        /// <summary>
        /// Закрывает вкладку/окно Chrome по PID. Пытаемся послать WM_CLOSE конкретному окну, а не убивать весь Chrome.
        /// </summary>
        public static void CloseChromeByProcessId(int? processId)
        {
            if (processId is null)
            {
                return;
            }

            try
            {
                using var process = Process.GetProcessById(processId.Value);
                if (process.HasExited)
                {
                    return;
                }

                IntPtr windowHandle = process.MainWindowHandle;
                if (windowHandle == IntPtr.Zero)
                {
                    windowHandle = FindWindowHandleByProcess(process.Id);
                }

                if (windowHandle != IntPtr.Zero)
                {
                    SendMessage(windowHandle, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
                    if (!process.WaitForExit(5000) && !process.HasExited)
                    {
                        process.Kill(entireProcessTree: false);
                    }
                }
                else
                {
                    process.Kill(entireProcessTree: false);
                }
            }
            catch (ArgumentException)
            {
                // Процесс уже завершён.
            }
            catch (InvalidOperationException)
            {
                // Нет доступа или процесс уже завершился.
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Не удалось закрыть Chrome (PID {processId}): {ex.Message}");
            }
        }

        private const int WM_CLOSE = 0x0010;

        private static string? GetProcessCommandLine(int processId)
        {
            try
            {
                using var searcher = new ManagementObjectSearcher($"SELECT CommandLine FROM Win32_Process WHERE ProcessId = {processId}");
                using var objects = searcher.Get();

                foreach (ManagementObject obj in objects)
                {
                    return obj["CommandLine"]?.ToString();
                }
            }
            catch (ManagementException ex)
            {
                Debug.WriteLine($"[Helpers] Failed to read command line for PID {processId}: {ex.Message}");
            }
            catch (System.ComponentModel.Win32Exception ex)
            {
                Debug.WriteLine($"[Helpers] Access denied for PID {processId}: {ex.Message}");
            }

            return null;
        }

        private static bool IsUrlMatch(string detectedUrl, string expectedUrl, Uri? expectedUri)
        {
            if (detectedUrl.IndexOf(expectedUrl, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return true;
            }

            if (expectedUri != null && Uri.TryCreate(detectedUrl, UriKind.Absolute, out var detectedUri))
            {
                bool sameHost = string.Equals(expectedUri.Host, detectedUri.Host, StringComparison.OrdinalIgnoreCase);
                bool samePath = string.Equals(
                    expectedUri.AbsolutePath.TrimEnd('/'),
                    detectedUri.AbsolutePath.TrimEnd('/'),
                    StringComparison.OrdinalIgnoreCase);

                if (sameHost && samePath)
                {
                    return true;
                }
            }

            return false;
        }

        private static string? ExtractUrlFromCommandLine(string? commandLine)
        {
            if (string.IsNullOrWhiteSpace(commandLine))
            {
                return null;
            }

            var args = ParseCommandLineArguments(commandLine);
            if (args.Count > 0)
            {
                for (int i = args.Count - 1; i >= 0; i--)
                {
                    var candidate = args[i]?.Trim('"');
                    if (IsWebUrl(candidate))
                    {
                        return candidate;
                    }
                }
            }

            var regexMatch = Regex.Match(commandLine, @"https?://[^\s\""]+", RegexOptions.IgnoreCase);
            if (regexMatch.Success && IsWebUrl(regexMatch.Value))
            {
                return regexMatch.Value.Trim('"');
            }

            return null;
        }

        private static IReadOnlyList<string> ParseCommandLineArguments(string commandLine)
        {
            IntPtr argv = CommandLineToArgvW(commandLine, out int argc);
            if (argv == IntPtr.Zero || argc == 0)
            {
                return Array.Empty<string>();
            }

            try
            {
                var args = new string[argc];
                for (int i = 0; i < argc; i++)
                {
                    IntPtr argPtr = Marshal.ReadIntPtr(argv, i * IntPtr.Size);
                    args[i] = Marshal.PtrToStringUni(argPtr) ?? string.Empty;
                }

                return args;
            }
            finally
            {
                _ = LocalFree(argv);
            }
        }

        private static bool IsWebUrl(string? candidate)
        {
            if (string.IsNullOrWhiteSpace(candidate))
            {
                return false;
            }

            if (!candidate.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                !candidate.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            return Uri.TryCreate(candidate, UriKind.Absolute, out var uri) && !string.IsNullOrEmpty(uri.Host);
        }

        private static IntPtr FindWindowHandleByProcess(int processId)
        {
            IntPtr foundHandle = IntPtr.Zero;

            bool Callback(IntPtr hWnd, IntPtr lParam)
            {
                if (!IsWindowVisible(hWnd))
                {
                    return true;
                }

                _ = GetWindowThreadProcessId(hWnd, out uint pid);
                if (pid == processId)
                {
                    foundHandle = hWnd;
                    return false;
                }

                return true;
            }

            EnumWindows(Callback, IntPtr.Zero);
            return foundHandle;
        }

        [DllImport("user32.dll")]
        private static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("user32.dll")]
        private static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("shell32.dll", SetLastError = true)]
        private static extern IntPtr CommandLineToArgvW(string lpCmdLine, out int pNumArgs);

        [DllImport("kernel32.dll")]
        private static extern IntPtr LocalFree(IntPtr hMem);

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);

        private static List<PerformanceCounter> GetGPUCounters(string param)
        {

            var category = new PerformanceCounterCategory("GPU Engine");
            var counterNames = category.GetInstanceNames();
            var gpuCounters = counterNames
                                .Where(counterName => counterName.EndsWith(param))
                                .SelectMany(counterName => category.GetCounters(counterName))
                                .Where(counter => counter.CounterName.Equals("Utilization Percentage"))
                                .ToList();
            return gpuCounters;
        }

        private static float GetGPUUsage(List<PerformanceCounter> gpuCounters)
        {

            gpuCounters.ForEach(x => x.NextValue());
            Thread.Sleep(500);
            var result = gpuCounters.Sum(x => x.NextValue());
            return result;
        }

        /// <summary>
        /// Возвращает GPU usage (в %)
        /// </summary>
        /// <param name="param">Может быть "3D", "VideoDecode", "VideoEncode", и т.д. См. Task Manager</param>
        public static float GetGPUUsage(string param)
        {
            var gpuCounters = GetGPUCounters(param);
            var gpuUsage = GetGPUUsage(gpuCounters);
            return gpuUsage;
        }

        /// <summary>
        /// Возвращает GPU Memory usage (в МБ)
        /// </summary>
        /// <param name="param">Может быть "Dedicated Usage", "Shared Usage", и т.д. См. Task Manager</param>
        public static float GetGPUMemoryUsage(string param)
        {
            var category = new PerformanceCounterCategory("GPU Adapter Memory");
            var counterNames = category.GetInstanceNames();
            var gpuCounters = new List<PerformanceCounter>();
            var gpuCountersShared = new List<PerformanceCounter>();
            var result = 0f;

            foreach (string counterName in counterNames)
            {
                foreach (var counter in category.GetCounters(counterName))
                {
                    if (counter.CounterName == param)
                    {
                        gpuCounters.Add(counter);
                    }
                }
            }

            gpuCounters.ForEach(x =>
            {
                _ = x.NextValue();
            });

            Thread.Sleep(1000);

            gpuCounters.ForEach(x =>
            {
                result += x.NextValue();
            });

            return result / 1024 / 1024;

        }

        /// <summary>
        /// Временно перемещает все файлы лицензий (*.lic) из папки Direct Take.
        /// </summary>
        /// <param name="dtExecutablePath">Полный путь к DirectTake.exe</param>
        /// <returns>Список путей для восстановления лицензии. Если лицензий нет, возвращается пустой список.</returns>
        public static List<(string originalPath, string backupPath)> BackupDtLicenses(string dtExecutablePath)
        {
            if (string.IsNullOrWhiteSpace(dtExecutablePath))
            {
                throw new ArgumentException("Path to Direct Take executable is not specified.", nameof(dtExecutablePath));
            }

            string? dtFolder = Path.GetDirectoryName(dtExecutablePath);
            if (string.IsNullOrEmpty(dtFolder) || !Directory.Exists(dtFolder))
            {
                throw new DirectoryNotFoundException("DT folder was not found. Unable to backup license files.");
            }

            string[] licenseFiles = Directory.GetFiles(dtFolder, "*.lic", SearchOption.TopDirectoryOnly);
            var movedLicenses = new List<(string originalPath, string backupPath)>();

            if (licenseFiles.Length == 0)
            {
                return movedLicenses;
            }

            string backupFolder = Path.Combine(Path.GetTempPath(), "DirectTake_LicensesBackup");
            Directory.CreateDirectory(backupFolder);

            foreach (var licensePath in licenseFiles)
            {
                string backupPath = Path.Combine(backupFolder, $"{Path.GetFileName(licensePath)}.{Guid.NewGuid():N}.bak");
                File.Move(licensePath, backupPath, true);
                movedLicenses.Add((licensePath, backupPath));
            }

            return movedLicenses;
        }

        /// <summary>
        /// Восстанавливает ранее перемещённые лицензии.
        /// </summary>
        public static void RestoreDtLicenses(IEnumerable<(string originalPath, string backupPath)> movedLicenses)
        {
            foreach (var license in movedLicenses)
            {
                try
                {
                    if (File.Exists(license.backupPath))
                    {
                        Directory.CreateDirectory(Path.GetDirectoryName(license.originalPath)!);
                        File.Move(license.backupPath, license.originalPath, true);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Не удалось восстановить лицензию {license.originalPath}: {ex.Message}");
                }
            }
        }
    }

}
