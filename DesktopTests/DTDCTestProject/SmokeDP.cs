using DTDCWrapperLib;
using static DTDCTests.DPTestHelpers;

namespace DTDCTests
{
    /// <summary>Базовый UI smoke Direct Play, без оборудования и настроек Direct Take.</summary>
    [TestClass]
    [DoNotParallelize]
    [TestCategory("DPBasicSmoke")]
    public class SmokeDP
    {
        const double FramesPerSecond = 25;
        const double FrameSeconds = 1.0 / FramesPerSecond;
        public TestContext TestContext { get; set; } = null!;

        [TestInitialize]
        public void Initialize() => DPTestBase.InitializeApplication();

        [TestCleanup]
        public void Cleanup() => DPTestBase.Cleanup(TestContext);

        [TestMethod, Timeout(120000)]
        [Description("01. Приложение запускается и завершается после закрытия крестиком.")]
        public void LaunchAndClose_DT450()
        {
            var window = DPWrapper.GetMainWindow();
            Assert.IsNotNull(window, "Главное окно Direct Play не появилось.");
            Assert.IsTrue(window.IsEnabled, "Главное окно недоступно.");
            Assert.IsNotNull(DPWrapper.Require("miFile"));
            DPWrapper.CloseApp();
            Assert.IsTrue(DPWrapper.WaitForExit(15000), "После закрытия окна процесс Direct Play остался запущен.");
        }

        [TestMethod, Timeout(120000)]
        [Description("02. Сетевое видео появляется в Multiview и на Timeline; покадровый шаг показывает изображение.")]
        public void LoadVideoShowsPreviewAndTimeline_DT450()
        {
            LoadLinkedVideo();
            CollectionAssert.AreEqual(new[] { Path.GetFileName(DPTestBase.VideoPath) }, DPWrapper.Multiview.SourceNames);
            Assert.AreEqual(1, DPWrapper.Timeline.TrackCount, "На Timeline нет дорожки загруженного видео.");
            Assert.AreEqual(90, DPWrapper.Timeline.GetLaneState(0).Duration, 0.05, "Длительность тестового видео должна быть 90 секунд.");
            // После загрузки приложение кэширует первый кадр; Seek/Step запускает его показ в превью.
            AdvanceLinkedFrames(1, FramesPerSecond);
            Assert.IsTrue(WaitForColorBarsPreview(), "В центре превью нет изображения цветных полос тестового видео.");
        }

        [TestMethod, Timeout(120000)]
        [Description("03. Выбор второго источника обновляет выбранную карточку и Cut inspector.")]
        public void SelectSourceUpdatesCutInspector_DT450()
        {
            string otherVideo = Path.Combine(DPTestBase.VideoDirectory, "QA_A_25fps_60s.mov");
            DPTestBase.AddVideo(DPTestBase.VideoPath, otherVideo);
            Assert.AreEqual(2, DPWrapper.Multiview.SourceCount);
            Assert.AreEqual(2, DPWrapper.Timeline.TrackCount);
            foreach (int index in new[] { 1, 0 })
            {
                DPWrapper.Multiview.SelectSource(index);
                Assert.AreEqual(index, DPWrapper.Multiview.SelectedSourceIndex);
                Assert.AreEqual("SOURCE", DPWrapper.Multiview.GetSourceSelection(1 - index));
                string expected = Path.GetFileName(index == 0 ? DPTestBase.VideoPath : otherVideo);
                WaitUntil(() => DPWrapper.CutInspector.SelectedSourceName == expected,
                    $"Cut inspector не переключился на {expected}.");
            }
        }

        [TestMethod, Timeout(120000)]
        [Description("04. Общий Play запускает воспроизведение связанного источника и мастер-таймлайна.")]
        public void LinkedPlayAdvancesSourceAndMaster_DT450()
        {
            LoadLinkedVideo();
            Assert.IsTrue(PlayAndWaitForMovement(), "Play не запустил движение источника и мастер-таймлайна.");
            Assert.IsTrue(ReadPosition(DPWrapper.Multiview.GetSourcePosition(0)) > 0);
            Assert.IsTrue(ReadPosition(DPWrapper.Transport.MasterPosition) > 0);
        }

