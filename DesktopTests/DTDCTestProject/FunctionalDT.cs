using DTDCWrapperLib;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Diagnostics;
using System.Drawing;
using System.Threading.Tasks;
using System.Xml.Linq;
using static DTDCTests.Helpers;

namespace DTDCTests
{
    [TestClass]
    public class FunctionalDT
    {
        private const string NDISourceName = "huddle";
        private const string PresetName = "newProject";
        private const string SRTUrl = "srt://127.0.0.1:7891?mode=listener";
        string OutputFolder => DeviceConfig.Instance.OutputFolder;

        [ClassCleanup]
        public static void ClassCleanup()
        {
            foreach (var proc in Process.GetProcessesByName("DirectTake"))
            {
                try { proc.Kill(); } catch { }
            }
        }

        [Timeout(75000)]
        [TestMethod]
        public async Task CheckPreviewPlaybackSRTOutput_DT406()
        {
            Bitmap? image1 = null;
            Bitmap? image2 = null;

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
                DTWrapper.Destinations.AddPreset(PresetName, "SRT", "H.264 AVC (Cisco");
                DTWrapper.Destinations.NetworkStreaming(PresetName, SRTUrl);
                Assert.IsFalse(string.IsNullOrEmpty(DTWrapper.GetDestinationInfo(0)), "Destination not added");

                // Шаг 5: Выбор канала
                await DTTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 6: Начало записи
                DTWrapper.Channels.StartRecording(0);

                // Шаг 7: Проверка воспроизведения превью (захват изображений)
                await Task.Delay(1500);
                image1 = DTWrapper.GetPreviewBitmap(0);
                await Task.Delay(1000);
                image2 = DTWrapper.GetPreviewBitmap(0);

                DTWrapper.Channels.PauseStopSplit(0, "stop");
                await Task.Delay(2000);

                // Проверка различия изображений после закрытия приложения
                Assert.IsNotNull(image1, "Первое изображение не было захвачено.");
                Assert.IsNotNull(image2, "Второе изображение не было захвачено.");
                Assert.IsTrue(Helpers.AreDifferent(image1!, image2!), "Preview static");
            }
            finally
            {
                // Закрываем DT и проверяем, завершился ли процесс (при принудительном kill - тест возвращает ошибку)
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");
            }
        }

        [Timeout(120000)]
        [TestMethod]
        public async Task TimecodePersistsWhenDisabledMXF_DT316()
        {
            string Output = OutputFolder;

            try
            {
                // Шаг 1: Запуск приложения 
                DTTestBase.InitializeApplication();

                // Шаг 2: Добавление источника NDI
                DTTestBase.AddNDISource(NDISourceName);

                // Шаг 3: Настройка превью канала
                await DTTestBase.SetupChannelPreview(0, 0);

                // Шаг 4: Настройка local file destination (контейнер MXF)
                DTWrapper.Destinations.AddEdit();
                DTWrapper.Destinations.AddPreset("newProject", "MXF", "H.264 AVC (Cisco");
                DTWrapper.Destinations.FileRecording("newProject", locationFolder: Output);
                Assert.IsFalse(string.IsNullOrEmpty(DTWrapper.GetDestinationInfo(0)), "Destination not added");

                // Шаг 5: Выбор канала
                await DTTestBase.SelectChannelAndValidateDestination(0, 0, 0);

                // Шаг 6: Запись в течении 3-х секунд
                DTWrapper.Channels.StartRecording(0);
                await Task.Delay(3000);
                DTWrapper.Channels.PauseStopSplit(0, "stop");

                // Шаг 7: Финализация
                await Task.Delay(2000);

                // Шаг 8: Проверка таймкодов в записанном файле, удаление файла
                string? latestFile = Helpers.GetLatestFileInFolder(Output);
                if (latestFile != null)
                {
                    bool timecodesAreEnabled = Helpers.CheckDisabledTimecode(latestFile);
                    Helpers.DeleteFile(latestFile);
                    Assert.IsFalse(timecodesAreEnabled, "Timecodes are enabled in the output file.");
                }
                else
                {
                    Assert.Fail("No output file was created.");
                }
            }
            finally
            {
                // Закрываем DT и проверяем, завершился ли процесс
                await DTTestBase.CloseAppAndCheckProcess("DirectTake");
            }

        }

    }
}