        [TestMethod, Timeout(120000)]
        [Description("05. Общая Pause удерживает позицию источника и мастер-таймлайна.")]
        public void PauseHoldsSourceAndMaster_DT450()
        {
            LoadLinkedVideo();
            Assert.IsTrue(PlayAndWaitForMovement(), "Воспроизведение перед Pause не началось.");
            DPWrapper.Transport.Pause();
            var positions = ObservePlaybackPositions();
            Assert.IsTrue(positions.MasterDrift <= 0.001, $"Мастер продолжает двигаться. {positions}");
            Assert.IsTrue(positions.SourceDrift <= 0.001, $"Источник продолжает двигаться. {positions}");
        }

        [TestMethod, Timeout(120000)]
        [Description("06. Общий Stop возвращает источник и мастер-таймлайн в начало.")]
        public void StopReturnsPlaybackToStart_DT450()
        {
            LoadLinkedVideo();
            Assert.IsTrue(PlayAndWaitForMovement(), "Воспроизведение перед Stop не началось.");
            DPWrapper.Transport.Stop();
            WaitUntil(() => ReadPosition(DPWrapper.Transport.MasterPosition) == 0 &&
                ReadPosition(DPWrapper.Multiview.GetSourcePosition(0)) == 0,
                () => "Stop не вернул мастер и источник в начало. " +
                $"Master: {DPWrapper.Transport.MasterPosition}; source: {DPWrapper.Multiview.GetSourcePosition(0)}.");
            var positions = ObservePlaybackPositions();
            Assert.IsTrue(positions.MasterDrift <= 0.001, $"Мастер продолжает двигаться после Stop. {positions}");
            Assert.IsTrue(positions.SourceDrift <= 0.001, $"Источник продолжает двигаться после Stop. {positions}");
        }

        [TestMethod, Timeout(120000)]
        [Description("07. Шаг вперёд и назад перемещает связанное видео ровно на один кадр при 25 FPS.")]
        public void StepForwardAndBackwardMovesOneFrame_DT450()
        {
            LoadLinkedVideo();
            AdvanceLinkedFrames(2, FramesPerSecond);
            DPWrapper.Transport.StepBackward();
            WaitForLinkedPosition(FrameSeconds);
            var positions = ObservePlaybackPositions();
            Assert.IsTrue(positions.MasterDrift <= 0.001, $"Мастер движется после покадрового шага. {positions}");
            Assert.IsTrue(positions.SourceDrift <= 0.001, $"Источник движется после покадрового шага. {positions}");
        }

        [TestMethod, Timeout(120000)]
        [Description("08. Mark in и Mark out задают корректный диапазон вырезки и её длительность.")]
        public void MarkInAndOutDefineCut_DT450()
        {
            LoadLinkedVideo();
            AdvanceLinkedFrames(2, FramesPerSecond);
            DPWrapper.CutInspector.MarkIn();
            AdvanceLinkedFrames(5, FramesPerSecond);
            DPWrapper.CutInspector.MarkOut();
            Assert.AreEqual(2 * FrameSeconds, ReadPosition(DPWrapper.CutInspector.MarkInText), 0.002, "Неверная позиция IN.");
            Assert.AreEqual(7 * FrameSeconds, ReadPosition(DPWrapper.CutInspector.MarkOutText), 0.002, "Неверная позиция OUT.");
            Assert.AreEqual(5 * FrameSeconds, ReadPosition(DPWrapper.CutInspector.CutDuration), 0.002, "Cut duration не равна OUT − IN.");
        }

        [TestMethod, Timeout(120000)]
        [Description("09. Add selected cut добавляет диапазон в очередь; Remove удаляет задание.")]
        public void AddAndRemoveSelectedCutInExportList_DT450()
        {
            LoadLinkedVideo();
            CreateSelectedCut(5, FramesPerSecond);
            Assert.AreEqual(0, ReadPosition(DPWrapper.CutInspector.MarkInText), 0.002);
            Assert.AreEqual(5 * FrameSeconds, ReadPosition(DPWrapper.CutInspector.MarkOutText), 0.002);
            Assert.AreEqual(5 * FrameSeconds, ReadPosition(DPWrapper.CutInspector.CutDuration), 0.002);
            var expected = (In: DPWrapper.CutInspector.MarkInText,
                Out: DPWrapper.CutInspector.MarkOutText, Duration: DPWrapper.CutInspector.CutDuration);
            DPWrapper.CutInspector.AddSelectedCut();
            DPWrapper.ExportList.Show();
            WaitUntil(() => DPWrapper.ExportList.JobCount == 1, "Вырезка не появилась в Export List.");
            Assert.AreEqual(expected, DPWrapper.ExportList.GetJobRange(0), "Очередь содержит другой диапазон.");
            Assert.AreEqual("Ready", DPWrapper.ExportList.GetJobState(0).Status);
            DPWrapper.ExportList.Remove(0);
            WaitUntil(() => DPWrapper.ExportList.JobCount == 0, "Remove не удалил задание из очереди.");
        }

        [TestMethod, Timeout(120000)]
        [Description("10. Re-encode выбранной вырезки создаёт новый MP4 с видео и аудио; задание становится Done.")]
        public void ReencodeSelectedCutCreatesMp4_DT450()
        {
            LoadLinkedVideo();
            CreateSelectedCut(25, FramesPerSecond);
            Assert.AreEqual(0, ReadPosition(DPWrapper.CutInspector.MarkInText), 0.002);
            Assert.AreEqual(1, ReadPosition(DPWrapper.CutInspector.MarkOutText), 0.002);
            Assert.AreEqual(1, ReadPosition(DPWrapper.CutInspector.CutDuration), 0.002);
            DPWrapper.CutInspector.AddSelectedCut();
            DPWrapper.ExportList.Show();
            WaitUntil(() => DPWrapper.ExportList.JobCount == 1, "Вырезка не появилась в Export List.");
            DPWrapper.SetChecked(DPWrapper.ExportList.GetJobCheckBox(0), true);
            DPWrapper.SetChecked(DPWrapper.ExportList.GetReencodeCheckBox(0), true);
            string destination = DPWrapper.GetText("txtExportDestination");
            Assert.IsFalse(string.IsNullOrWhiteSpace(destination), "Папка экспорта не задана.");
            const string pattern = "QA_B_25fps_90s_selected_reencoded_cut_*.mp4";
            var before = SnapshotFiles(destination, pattern);
            DPWrapper.ExportList.ExportSelectedJobs();
            DPWrapper.ExportList.WaitForDone(0);
            string[] created = FindNewFiles(destination, pattern, before);
            Assert.AreEqual(1, created.Length, "Экспорт должен создать один новый MP4 выбранного источника.");
            string file = created[0];
            TestContext.WriteLine($"Exported file: {file}");
            Assert.IsTrue(new FileInfo(file).Length > 0, "Экспортированный MP4 пуст.");
            SaveExportArtifact(file);
            var media = ReadExportMediaInfo(file);
            Assert.AreEqual("MPEG-4", media.Format);
            Assert.AreEqual(1, media.VideoStreams, "В MP4 нет одного видеопотока.");
            Assert.AreEqual(1, media.AudioStreams, "В MP4 нет одного аудиопотока.");
            Assert.AreEqual("640", media.Width);
            Assert.AreEqual("360", media.Height);
            Assert.AreEqual("25.000", media.FrameRate);
            Assert.AreEqual(1000, media.DurationMilliseconds, FrameSeconds * 1000 + 1,
                "В MP4 должна быть выбранная секундная вырезка (допуск один кадр), а не полный источник.");
        }

        [DataTestMethod, Timeout(180000)]
        [DataRow(false)]
        [DataRow(true)]
        [Description("11. Поля и галочка REST Settings выровнены по центру; недоступные без REST-лицензии проверки отмечаются Inconclusive.")]
        public void RestSettingsControlsAreCentered_DT485(bool lightTheme)
        {
            var appearance = DPWrapper.Appearance.Open();
            DPWrapper.Appearance.SetLightTheme(appearance, lightTheme);
            Assert.AreEqual(lightTheme, DPWrapper.Appearance.IsLightTheme(appearance), "The requested theme was not selected");
            DPWrapper.Appearance.Close(appearance);
            Thread.Sleep(500);
            TestContext.WriteLine($"DT-485 REST checks: {(lightTheme ? "light" : "dark")} theme");

            var checks = new List<UiCheckResult>();
            var rest = DPWrapper.RestSettings.Open();
            try
            {
                checks.Add(DPTestBase.CheckTextVerticallyCentered("REST prefix", DPWrapper.RestSettings.PrefixBox(rest)));
                checks.Add(DPTestBase.CheckTextVerticallyCentered("REST token", DPWrapper.RestSettings.TokenBox(rest)));
                checks.Add(DPTestBase.CheckCheckMarkCentered("Enable REST API", DPWrapper.RestSettings.EnableCheckBox(rest)));
            }
            finally
            {
                DPWrapper.RestSettings.Close(rest);
            }
            DPTestBase.AssertUiChecks(TestContext, checks);
        }
    }
}
