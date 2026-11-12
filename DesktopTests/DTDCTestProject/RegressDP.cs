using DTDCWrapperLib;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Input;
using System.Diagnostics;
using System.Drawing;
using static DTDCTests.DPTestHelpers;

namespace DTDCTests
{
    /// <summary>
    /// Регрессионные тесты Direct Play по задачам DT и результатам ручного QA.
    /// DP берётся из C:\Program Files\Medialooks\Direct Play или из переменной окружения DIRECTPLAY_EXE.
    /// </summary>
    [TestClass]
    [DoNotParallelize]
    public class RegressDP
    {
        string videoPath => DPTestBase.VideoPath;
        public TestContext TestContext { get; set; } = null!;

        // Временная папка с копиями видео, которую тест удаляет после закрытия DP
        string? temporaryFolder;
        string? networkTestFolder;

        [TestCleanup]
        public void TestCleanup()
        {
            DPTestBase.Cleanup(TestContext);
            if (networkTestFolder != null)
            {
                CleanupNetworkTestFolder(networkTestFolder, TestContext.CurrentTestOutcome == UnitTestOutcome.Passed);
                networkTestFolder = null;
            }
            if (temporaryFolder != null)
            {
                try { Directory.Delete(temporaryFolder, true); } catch (IOException) { } catch (UnauthorizedAccessException) { }
                temporaryFolder = null;
            }
        }

        /// <summary>
        /// DT-484: после закрытия DP крестиком во время воспроизведения процесс должен завершиться,
        /// и DP должен снова запускаться.
        /// </summary>
        [Timeout(300000)]
        [DataTestMethod]
        [TestCategory("DPShutdown")]
        [DataRow(500, 1)]
        [DataRow(500, 2)]
        [DataRow(2000, 1)]
        [DataRow(2000, 2)]
        [DataRow(5000, 1)]
        [DataRow(5000, 2)]
        [DataRow(15000, 1)]
        [DataRow(15000, 2)]
        public void ProcessExitsAfterCloseDuringPlayback_DT484(int playbackMilliseconds, int attempt)
        {
            DPTestBase.InitializeApplication();
            LoadLinkedVideo();
            using Process original = CaptureLaunchedProcess();
            Console.WriteLine($"DT-484: attempt {attempt}, delay {playbackMilliseconds} ms after confirmed playback; PID {original.Id}.");

            // Мышь проходит тот же путь WPF input, что ручной центральный Play.
            string master = DPWrapper.Transport.MasterPosition;
            string source = DPWrapper.Multiview.GetSourcePosition(0);
            var playback = Stopwatch.StartNew();
            ClickByMouse("btnPlay");
            Assert.IsTrue(DPTestBase.WaitForPositionChange(() => DPWrapper.Multiview.GetSourcePosition(0), source),
                $"The source did not start playing from {source}.");
            Assert.IsTrue(DPTestBase.WaitForPositionChange(() => DPWrapper.Transport.MasterPosition, master),
                $"The master did not start playing from {master}.");
            Assert.IsTrue(WaitForColorBarsPreview(), "The playing source has no decoded video in its preview.");
            Thread.Sleep(playbackMilliseconds);

            // Проверка непосредственно перед X: оба счётчика продолжают двигаться,
            // включая последнюю пару замеров. Ранний Play сам по себе этого не доказывает.
            DPPositionSamples positions = ObservePlaybackPositions();
            Console.WriteLine($"DT-484: before close, {playback.Elapsed.TotalSeconds:F3} s since Play. {positions}");
            Assert.IsTrue(positions.Master[^1] > positions.Master[^2] && positions.Source[^1] > positions.Source[^2],
                $"Playback must still advance immediately before closing. {positions}");
            AssertProcessExitsAfterMouseClose(original, "during playback");

            // Повторно запустить DP
            Window? window = DPWrapper.LaunchDP(60000);
            Assert.IsNotNull(window, "Direct Play did not start again after it was closed during playback.");
            using Process relaunched = CaptureLaunchedProcess();
            DPWrapper.ContinueTrial();
            AssertProcessExitsAfterMouseClose(relaunched, "after relaunch");
            // Действия этого сценария остаются внутри теста, не меняя общую обёртку.
            static Process CaptureLaunchedProcess()
            {
                int pid = DPWrapper.LaunchedProcessId ?? throw new InvalidOperationException("Direct Play has no launched PID.");
                Process process = Process.GetProcessById(pid);
                try
                {
                    // Handle сохраняет конкретный процесс и ExitCode даже после его завершения.
                    _ = process.Handle;
                    return process;
                }
                catch
                {
                    process.Dispose();
                    throw;
                }
            }

            static void ClickByMouse(string automationId)
            {
                Window main = DPWrapper.GetMainWindow()?.AsWindow()
                    ?? throw new InvalidOperationException("Direct Play has no main window.");
                main.SetForeground();
                AutomationElement button = DPWrapper.Require(automationId);
                WaitUntil(() => button.IsEnabled && !button.IsOffscreen,
                    $"The button '{automationId}' is not available for a mouse click.");
                Point point = button.GetClickablePoint();
                Assert.IsTrue(button.BoundingRectangle.Contains(point), $"Invalid click point for '{automationId}'.");
                Mouse.Position = point;
                Mouse.Click();
            }

            static void AssertProcessExitsAfterMouseClose(Process process, string phase)
            {
                Assert.IsFalse(process.HasExited, $"Direct Play PID {process.Id} exited before the Close click ({phase}).");
                var close = Stopwatch.StartNew();
                Console.WriteLine($"DT-484: clicking the main X ({phase}), PID {process.Id}.");
                ClickByMouse("btnClose");
                // Исчезновение окна не означает завершение; ждём именно запущенный PID до cleanup.
                bool exited = process.WaitForExit(15000);
                if (!exited)
                {
                    process.Refresh();
                    string reason = $"Direct Play PID {process.Id} is still running 15 s after the Close click ({phase}). " +
                        $"Main window: 0x{process.MainWindowHandle.ToInt64():X}.";
                    Console.WriteLine(reason);
                    DPTestBase.CollectDiagnostics(reason);
                    // Завершение во время диагностики не отменяет уже обнаруженный timeout.
                    Assert.Fail(reason);
                }
                Console.WriteLine($"DT-484: PID {process.Id} exited after {close.ElapsedMilliseconds} ms; " +
                    $"exit code {process.ExitCode} (0x{process.ExitCode:X8}).");
                Assert.AreEqual(0, process.ExitCode, $"Direct Play crashed instead of closing normally ({phase}).");
            }
        }

        /// <summary>
        /// DT-483: Stop из ненулевой позиции обнуляет все счётчики: мастер, счётчик источника на превью,
        /// счётчик Cut inspector и позицию дорожки.
        /// </summary>
        [Timeout(180000)]
        [TestMethod]
        public void StopResetsAllCounters_DT483()
        {
            DPTestBase.InitializeApplication();
            DPTestBase.AddVideo(videoPath);
            DPWrapper.Multiview.SelectSource(0);

            // Переместиться к позиции, отличной от нуля
            string baseline = DPWrapper.Transport.MasterPosition;
            DPWrapper.Transport.Play();
            Assert.IsTrue(DPTestBase.WaitForPositionChange(() => DPWrapper.Transport.MasterPosition, baseline),
                $"Playback did not advance from the initial master position {baseline}");
            Thread.Sleep(2500);
            DPWrapper.Transport.Pause();
            Thread.Sleep(1000);

            string masterBefore = DPWrapper.Transport.MasterPosition;
            string sourceBefore = DPWrapper.Multiview.GetSourcePosition(0);
            string inspectorBefore = DPWrapper.CutInspector.SelectedSourcePosition;
            Console.WriteLine($"Before Stop: master {masterBefore}, source {sourceBefore}, inspector {inspectorBefore}");
            Assert.IsTrue(DPTestBase.TimecodeSeconds(sourceBefore) > 0, $"The source counter did not move ({sourceBefore})");
            Assert.IsTrue(DPTestBase.TimecodeSeconds(inspectorBefore) > 0, $"The Cut inspector counter did not move ({inspectorBefore})");

            // Нажать Stop
            DPWrapper.Transport.Stop();
            Thread.Sleep(1500);

            var problems = new List<string>();
            string master = DPWrapper.Transport.MasterPosition;
            string source = DPWrapper.Multiview.GetSourcePosition(0);
            string inspector = DPWrapper.CutInspector.SelectedSourcePosition;
            double lanePosition = DPWrapper.Timeline.GetLaneState(0).Position;
            double rulerPosition = DPWrapper.Timeline.GetView().Position;
            Console.WriteLine($"After Stop: master {master}, source {source}, inspector {inspector}, lane {lanePosition:0.###} s, ruler {rulerPosition:0.###} s");
            if (!DPTestBase.IsZeroTimecode(master))
                problems.Add($"master counter {master}");
            if (!DPTestBase.IsZeroTimecode(source))
                problems.Add($"source counter on the preview {source}");
            if (!DPTestBase.IsZeroTimecode(inspector))
                problems.Add($"Cut inspector counter {inspector}");
            if (!(Math.Abs(lanePosition) < 0.05))
                problems.Add($"track position {lanePosition:0.###} s");
            if (!(Math.Abs(rulerPosition) < 0.05))
                problems.Add($"master timeline playhead {rulerPosition:0.###} s");
            Assert.AreEqual(0, problems.Count, "After Stop these counters are not reset: " + string.Join("; ", problems));
        }

        /// <summary>
        /// DT-482: пользовательская конфигурация (тема, размер текста, режимы таймлайна, скрытая панель, загруженные файлы)
        /// сохраняется после закрытия и повторного открытия DP.
        /// </summary>
        [Timeout(300000)]
        [TestMethod]
        public void UserConfigurationSurvivesRestart_DT482()
        {
            DPTestBase.InitializeApplication();

            // Настроить интерфейс отлично от дефолта
            AutomationElement appearance = DPWrapper.Appearance.Open();
            DPWrapper.Appearance.SetLightTheme(appearance, true);
            DPWrapper.Appearance.SetTextSize(appearance, 13);
            Thread.Sleep(500);
            DPWrapper.Appearance.Close(appearance);

            string defaultFollow = DPWrapper.Timeline.FollowMode;
            string defaultSync = DPWrapper.Timeline.SyncMode;
            DPWrapper.Timeline.CycleFollowMode();
            DPWrapper.Timeline.ToggleSyncMode();
            string follow = DPWrapper.Timeline.FollowMode;
            string sync = DPWrapper.Timeline.SyncMode;
            Assert.AreNotEqual(defaultFollow, follow, "The timeline follow mode did not change");
            Assert.AreNotEqual(defaultSync, sync, "The timeline align mode did not change");

            // Скрыть панель Cut inspector (раскладка рабочей области)
            DPWrapper.HidePane(DPWrapper.Pane.CutInspector);
            Thread.Sleep(500);
            Assert.IsFalse(DPWrapper.IsPaneVisible(DPWrapper.Pane.CutInspector), "The Cut inspector pane did not hide");

            // Загрузить файлы в превью мультивью
            DPTestBase.AddVideo(videoPath);
            string[] sources = DPWrapper.Multiview.SourceNames;

            // Закрыть и снова открыть DP
            DPWrapper.CloseApp();
            Assert.IsTrue(DPWrapper.WaitForExit(15000), "Direct Play did not exit after closing");
            Assert.IsNotNull(DPWrapper.LaunchDP(60000), "Direct Play did not start again");
            DPWrapper.ContinueTrial();
            Assert.IsTrue(DPWrapper.Multiview.WaitForSources(sources.Length, 15000), "Multiview sources were not restored after restart");
            DPTestBase.WaitForVideoLoad();

            var lost = new List<string>();
            appearance = DPWrapper.Appearance.Open();
            if (!DPWrapper.Appearance.IsLightTheme(appearance))
                lost.Add("light theme");
            int textSize = DPWrapper.Appearance.GetTextSize(appearance);
            if (textSize != 13)
                lost.Add($"text size 13 px (now {textSize} px)");
            DPWrapper.Appearance.Close(appearance);
            if (DPWrapper.Timeline.FollowMode != follow)
                lost.Add($"timeline '{follow}' (now '{DPWrapper.Timeline.FollowMode}')");
            if (DPWrapper.Timeline.SyncMode != sync)
                lost.Add($"timeline '{sync}' (now '{DPWrapper.Timeline.SyncMode}')");
            if (DPWrapper.IsPaneVisible(DPWrapper.Pane.CutInspector))
                lost.Add("hidden Cut inspector pane (it is shown again)");
            string[] restored = DPWrapper.Multiview.SourceNames;
            if (!sources.SequenceEqual(restored))
                lost.Add($"multiview sources [{string.Join(", ", sources)}] (now [{string.Join(", ", restored)}])");

            Assert.AreEqual(0, lost.Count, "After restart the user configuration is lost: " + string.Join("; ", lost));
        }

        /// <summary>
        /// DT-487: при zoom in миниатюры заполняют всю дорожку, без пустых участков.
        /// </summary>
        [Timeout(240000)]
        [TestMethod]
        public void ThumbnailsFillTrackWhenZoomedIn_DT487()
        {
            DPTestBase.InitializeApplication();
            DPTestBase.AddVideo(videoPath);

            // Миниатюры таймлайна снимаются с воспроизводимых кадров (одна на интервал): проиграть начало записи
            const double playedSeconds = 22;
            double sourceDuration = DPWrapper.Timeline.GetLaneState(0).Duration;
            Assert.IsTrue(double.IsFinite(sourceDuration) && sourceDuration > 0,
                $"The loaded source duration is not valid ({sourceDuration})");
            if (sourceDuration <= playedSeconds)
                Assert.Inconclusive($"DT-487 requires a source longer than {playedSeconds} s; this fixture is {sourceDuration:0.###} s");
            DPWrapper.Transport.Play();
            Assert.IsTrue(DPTestBase.WaitForSeconds(() => DPWrapper.Transport.MasterPosition, playedSeconds, 60000),
                $"Playback did not reach {playedSeconds} s (master counter {DPWrapper.Transport.MasterPosition})");
            DPWrapper.Transport.Stop();
            int thumbnails = DPWrapper.Timeline.WaitForThumbnails(0, minimum: 1, timeoutMilliseconds: 15000);
            Assert.IsTrue(thumbnails >= 1, "The played part has no timeline pictures");

            // Zoom in ("+") от начала записи, внутри проигранного участка
            DPWrapper.Timeline.ZoomFit();
            Thread.Sleep(500);
            double fitSeconds = DPWrapper.Timeline.GetView().ViewSeconds;
            Assert.IsTrue(double.IsFinite(fitSeconds) && fitSeconds > 0, $"Fit returned an invalid view duration ({fitSeconds})");
            var view = DPWrapper.Timeline.GetView();
            int zoomSteps = 0;
            while ((view.ViewSeconds >= fitSeconds * 0.5 || view.ViewStart + view.ViewSeconds > playedSeconds) && zoomSteps < 12)
            {
                DPWrapper.Timeline.ZoomIn();
                Thread.Sleep(400);
                zoomSteps++;
                view = DPWrapper.Timeline.GetView();
            }
            Console.WriteLine($"View after {zoomSteps} zoom steps: {view.ViewStart:0.#}..{view.ViewStart + view.ViewSeconds:0.#} s (fit {fitSeconds:0.#} s), {thumbnails} pictures");
            Assert.IsTrue(view.ViewSeconds < fitSeconds * 0.5, $"Zoom in did not narrow the view ({fitSeconds:0.#} s -> {view.ViewSeconds:0.#} s)");
            Assert.IsTrue(view.ViewStart + view.ViewSeconds <= playedSeconds,
                $"The zoomed view ({view.ViewStart:0.#}..{view.ViewStart + view.ViewSeconds:0.#} s) goes beyond the played part (0..{playedSeconds} s)");
            int settledThumbnails = DPWrapper.Timeline.WaitForThumbnails(0, minimum: 1, timeoutMilliseconds: 10000, stableMilliseconds: 1000);
            Assert.IsTrue(settledThumbnails >= 1,
                $"The thumbnail cache did not remain available after zoom ({settledThumbnails} pictures)");
            Thread.Sleep(300);

            using Bitmap zoomed = DPWrapper.Timeline.CaptureLane(0);
            var (longestGap, emptyFraction) = DPTestBase.AnalyzeThumbnailBand(zoomed);
            double scale = zoomed.Height / 36.0;
            Console.WriteLine($"Zoomed lane: longest empty area {longestGap} px, {emptyFraction:P0} empty");
            if (longestGap > Math.Ceiling(3 * scale))
            {
                string path = Path.Combine(Path.GetTempPath(), $"DP_DT487_zoomed_lane_{Guid.NewGuid():N}.png");
                zoomed.Save(path);
                TestContext.AddResultFile(path);
                Assert.Fail($"After zoom in the track pictures have empty areas: the longest is {longestGap} px, " +
                            $"{emptyFraction:P0} of the track is empty ({view.ViewSeconds:0.#} s view, every part of it played). Capture: {path}");
            }
        }

        /// <summary>
        /// DT-488: Seek to mark возвращает Linked-источник к метке во время обратного shuttle (J).
        /// https://medialooks.myjetbrains.com/youtrack/issue/DT-488
        /// </summary>
        [Timeout(180000)]
        [TestMethod]
        public void SeekToMarkDuringReverseShuttle_DT488()
        {
            const double markerTarget = 20;
            const double reverseDistance = 10;
            const double frameTolerance = 1.0 / 25 + 0.002;
            const string markerText = "DT-488 reverse shuttle";

            DPTestBase.InitializeApplication();
            LoadLinkedVideo();
            Assert.IsTrue(DPWrapper.Timeline.GetLaneState(0).Duration > markerTarget + 1,
                "DT-488 requires a source longer than 21 seconds.");

            // Клик по линейке округляется до пикселя: проверяем сохранённую позицию метки,
            // а не предполагаем, что клик попал ровно в 20.000 с.
            SeekLinkedPosition(markerTarget);
            double positionWhenMarked = ReadPosition(DPWrapper.Transport.MasterPosition);
            DPWrapper.CutInspector.AddTimelineMark(markerText);
            WaitUntil(() => DPWrapper.CutInspector.TimelineMarks.SequenceEqual(new[] { markerText }),
                "The test's single timeline mark did not appear in Cut inspector.");
            double markerPosition = ReadPosition(DPWrapper.CutInspector.GetTimelineMarkPosition(0));
            Assert.AreEqual(positionWhenMarked, markerPosition, 0.002,
                "The timeline mark was saved at a different position.");

            // Именно J из ручного сценария. Состояния колеса недостаточно:
            // подтверждаем фактическое движение назад у master и у источника.
            DPWrapper.Transport.PressKey(FlaUI.Core.WindowsAPI.VirtualKeyShort.KEY_J);
            WaitUntil(() => DPWrapper.Transport.ShuttleState.Contains("◀") &&
                DPWrapper.Transport.ShuttleState.Contains("1x"),
                () => $"J did not start reverse 1x shuttle (wheel '{DPWrapper.Transport.ShuttleState}').");
            DPPositionSamples reversing = ObservePlaybackPositions();
            Assert.IsTrue(reversing.Master[0] - reversing.Master[^1] >= 0.5 &&
                reversing.Source[0] - reversing.Source[^1] >= 0.5,
                $"The master and source must actually move backwards before Seek to mark. {reversing}");

            double reverseTarget = markerPosition - reverseDistance;
            WaitUntil(() => ReadPosition(DPWrapper.Transport.MasterPosition) <= reverseTarget &&
                ReadPosition(DPWrapper.Multiview.GetSourcePosition(0)) <= reverseTarget,
                () => $"Reverse shuttle did not reach about {reverseTarget:0.000} s. " +
                    $"Master: {DPWrapper.Transport.MasterPosition}; source: {DPWrapper.Multiview.GetSourcePosition(0)}.",
                timeoutMilliseconds: 20000);
            double masterBeforeSeek = ReadPosition(DPWrapper.Transport.MasterPosition);
            double sourceBeforeSeek = ReadPosition(DPWrapper.Multiview.GetSourcePosition(0));
            Assert.IsTrue(masterBeforeSeek > 1 && sourceBeforeSeek > 1 &&
                masterBeforeSeek < markerPosition - 5 && sourceBeforeSeek < markerPosition - 5,
                $"Seek must be tested away from the mark and before reaching zero. " +
                $"Master: {masterBeforeSeek:0.000}; source: {sourceBeforeSeek:0.000}; mark: {markerPosition:0.000}.");
            Assert.IsTrue(DPWrapper.Transport.ShuttleState.Contains("◀"),
                "Reverse shuttle stopped before the Seek to mark click.");
            Console.WriteLine($"DT-488: mark {markerPosition:0.000} s; before Seek: " +
                $"master {masterBeforeSeek:0.000} s, source {sourceBeforeSeek:0.000} s.");

            // Не нажимать K/Pause и не делать seek перед этой кнопкой: это скрыло бы DT-488.
            DPWrapper.CutInspector.SeekTimelineMark(0);
            WaitForLinkedPosition(markerPosition, frameTolerance, timeoutMilliseconds: 5000);
            WaitUntil(() => Math.Abs(ReadPosition(DPWrapper.CutInspector.SelectedSourcePosition) - markerPosition) <= frameTolerance,
                () => $"Cut inspector did not return to the mark {markerPosition:0.000} s " +
                    $"(counter {DPWrapper.CutInspector.SelectedSourcePosition}).",
                timeoutMilliseconds: 5000);
            Console.WriteLine($"DT-488: after Seek: master {DPWrapper.Transport.MasterPosition}, " +
                $"source {DPWrapper.Multiview.GetSourcePosition(0)}, inspector {DPWrapper.CutInspector.SelectedSourcePosition}.");
        }

        /// <summary>
        /// DT-489: Step во время Play ставит мастер-часы на паузу;
        /// следующий Step спустя 10 секунд сдвигает источник и master только на один кадр.
        /// </summary>
        [Timeout(180000)]
        [TestMethod]
        public void StepDuringPlayDoesNotCountPausedTime_DT489()
        {
            const double frameSeconds = 1.0 / 25;
            const double counterTolerance = 0.002;
            const double masterTolerance = frameSeconds + counterTolerance;
            const int waitMilliseconds = 10000;

            DPTestBase.InitializeApplication();
            LoadLinkedVideo(QaVideo("QA_A_25fps_60s.mov"));
            Assert.AreEqual(60, DPWrapper.Timeline.GetLaneState(0).Duration, 0.05,
                "DT-489 requires the 60-second, 25 fps QA fixture.");
            SeekLinkedPosition(10);

            // Центральный Play, 10 секунд воспроизведения. Непосредственно перед Step
            // подтверждаем движение обоих счётчиков, чтобы не проверить уже стоящий транспорт.
            var playingFor = Stopwatch.StartNew();
            Assert.IsTrue(PlayAndWaitForMovement(), "Playback did not start before the first Step.");
            WaitForElapsed(playingFor, waitMilliseconds);
            DPPositionSamples playing = ObservePlaybackPositions();
            Assert.IsTrue(playing.Master[^1] > playing.Master[^2] && playing.Source[^1] > playing.Source[^2],
                $"Playback must still advance immediately before the first Step. {playing}");

            DPWrapper.Transport.StepForward();
            var pausedFor = Stopwatch.StartNew();
            DPPositionSamples firstStep = ObservePlaybackPositions();
            Assert.IsTrue(firstStep.SourceDrift <= 0.001 && firstStep.MasterDrift <= 0.001,
                $"The first Step must hold the source and master on pause. {firstStep}");
            double sourceAtPause = firstStep.Source[^1];
            double masterAtPause = firstStep.Master[^1];
            Assert.IsTrue(sourceAtPause > 15 && sourceAtPause < 40,
                $"The first Step must pause the source around 20 s, away from either end ({sourceAtPause:0.000} s).");
            Assert.AreEqual(sourceAtPause, masterAtPause, masterTolerance,
                "The master and the single Linked source disagree immediately after the first Step.");
            SavePlaybackPreview("DT489-first-step.png");

            // Не вызывать Pause, K, Stop или seek: они остановят скрытые мастер-часы
            // и могут скрыть дефект. Ждём именно от первого Step, включая замеры выше.
            WaitForElapsed(pausedFor, waitMilliseconds);
            double sourceBeforeSecond = ReadPosition(DPWrapper.Multiview.GetSourcePosition(0));
            double masterBeforeSecond = ReadPosition(DPWrapper.Transport.MasterPosition);
            Assert.AreEqual(sourceAtPause, sourceBeforeSecond, 0.001, "The paused source moved during the wait.");
            Assert.AreEqual(masterAtPause, masterBeforeSecond, 0.001, "The displayed master moved during the wait.");
            Console.WriteLine($"DT-489: after {pausedFor.Elapsed.TotalSeconds:0.000} s on pause, " +
                $"source {sourceBeforeSecond:0.000}, master {masterBeforeSecond:0.000}.");

            DPWrapper.Transport.StepForward();
            double expected = sourceAtPause + frameSeconds;
            // Дожидаемся применения шага к источнику; master проверяется ниже отдельно,
            // чтобы его ошибочный скачок не превратился в неопределённый timeout.
            WaitUntil(() => Math.Abs(ReadPosition(DPWrapper.Multiview.GetSourcePosition(0)) - expected) <= counterTolerance,
                () => $"The second Step must advance the source by one 25 fps frame to {expected:0.000} s " +
                    $"(source {DPWrapper.Multiview.GetSourcePosition(0)}; master {DPWrapper.Transport.MasterPosition}).",
                timeoutMilliseconds: 5000);
            DPPositionSamples secondStep = ObservePlaybackPositions();
            double sourceAfterSecond = secondStep.Source[^1];
            double masterAfterSecond = secondStep.Master[^1];
            double inspectorAfterSecond = ReadPosition(DPWrapper.CutInspector.SelectedSourcePosition);
            double laneAfterSecond = DPWrapper.Timeline.GetLaneState(0).Position;
            SavePlaybackPreview("DT489-second-step.png");
            Console.WriteLine($"DT-489: first Step source/master {sourceAtPause:0.000}/{masterAtPause:0.000}; " +
                $"second Step {sourceAfterSecond:0.000}/{masterAfterSecond:0.000}; " +
                $"expected {expected:0.000}; inspector {inspectorAfterSecond:0.000}; lane {laneAfterSecond:0.000}.");

            Assert.AreEqual(frameSeconds, sourceAfterSecond - sourceAtPause, counterTolerance,
                "The second Step must advance the source by exactly one frame.");
            Assert.AreEqual(expected, masterAfterSecond, masterTolerance,
                $"DT-489: master included the paused waiting time instead of stepping from {sourceAtPause:0.000} s. {secondStep}");
            Assert.AreEqual(expected, inspectorAfterSecond, counterTolerance, "Cut inspector does not show the next frame.");
            Assert.AreEqual(expected, laneAfterSecond, counterTolerance, "The source lane does not show the next frame.");
            Assert.IsTrue(secondStep.MasterDrift <= 0.001 && secondStep.SourceDrift <= 0.001,
                $"The second Step must leave playback paused. {secondStep}");
        }

        /// <summary>
        /// DT-485 (1): текст в полях ввода выровнен по центру по вертикали
        /// (Timeline marks, SEARCH/TIMECODE/RECORDED DATE/RECORDED TIME, Email запроса лицензии).
        /// </summary>
        [Timeout(180000)]
        [TestMethod]
        public void TextFieldsAreVerticallyCentered_DT485()
        {
            DPTestBase.InitializeApplication();
            var problems = new List<UiCheckResult>();

            // Cut inspector, Timeline marks
            problems.Add(DPTestBase.CheckTextVerticallyCentered("Timeline marks", DPWrapper.CutInspector.TimelineMarkTextBox));

            // Archive: SEARCH, TIMECODE, RECORDED DATE, RECORDED TIME
            DPWrapper.Archive.OpenSearch();
            problems.Add(DPTestBase.CheckTextVerticallyCentered("Archive SEARCH", DPWrapper.Archive.SearchBox));
            problems.Add(DPTestBase.CheckTextVerticallyCentered("Archive TIMECODE", DPWrapper.Archive.TimecodeBox, "00:00:12:00"));
            problems.Add(DPTestBase.CheckTextVerticallyCentered("Archive RECORDED DATE", DPWrapper.Archive.DateBox, "2026-10-12"));
            problems.Add(DPTestBase.CheckTextVerticallyCentered("Archive RECORDED TIME", DPWrapper.Archive.HoursBox, "12"));
            DPWrapper.Archive.Clear();

            // Help, Request license: Email
            AutomationElement license = DPWrapper.LicenseRequest.Open();
            problems.Add(DPTestBase.CheckTextVerticallyCentered("License request Email", DPWrapper.LicenseRequest.EmailBox(license)));
            DPWrapper.LicenseRequest.Close(license);

            DPTestBase.AssertUiChecks(TestContext, problems);
        }

        /// <summary>
        /// DT-485 (2): галочки в чекбоксах заданий Export List стоят по центру квадрата.
        /// </summary>
        [Timeout(180000)]
        [DataTestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void CheckMarksAreCentered_DT485(bool lightTheme)
        {
            DPTestBase.InitializeApplication();
            AutomationElement appearance = DPWrapper.Appearance.Open();
            DPWrapper.Appearance.SetLightTheme(appearance, lightTheme);
            Assert.AreEqual(lightTheme, DPWrapper.Appearance.IsLightTheme(appearance), "The requested theme was not selected");
            DPWrapper.Appearance.Close(appearance);
            Thread.Sleep(500);
            TestContext.WriteLine($"DT-485 checkbox checks: {(lightTheme ? "light" : "dark")} theme");
            var problems = new List<UiCheckResult>();

            // Export List: чекбокс задания и Re-encode
            DPTestBase.AddVideo(videoPath);
            DPWrapper.Multiview.SelectSource(0);
            DPWrapper.CutInspector.AddSelectedCut();
            DPWrapper.ExportList.Show();
            Thread.Sleep(1000);
            Assert.IsTrue(DPWrapper.ExportList.JobCount > 0, "The cut was not added to the Export List");
            problems.Add(DPTestBase.CheckCheckMarkCentered("Export job", DPWrapper.ExportList.GetJobCheckBox(0)));
            problems.Add(DPTestBase.CheckCheckMarkCentered("Re-encode", DPWrapper.ExportList.GetReencodeCheckBox(0)));

            DPTestBase.AssertUiChecks(TestContext, problems);
        }

        static string QaVideo(string fileName) => Path.Combine(DPTestBase.VideoDirectory, fileName);

        /// <summary>Клик по общей линейке около seconds; точное время клика задаёт пиксель, поэтому допуск 1 с.</summary>
        static void SeekNear(double seconds)
        {
            DPWrapper.Timeline.ClickRuler(seconds);
            WaitUntil(() => Math.Abs(ReadPosition(DPWrapper.Transport.MasterPosition) - seconds) < 1,
                () => $"The master did not move to about {seconds:0.###} s (master {DPWrapper.Transport.MasterPosition})");
        }

        /// <summary>
        /// DT-499: View / Reset workspace возвращает Cut inspector, скрытый крестиком в заголовке.
        /// </summary>
        [Timeout(180000)]
        [TestMethod]
        public void ResetWorkspaceShowsHiddenCutInspector_DT499()
        {
            DPTestBase.InitializeApplication();
            Assert.IsTrue(DPWrapper.IsPaneVisible(DPWrapper.Pane.CutInspector), "The Cut inspector is not shown in the default workspace");

            // Скрыть Cut inspector крестиком в заголовке
            DPWrapper.HidePane(DPWrapper.Pane.CutInspector);
            WaitUntil(() => !DPWrapper.IsPaneVisible(DPWrapper.Pane.CutInspector), "The Cut inspector pane did not hide");

            // View / Reset workspace
            DPWrapper.MainMenu.ResetWorkspace();
            WaitUntil(() => DPWrapper.IsPaneVisible(DPWrapper.Pane.CutInspector),
                "Reset workspace did not bring back the hidden Cut inspector", 5000);
            Assert.IsTrue(DPWrapper.IsPaneVisible(DPWrapper.Pane.Timeline), "Reset workspace lost the Timeline pane");
            Assert.IsTrue(DPWrapper.IsPaneVisible(DPWrapper.Pane.Multiview), "Reset workspace lost the Multiview pane");
        }

        /// <summary>
        /// DT-501: задание, удалённое из Export List во время Export all (пока экспортируется предыдущее), не экспортируется.
        /// </summary>
        [Timeout(420000)]
        [TestMethod]
        public void RemovedJobIsNotExportedDuringExportAll_DT501()
        {
            DPTestBase.InitializeApplication();
            string second = QaVideo("QA_A_25fps_60s.mov");
            DPTestBase.AddVideo(videoPath, second);
            DPWrapper.Multiview.SelectSource(0);

            // Задание 1: linked cut обоих файлов целиком с Re-encode, чтобы оно экспортировалось достаточно долго
            DPWrapper.CutInspector.AddLinkedCut();
            DPWrapper.ExportList.Show();
            WaitUntil(() => DPWrapper.ExportList.JobCount == 1, "The linked cut was not added to the Export List");
            DPWrapper.SetChecked(DPWrapper.ExportList.GetReencodeCheckBox(0), true);
            // Задание 2: selected cut первого файла
            DPWrapper.CutInspector.AddSelectedCut();
            DPWrapper.ExportList.Show();
            WaitUntil(() => DPWrapper.ExportList.JobCount == 2, "The selected cut was not added to the Export List");

            string destination = DPWrapper.GetText("txtExportDestination");
            Assert.IsFalse(string.IsNullOrWhiteSpace(destination), "The export folder is not set");
            const string removedPattern = "*_selected_cut_*";
            var before = SnapshotFiles(destination, "*");
            try
            {
                // Export all; пока первое задание Exporting, а второе Ready - удалить второе
                DPWrapper.ExportList.ExportAll();
                WaitUntil(() => DPWrapper.ExportList.GetJobState(0).Status == "Exporting",
                    () => $"The first job did not start exporting (status {DPWrapper.ExportList.GetJobState(0).Status})", 30000);
                Assert.AreEqual("Ready", DPWrapper.ExportList.GetJobState(1).Status, "The second job must still wait while the first one exports");
                DPWrapper.ExportList.Remove(1);
                WaitUntil(() => DPWrapper.ExportList.JobCount == 1, "Remove did not delete the waiting job");
                Assert.AreEqual("Exporting", DPWrapper.ExportList.GetJobState(0).Status,
                    "The first job finished before the second one was removed; the scenario needs a longer first job");

                // Дождаться завершения пакета
                DPWrapper.ExportList.WaitForDone(0, 300000);
                WaitUntil(() => DPWrapper.GetText("txtStatus").Contains("export job(s) completed"),
                    () => $"The batch did not finish (status '{DPWrapper.GetText("txtStatus")}')", 120000);
                string status = DPWrapper.GetText("txtStatus");
                string[] removedOutputs = FindNewFiles(destination, removedPattern, before);
                Console.WriteLine($"DT-501: status '{status}', outputs of the removed job: {removedOutputs.Length}");

                var problems = new List<string>();
                if (removedOutputs.Length > 0)
                    problems.Add($"the removed job was exported anyway: {string.Join(", ", removedOutputs.Select(Path.GetFileName))}");
                if (!status.StartsWith("1 export job(s) completed"))
                    problems.Add($"the status counts the removed job: '{status}'");
                Assert.AreEqual(0, problems.Count, string.Join("; ", problems));
            }
            finally
            {
                // Удалить только файлы, созданные этим тестом
                if (Directory.Exists(destination))
                {
                    foreach (string file in FindNewFiles(destination, "*", before))
                    {
                        try { File.Delete(file); } catch (IOException) { } catch (UnauthorizedAccessException) { }
                    }
                }
            }
        }

        /// <summary>
        /// DT-502: локальный Play на Independent-источнике №2 не останавливает обратный shuttle (J) Linked-источника №1.
        /// </summary>
        [Timeout(240000)]
        [TestMethod]
        public void LocalPlayOfIndependentSourceKeepsShuttle_DT502()
        {
            DPTestBase.InitializeApplication();
            DPTestBase.AddVideo(videoPath, QaVideo("QA_A_25fps_60s.mov"));

            // №1 Linked, №2 Independent и стоит
            DPWrapper.SetChecked(DPWrapper.Timeline.GetLinkToggle(1), false);
            Assert.IsTrue(DPWrapper.IsChecked(DPWrapper.Timeline.GetLinkToggle(0)), "Source #1 must stay Linked");
            DPWrapper.Multiview.SelectSource(0);

            // Перейти на общей линейке примерно к 60 секундам: запас, чтобы обратный shuttle не дошёл до начала файла,
            // даже если чтение UI медленное
            DPWrapper.Timeline.ClickRuler(60);
            WaitUntil(() => ReadPosition(DPWrapper.Transport.MasterPosition) >= 55,
                () => $"The master did not move to about 60 s (master {DPWrapper.Transport.MasterPosition})");

            // J: №1 идёт назад 1x
            DPWrapper.Transport.PressKey(FlaUI.Core.WindowsAPI.VirtualKeyShort.KEY_J);
            WaitUntil(() => DPWrapper.Transport.ShuttleState.Contains("1x"),
                () => $"J did not start the reverse shuttle (wheel '{DPWrapper.Transport.ShuttleState}')");
            double firstBefore = ReadPosition(DPWrapper.Multiview.GetSourcePosition(0));
            Thread.Sleep(1000);
            Assert.IsTrue(ReadPosition(DPWrapper.Multiview.GetSourcePosition(0)) < firstBefore - 0.5,
                "Source #1 does not play backwards after J");

            // Локальный Play под превью №2
            string secondStart = DPWrapper.Multiview.GetSourcePosition(1);
            DPWrapper.Multiview.PlaySource(1);
            Assert.IsTrue(DPTestBase.WaitForPositionChange(() => DPWrapper.Multiview.GetSourcePosition(1), secondStart),
                $"Local Play did not start source #2 ({secondStart})");

            // Несколько секунд: №1 и master продолжают идти назад, №2 вперёд
            double first0 = ReadPosition(DPWrapper.Multiview.GetSourcePosition(0));
            double master0 = ReadPosition(DPWrapper.Transport.MasterPosition);
            double second0 = ReadPosition(DPWrapper.Multiview.GetSourcePosition(1));
            var observed = Stopwatch.StartNew();
            Thread.Sleep(2500);
            double first1 = ReadPosition(DPWrapper.Multiview.GetSourcePosition(0));
            double master1 = ReadPosition(DPWrapper.Transport.MasterPosition);
            double second1 = ReadPosition(DPWrapper.Multiview.GetSourcePosition(1));
            string wheel = DPWrapper.Transport.ShuttleState;
            Console.WriteLine($"DT-502: #1 {first0:0.000} -> {first1:0.000}, master {master0:0.000} -> {master1:0.000}, " +
                $"#2 {second0:0.000} -> {second1:0.000}, wheel '{wheel}', observed {observed.Elapsed.TotalSeconds:0.0} s");

            var problems = new List<string>();
            if (!(first1 < first0 - 1.5))
                problems.Add($"source #1 stopped its reverse shuttle ({first0:0.000} -> {first1:0.000} s)");
            if (!(master1 < master0 - 1.5))
                problems.Add($"the master stopped ({master0:0.000} -> {master1:0.000} s)");
            if (!(second1 > second0 + 1.5))
                problems.Add($"source #2 does not play ({second0:0.000} -> {second1:0.000} s)");
            if (wheel.Contains("STOP", StringComparison.OrdinalIgnoreCase))
                problems.Add("the shuttle wheel shows STOP");
            Assert.AreEqual(0, problems.Count, "Local Play of the Independent source #2: " + string.Join("; ", problems));
        }

        /// <summary>
        /// DT-503: если IN и OUT совпадают (больше нуля), OUT можно перетащить по общей линейке вправо, IN остаётся на месте.
        /// </summary>
        [Timeout(180000)]
        [TestMethod]
        public void CoincidentOutCanBeDraggedRight_DT503()
        {
            DPTestBase.InitializeApplication();
            DPTestBase.AddVideo(videoPath);
            DPWrapper.Multiview.SelectSource(0);

            // Пауза примерно на 10 секунде
            DPWrapper.Timeline.ClickRuler(10);
            WaitUntil(() => ReadPosition(DPWrapper.Transport.MasterPosition) >= 5,
                () => $"The master did not move to about 10 s (master {DPWrapper.Transport.MasterPosition})");

            // Обе границы в одной позиции. Set out в позиции IN DP отклоняет, поэтому сначала OUT, затем IN.
            DPWrapper.Transport.SetOut();
            DPWrapper.Transport.SetIn();
            double mark = ReadPosition(DPWrapper.CutInspector.MarkInText);
            Assert.IsTrue(mark > 0, $"IN must be after the start ({DPWrapper.CutInspector.MarkInText})");
            Assert.AreEqual(mark, ReadPosition(DPWrapper.CutInspector.MarkOutText), 0.002,
                $"IN and OUT must coincide (IN {DPWrapper.CutInspector.MarkInText}, OUT {DPWrapper.CutInspector.MarkOutText})");

            // Перетащить совпавшую границу вправо на 10 секунд
            double target = mark + 10;
            DPWrapper.Timeline.DragRuler(mark, target);
            Thread.Sleep(500);
            double markIn = ReadPosition(DPWrapper.CutInspector.MarkInText);
            double markOut = ReadPosition(DPWrapper.CutInspector.MarkOutText);
            Console.WriteLine($"DT-503: dragged {mark:0.000} -> {target:0.000} s; IN {markIn:0.000}, OUT {markOut:0.000}");

            var problems = new List<string>();
            if (Math.Abs(markIn - mark) > 0.002)
                problems.Add($"IN moved from {mark:0.000} to {markIn:0.000} s");
            // Допуск - пиксель линейки при текущем масштабе
            double secondsPerPixel = DPWrapper.Timeline.GetView().ViewSeconds / DPWrapper.Require("timelineRuler").BoundingRectangle.Width;
            if (Math.Abs(markOut - target) > Math.Max(0.1, 3 * secondsPerPixel))
                problems.Add($"OUT is at {markOut:0.000} s instead of {target:0.000} s");
            Assert.AreEqual(0, problems.Count, "Dragging the coincident OUT to the right: " + string.Join("; ", problems));
        }

        /// <summary>
        /// DT-504: выделенные часы можно заменить вводом или удалить Backspace и ввести заново;
        /// маска HH:MM:SS:FF и остальные группы не должны меняться.
        /// </summary>
        [Timeout(120000)]
        [DataTestMethod]
        [DataRow(false)]
        [DataRow(true)]
        public void TimecodeHoursCanBeRetyped_DT504(bool deleteBeforeRetype)
        {
            DPTestBase.InitializeApplication();
            DPWrapper.Archive.OpenSearch();
            AutomationElement box = DPWrapper.Archive.TimecodeBox;

            // Ненулевые MM/SS/FF в случае Backspace позволяют заметить сдвиг групп.
            string suffix = deleteBeforeRetype ? ":34:56:07" : ":00:00:00";
            string initial = "10" + suffix;
            box.Focus();
            Keyboard.Type(deleteBeforeRetype ? "10345607" : "10000000");
            WaitUntil(() => TimecodeText(box) == initial,
                () => $"The Timecode field shows '{TimecodeText(box)}' instead of {initial}");

            // Выделить часы и набрать 1, затем 2
            var hours = box.Patterns.Text.Pattern.DocumentRange.FindText("10", false, false)
                ?? throw new InvalidOperationException("The hours '10' were not found in the Timecode field");
            hours.Select();
            Assert.AreEqual("10", box.Patterns.Text.Pattern.GetSelection().Single().GetText(-1), "The hours were not selected");

            if (deleteBeforeRetype)
            {
                Keyboard.Type(FlaUI.Core.WindowsAPI.VirtualKeyShort.BACK);
                Thread.Sleep(200);
                string afterDelete = TimecodeText(box);
                Console.WriteLine($"DT-504: '{initial}', select hours, Backspace -> '{afterDelete}'");
                Assert.AreEqual(11, afterDelete.Length,
                    $"Backspace broke the HH:MM:SS:FF mask: '{afterDelete}'. The four two-character groups and separators must remain.");
                Assert.AreEqual(suffix, afterDelete[2..],
                    $"Deleting hours shifted or changed MM:SS:FF: '{afterDelete}'.");
                Assert.IsTrue(afterDelete[..2].All(c => c is '0' or '_' or ' ' or '-'),
                    $"Backspace did not clear the selected hours: '{afterDelete}'.");
                // Не выделять часы повторно и не менять позицию курсора:
                // после удаления следующий ввод должен остаться в группе HH.
            }

            Keyboard.Type("1");
            Thread.Sleep(200);
            string afterFirst = TimecodeText(box);
            Keyboard.Type("2");
            Thread.Sleep(200);
            string result = TimecodeText(box);
            Console.WriteLine($"DT-504 (Backspace={deleteBeforeRetype}): after 1 '{afterFirst}', after 2 '{result}'");
            Assert.AreEqual("12" + suffix, result,
                $"Retyping hours (Backspace={deleteBeforeRetype}) changed the mask, other groups or caret position " +
                $"(after the first digit: '{afterFirst}').");

            static string TimecodeText(AutomationElement element) => element.Patterns.Value.Pattern.Value.Value ?? "";
        }

        /// <summary>
        /// DT-520: замена выделенного месяца 10 на 09 сохраняет год, день и маску даты;
        /// потеря фокуса и Search не возвращают прежнюю дату.
        /// </summary>
        [Timeout(180000)]
        [TestMethod]
        [TestCategory("DT520")]
        public void ArchiveMonthCanBeRetyped_DT520()
        {
            const string initial = "2026-10-14";
            const string expected = "2026-09-14";

            DPTestBase.InitializeApplication();
            DPWrapper.Archive.OpenSearch();
            AutomationElement box = DPWrapper.Archive.DateBox;
            // Подготовка валидной даты через UIA; проверяемое редактирование выполняется клавиатурой.
            DPWrapper.SetText(box, initial);
            WaitUntil(() => ReadTextValue(box) == initial,
                () => $"The Recorded date field shows '{ReadTextValue(box)}' instead of {initial}");

            box.Focus();
            // В исходной дате 10 встречается только в месяце: год и день остаются вне выделения.
            var month = box.Patterns.Text.Pattern.DocumentRange.FindText("10", false, false)
                ?? throw new InvalidOperationException("The month '10' was not found in Recorded date");
            month.Select();
            Assert.AreEqual("10", box.Patterns.Text.Pattern.GetSelection().Single().GetText(-1),
                "Only the month must be selected before typing");

            Keyboard.Type("0");
            Thread.Sleep(200);
            string afterFirst = ReadTextValue(box);
            SaveUiCapture("DT520-date-after-first-digit.png", box);
            // Не восстанавливать выделение и не менять фокус между цифрами.
            Keyboard.Type("9");
            Thread.Sleep(200);
            string afterSecond = ReadTextValue(box);
            SaveUiCapture("DT520-date-after-month-edit.png", box);

            // UIA Invoke сам по себе не снимает фокус с даты. Явно выполнить commit,
            // как при нажатии Search мышью, и проверить возможный тихий возврат старой даты.
            DPWrapper.Archive.SearchBox.Focus();
            Thread.Sleep(200);
            string afterFocusLost = ReadTextValue(box);
            WaitUntil(() => DPWrapper.Require("btnArchiveSearch").IsEnabled,
                () => $"Archive search is not ready (status '{DPWrapper.GetText("txtStatus")}')", 60000);
            DPWrapper.Archive.Search();
            Thread.Sleep(200);
            WaitUntil(() => DPWrapper.Require("btnArchiveSearch").IsEnabled,
                () => $"Archive search did not finish (status '{DPWrapper.GetText("txtStatus")}')", 60000);
            string afterSearch = ReadTextValue(box);
            SaveUiCapture("DT520-date-after-search.png", box);

            string[] observations =
            {
                $"Initial: {initial}; expected: {expected}",
                $"After 0: '{afterFirst}'",
                $"After 9: '{afterSecond}'",
                $"After focus lost: '{afterFocusLost}'",
                $"After Search: '{afterSearch}'; status: '{DPWrapper.GetText("txtStatus")}'"
            };
            File.WriteAllLines(Path.Combine(DPTestBase.ArtifactsDirectory, "DT520-date-values.txt"), observations);
            Console.WriteLine("DT-520: " + string.Join("; ", observations));
            // Ошибки собираются после Search, чтобы повреждение маски не скрыло второй симптом.
            var problems = new List<string>();
            if (afterSecond != expected)
                problems.Add($"Retyping the month produced '{afterSecond}' instead of '{expected}' (after 0: '{afterFirst}')");
            if (afterFocusLost != expected)
                problems.Add($"Losing focus changed or restored the date to '{afterFocusLost}' instead of '{expected}'");
            if (afterSearch != expected)
                problems.Add($"Search left '{afterSearch}' instead of the edited date '{expected}'");
            Assert.AreEqual(0, problems.Count, "DT-520: " + string.Join("; ", problems));
        }

        /// <summary>Открыть Archive и добавить папку с видео (по умолчанию общую тестовую); ждёт, пока архив покажет файлы.</summary>
        static void OpenArchiveWithTestFiles(string? folder = null)
        {
            folder ??= DPTestBase.VideoDirectory;
            DPWrapper.Archive.OpenSearch();
            DPWrapper.Archive.AddRoot(folder);
            int expected = Directory.GetFiles(folder, "*.mov").Length;
            WaitUntil(() => DPWrapper.Archive.ResultNames.Length >= expected && DPWrapper.GetText("txtStatus").StartsWith("Archive search found"),
                () => $"The archive shows {DPWrapper.Archive.ResultNames.Length} of {expected} test files (status '{DPWrapper.GetText("txtStatus")}')", 120000);
        }

        /// <summary>Ввести Recorded time с клавиатуры (часы, минуты) и нажать Search.</summary>
        static void SearchWithRecordedTime(string hours, string minutes)
        {
            DPWrapper.Archive.HoursBox.Focus();
            Keyboard.Type(hours);
            DPWrapper.Archive.MinutesBox.Focus();
            Keyboard.Type(minutes);
            DPWrapper.Archive.SearchBox.Focus();
            DPWrapper.Archive.Search();
            // Повторный поиск идёт по индексу (папки только что просмотрены) и заканчивается за доли секунды
            Thread.Sleep(2000);
            WaitUntil(() => !DPWrapper.GetText("txtStatus").StartsWith("Searching"),
                () => $"The archive search did not finish (status '{DPWrapper.GetText("txtStatus")}')", 60000);
        }

        /// <summary>
        /// DT-505: Search с невалидным Recorded time 99:16 не показывает файлы и сообщает о неверном времени.
        /// </summary>
        [Timeout(240000)]
        [TestMethod]
        public void InvalidRecordedTimeShowsNoFiles_DT505()
        {
            DPTestBase.InitializeApplication();
            OpenArchiveWithTestFiles();

            SearchWithRecordedTime("99", "16");
            string[] shown = DPWrapper.Archive.ResultNames;
            string message = DPWrapper.Archive.EmptyMessage;
            string status = DPWrapper.GetText("txtStatus");
            Console.WriteLine($"DT-505: {shown.Length} files, message '{message}', status '{status}'");

            var problems = new List<string>();
            if (shown.Length > 0)
                problems.Add($"{shown.Length} files are shown ({string.Join(", ", shown.Take(3))}...)");
            if (!message.Contains("99:16") && !status.Contains("99:16"))
                problems.Add($"no validation message for 99:16 (message '{message}', status '{status}')");
            Assert.AreEqual(0, problems.Count, "Search with Recorded time 99:16: " + string.Join("; ", problems));
        }

        /// <summary>
        /// DT-506: Clear очищает Recorded time, даже если в нём невалидное значение (99:16) после Search.
        /// </summary>
        [Timeout(240000)]
        [TestMethod]
        public void ClearEmptiesInvalidRecordedTime_DT506()
        {
            DPTestBase.InitializeApplication();
            OpenArchiveWithTestFiles();

            SearchWithRecordedTime("99", "16");
            DPWrapper.Archive.Clear();
            Thread.Sleep(1000);
            string hours = DPWrapper.Archive.HoursBox.Patterns.Value.Pattern.Value.Value ?? "";
            string minutes = DPWrapper.Archive.MinutesBox.Patterns.Value.Pattern.Value.Value ?? "";
            Console.WriteLine($"DT-506: after Clear Recorded time '{hours}:{minutes}'");
            Assert.IsTrue(hours.Length == 0 && minutes.Length == 0, $"Clear left Recorded time '{hours}:{minutes}'");
        }

        /// <summary>
        /// DT-507: после выбора источника 50 fps общая линейка считает кадры в его FPS:
        /// 0,200 с - это 00:00:00:05 у источника 25 fps и 00:00:00:10 у источника 50 fps.
        /// </summary>
        [Timeout(180000)]
        [TestMethod]
        public void MasterRulerUsesFrameRateOfSelectedSource_DT507()
        {
            DPTestBase.InitializeApplication();
            DPTestBase.AddVideo(QaVideo("QA_A_25fps_60s.mov"), QaVideo("QA_D_50fps_20s.mov"));

            // #1 (25 fps), 5 раз Right: Master = 0,200 с, линейка 00:00:00:05
            DPWrapper.Multiview.SelectSource(0);
            for (int i = 0; i < 5; i++)
                DPWrapper.Transport.PressKey(FlaUI.Core.WindowsAPI.VirtualKeyShort.RIGHT);
            WaitUntil(() => Math.Abs(ReadPosition(DPWrapper.Transport.MasterPosition) - 0.2) < 0.002,
                () => $"Five frames at 25 fps must be 0.200 s (master {DPWrapper.Transport.MasterPosition})");
            string before = RulerTimecode();
            Assert.AreEqual("00:00:00:05", before, "At 25 fps the ruler must show frame 5 at 0.200 s");

            // #2 (50 fps), Set in
            DPWrapper.Multiview.SelectSource(1);
            DPWrapper.Transport.SetIn();
            Thread.Sleep(500);
            string after = RulerTimecode();
            double markIn = ReadPosition(DPWrapper.CutInspector.MarkInText);
            double duration = ReadPosition(DPWrapper.CutInspector.CutDuration);
            double sourceDuration = DPWrapper.Timeline.GetLaneState(1).Duration;
            Console.WriteLine($"DT-507: ruler {before} -> {after}; IN {markIn:0.000} s, selection {duration:0.000} s of {sourceDuration:0.000} s");

            var problems = new List<string>();
            if (after != "00:00:00:10")
                problems.Add($"the ruler shows {after} instead of 00:00:00:10");
            // IN остаётся в той же точке времени (0,200 с = кадр 10 при 50 fps), поэтому выделение до конца 20-секундного
            // файла - 19,800 с; 19,900 из задачи соответствовало бы IN на 5-м кадре 50 fps (0,100 с).
            if (Math.Abs(markIn - 0.2) > 0.002)
                problems.Add($"IN is {markIn:0.000} s instead of 0.200 s");
            if (Math.Abs(duration - (sourceDuration - 0.2)) > 0.021)
                problems.Add($"the selection is {duration:0.000} s instead of {sourceDuration - 0.2:0.000} s");
            Assert.AreEqual(0, problems.Count, "After selecting the 50 fps source: " + string.Join("; ", problems));

            static string RulerTimecode() => DPWrapper.Timeline.RulerStatus.TryGetValue("timecode", out string? value)
                ? value : "(the ruler does not report its timecode)";
        }

        /// <summary>
        /// DT-508: архив показывает стартовый таймкод, записанный в файле (QA_*_TCHHMMSSFF.mov), а не 00:00:00:00.
        /// </summary>
        [Timeout(240000)]
        [TestMethod]
        public void ArchiveCardsShowEmbeddedTimecodes_DT508()
        {
            // Индекс архива общий для всех запусков DP: свежая копия файлов гарантирует, что их таймкоды
            // читаются при индексации именно в этом запуске, а не берутся из записи прошлого.
            string folder = temporaryFolder = Path.Combine(Path.GetTempPath(), "DirectPlay-tests", "DT508-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
            foreach (string file in Directory.GetFiles(DPTestBase.VideoDirectory, "*_TC*.mov"))
                File.Copy(file, Path.Combine(folder, Path.GetFileName(file)));

            DPTestBase.InitializeApplication();
            OpenArchiveWithTestFiles(folder);

            // Таймкод в имени файла: _TC10011000 - 10:01:10:00
            var expected = Directory.GetFiles(folder, "*_TC*.mov")
                .Select(Path.GetFileName)
                .Select(name => (Name: name!, Timecode: System.Text.RegularExpressions.Regex.Match(name!, @"_TC(\d{2})(\d{2})(\d{2})(\d{2})\.")))
                .Where(item => item.Timecode.Success)
                .ToDictionary(item => item.Name, item => string.Join(":", item.Timecode.Groups.Values.Skip(1).Select(g => g.Value)));
            Assert.IsTrue(expected.Values.Any(tc => tc != "00:00:00:00"), "The test folder has no file with a non-zero timecode");

            // Таймкод файла читается при индексации; дождаться, пока карточки перестанут меняться
            Thread.Sleep(3000);
            var cards = DPWrapper.Archive.Results.ToDictionary(card => card.Name, card => card.Timecode, StringComparer.OrdinalIgnoreCase);
            var problems = new List<string>();
            foreach (var (name, timecode) in expected)
            {
                string shown = cards.TryGetValue(name, out string? value) ? value : "(no card)";
                Console.WriteLine($"DT-508: {name}: card {shown}, file {timecode}");
                if (shown != timecode)
                    problems.Add($"{name} shows {shown} instead of {timecode}");
            }
            Assert.AreEqual(0, problems.Count, "Archive start timecodes: " + string.Join("; ", problems));
        }
        /// <summary>
        /// DT-487: после обратного shuttle (J) zoom in, zoom out и снова zoom in не оставляют пустых участков
        /// в проигранной части дорожки.
        /// </summary>
        [Timeout(300000)]
        [DataTestMethod]
        [DataRow("QA_B_25fps_90s.mov")]
        // Как в задаче: 1080p 30 fps длиной больше двух минут
        [DataRow(@"\\192.168.10.100\MLFiles\Trash\DTDCMediatest\video.mp4")]
        public void ThumbnailsFillTrackAfterReverseShuttleAndZoom_DT487(string video)
        {
            const double reverseFrom = 60;
            const double reverseTo = 20;
            DPTestBase.InitializeApplication();
            LoadLinkedVideo(Path.IsPathRooted(video) ? video : QaVideo(video));

            // Миниатюры снимаются с проигранных кадров: проиграть 60 -> 20 с назад (J дважды = 2x)
            SeekNear(reverseFrom);
            DPWrapper.Transport.PressKey(FlaUI.Core.WindowsAPI.VirtualKeyShort.KEY_J);
            DPWrapper.Transport.PressKey(FlaUI.Core.WindowsAPI.VirtualKeyShort.KEY_J);
            WaitUntil(() => DPWrapper.Transport.ShuttleState.Contains("◀"),
                () => $"J did not start the reverse shuttle (wheel '{DPWrapper.Transport.ShuttleState}')");
            WaitUntil(() => ReadPosition(DPWrapper.Transport.MasterPosition) <= reverseTo,
                () => $"Reverse shuttle did not reach {reverseTo} s (master {DPWrapper.Transport.MasterPosition})", 60000);
            DPWrapper.Transport.PressKey(FlaUI.Core.WindowsAPI.VirtualKeyShort.KEY_K);
            DPWrapper.Timeline.WaitForThumbnails(0, minimum: 4, timeoutMilliseconds: 15000);

            // Середина проигранного участка: zoom in центрируется на плейхеде
            SeekNear((reverseFrom + reverseTo) / 2);
            var problems = new List<string>();
            CheckZoomedLane("zoom in", zoomIn: true);
            CheckZoomedLane("zoom out", zoomIn: false);
            CheckZoomedLane("zoom in again", zoomIn: true);
            Assert.AreEqual(0, problems.Count, "After reverse shuttle the zoomed track has empty areas: " + string.Join("; ", problems));

            void CheckZoomedLane(string step, bool zoomIn)
            {
                if (zoomIn)
                {
                    for (int i = 0; i < 12 && DPWrapper.Timeline.GetView().ViewSeconds > 15; i++)
                    {
                        DPWrapper.Timeline.ZoomIn();
                        Thread.Sleep(300);
                    }
                }
                else
                {
                    DPWrapper.Timeline.ZoomOut();
                    Thread.Sleep(300);
                }
                var view = DPWrapper.Timeline.GetView();
                Assert.IsTrue(view.ViewStart >= reverseTo && view.ViewStart + view.ViewSeconds <= reverseFrom,
                    $"{step}: the view {view.ViewStart:0.#}..{view.ViewStart + view.ViewSeconds:0.#} s goes beyond the played part {reverseTo}..{reverseFrom} s");
                Thread.Sleep(500);
                using Bitmap lane = DPWrapper.Timeline.CaptureLane(0);
                var (longestGap, emptyFraction) = DPTestBase.AnalyzeThumbnailBand(lane);
                Console.WriteLine($"DT-487 {step}: view {view.ViewStart:0.#}..{view.ViewStart + view.ViewSeconds:0.#} s, " +
                    $"longest empty area {longestGap} px, {emptyFraction:P0} empty");
                if (longestGap > Math.Ceiling(3 * lane.Height / 36.0))
                {
                    string path = Path.Combine(DPTestBase.ArtifactsDirectory, $"DT487-{step.Replace(' ', '-')}.png");
                    lane.Save(path);
                    TestContext.AddResultFile(path);
                    problems.Add($"{step} ({view.ViewSeconds:0.#} s view): {longestGap} px empty, {emptyFraction:P0} of the track; capture {path}");
                }
            }
        }

        /// <summary>
        /// DT-509: Linked cut 0..2 с не включает источник B, который начинается на master с 4-й секунды (Align: timecode),
        /// и экспортирует только A.
        /// </summary>
        [Timeout(300000)]
        [TestMethod]
        public void LinkedCutSkipsSourceOutsideRange_DT509()
        {
            DPTestBase.InitializeApplication();
            DPTestBase.AddVideo(QaVideo("QA_A_25fps_60s_TC00000100.mov"), QaVideo("QA_B_25fps_90s_TC00000500.mov"));
            Assert.IsTrue(DPWrapper.Timeline.SyncMode.Contains("timecode", StringComparison.OrdinalIgnoreCase),
                $"The sources must be aligned by timecode ({DPWrapper.Timeline.SyncMode})");
            DPWrapper.Multiview.SelectSource(0);

            // IN в начале master, OUT около 2 с: B (с 4 с на master) в диапазон не попадает
            DPWrapper.Transport.SetIn();
            DPWrapper.Timeline.ClickRuler(2);
            WaitUntil(() => ReadPosition(DPWrapper.Transport.MasterPosition) is > 1 and < 3,
                () => $"The master did not move to about 2 s (master {DPWrapper.Transport.MasterPosition})");
            double rangeOut = ReadPosition(DPWrapper.Transport.MasterPosition);
            DPWrapper.Transport.SetOut();

            DPWrapper.CutInspector.AddLinkedCut();
            DPWrapper.ExportList.Show();
            WaitUntil(() => DPWrapper.ExportList.JobCount == 1, "The linked cut was not added to the Export List");
            string sources = DPWrapper.ExportList.GetJobSources(0);
            double duration = ReadPosition(DPWrapper.ExportList.GetJobState(0).Duration);
            Console.WriteLine($"DT-509: range 0..{rangeOut:0.000} s; job sources '{sources}', duration {duration:0.000} s");

            DPWrapper.SetChecked(DPWrapper.ExportList.GetJobCheckBox(0), true);
            string destination = DPWrapper.GetText("txtExportDestination");
            var before = SnapshotFiles(destination, "*");
            try
            {
                DPWrapper.ExportList.ExportSelectedJobs();
                DPWrapper.ExportList.WaitForDone(0, 180000);
                string[] created = FindNewFiles(destination, "*", before);
                var problems = new List<string>();
                if (sources.Contains("linked sources"))
                    problems.Add($"the job contains '{sources}'");
                if (Math.Abs(duration - rangeOut) > 0.05)
                    problems.Add($"the job duration is {duration:0.000} s instead of {rangeOut:0.000} s");
                foreach (string file in created)
                {
                    double seconds = ReadExportMediaInfo(file).DurationMilliseconds / 1000;
                    Console.WriteLine($"DT-509: exported {Path.GetFileName(file)}, {seconds:0.000} s");
                    if (Path.GetFileName(file).StartsWith("QA_B", StringComparison.OrdinalIgnoreCase))
                        problems.Add($"source B was exported: {Path.GetFileName(file)}, {seconds:0.000} s");
                    else if (seconds > rangeOut + 1)
                        problems.Add($"{Path.GetFileName(file)} is {seconds:0.000} s instead of about {rangeOut:0.000} s");
                }
                if (!created.Any(file => Path.GetFileName(file).StartsWith("QA_A", StringComparison.OrdinalIgnoreCase)))
                    problems.Add("source A was not exported");
                Assert.AreEqual(0, problems.Count, $"Linked cut 0..{rangeOut:0.000} s: " + string.Join("; ", problems));
            }
            finally
            {
                if (Directory.Exists(destination))
                    foreach (string file in FindNewFiles(destination, "*", before))
                        try { File.Delete(file); } catch (IOException) { } catch (UnauthorizedAccessException) { }
            }
        }

        /// <summary>
        /// DT-510: K ставит на паузу Independent-источник, запущенный локальным Play.
        /// </summary>
        [Timeout(180000)]
        [TestMethod]
        public void KPausesIndependentSource_DT510()
        {
            DPTestBase.InitializeApplication();
            LoadLinkedVideo();
            DPWrapper.SetChecked(DPWrapper.Timeline.GetLinkToggle(0), false);
            DPWrapper.Multiview.SelectSource(0);

            string start = DPWrapper.Multiview.GetSourcePosition(0);
            DPWrapper.Multiview.PlaySource(0);
            // Счётчик карточки на мгновение пропадает из UIA сразу после кнопки на наведении
            Thread.Sleep(1000);
            Assert.IsTrue(DPTestBase.WaitForPositionChange(() => DPWrapper.Multiview.GetSourcePosition(0), start),
                $"Local Play did not start the Independent source ({start})");

            DPWrapper.Transport.PressKey(FlaUI.Core.WindowsAPI.VirtualKeyShort.KEY_K);
            Thread.Sleep(500);
            double paused = ReadPosition(DPWrapper.Multiview.GetSourcePosition(0));
            Thread.Sleep(2000);
            double later = ReadPosition(DPWrapper.Multiview.GetSourcePosition(0));
            Console.WriteLine($"DT-510: after K {paused:0.000} s, 2 s later {later:0.000} s");
            Assert.AreEqual(paused, later, 0.001, "K did not pause the Independent source: it keeps playing");
        }

        /// <summary>
        /// DT-511: общий Step Forward на 70 с (после конца 60-секундного видео 1) переводит master на следующий кадр,
        /// а не возвращает к концу видео 1.
        /// </summary>
        [Timeout(180000)]
        [TestMethod]
        public void StepForwardAfterEndOfShorterSource_DT511()
        {
            DPTestBase.InitializeApplication();
            DPTestBase.AddVideo(QaVideo("QA_A_25fps_60s.mov"), videoPath);
            DPWrapper.Multiview.SelectSource(0);

            DPWrapper.Timeline.ClickRuler(70);
            WaitUntil(() => Math.Abs(ReadPosition(DPWrapper.Transport.MasterPosition) - 70) < 0.5,
                () => $"The master did not move to about 70 s (master {DPWrapper.Transport.MasterPosition})");
            double before = ReadPosition(DPWrapper.Transport.MasterPosition);

            DPWrapper.Transport.StepForward();
            Thread.Sleep(1000);
            double after = ReadPosition(DPWrapper.Transport.MasterPosition);
            double second = ReadPosition(DPWrapper.Multiview.GetSourcePosition(1));
            Console.WriteLine($"DT-511: master {before:0.000} -> {after:0.000} s; video 2 at {second:0.000} s");
            Assert.AreEqual(before + 1.0 / 25, after, 1.0 / 25 / 2 + 0.002,
                $"Step Forward moved the master from {before:0.000} to {after:0.000} s instead of the next frame");
        }

        /// <summary>
        /// DT519: общий Step сохраняет первый кадр ещё не начавшегося Linked-источника
        /// и последний кадр уже закончившегося; master и активный источник двигаются на один кадр.
        /// </summary>
        [Timeout(180000)]
        [DataTestMethod]
        [TestCategory("DT519")]
        [DataRow(false, DisplayName = "Step forward before source start")]
        [DataRow(true, DisplayName = "Step backward after source end")]
        public void LinkedStepHoldsSourceOutsideActiveRange_DT519(bool afterSourceEnd)
        {
            const double frameSeconds = 1.0 / 25;
            const double sourceBOffset = 4;
            const double tolerance = 0.002;
            const int stepCount = 3;

            DPTestBase.InitializeApplication();
            DPTestBase.AddVideo(QaVideo("QA_A_25fps_60s_TC00000100.mov"), QaVideo("QA_B_25fps_90s_TC00000500.mov"));
            Assert.AreEqual(2, DPWrapper.Multiview.SourceCount, "The scenario requires exactly two sources");
            for (int source = 0; source < 2; source++)
                DPWrapper.SetChecked(DPWrapper.Timeline.GetLinkToggle(source), true);
            if (!DPWrapper.Timeline.SyncMode.Contains("timecode", StringComparison.OrdinalIgnoreCase))
                DPWrapper.Timeline.ToggleSyncMode();
            WaitUntil(() => DPWrapper.Timeline.SyncMode.Contains("timecode", StringComparison.OrdinalIgnoreCase),
                "Align: timecode was not enabled");

            double durationA = DPWrapper.Timeline.GetLaneState(0).Duration;
            Assert.AreEqual(60, durationA, tolerance, "Source A must be the 60-second, 25 fps fixture");
            Assert.AreEqual(90, DPWrapper.Timeline.GetLaneState(1).Duration, tolerance,
                "Source B must be the 90-second, 25 fps fixture");

            // Проверить реальное выравнивание, а не только подпись кнопки: на master около 6 с
            // A находится около 6 с, B около 2 с. Без смещения тест мог бы пройти ложно.
            DPWrapper.Multiview.SelectSource(0);
            SeekLinkedPosition(6);
            WaitUntil(() => Math.Abs(ReadPosition(DPWrapper.Transport.MasterPosition) -
                    ReadPosition(DPWrapper.Multiview.GetSourcePosition(0))) <= tolerance &&
                Math.Abs(ReadPosition(DPWrapper.Transport.MasterPosition) -
                    ReadPosition(DPWrapper.Multiview.GetSourcePosition(1)) - sourceBOffset) <= tolerance,
                () => $"Expected B to start 4 s after A; master {DPWrapper.Transport.MasterPosition}, " +
                    $"A {DPWrapper.Multiview.GetSourcePosition(0)}, B {DPWrapper.Multiview.GetSourcePosition(1)}");

            int activeSource = afterSourceEnd ? 1 : 0;
            int heldSource = afterSourceEnd ? 0 : 1;
            double activeOffset = afterSourceEnd ? sourceBOffset : 0;
            // На последнем кадре допустимы и timestamp 59.960, и счётчик полной длины 60.000.
            double heldMinimum = afterSourceEnd ? durationA - frameSeconds : 0;
            double heldMaximum = afterSourceEnd ? durationA : 0;
            string variant = afterSourceEnd ? "after-end" : "before-start";
            DPWrapper.Multiview.SelectSource(activeSource);
            if (afterSourceEnd)
                SeekNear(70);
            else
                // Home выполняет seek к первому кадру; Stop очищает превью и здесь не подходит.
                DPWrapper.Transport.PressKey(FlaUI.Core.WindowsAPI.VirtualKeyShort.HOME);
            WaitUntil(() =>
            {
                double master = ReadPosition(DPWrapper.Transport.MasterPosition);
                double active = ReadPosition(DPWrapper.Multiview.GetSourcePosition(activeSource));
                double held = ReadPosition(DPWrapper.Multiview.GetSourcePosition(heldSource));
                return (afterSourceEnd ? Math.Abs(master - 70) < 1 : Math.Abs(master) <= tolerance) &&
                    Math.Abs(active - (master - activeOffset)) <= tolerance &&
                    held >= heldMinimum - tolerance && held <= heldMaximum + tolerance;
            }, () => $"Initial seek did not hold the inactive source at its boundary: master {DPWrapper.Transport.MasterPosition}, " +
                $"A {DPWrapper.Multiview.GetSourcePosition(0)}, B {DPWrapper.Multiview.GetSourcePosition(1)}");

            double start = ReadPosition(DPWrapper.Transport.MasterPosition);
            Assert.IsTrue(WaitForColorBarsPreview(heldSource),
                "The inactive source must show its boundary frame before Step");
            SavePlaybackPreview($"DT519-{variant}-before.png", heldSource);
            var problems = new List<string>();
            for (int step = 1; step <= stepCount; step++)
            {
                double expectedMaster = start + (afterSourceEnd ? -1 : 1) * step * frameSeconds;
                if (afterSourceEnd)
                    DPWrapper.Transport.StepBackward();
                else
                    DPWrapper.Transport.StepForward();
                WaitUntil(() => Math.Abs(ReadPosition(DPWrapper.Transport.MasterPosition) - expectedMaster) <= tolerance &&
                    Math.Abs(ReadPosition(DPWrapper.Multiview.GetSourcePosition(activeSource)) -
                        (expectedMaster - activeOffset)) <= tolerance,
                    () => $"Step {step}: expected master {expectedMaster:0.000} s and active source " +
                        $"{expectedMaster - activeOffset:0.000} s; master {DPWrapper.Transport.MasterPosition}, " +
                        $"source {DPWrapper.Multiview.GetSourcePosition(activeSource)}");
                // Наблюдать несколько обновлений UI, чтобы не принять старый счётчик за удержание кадра.
                DPPositionSamples positions = ObservePlaybackPositions(heldSource);
                Console.WriteLine($"DT519 {variant}, step {step}: master {DPWrapper.Transport.MasterPosition}, " +
                    $"A {DPWrapper.Multiview.GetSourcePosition(0)}, B {DPWrapper.Multiview.GetSourcePosition(1)}; " +
                    $"held source {(afterSourceEnd ? "A" : "B")}: {positions}");
                SavePlaybackPreview($"DT519-{variant}-step{step}.png", heldSource);
                if (positions.Master.Any(position => Math.Abs(position - expectedMaster) > tolerance))
                    problems.Add($"Step {step}: master did not stay at {expectedMaster:0.000} s; {positions}");
                if (positions.Source.Any(position => position < heldMinimum - tolerance || position > heldMaximum + tolerance))
                    problems.Add($"Step {step}: inactive source {(afterSourceEnd ? "A" : "B")} moved; " +
                        $"it must hold {(afterSourceEnd ? "the last frame" : "frame 0")} " +
                        $"({heldMinimum:0.000}..{heldMaximum:0.000} s); {positions}");
            }
            Assert.AreEqual(0, problems.Count, $"DT519 ({variant}): " + string.Join("; ", problems));
        }

        /// <summary>
        /// DT-512: Linked-воспроизведение доходит до границы файла: обратный shuttle до кадра 0, Play до полной длительности файла.
        /// </summary>
        [Timeout(180000)]
        [DataTestMethod]
        [DataRow(true)]
        [DataRow(false)]
        public void LinkedPlaybackReachesFileBoundary_DT512(bool reverse)
        {
            DPTestBase.InitializeApplication();
            LoadLinkedVideo(QaVideo("QA_A_25fps_60s.mov"));
            double duration = DPWrapper.Timeline.GetLaneState(0).Duration;
            double expected = reverse ? 0 : duration;

            SeekNear(reverse ? 2.5 : duration - 2.5);
            string start = DPWrapper.Transport.MasterPosition;
            if (reverse)
                DPWrapper.Transport.PressKey(FlaUI.Core.WindowsAPI.VirtualKeyShort.KEY_J);
            else
                DPWrapper.Transport.Play();
            Assert.IsTrue(DPTestBase.WaitForPositionChange(() => DPWrapper.Transport.MasterPosition, start, 5000), "Playback did not start");

            // Дождаться автоматической остановки у границы
            WaitUntil(() => DPWrapper.Transport.ShuttleState.Contains("STOP"),
                () => $"Playback did not stop at the file boundary (wheel '{DPWrapper.Transport.ShuttleState}', master {DPWrapper.Transport.MasterPosition})", 15000);
            Thread.Sleep(1000);
            double master = ReadPosition(DPWrapper.Transport.MasterPosition);
            double source = ReadPosition(DPWrapper.Multiview.GetSourcePosition(0));
            SavePlaybackPreview($"DT512-{(reverse ? "reverse" : "forward")}.png");
            Console.WriteLine($"DT-512 ({(reverse ? "J" : "Play")}): stopped at master {master:0.000}, source {source:0.000}; expected {expected:0.000}");
            Assert.AreEqual(expected, source, 0.002, $"The source stopped at {source:0.000} s instead of the {(reverse ? "first frame" : "end of file")} position {expected:0.000} s");
            Assert.AreEqual(expected, master, 0.002, $"The master stopped at {master:0.000} s instead of {expected:0.000} s");
        }

        /// <summary>
        /// DP521: автоматическое окончание Linked A не останавливает обратный shuttle Independent B.
        /// A идёт вперёд до EOF, B остаётся далеко от своих границ и продолжает двигаться назад.
        /// </summary>
        [Timeout(180000)]
        [TestMethod]
        [TestCategory("DP521")]
        public void LinkedSourceEndKeepsIndependentReverseShuttle_DP521()
        {
            const double frameSeconds = 1.0 / 25;
            const double tolerance = 0.002;

            DPTestBase.InitializeApplication();
            DPTestBase.AddVideo(QaVideo("QA_A_25fps_60s_TC00000100.mov"), QaVideo("QA_B_25fps_90s_TC00000500.mov"));
            Assert.AreEqual(2, DPWrapper.Multiview.SourceCount, "The scenario requires exactly A and B");
            double durationA = DPWrapper.Timeline.GetLaneState(0).Duration;
            Assert.AreEqual(60, durationA, tolerance, "A must be the 60-second, 25 fps fixture");
            Assert.AreEqual(90, DPWrapper.Timeline.GetLaneState(1).Duration, tolerance,
                "B must be the 90-second, 25 fps fixture");
            DPWrapper.SetChecked(DPWrapper.Timeline.GetLinkToggle(0), true);
            DPWrapper.SetChecked(DPWrapper.Timeline.GetLinkToggle(1), true);
            if (!DPWrapper.Timeline.SyncMode.Contains("timecode", StringComparison.OrdinalIgnoreCase))
                DPWrapper.Timeline.ToggleSyncMode();
            WaitUntil(() => DPWrapper.Timeline.SyncMode.Contains("timecode", StringComparison.OrdinalIgnoreCase),
                "Align: timecode was not enabled");

            // Подготовить B около 76 с общей линейкой, пока он Linked, затем заранее отключить Link.
            // Это оставляет запас для обратного движения и не требует локальных seek во время проверки.
            DPWrapper.Multiview.SelectSource(1);
            DPWrapper.Timeline.ZoomFit();
            SeekNear(80);
            WaitUntil(() => Math.Abs(ReadPosition(DPWrapper.Transport.MasterPosition) -
                    ReadPosition(DPWrapper.Multiview.GetSourcePosition(1)) - 4) <= tolerance,
                () => $"B was not aligned 4 s after A: master {DPWrapper.Transport.MasterPosition}, " +
                    $"B {DPWrapper.Multiview.GetSourcePosition(1)}");
            DPWrapper.SetChecked(DPWrapper.Timeline.GetLinkToggle(1), false);
            DPWrapper.Multiview.SelectSource(0);
            SeekLinkedPosition(40);
            DPPositionSamples prepared = ObservePlaybackPositions(1);
            Assert.IsTrue(prepared.SourceDrift <= tolerance && prepared.Source.All(position => position is > 70 and < 85),
                $"B must be Independent, paused and far from its boundaries before starting. {prepared}");

            // Оставить выбранным B: центральный Play запускает Linked A, J — выбранный Independent B.
            DPWrapper.Multiview.SelectSource(1);
            Assert.IsTrue(PlayAndWaitForMovement(), "Central Play did not start A and the master");
            Assert.AreEqual(1, DPWrapper.Multiview.SelectedSourceIndex, "B must be selected before J");
            DPWrapper.Transport.PressKey(FlaUI.Core.WindowsAPI.VirtualKeyShort.KEY_J);
            WaitUntil(() => DPWrapper.Transport.ShuttleState.Contains("◀") && DPWrapper.Transport.ShuttleState.Contains("1x"),
                () => $"J did not start reverse 1x shuttle (wheel '{DPWrapper.Transport.ShuttleState}')");

            double aBefore = ReadPosition(DPWrapper.Multiview.GetSourcePosition(0));
            DPPositionSamples beforeEnd = ObservePlaybackPositions(1);
            double aAfter = ReadPosition(DPWrapper.Multiview.GetSourcePosition(0));
            Console.WriteLine($"DP521 before EOF: A {aBefore:0.000} -> {aAfter:0.000} s; B {beforeEnd}");
            Assert.IsTrue(aAfter - aBefore >= 0.5 && beforeEnd.Master[^1] - beforeEnd.Master[0] >= 0.5 &&
                beforeEnd.Source[0] - beforeEnd.Source[^1] >= 0.5 && aAfter < durationA - 2,
                $"Before EOF, A and master must advance while B actually reverses. " +
                    $"A {aBefore:0.000} -> {aAfter:0.000} s; B {beforeEnd}");
            SavePlaybackPreview("DP521-B-reversing-before-EOF.png", 1);

            // После J не нажимать Pause/Stop/K, не менять Link и не делать seek: нужен именно автоматический EOF.
            // 59.960 и 60.000 могут обозначать последний кадр A; не ждать STOP на общем колесе — B ещё играет.
            double lastFrame = durationA - frameSeconds;
            WaitUntil(() => ReadPosition(DPWrapper.Multiview.GetSourcePosition(0)) >= lastFrame - tolerance &&
                ReadPosition(DPWrapper.Multiview.GetSourcePosition(0)) <= durationA + tolerance,
                () => $"A did not reach EOF: A {DPWrapper.Multiview.GetSourcePosition(0)}, " +
                    $"B {DPWrapper.Multiview.GetSourcePosition(1)}, master {DPWrapper.Transport.MasterPosition}", 45000);
            DPPositionSamples endedA = ObservePlaybackPositions(0);
            DPPositionSamples afterEnd = ObservePlaybackPositions(1);
            Thread.Sleep(2000);
            DPPositionSamples later = ObservePlaybackPositions(1);
            SavePlaybackPreview("DP521-A-after-EOF.png", 0);
            SavePlaybackPreview("DP521-B-after-EOF.png", 1);
            string wheel = DPWrapper.Transport.ShuttleState;
            string[] observations =
            {
                $"Before EOF: A {aBefore:0.000} -> {aAfter:0.000} s; B {beforeEnd}",
                $"A at EOF: {endedA}",
                $"B after EOF: {afterEnd}",
                $"B later: {later}; wheel '{wheel}'"
            };
            File.WriteAllLines(Path.Combine(DPTestBase.ArtifactsDirectory, "DP521-playback-positions.txt"), observations);
            Console.WriteLine("DP521: " + string.Join(Environment.NewLine, observations));

            var problems = new List<string>();
            if (endedA.Source.Any(position => position < lastFrame - tolerance || position > durationA + tolerance))
                problems.Add($"A did not hold its last frame after EOF: {endedA}");
            if (afterEnd.Master.Concat(later.Master).Any(position => position < lastFrame - tolerance || position > durationA + tolerance))
                problems.Add($"The master did not stay at the end of A: {afterEnd}; {later}");
            if (afterEnd.Source[0] - afterEnd.Source[^1] < 0.5 || later.Source[0] - later.Source[^1] < 0.5 ||
                afterEnd.Source[^1] - later.Source[^1] < 2)
                problems.Add($"Independent B stopped or lost reverse playback after A ended: {afterEnd}; {later}; wheel '{wheel}'");
            if (afterEnd.Source.Concat(later.Source).Any(position => position <= 5 || position >= 85))
                problems.Add("B reached its own boundary area; it must remain well inside the file");
            if (!DPWrapper.IsChecked(DPWrapper.Timeline.GetLinkToggle(0)) || DPWrapper.IsChecked(DPWrapper.Timeline.GetLinkToggle(1)))
                problems.Add("The scenario must keep A Linked and B Independent");
            Assert.AreEqual(0, problems.Count, "DP521: " + string.Join("; ", problems));
        }

        /// <summary>
        /// DT-522: физические Left/Right шагают выбранный Independent даже при отсутствии Linked-источников.
        /// Контроли: Shift+стрелка на секунду и та же стрелка после включения Link у другой камеры.
        /// </summary>
        [Timeout(180000)]
        [DataTestMethod]
        [TestCategory("DT522")]
        [DataRow(-1, DisplayName = "DT522: Left with no linked sources")]
        [DataRow(1, DisplayName = "DT522: Right with no linked sources")]
        public void ArrowKeysStepIndependentWithoutLinkedSources_DT522(int direction)
        {
            const double frameSeconds = 1.0 / 25;
            const double tolerance = 0.002;
            var arrow = direction < 0 ? FlaUI.Core.WindowsAPI.VirtualKeyShort.LEFT : FlaUI.Core.WindowsAPI.VirtualKeyShort.RIGHT;
            string keyName = direction < 0 ? "Left" : "Right";

            DPTestBase.InitializeApplication();
            DPTestBase.AddVideo(QaVideo("QA_A_25fps_60s.mov"), videoPath);
            Assert.AreEqual(2, DPWrapper.Multiview.SourceCount, "The scenario requires exactly A and B");
            Assert.AreEqual(60, DPWrapper.Timeline.GetLaneState(0).Duration, tolerance,
                "A must be the 60-second, 25 fps fixture");
            if (!DPWrapper.Timeline.SyncMode.Contains("off", StringComparison.OrdinalIgnoreCase))
                DPWrapper.Timeline.ToggleSyncMode();
            WaitUntil(() => DPWrapper.Timeline.SyncMode.Contains("off", StringComparison.OrdinalIgnoreCase),
                "Align: off was not enabled");
            DPWrapper.SetChecked(DPWrapper.Timeline.GetLinkToggle(0), true);
            DPWrapper.SetChecked(DPWrapper.Timeline.GetLinkToggle(1), true);
            DPWrapper.Multiview.SelectSource(0);
            SeekLinkedPosition(15);
            DPWrapper.SetChecked(DPWrapper.Timeline.GetLinkToggle(0), false);
            DPWrapper.SetChecked(DPWrapper.Timeline.GetLinkToggle(1), false);
            DPWrapper.Multiview.SelectSource(0);
            DPPositionSamples prepared = ObservePlaybackPositions();
            Assert.IsTrue(prepared.SourceDrift <= tolerance && prepared.Source.All(position => position is > 10 and < 20),
                $"A must be paused away from its boundaries before keyboard input. {prepared}");

            // Положительный контроль при 0 Linked: фокус вне текстового поля, Shift+стрелка двигает A на секунду.
            double beforeShift = ReadPosition(DPWrapper.Multiview.GetSourcePosition(0));
            double heldB = ReadPosition(DPWrapper.Multiview.GetSourcePosition(1));
            Window main = DPWrapper.GetMainWindow()?.AsWindow() ?? throw new InvalidOperationException("Direct Play has no main window");
            main.SetForeground();
            DPWrapper.Require("btnPlay").Focus();
            Keyboard.TypeSimultaneously(FlaUI.Core.WindowsAPI.VirtualKeyShort.SHIFT, arrow);
            WaitUntil(() => Math.Abs(ReadPosition(DPWrapper.Multiview.GetSourcePosition(0)) - (beforeShift + direction)) <= tolerance,
                () => $"Shift+{keyName} did not move A by one second with 0 Linked: " +
                    $"expected {beforeShift + direction:0.000} s, actual {DPWrapper.Multiview.GetSourcePosition(0)}");
            Assert.AreEqual(heldB, ReadPosition(DPWrapper.Multiview.GetSourcePosition(1)), tolerance,
                "Shift+arrow must leave the other Independent source B unchanged");

            var observations = new List<string> { $"Shift+{keyName} with 0 Linked: A {beforeShift:0.000} -> {DPWrapper.Multiview.GetSourcePosition(0)}; B {heldB:0.000}" };
            var problems = new List<string>();
            foreach (bool linkOtherSource in new[] { false, true })
            {
                DPWrapper.SetChecked(DPWrapper.Timeline.GetLinkToggle(1), linkOtherSource);
                // Link выбирает B: вернуть выбор A перед повтором той же физической клавиши.
                DPWrapper.Multiview.SelectSource(0);
                Assert.IsFalse(DPWrapper.IsChecked(DPWrapper.Timeline.GetLinkToggle(0)), "A must remain Independent");
                Assert.AreEqual(linkOtherSource, DPWrapper.IsChecked(DPWrapper.Timeline.GetLinkToggle(1)), "Unexpected Link state of B");
                Assert.AreEqual(0, DPWrapper.Multiview.SelectedSourceIndex, "A must be selected before the arrow key");
                string variant = linkOtherSource ? "with-linked-B" : "no-linked-sources";
                double before = ReadPosition(DPWrapper.Multiview.GetSourcePosition(0));
                double beforeOther = ReadPosition(DPWrapper.Multiview.GetSourcePosition(1));
                double expected = before + direction * frameSeconds;
                SavePlaybackPreview($"DT522-{keyName}-{variant}-before.png");
                // Раздельные нажатия: не включать ускоренный keyboard jog и не попадать в его idle-паузу.
                Thread.Sleep(500);
                DPWrapper.Transport.PressKey(arrow);
                // Ждём одну точную позицию; playback-хелпер WaitForPositionChange требует нескольких изменений.
                try
                {
                    WaitUntil(() => Math.Abs(ReadPosition(DPWrapper.Multiview.GetSourcePosition(0)) - expected) <= tolerance,
                        () => $"{keyName} ({variant}): expected A {expected:0.000} s, actual {DPWrapper.Multiview.GetSourcePosition(0)}", 5000);
                }
                catch (TimeoutException ex)
                {
                    // Даже при воспроизведении бага выполнить контроль с Linked B.
                    problems.Add(ex.Message);
                }
                DPPositionSamples result = ObservePlaybackPositions();
                double other = ReadPosition(DPWrapper.Multiview.GetSourcePosition(1));
                SavePlaybackPreview($"DT522-{keyName}-{variant}-after.png");
                observations.Add($"{keyName} ({variant}): A before {before:0.000}, expected {expected:0.000}; {result}; B {beforeOther:0.000} -> {other:0.000}");
                if (result.Source.Any(position => Math.Abs(position - expected) > tolerance))
                    problems.Add($"{keyName} ({variant}) did not hold A at the next 25 fps frame {expected:0.000} s. {result}");
                if (Math.Abs(other - beforeOther) > tolerance)
                    problems.Add($"{keyName} ({variant}) moved the other source B: {beforeOther:0.000} -> {other:0.000} s");
            }
            File.WriteAllLines(Path.Combine(DPTestBase.ArtifactsDirectory, $"DT522-{keyName}-positions.txt"), observations);
            Console.WriteLine("DT-522: " + string.Join(Environment.NewLine, observations));
            Assert.AreEqual(0, problems.Count, "DT-522: " + string.Join("; ", problems));
        }

        /// <summary>
        /// DT-523: клавиатурный Step выбранного Independent не прокручивает Timeline к постороннему master.
        /// При Follow off и видимом A локальный и клавиатурный шаги сохраняют область просмотра.
        /// </summary>
        [Timeout(180000)]
        [DataTestMethod]
        [TestCategory("DT523")]
        [DataRow(-1, DisplayName = "DT523: Independent Left keeps timeline view")]
        [DataRow(1, DisplayName = "DT523: Independent Right keeps timeline view")]
        public void IndependentKeyboardStepKeepsTimelineView_DT523(int direction)
        {
            const double frameSeconds = 1.0 / 25;
            const double tolerance = 0.002;
            var arrow = direction < 0 ? FlaUI.Core.WindowsAPI.VirtualKeyShort.LEFT : FlaUI.Core.WindowsAPI.VirtualKeyShort.RIGHT;
            string keyName = direction < 0 ? "Left" : "Right";

            DPTestBase.InitializeApplication();
            DPTestBase.AddVideo(QaVideo("QA_A_25fps_60s.mov"), videoPath);
            Assert.AreEqual(2, DPWrapper.Multiview.SourceCount, "The scenario requires exactly A and B");
            Assert.AreEqual(60, DPWrapper.Timeline.GetLaneState(0).Duration, tolerance, "A must be the 60-second, 25 fps fixture");
            Assert.AreEqual(90, DPWrapper.Timeline.GetLaneState(1).Duration, tolerance, "B must be the 90-second fixture");
            if (!DPWrapper.Timeline.SyncMode.Contains("off", StringComparison.OrdinalIgnoreCase))
                DPWrapper.Timeline.ToggleSyncMode();
            WaitUntil(() => DPWrapper.Timeline.SyncMode.Contains("off", StringComparison.OrdinalIgnoreCase), "Align: off was not enabled");
            DPWrapper.SetChecked(DPWrapper.Timeline.GetLinkToggle(0), true);
            DPWrapper.SetChecked(DPWrapper.Timeline.GetLinkToggle(1), true);
            DPWrapper.Multiview.SelectSource(0);
            SeekLinkedPosition(50);
            DPWrapper.SetChecked(DPWrapper.Timeline.GetLinkToggle(0), false);
            double independentPosition = ReadPosition(DPWrapper.Multiview.GetSourcePosition(0));
            DPWrapper.Multiview.SelectSource(1);
            DPWrapper.Transport.PressKey(FlaUI.Core.WindowsAPI.VirtualKeyShort.HOME);
            WaitUntil(() => Math.Abs(ReadPosition(DPWrapper.Transport.MasterPosition)) <= tolerance &&
                Math.Abs(ReadPosition(DPWrapper.Multiview.GetSourcePosition(1))) <= tolerance,
                "Home did not return Linked B and master to 0");
            DPWrapper.Multiview.SelectSource(0);

            for (int attempt = 0; attempt < 3 && !DPWrapper.Timeline.FollowMode.Contains("off", StringComparison.OrdinalIgnoreCase); attempt++)
            {
                string previous = DPWrapper.Timeline.FollowMode;
                DPWrapper.Timeline.CycleFollowMode();
                WaitUntil(() => DPWrapper.Timeline.FollowMode != previous, "Follow mode did not change");
            }
            Assert.IsTrue(DPWrapper.Timeline.FollowMode.Contains("off", StringComparison.OrdinalIgnoreCase), "The scenario requires Follow off");
            DPWrapper.Timeline.ZoomFit();
            WaitUntil(() => Math.Abs(DPWrapper.Timeline.GetView().ViewSeconds - 90) <= tolerance, "Fit did not show the whole 90-second timeline");
            for (int attempt = 0; attempt < 8 && DPWrapper.Timeline.GetView().ViewSeconds > 45 + tolerance; attempt++)
            {
                double previous = DPWrapper.Timeline.GetView().ViewSeconds;
                DPWrapper.Timeline.ZoomIn();
                WaitUntil(() => DPWrapper.Timeline.GetView().ViewSeconds < previous, "Zoom in did not narrow the timeline view");
            }

            // Shift+wheel перемещает только вид. Геометрия берётся из UIA, без фиксированных экранных координат.
            Window main = DPWrapper.GetMainWindow()?.AsWindow() ?? throw new InvalidOperationException("Direct Play has no main window");
            main.SetForeground();
            Rectangle ruler = DPWrapper.Require("timelineRuler").BoundingRectangle;
            Assert.IsTrue(ruler.Width > 0 && ruler.Height > 0, "The timeline ruler must be visible");
            Mouse.Position = new Point(ruler.Left + ruler.Width / 2, ruler.Top + ruler.Height / 2);
            using (Keyboard.Pressing(FlaUI.Core.WindowsAPI.VirtualKeyShort.SHIFT))
            {
                Mouse.Scroll(-1);
                Thread.Sleep(200);
            }
            WaitUntil(() =>
            {
                var view = DPWrapper.Timeline.GetView();
                return view.ViewStart > 1 && independentPosition > view.ViewStart + 1 &&
                    independentPosition < view.ViewStart + view.ViewSeconds - 1;
            }, () => $"The zoomed view must contain A around {independentPosition:0.000} s with margin, while master 0 is outside: {DPWrapper.Timeline.GetView()}");
            Assert.AreEqual(independentPosition, ReadPosition(DPWrapper.Multiview.GetSourcePosition(0)), tolerance,
                "Panning or seeking Linked B must not change Independent A");
            Assert.IsFalse(DPWrapper.IsChecked(DPWrapper.Timeline.GetLinkToggle(0)), "A must remain Independent");
            Assert.IsTrue(DPWrapper.IsChecked(DPWrapper.Timeline.GetLinkToggle(1)), "B must stay Linked so keyboard Step is available independently of DT522");
            Assert.AreEqual(0, DPWrapper.Multiview.SelectedSourceIndex, "A must be selected");

            // Положительный контроль: локальный Step меняет A на один кадр и сохраняет выбранную область.
            var beforeLocal = DPWrapper.Timeline.GetView();
            double expectedLocal = independentPosition + direction * frameSeconds;
            SaveUiCapture($"DT523-{keyName}-before-local-step.png", main);
            if (direction < 0)
                DPWrapper.Multiview.StepSourceBackward(0);
            else
                DPWrapper.Multiview.StepSourceForward(0);
            WaitUntil(() => Math.Abs(ReadPosition(DPWrapper.Multiview.GetSourcePosition(0)) - expectedLocal) <= tolerance,
                () => $"Local {keyName} did not step A to {expectedLocal:0.000} s");
            var beforeKey = DPWrapper.Timeline.GetView();
            Assert.AreEqual(beforeLocal.ViewStart, beforeKey.ViewStart, tolerance, "The local Step control unexpectedly scrolled the view");
            Assert.AreEqual(beforeLocal.ViewSeconds, beforeKey.ViewSeconds, tolerance, "The local Step control unexpectedly changed the zoom");
            Assert.AreEqual(0, ReadPosition(DPWrapper.Multiview.GetSourcePosition(1)), tolerance, "Local Step must leave B at 0");

            double before = ReadPosition(DPWrapper.Multiview.GetSourcePosition(0));
            double expected = before + direction * frameSeconds;
            Assert.IsTrue(expected > beforeKey.ViewStart + 1 && expected < beforeKey.ViewStart + beforeKey.ViewSeconds - 1,
                "The next frame must be well inside the current view, so no automatic reveal is needed");
            SaveUiCapture($"DT523-{keyName}-before-keyboard-step.png", main);
            Thread.Sleep(500); // Одиночный кадр, без ускоренного jog и его idle-паузы.
            DPWrapper.Transport.PressKey(arrow);
            WaitUntil(() => Math.Abs(ReadPosition(DPWrapper.Multiview.GetSourcePosition(0)) - expected) <= tolerance,
                () => $"Keyboard {keyName} did not step Independent A to {expected:0.000} s; actual {DPWrapper.Multiview.GetSourcePosition(0)}", 5000);
            DPPositionSamples result = ObservePlaybackPositions();
            var afterKey = DPWrapper.Timeline.GetView();
            double other = ReadPosition(DPWrapper.Multiview.GetSourcePosition(1));
            SaveUiCapture($"DT523-{keyName}-after-keyboard-step.png", main);
            string[] observations =
            {
                $"Local {keyName}: A {independentPosition:0.000} -> {expectedLocal:0.000}; view {beforeLocal} -> {beforeKey}",
                $"Keyboard {keyName}: A {before:0.000} -> expected {expected:0.000}; {result}; B {other:0.000}",
                $"View before keyboard Step: {beforeKey.ViewStart:0.000}..{beforeKey.ViewStart + beforeKey.ViewSeconds:0.000} s ({beforeKey.ViewSeconds:0.000} s wide)",
                $"View after keyboard Step: {afterKey.ViewStart:0.000}..{afterKey.ViewStart + afterKey.ViewSeconds:0.000} s ({afterKey.ViewSeconds:0.000} s wide)"
            };
            File.WriteAllLines(Path.Combine(DPTestBase.ArtifactsDirectory, $"DT523-{keyName}-positions-and-view.txt"), observations);
            Console.WriteLine("DT-523: " + string.Join(Environment.NewLine, observations));

            var problems = new List<string>();
            if (Math.Abs(afterKey.ViewStart - beforeKey.ViewStart) > tolerance || Math.Abs(afterKey.ViewSeconds - beforeKey.ViewSeconds) > tolerance)
                problems.Add($"Keyboard {keyName} changed the view from {beforeKey.ViewStart:0.000}..{beforeKey.ViewStart + beforeKey.ViewSeconds:0.000} " +
                    $"to {afterKey.ViewStart:0.000}..{afterKey.ViewStart + afterKey.ViewSeconds:0.000} s while master stayed at 0");
            if (result.Source.Any(position => Math.Abs(position - expected) > tolerance))
                problems.Add($"Independent A did not stay at the expected next frame {expected:0.000} s: {result}");
            if (Math.Abs(other) > tolerance || result.Master.Any(position => Math.Abs(position) > tolerance))
                problems.Add($"Keyboard Step moved Linked B or master away from 0: B {other:0.000}; {result}");
            Assert.AreEqual(0, problems.Count, "DT-523: " + string.Join("; ", problems));
        }

        /// <summary>
        /// DT-524: после естественной остановки Independent на границе файла индикатор shuttle показывает STOP.
        /// Проверяются L до конца и J до начала без команды K/Pause/Stop перед проверкой индикатора.
        /// </summary>
        [Timeout(180000)]
        [DataTestMethod]
        [TestCategory("DT524")]
        [DataRow(false, DisplayName = "DT524: Independent forward shuttle stops at EOF")]
        [DataRow(true, DisplayName = "DT524: Independent reverse shuttle stops at zero")]
        public void IndependentShuttleIndicatorStopsAtFileBoundary_DT524(bool reverse)
        {
            const double frameSeconds = 1.0 / 25;
            const double tolerance = 0.002;
            string variant = reverse ? "reverse" : "forward";
            string directionLabel = reverse ? "◀" : "▶";
            int direction = reverse ? -1 : 1;

            DPTestBase.InitializeApplication();
            DPTestBase.AddVideo(QaVideo("QA_A_25fps_60s.mov"), videoPath);
            Assert.AreEqual(2, DPWrapper.Multiview.SourceCount, "The scenario requires exactly A and B");
            double duration = DPWrapper.Timeline.GetLaneState(0).Duration;
            Assert.AreEqual(60, duration, tolerance, "A must be the 60-second, 25 fps fixture");
            Assert.AreEqual(90, DPWrapper.Timeline.GetLaneState(1).Duration, tolerance, "B must be the 90-second fixture");
            if (!DPWrapper.Timeline.SyncMode.Contains("off", StringComparison.OrdinalIgnoreCase))
                DPWrapper.Timeline.ToggleSyncMode();
            WaitUntil(() => DPWrapper.Timeline.SyncMode.Contains("off", StringComparison.OrdinalIgnoreCase), "Align: off was not enabled");
            DPWrapper.SetChecked(DPWrapper.Timeline.GetLinkToggle(0), true);
            DPWrapper.SetChecked(DPWrapper.Timeline.GetLinkToggle(1), true);
            DPWrapper.Multiview.SelectSource(0);
            SeekLinkedPosition(reverse ? 10 : duration - 10);

            // Подготовить A до Unlink, затем вернуть только Linked B/master в 0.
            // Запас в десять секунд позволяет проверить движение до естественной остановки.
            DPWrapper.SetChecked(DPWrapper.Timeline.GetLinkToggle(0), false);
            double start = ReadPosition(DPWrapper.Multiview.GetSourcePosition(0));
            DPWrapper.Multiview.SelectSource(1);
            DPWrapper.Transport.PressKey(FlaUI.Core.WindowsAPI.VirtualKeyShort.HOME);
            WaitUntil(() => Math.Abs(ReadPosition(DPWrapper.Transport.MasterPosition)) <= tolerance &&
                Math.Abs(ReadPosition(DPWrapper.Multiview.GetSourcePosition(1))) <= tolerance,
                "Linked B and master were not reset to 0");
            DPWrapper.Multiview.SelectSource(0);
            DPPositionSamples prepared = ObservePlaybackPositions();
            Assert.IsTrue(prepared.Source.All(position => Math.Abs(position - start) <= tolerance) &&
                prepared.Master.All(position => Math.Abs(position) <= tolerance),
                $"A must be paused at its prepared position while master stays at 0: {prepared}");
            Assert.AreEqual(0, DPWrapper.Multiview.SelectedSourceIndex, "Independent A must be selected before J/L");
            Assert.IsFalse(DPWrapper.IsChecked(DPWrapper.Timeline.GetLinkToggle(0)), "A must be Independent");
            Assert.IsTrue(DPWrapper.IsChecked(DPWrapper.Timeline.GetLinkToggle(1)), "B must stay Linked");
            Assert.AreEqual("STOP", DPWrapper.Transport.ShuttleState.Trim(), "Shuttle must be stopped before the scenario");
            var main = DPWrapper.GetMainWindow() ?? throw new InvalidOperationException("Direct Play has no main window");
            SaveUiCapture($"DT524-{variant}-before-shuttle.png", main);

            DPWrapper.Transport.PressKey(reverse ? FlaUI.Core.WindowsAPI.VirtualKeyShort.KEY_J : FlaUI.Core.WindowsAPI.VirtualKeyShort.KEY_L);
            WaitUntil(() => DPWrapper.Transport.ShuttleState.Contains(directionLabel) && DPWrapper.Transport.ShuttleState.Contains("1x"),
                () => $"J/L did not start {variant} 1x shuttle (wheel '{DPWrapper.Transport.ShuttleState}')");
            DPPositionSamples moving = ObservePlaybackPositions();
            Console.WriteLine($"DT-524 {variant} before boundary: start {start:0.000}; {moving}; wheel '{DPWrapper.Transport.ShuttleState}'");
            Assert.IsTrue(direction * (moving.Source[^1] - moving.Source[0]) >= 0.5 &&
                moving.Source.All(position => position > 1 && position < duration - 1),
                $"Independent A must actually move {variant} before reaching its own boundary: {moving}");
            Assert.IsTrue(moving.Master.All(position => Math.Abs(position) <= tolerance) &&
                Math.Abs(ReadPosition(DPWrapper.Multiview.GetSourcePosition(1))) <= tolerance,
                $"Independent shuttle must leave Linked B and master at 0: {moving}");
            SaveUiCapture($"DT524-{variant}-moving.png", main);

            // Сначала дождаться самой границы, а не STOP: именно индикатор является предметом регрессии.
            // Последний кадр Independent может обозначаться как 59.960 или 60.000 с.
            double minimum = reverse ? 0 : duration - frameSeconds;
            double maximum = reverse ? 0 : duration;
            WaitUntil(() =>
            {
                double position = ReadPosition(DPWrapper.Multiview.GetSourcePosition(0));
                return position >= minimum - tolerance && position <= maximum + tolerance;
            }, () => $"Independent A did not reach its {variant} boundary: {DPWrapper.Multiview.GetSourcePosition(0)}; " +
                $"wheel '{DPWrapper.Transport.ShuttleState}'", 25000);
            SaveUiCapture($"DT524-{variant}-at-boundary.png", main);

            // Дать UI обработать автоматическую остановку; не посылать транспортных команд.
            var stopWait = Stopwatch.StartNew();
            while (stopWait.ElapsedMilliseconds < 5000 && DPWrapper.Transport.ShuttleState.Trim() != "STOP")
                Thread.Sleep(100);
            Thread.Sleep(300); // Дождаться обновления счётчиков после изменения индикатора.
            var stopped = new List<(double Source, double Other, double Master, string Wheel)>();
            for (int sample = 0; sample < 5; sample++)
            {
                if (sample > 0) Thread.Sleep(250);
                stopped.Add((ReadPosition(DPWrapper.Multiview.GetSourcePosition(0)),
                    ReadPosition(DPWrapper.Multiview.GetSourcePosition(1)), ReadPosition(DPWrapper.Transport.MasterPosition),
                    DPWrapper.Transport.ShuttleState.Trim()));
            }
            SaveUiCapture($"DT524-{variant}-after-automatic-stop.png", main);
            string[] observations = new[] { $"Prepared: {prepared}", $"Moving {variant}: {moving}" }
                .Concat(stopped.Select((sample, index) => $"After boundary #{index + 1}: A {sample.Source:0.000}, " +
                    $"B {sample.Other:0.000}, master {sample.Master:0.000}; wheel '{sample.Wheel}'")).ToArray();
            File.WriteAllLines(Path.Combine(DPTestBase.ArtifactsDirectory, $"DT524-{variant}-positions-and-wheel.txt"), observations);
            Console.WriteLine("DT-524: " + string.Join(Environment.NewLine, observations));

            var problems = new List<string>();
            if (stopped.Any(sample => sample.Source < minimum - tolerance || sample.Source > maximum + tolerance) ||
                stopped.Max(sample => sample.Source) - stopped.Min(sample => sample.Source) > tolerance)
                problems.Add("Independent A did not hold its boundary position after automatic stop");
            if (stopped.Any(sample => sample.Wheel != "STOP"))
                problems.Add("The source stopped, but the shuttle indicator did not stay at STOP: " +
                    string.Join(", ", stopped.Select(sample => $"'{sample.Wheel}'")));
            if (stopped.Any(sample => Math.Abs(sample.Other) > tolerance || Math.Abs(sample.Master) > tolerance))
                problems.Add("Independent shuttle moved Linked B or master away from 0");
            if (DPWrapper.IsChecked(DPWrapper.Timeline.GetLinkToggle(0)) || !DPWrapper.IsChecked(DPWrapper.Timeline.GetLinkToggle(1)))
                problems.Add("The scenario must keep A Independent and B Linked");
            Assert.AreEqual(0, problems.Count, $"DT-524 ({variant}): " + string.Join("; ", problems));
        }

        /// <summary>
        /// DT-525: первый кадр Re-encode совпадает с кадром исходника, показанным при Mark in после клика мышью.
        /// Начало определяется по изображению и зашитому счётчику, а не по длительности или timecode MP4.
        /// </summary>
        [Timeout(300000)]
        [TestMethod]
        [TestCategory("DT525")]
        public void ReencodedCutStartsWithFrameShownAtMouseMarkIn_DT525()
        {
            const double frameSeconds = 1.0 / 25;
            const double tolerance = 0.002;
            string source = QaVideo("QA_A_25fps_60s.mov");
            DPTestBase.InitializeApplication();
            DPTestBase.AddVideo(source, videoPath);
            Assert.AreEqual(2, DPWrapper.Multiview.SourceCount, "The scenario requires A and B, as in the manual reproduction");
            Assert.AreEqual(60, DPWrapper.Timeline.GetLaneState(0).Duration, tolerance, "A must be the 60-second, 25 fps fixture");
            if (!DPWrapper.Timeline.SyncMode.Contains("off", StringComparison.OrdinalIgnoreCase))
                DPWrapper.Timeline.ToggleSyncMode();
            WaitUntil(() => DPWrapper.Timeline.SyncMode.Contains("off", StringComparison.OrdinalIgnoreCase), "Align: off was not enabled");
            DPWrapper.Multiview.SelectSource(0);
            SeekLinkedPosition(10);

            // Увеличение даёт точность клика лучше половины кадра и убирает зависимость от разрешения экрана.
            for (int attempt = 0; attempt < 8 && DPWrapper.Timeline.GetView().ViewSeconds > 5; attempt++)
            {
                double previous = DPWrapper.Timeline.GetView().ViewSeconds;
                DPWrapper.Timeline.ZoomIn();
                WaitUntil(() => DPWrapper.Timeline.GetView().ViewSeconds < previous, "Zoom in did not narrow the view");
            }
            DPWrapper.SetChecked(DPWrapper.Timeline.GetLinkToggle(0), false);
            var view = DPWrapper.Timeline.GetView();
            Rectangle lane = DPWrapper.Timeline.GetLane(0).BoundingRectangle;
            Assert.IsTrue(lane.Width > 2 && lane.Height > 2 && view.ViewSeconds / lane.Width < 0.01,
                "The source lane must be visible with sufficient mouse precision");
            int mouseX = (int)Math.Round((10.664 - view.ViewStart) / view.ViewSeconds * lane.Width);
            Assert.IsTrue(mouseX > 0 && mouseX < lane.Width, "The mouse seek must be inside the visible source lane");
            double requested = view.ViewStart + mouseX * view.ViewSeconds / lane.Width;
            var main = DPWrapper.GetMainWindow()?.AsWindow() ?? throw new InvalidOperationException("Direct Play has no main window");
            main.SetForeground();
            Mouse.Position = new Point(lane.Left + mouseX, lane.Top + lane.Height / 2);
            Mouse.Click();
            WaitUntil(() => Math.Abs(ReadPosition(DPWrapper.Multiview.GetSourcePosition(0)) - requested) <= frameSeconds + tolerance,
                () => $"Mouse seek did not reach {requested:0.000} s: {DPWrapper.Multiview.GetSourcePosition(0)}");
            Thread.Sleep(300); // Position и асинхронное изображение превью обновляются отдельно.
            Assert.IsTrue(WaitForColorBarsPreview(), "The clicked source has no decoded QA video in its preview");
            double selected = ReadPosition(DPWrapper.Multiview.GetSourcePosition(0));
            DPWrapper.CutInspector.MarkIn();
            WaitUntil(() => Math.Abs(ReadPosition(DPWrapper.CutInspector.MarkInText) - selected) <= frameSeconds + tolerance,
                "Mark in did not update to the selected frame");
            double markIn = ReadPosition(DPWrapper.CutInspector.MarkInText);
            SaveUiCapture("DT525-mouse-MarkIn.png", main);
            using Bitmap expected = CaptureQaFrameCounter(0);
            expected.Save(Path.Combine(DPTestBase.ArtifactsDirectory, "DT525-IN-counter.png"));

            double beforeStep = ReadPosition(DPWrapper.Multiview.GetSourcePosition(0));
            DPWrapper.Multiview.StepSourceForward(0);
            WaitUntil(() => Math.Abs(ReadPosition(DPWrapper.Multiview.GetSourcePosition(0)) - beforeStep - frameSeconds) <= tolerance,
                "Local Step did not move the source by one frame");
            Thread.Sleep(300);
            using Bitmap nextFrame = CaptureQaFrameCounter(0);
            nextFrame.Save(Path.Combine(DPTestBase.ArtifactsDirectory, "DT525-next-counter.png"));
            double separation = QaFrameCounterDifference(expected, nextFrame);
            Assert.IsTrue(separation >= 0.02, "The IN frame and the next frame must be visibly different");
            DPWrapper.CutInspector.MarkOut();
            WaitUntil(() => TimecodeValue.TryParse(DPWrapper.CutInspector.MarkOutText, out double position) &&
                Math.Abs(position - ReadPosition(DPWrapper.Multiview.GetSourcePosition(0))) <= tolerance,
                "Mark out did not update to the stepped position");
            double markOut = ReadPosition(DPWrapper.CutInspector.MarkOutText);
            Assert.IsTrue(markOut > markIn && markOut - markIn < 3 * frameSeconds,
                $"The scenario requires a short cut around IN, not the whole source: {markIn:0.000}..{markOut:0.000}");
            DPWrapper.CutInspector.AddSelectedCut();
            DPWrapper.ExportList.Show();
            WaitUntil(() => DPWrapper.ExportList.JobCount == 1, "The selected cut was not added to the Export List");
            DPWrapper.SetChecked(DPWrapper.ExportList.GetJobCheckBox(0), true);
            DPWrapper.SetChecked(DPWrapper.ExportList.GetReencodeCheckBox(0), true);
            var container = DPWrapper.Require("cbReencodeContainer").AsComboBox();
            Assert.IsNotNull(container.Select("mp4"), "MP4 was not available for Re-encode");
            WaitUntil(() => container.SelectedItem?.Name == "mp4", "MP4 was not selected");
            string destination = DPWrapper.GetText("txtExportDestination");
            Assert.IsFalse(string.IsNullOrWhiteSpace(destination), "The export destination was not set");
            const string pattern = "QA_A_25fps_60s_selected_reencoded_cut_*.mp4";
            var before = SnapshotFiles(destination, pattern);
            DPWrapper.ExportList.ExportSelectedJobs();
            DPWrapper.ExportList.WaitForDone(0, 180000);
            string[] created = FindNewFiles(destination, pattern, before);
            Assert.AreEqual(1, created.Length, "The job must create exactly one new MP4 for A");
            SaveExportArtifact(created[0]);
            SaveUiCapture("DT525-export-Done.png", main);
            // Открыть готовый файл обычным UI. Замена B сохраняет две карточки и размер превью.
            DPWrapper.MainMenu.ShowPane(DPWrapper.Pane.Multiview);
            DPWrapper.MainMenu.ShowPane(DPWrapper.Pane.Timeline);
            DPWrapper.Multiview.RemoveSource(1);
            WaitUntil(() => DPWrapper.Multiview.SourceCount == 1, "B was not unloaded from Multiview");
            DPTestBase.AddVideo(created[0]);
            DPWrapper.Multiview.SelectSource(1);
            DPWrapper.SetChecked(DPWrapper.Timeline.GetLinkToggle(1), false);
            DPWrapper.Transport.PressKey(FlaUI.Core.WindowsAPI.VirtualKeyShort.HOME);
            WaitUntil(() => Math.Abs(ReadPosition(DPWrapper.Multiview.GetSourcePosition(1))) <= tolerance,
                "The exported cut did not seek to its first frame");
            Assert.IsTrue(WaitForColorBarsPreview(1), "The exported cut has no visible QA frame");
            using Bitmap firstCapture = CaptureQaFrameCounter(1);
            Thread.Sleep(300);
            using Bitmap exported = CaptureQaFrameCounter(1);
            Assert.IsTrue(QaFrameCounterDifference(firstCapture, exported) < 0.01, "The first-frame preview has not settled");
            exported.Save(Path.Combine(DPTestBase.ArtifactsDirectory, "DT525-export-first-counter.png"));
            SaveUiCapture("DT525-export-opened-at-start.png", main);
            double expectedDifference = QaFrameCounterDifference(exported, expected);
            double nextDifference = QaFrameCounterDifference(exported, nextFrame);
            string details = $"Mouse {requested:0.000000} s; UI {selected:0.000} s; IN {markIn:0.000}, OUT {markOut:0.000}; " +
                $"reference separation {separation:0.000000}; " +
                $"first exported counter vs IN {expectedDifference:0.000000}, vs next frame {nextDifference:0.000000}";
            File.WriteAllText(Path.Combine(DPTestBase.ArtifactsDirectory, "DT525-first-frame-comparison.txt"), details + Environment.NewLine + created[0]);
            Console.WriteLine("DT-525: " + details);

            Assert.IsTrue(expectedDifference < separation * 0.5 && nextDifference - expectedDifference > separation * 0.2,
                "DT-525: Re-encode skipped the frame shown at mouse Mark in. " + details);
        }

        /// <summary>
        /// DT-513: после выгрузки единственного играющего источника первый локальный Play нового видео из Archive
        /// запускает его с нуля, и master совпадает с ним.
        /// </summary>
        [Timeout(300000)]
        [TestMethod]
        public void FirstLocalPlayAfterUnloadingPlayingSource_DT513()
        {
            DPTestBase.InitializeApplication();
            LoadLinkedVideo();
            SeekNear(40);
            Assert.IsTrue(PlayAndWaitForMovement(), "Central Play did not start source B");

            // Выгрузить B во время Play: мультивью пустой
            DPWrapper.Multiview.RemoveSource(0);
            WaitUntil(() => DPWrapper.Multiview.SourceCount == 0, "The multiview did not become empty");
            Thread.Sleep(1000);
            Console.WriteLine($"DT-513: empty multiview, master {DPWrapper.Transport.MasterPosition}");

            // C из Archive, Load selected
            OpenArchiveWithTestFiles();
            DPWrapper.Archive.SelectResult("QA_C_2997fps_20s.mov");
            DPWrapper.Archive.LoadSelected();
            // Карточки мультивью есть в UIA, только когда вкладка Multiview впереди
            DPWrapper.MainMenu.ShowPane(DPWrapper.Pane.Multiview);
            Assert.IsTrue(DPWrapper.Multiview.WaitForSources(1), "Load selected did not open C");
            DPTestBase.WaitForVideoLoad();
            Assert.AreEqual(0, ReadPosition(DPWrapper.Multiview.GetSourcePosition(0)), 0.002, "C must open at 0");

            // Локальный Play C без Stop и без перемещения playhead
            DPWrapper.Multiview.PlaySource(0);
            Thread.Sleep(3000);
            double source = ReadPosition(DPWrapper.Multiview.GetSourcePosition(0));
            double master = ReadPosition(DPWrapper.Transport.MasterPosition);
            Thread.Sleep(1000);
            double sourceLater = ReadPosition(DPWrapper.Multiview.GetSourcePosition(0));
            string status = DPWrapper.GetText("txtStatus");
            Console.WriteLine($"DT-513: C {source:0.000} -> {sourceLater:0.000} s, master {master:0.000} s, status '{status}'");

            var problems = new List<string>();
            if (!(sourceLater > source + 0.5 && source > 1.5))
                problems.Add($"C does not keep playing ({source:0.000} -> {sourceLater:0.000} s)");
            if (Math.Abs(master - source) > 0.5)
                problems.Add($"the master {master:0.000} s does not match C {source:0.000} s");
            Assert.AreEqual(0, problems.Count, "First local Play of C: " + string.Join("; ", problems));
        }

        /// <summary>
        /// DT-514: клик по увеличенному превью A выбирает A, даже если перед этим была выбрана дорожка B;
        /// Mark in затем ставит IN у A.
        /// </summary>
        [Timeout(180000)]
        [TestMethod]
        public void ClickOnEnlargedPreviewSelectsSource_DT514()
        {
            DPTestBase.InitializeApplication();
            DPTestBase.AddVideo(QaVideo("QA_A_25fps_60s.mov"), videoPath);
            DPWrapper.Multiview.SelectSource(0);
            SeekNear(10);

            // Увеличенное превью A, затем выбрать дорожку B
            DPWrapper.Multiview.FocusSource(0);
            StringAssert.Contains(DPWrapper.Multiview.FocusedSourceName, "QA_A", "The enlarged preview must show A");
            // Карточки скрыты увеличенным превью: выбрать B кнопкой с названием дорожки на Timeline
            DPWrapper.Invoke(DPWrapper.FindAllById("btnTrackSelect")[1]);
            WaitUntil(() => DPWrapper.CutInspector.SelectedSourceName.Contains("QA_B"),
                () => $"Cut inspector must show B after selecting its track ('{DPWrapper.CutInspector.SelectedSourceName}')");

            // Клик по картинке A, затем Mark in
            DPWrapper.Multiview.ClickFocusedPreview();
            string selected = DPWrapper.CutInspector.SelectedSourceName;
            DPWrapper.CutInspector.MarkIn();
            Thread.Sleep(500);
            string markIn = DPWrapper.CutInspector.MarkInText;
            string selectedPosition = DPWrapper.CutInspector.SelectedSourcePosition;

            // IN дорожки B не должен измениться
            DPWrapper.Invoke(DPWrapper.FindAllById("btnTrackSelect")[1]);
            WaitUntil(() => DPWrapper.CutInspector.SelectedSourceName.Contains("QA_B"), "Track B could not be selected to read its IN");
            string markInB = DPWrapper.CutInspector.MarkInText;
            Console.WriteLine($"DT-514: after the click Cut inspector shows '{selected}' at {selectedPosition}, IN {markIn}; IN of B {markInB}");

            var problems = new List<string>();
            if (!selected.Contains("QA_A"))
                problems.Add($"the click on the enlarged picture of A left '{selected}' selected");
            if (Math.Abs(ReadPosition(markIn) - ReadPosition(selectedPosition)) > 0.05 || ReadPosition(markIn) < 1)
                problems.Add($"Mark in set IN {markIn} instead of the position {selectedPosition}");
            if (ReadPosition(markInB) != 0)
                problems.Add($"Mark in changed IN of B to {markInB}");
            Assert.AreEqual(0, problems.Count, "Click on the enlarged preview of A, then Mark in: " + string.Join("; ", problems));
        }

        /// <summary>
        /// DT-515: файл из только что добавленного root (самый новый) показывается в Archive первым уже после первого сканирования.
        /// </summary>
        [Timeout(300000)]
        [TestMethod]
        public void NewRootRecordIsFirstInArchive_DT515()
        {
            string folder = temporaryFolder = Path.Combine(Path.GetTempPath(), "DirectPlay-tests", "DT515-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
            string fresh = Path.Combine(folder, "DT515-" + Guid.NewGuid().ToString("N")[..8] + ".mov");
            File.Copy(QaVideo("QA_D_50fps_20s.mov"), fresh);
            File.SetCreationTimeUtc(fresh, DateTime.UtcNow);

            DPTestBase.InitializeApplication();
            OpenArchiveWithTestFiles();
            int indexed = DPWrapper.Archive.ResultNames.Length;

            DPWrapper.Archive.AddRoot(folder);
            WaitUntil(() => DPWrapper.Archive.ResultNames.Length > indexed && DPWrapper.GetText("txtStatus").StartsWith("Archive search found"),
                () => $"The new root was not scanned ({DPWrapper.Archive.ResultNames.Length} cards, status '{DPWrapper.GetText("txtStatus")}')", 120000);
            string[] names = DPWrapper.Archive.ResultNames;
            Console.WriteLine($"DT-515: after the first scan [{string.Join(", ", names)}]");
            Assert.AreEqual(Path.GetFileName(fresh), names[0],
                $"The newest recording is card {Array.IndexOf(names, Path.GetFileName(fresh)) + 1} of {names.Length} instead of the first");
        }
        /// <summary>
        /// DT-516: при максимальном увеличении минимальные деления линейки идут через кадр выбранного источника:
        /// 0,020 с у видео 50 fps, а не 0,040 с.
        /// </summary>
        [Timeout(180000)]
        [TestMethod]
        public void RulerMinorDivisionsFollowFrameRate_DT516()
        {
            const double frameSeconds = 1.0 / 50;
            DPTestBase.InitializeApplication();
            LoadLinkedVideo(QaVideo("QA_D_50fps_20s.mov"));
            DPWrapper.Timeline.ZoomFit();
            Thread.Sleep(300);

            // Увеличить до максимума: пока вид сужается
            double previous = double.MaxValue;
            for (int i = 0; i < 20; i++)
            {
                double seconds = DPWrapper.Timeline.GetView().ViewSeconds;
                if (seconds >= previous - 1e-6) break;
                previous = seconds;
                DPWrapper.Timeline.ZoomIn();
                Thread.Sleep(250);
            }
            var view = DPWrapper.Timeline.GetView();
            Assert.IsTrue(view.ViewSeconds <= 1.5, $"The timeline did not zoom in to about 1 s ({view.ViewSeconds:0.###} s)");

            // Расстояние между мелкими делениями на снимке линейки
            AutomationElement ruler = DPWrapper.Require("timelineRuler");
            using Bitmap image = DPWrapper.CaptureElement(ruler);
            double scale = image.Height / 92.0;
            int row = (int)Math.Round((53 + 2) * scale);
            var columns = new List<int>();
            var brightness = Enumerable.Range(0, image.Width).Select(x => image.GetPixel(x, row).GetBrightness()).ToArray();
            double background = brightness.OrderBy(value => value).ElementAt(brightness.Length / 2);
            for (int x = 1; x < image.Width - 1; x++)
                if (Math.Abs(brightness[x] - background) > 0.06 && Math.Abs(brightness[x - 1] - background) <= 0.06)
                    columns.Add(x);
            var gaps = columns.Zip(columns.Skip(1), (left, right) => right - left).Where(gap => gap > 2).OrderBy(gap => gap).ToArray();
            Assert.IsTrue(gaps.Length >= 5, $"Too few divisions were found on the ruler ({columns.Count})");
            double gapPixels = gaps[gaps.Length / 2];
            double gapSeconds = gapPixels * view.ViewSeconds / image.Width;
            string path = Path.Combine(DPTestBase.ArtifactsDirectory, "DT516-ruler.png");
            image.Save(path);
            Console.WriteLine($"DT-516: view {view.ViewSeconds:0.###} s, {columns.Count} divisions, median gap {gapPixels} px = {gapSeconds:0.0000} s; capture {path}");
            Assert.AreEqual(frameSeconds, gapSeconds, frameSeconds / 4,
                $"The smallest ruler divisions are {gapSeconds:0.000} s apart instead of one 50 fps frame ({frameSeconds:0.000} s)");
        }

        /// <summary>
        /// DT-518 (10): двойной клик по записи в Archive загружает её в мультивью.
        /// </summary>
        [Timeout(240000)]
        [TestMethod]
        public void ArchiveDoubleClickLoadsRecording_DT518()
        {
            DPTestBase.InitializeApplication();
            OpenArchiveWithTestFiles();
            // Первая карточка: она точно в видимой части списка
            string name = DPWrapper.Archive.ResultNames[0];
            DPWrapper.Archive.DoubleClickResult(name);
            DPWrapper.MainMenu.ShowPane(DPWrapper.Pane.Multiview);
            Assert.IsTrue(DPWrapper.Multiview.WaitForSources(1, 15000), $"The double click did not load {name} into the multiview");
            CollectionAssert.Contains(DPWrapper.Multiview.SourceNames, name, "Another recording was loaded");
        }

        /// <summary>
        /// DT-518 (12): Clear в Cut inspector сбрасывает установленные IN и OUT выбранного источника.
        /// </summary>
        [Timeout(180000)]
        [TestMethod]
        public void ClearRemovesMarkInAndOut_DT518()
        {
            DPTestBase.InitializeApplication();
            LoadLinkedVideo();
            SeekNear(10);
            DPWrapper.CutInspector.MarkIn();
            SeekNear(20);
            DPWrapper.CutInspector.MarkOut();
            WaitUntil(() => ReadPosition(DPWrapper.CutInspector.MarkInText) > 5 && TimecodeValue.TryParse(DPWrapper.CutInspector.MarkOutText, out _),
                () => $"IN/OUT were not set (IN {DPWrapper.CutInspector.MarkInText}, OUT {DPWrapper.CutInspector.MarkOutText})");

            DPWrapper.CutInspector.ClearMarks();
            WaitUntil(() => ReadPosition(DPWrapper.CutInspector.MarkInText) == 0 && !TimecodeValue.TryParse(DPWrapper.CutInspector.MarkOutText, out _),
                () => $"Clear did not remove IN/OUT (IN {DPWrapper.CutInspector.MarkInText}, OUT {DPWrapper.CutInspector.MarkOutText})");
            double duration = ReadPosition(DPWrapper.CutInspector.CutDuration);
            Assert.AreEqual(DPWrapper.Timeline.GetLaneState(0).Duration, duration, 0.05, "After Clear the cut must be the whole file");
        }

        /// <summary>
        /// DT-527: в Export List задание одного источника не повторяет имя файла несколько раз.
        /// </summary>
        [Timeout(180000)]
        [TestMethod]
        public void ExportJobShowsSourceNameOnce_DT527()
        {
            DPTestBase.InitializeApplication();
            LoadLinkedVideo(QaVideo("QA_D_50fps_20s.mov"));
            DPWrapper.CutInspector.AddSelectedCut();
            DPWrapper.ExportList.Show();
            WaitUntil(() => DPWrapper.ExportList.JobCount == 1, "The selected cut was not added to the Export List");
            string[] texts = DPWrapper.ExportList.GetJobTexts(0);
            int repeats = texts.Count(text => text == "QA_D_50fps_20s.mov");
            Console.WriteLine($"DT-527: job texts [{string.Join(" | ", texts)}]");
            Assert.AreEqual(1, repeats, $"The file name is shown {repeats} times in one export job");
        }

        /// <summary>
        /// DT-528: поиск Archive без учёта регистра и для кириллицы: "тест_видео" находит "Тест_Видео".
        /// </summary>
        [Timeout(240000)]
        [TestMethod]
        public void ArchiveSearchIgnoresCyrillicCase_DT528()
        {
            string folder = temporaryFolder = Path.Combine(Path.GetTempPath(), "DirectPlay-tests", "DT528-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
            string name = "Тест_Видео_" + Guid.NewGuid().ToString("N")[..6] + ".mov";
            File.Copy(QaVideo("QA_D_50fps_20s.mov"), Path.Combine(folder, name));

            DPTestBase.InitializeApplication();
            OpenArchiveWithTestFiles(folder);
            var found = new Dictionary<string, string[]>();
            foreach (string query in new[] { "Тест_Видео", "тест_видео", "ТЕСТ_ВИДЕО" })
            {
                DPWrapper.SetText(DPWrapper.Archive.SearchBox, query);
                DPWrapper.Archive.Search();
                Thread.Sleep(2000);
                WaitUntil(() => DPWrapper.GetText("txtStatus").StartsWith("Archive search found"),
                    () => $"The search for '{query}' did not finish (status '{DPWrapper.GetText("txtStatus")}')", 60000);
                found[query] = DPWrapper.Archive.ResultNames;
                Console.WriteLine($"DT-528: '{query}' -> [{string.Join(", ", found[query])}]");
            }
            var missing = found.Where(pair => !pair.Value.Contains(name)).Select(pair => $"'{pair.Key}'").ToArray();
            Assert.AreEqual(0, missing.Length, $"Search for {string.Join(", ", missing)} does not find {name}");
        }

        /// <summary>DT-536: Done означает созданный файл; диапазон без кадров можно явно отклонить.</summary>
        [TestMethod, Timeout(240000)]
        [TestCategory("DT536")]
        public void ShortCutDoesNotFinishSuccessfullyWithoutFile_DT536()
        {
            DPTestBase.InitializeApplication();
            networkTestFolder = CreateNetworkTestFolder("DT536");
            string destination = Path.Combine(networkTestFolder, "exports");
            Directory.CreateDirectory(destination);
            LoadLinkedVideo(QaVideo("QA_A_25fps_60s.mov"));
            DPWrapper.Transport.PressKey(FlaUI.Core.WindowsAPI.VirtualKeyShort.HOME);
            DPWrapper.Timeline.ZoomFit();
            for (int zoom = 0; zoom < 10 && DPWrapper.Timeline.GetView().ViewSeconds > 1.001; zoom++)
            {
                double previous = DPWrapper.Timeline.GetView().ViewSeconds;
                DPWrapper.Timeline.ZoomIn();
                WaitUntil(() => DPWrapper.Timeline.GetView().ViewSeconds < previous, "Zoom in did not narrow the view.");
            }
            Assert.AreEqual(1, DPWrapper.Timeline.GetView().ViewSeconds, 0.001, "A one-second view is needed for the mouse marks.");

            // Далёкие исходные границы позволяют заметить пропущенный drag. Цель лежит между кадрами 0,200 и 0,240 с.
            DPWrapper.Timeline.ClickRuler(0.1);
            DPWrapper.Transport.SetIn();
            WaitUntil(() => ReadPosition(DPWrapper.CutInspector.MarkInText) is > 0.04 and < 0.15,
                "The initial IN was not set near 0.1 s.");
            double seedIn = ReadPosition(DPWrapper.CutInspector.MarkInText);
            DPWrapper.Timeline.ClickRuler(0.8);
            DPWrapper.Transport.SetOut();
            WaitUntil(() => TimecodeValue.TryParse(DPWrapper.CutInspector.MarkOutText, out double value) && value > 0.7 && value < 0.9,
                "The initial OUT was not set near 0.8 s.");
            double seedOut = ReadPosition(DPWrapper.CutInspector.MarkOutText);
            Assert.IsTrue(DPWrapper.Require("btnAddSelectedCut").IsEnabled, "A valid initial cut must be available before dragging.");
            DPWrapper.Timeline.DragRuler(seedIn, 0.212);
            DPWrapper.Timeline.DragRuler(seedOut, 0.229);
            double markIn = ReadPosition(DPWrapper.CutInspector.MarkInText);
            double markOut = ReadPosition(DPWrapper.CutInspector.MarkOutText);
            // Привязка к кадрам тоже допустимое исправление; старые seed-границы в этот допуск не попадают.
            double tolerance = 0.04 + 2 * DPWrapper.Timeline.GetView().ViewSeconds /
                DPWrapper.Require("timelineRuler").BoundingRectangle.Width + 0.001;
            Assert.AreEqual(0.212, markIn, tolerance, "IN was not dragged to the short range.");
            Assert.AreEqual(0.229, markOut, tolerance, "OUT was not dragged to the short range.");
            Console.WriteLine($"DT-536: IN {markIn:0.000}, OUT {markOut:0.000}, Cut duration {DPWrapper.CutInspector.CutDuration}.");
            SaveUiCapture("DT536-short-range.png", DPWrapper.GetMainWindow()!);

            if (!DPWrapper.Require("btnAddSelectedCut").IsEnabled)
            {
                Console.WriteLine("DT-536: adding this short range is disabled.");
                return;
            }
            DPWrapper.CutInspector.AddSelectedCut();
            string rejection = DPWrapper.OkForMessageWindow(1000);
            if (!string.IsNullOrEmpty(rejection))
            {
                Assert.IsTrue(IsRangeError(rejection), $"Unexpected error instead of a cut range validation: {rejection}");
                Assert.AreEqual(0, DPWrapper.ExportList.JobCount, "A rejected cut must not enter the export queue.");
                Console.WriteLine($"DT-536: range rejected: {rejection}");
                return;
            }
            DPWrapper.ExportList.Show();
            WaitUntil(() => DPWrapper.ExportList.JobCount == 1, "The selected cut did not enter the export queue.");
            DPWrapper.SetChecked(DPWrapper.ExportList.GetJobCheckBox(0), true);
            DPWrapper.SetChecked(DPWrapper.ExportList.GetReencodeCheckBox(0), false);
            DPWrapper.ExportList.SetDestination(destination);
            DPWrapper.ExportList.ExportSelectedJobs();
            WaitUntil(() => DPWrapper.ExportList.GetJobState(0).Status is "Done" or "Failed",
                () => $"The short export did not finish: {DPWrapper.ExportList.GetJobState(0)}.", 60000);
            var job = DPWrapper.ExportList.GetJobState(0);
            string[] files = Directory.GetFiles(destination);
            File.WriteAllText(Path.Combine(DPTestBase.ArtifactsDirectory, "DT536-export-result.txt"),
                $"Job: {job}{Environment.NewLine}Destination: {destination}{Environment.NewLine}Files: {string.Join(", ", files)}");
            SaveUiCapture("DT536-export-result.png", DPWrapper.GetMainWindow()!);
            if (job.Status == "Failed")
            {
                Assert.IsTrue(IsRangeError(job.Error), $"Export failed for a reason other than an empty cut: {job.Error}");
                return;
            }
            Assert.AreEqual(1, files.Length, $"DT-536: export is Done, but it did not create one output file in {destination}.");
            Assert.IsTrue(new FileInfo(files[0]).Length > 0, "DT-536: export is Done, but the output file is empty.");
            var media = ReadExportMediaInfo(files[0]);
            Assert.AreEqual(1, media.VideoStreams, "DT-536: export is Done, but the output has no video stream.");
            Assert.IsTrue(media.DurationMilliseconds > 0, "DT-536: export is Done, but the output has zero duration.");

            static bool IsRangeError(string message) => new[] { "range", "frame", "duration", "empty" }
                .Any(word => message.Contains(word, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>DT-537: повторное сканирование заменённого по прежнему пути файла обновляет его стартовый TC.</summary>
        [TestMethod, Timeout(360000)]
        [TestCategory("DT537")]
        public void ArchiveRefreshesTimecodeAfterReplacingFile_DT537()
        {
            DPTestBase.InitializeApplication();
            networkTestFolder = CreateNetworkTestFolder("DT537");
            string mediaFolder = Path.Combine(networkTestFolder, "media");
            string rescanFolder = Path.Combine(networkTestFolder, "rescan");
            Directory.CreateDirectory(mediaFolder);
            Directory.CreateDirectory(rescanFolder);
            string name = "DT537_Probe_" + Guid.NewGuid().ToString("N") + ".mov";
            string probe = Path.Combine(mediaFolder, name);
            File.Copy(QaVideo("QA_A_25fps_60s_TC00000100.mov"), probe);
            long originalSize = new FileInfo(probe).Length;

            DPWrapper.Archive.OpenSearch();
            DPWrapper.SetText(DPWrapper.Archive.SearchBox, name);
            DPWrapper.Archive.AddRoot(mediaFolder);
            WaitForArchiveResults(name);
            Assert.AreEqual("00:00:01:00", DPWrapper.Archive.Results.Single().Timecode, "The initial file was not indexed with its embedded timecode.");
            SaveUiCapture("DT537-before-replacement.png", DPWrapper.GetMainWindow()!);

            // В Multiview копию не открываем. Заменяем только собственный Probe, исходные QA-файлы не меняются.
            File.Copy(QaVideo("QA_B_25fps_90s_TC00000500.mov"), probe, true);
            long replacementSize = new FileInfo(probe).Length;
            Assert.AreNotEqual(originalSize, replacementSize, "The replacement fixture must have a different file size.");
            // Новый пустой root меняет ключ 60-секундного кэша. Запрос без совпадений исключает старый результат ожидания.
            DPWrapper.SetText(DPWrapper.Archive.SearchBox, "no_match_" + Guid.NewGuid().ToString("N"));
            DPWrapper.Archive.AddRoot(rescanFolder);
            WaitForArchiveResults();
            // Повторный поиск читает обновлённый индекс после завершения полного scan.
            DPWrapper.SetText(DPWrapper.Archive.SearchBox, name);
            DPWrapper.Archive.Search();
            WaitForArchiveResults(name);
            string actual = DPWrapper.Archive.Results.Single().Timecode;
            File.WriteAllText(Path.Combine(DPTestBase.ArtifactsDirectory, "DT537-timecodes.txt"),
                $"Probe: {probe}{Environment.NewLine}Size: {originalSize} -> {replacementSize}{Environment.NewLine}" +
                $"Before: 00:00:01:00; expected after replacement: 00:00:05:00; actual: {actual}");
            SaveUiCapture("DT537-after-replacement.png", DPWrapper.GetMainWindow()!);
            Assert.AreEqual("00:00:05:00", actual, "DT-537: Archive kept the old timecode after the file was replaced and fully rescanned.");
        }

        /// <summary>DT-538: после замены файла по прежнему пути Timeline показывает waveform нового содержимого.</summary>
        [TestMethod, Timeout(240000)]
        [TestCategory("DT538")]
        public void WaveformRefreshesAfterReplacingFile_DT538()
        {
            DPTestBase.InitializeApplication();
            networkTestFolder = CreateNetworkTestFolder("DT538");
            string original = QaVideo("QA_A_25fps_60s.mov");
            string replacement = QaVideo("QA_D_50fps_20s.mov");
            Assert.IsTrue(ReadExportMediaInfo(original).AudioStreams > 0, "The initial fixture must contain audio.");
            var replacementInfo = ReadExportMediaInfo(replacement);
            Assert.AreEqual(0, replacementInfo.AudioStreams, "The replacement fixture must have no audio track.");
            string probe = Path.Combine(networkTestFolder, "DT538_Probe.mov");
            string control = Path.Combine(networkTestFolder, "DT538_Control.mov");
            File.Copy(original, probe);

            LoadLinkedVideo(probe);
            DPWrapper.Timeline.ZoomFit();
            double before = 0;
            WaitUntil(() => (before = ReadWaveformCoverage(0, "DT538-before-replacement.png")) > 0.15,
                () => $"The initial audio waveform did not appear; coverage {before:P1}.", 60000);
            DPWrapper.Multiview.RemoveSource(0);
            WaitUntil(() => DPWrapper.Multiview.SourceCount == 0 && DPWrapper.Timeline.TrackCount == 0,
                "The original source was not unloaded.");

            ReplaceNetworkTestVideo(replacement, probe);
            File.Copy(probe, control); // Контроль получает те же байты, но новый путь без прежнего кэша.
            DPTestBase.AddVideo(probe, control); // Общий шаг включает 3 секунды на загрузку.
            DPWrapper.Timeline.ZoomFit();
            double duration = replacementInfo.DurationMilliseconds / 1000;
            WaitUntil(() => Math.Abs(DPWrapper.Timeline.GetLaneState(0).Duration - duration) < 0.05 &&
                Math.Abs(DPWrapper.Timeline.GetLaneState(1).Duration - duration) < 0.05,
                "The replaced source and its control did not load the new file duration.");
            double actual = WaitForStableWaveform(0, "DT538-replaced-waveform.png");
            double fresh = WaitForStableWaveform(1, "DT538-control-waveform.png");
            SaveUiCapture("DT538-replaced-and-control.png", DPWrapper.GetMainWindow()!);
            string details = $"Initial audio waveform: {before:P1}; replaced path: {actual:P1}; fresh identical copy: {fresh:P1}.";
            Console.WriteLine("DT-538: " + details);
            File.WriteAllText(Path.Combine(DPTestBase.ArtifactsDirectory, "DT538-waveform-comparison.txt"), details);
            Assert.IsTrue(fresh <= 0.02, "The no-audio control must have a flat waveform. " + details);
            Assert.IsTrue(actual <= 0.02, "DT-538: the replaced file still shows the previous audio waveform. " + details);
        }

        /// <summary>
        /// DT-533: Help / About показывает номер сборки (версию файла DirectPlay.exe) и лицензию.
        /// </summary>
        [Timeout(120000)]
        [TestMethod]
        public void AboutShowsBuildAndLicense_DT533()
        {
            DPTestBase.InitializeApplication();
            string expected = FileVersionInfo.GetVersionInfo(DPWrapper.PathToDP).FileVersion ?? "";
            AutomationElement about = DPWrapper.MainMenu.OpenAbout();
            string version = DPWrapper.GetText("txtAboutVersion", about);
            string license = DPWrapper.GetText("txtAboutLicense", about);
            Console.WriteLine($"DT-533: version '{version}' (file {expected}), license '{license}'");
            Assert.AreEqual(expected, version, "About must show the build number of DirectPlay.exe");
            Assert.IsFalse(string.IsNullOrWhiteSpace(license), "About must show the license");
            DPWrapper.Invoke(DPWrapper.Require("btnClose", about));
        }

        /// <summary>
        /// DT-534: в Archive можно выбрать несколько записей; Load selected загружает их все.
        /// </summary>
        [Timeout(240000)]
        [TestMethod]
        public void LoadSelectedOpensSeveralRecordings_DT534()
        {
            DPTestBase.InitializeApplication();
            OpenArchiveWithTestFiles();
            string[] names = DPWrapper.Archive.ResultNames.Take(2).ToArray();
            DPWrapper.Archive.SelectResult(names[0]);
            try
            {
                DPWrapper.Archive.AddResultToSelection(names[1]);
            }
            catch (InvalidOperationException ex)
            {
                Assert.Fail($"The archive list does not allow selecting a second recording: {ex.Message}");
            }
            DPWrapper.Archive.LoadSelected();
            DPWrapper.MainMenu.ShowPane(DPWrapper.Pane.Multiview);
            DPWrapper.Multiview.WaitForSources(2, 20000);
            string[] loaded = DPWrapper.Multiview.SourceNames;
            Console.WriteLine($"DT-534: selected [{string.Join(", ", names)}], loaded [{string.Join(", ", loaded)}]");
            CollectionAssert.AreEquivalent(names, loaded, "Load selected must open every selected recording");
        }

        /// <summary>DT-539: источник, добавленный во время общего Play, сразу воспроизводится на позиции master.</summary>
        [TestMethod, Timeout(180000)]
        [TestCategory("DT539")]
        public void NewLinkedSourceJoinsCurrentPlayback_DT539()
        {
            DPTestBase.InitializeApplication();
            LoadLinkedVideo(QaVideo("QA_A_25fps_60s.mov"));
            if (DPWrapper.Timeline.SyncMode != "Align: off")
                DPWrapper.Timeline.ToggleSyncMode();
            Assert.AreEqual("Align: off", DPWrapper.Timeline.SyncMode, "This scenario needs relative file positions.");
            Assert.IsTrue(PlayAndWaitForMovement(), "A and master did not start playing.");
            Assert.IsTrue(DPTestBase.WaitForSeconds(() => DPWrapper.Transport.MasterPosition, 5, 10000),
                "A must already be playing at a nonzero master position before B is added.");

            DPTestBase.AddVideo(QaVideo("QA_B_25fps_90s.mov")); // Включает 3 секунды на загрузку.
            Assert.IsTrue(DPWrapper.IsChecked(DPWrapper.Timeline.GetLinkToggle(0)) &&
                DPWrapper.IsChecked(DPWrapper.Timeline.GetLinkToggle(1)), "Both sources must be Linked.");

            // Повторный Play, Pause или seek здесь подключил бы B и скрыл дефект.
            double aBefore = ReadPosition(DPWrapper.Multiview.GetSourcePosition(0));
            DPPositionSamples positions = ObservePlaybackPositions(1);
            double aAfter = ReadPosition(DPWrapper.Multiview.GetSourcePosition(0));
            double largestOffset = positions.Master.Zip(positions.Source, (master, source) => Math.Abs(master - source)).Max();
            string details = $"A: {aBefore:0.000} -> {aAfter:0.000} s; B samples: {positions} Maximum offset: {largestOffset:0.000} s.";
            Console.WriteLine("DT-539: " + details);
            File.WriteAllText(Path.Combine(DPTestBase.ArtifactsDirectory, "DT539-playback-positions.txt"), details);
            SaveUiCapture("DT539-new-linked-source.png", DPWrapper.GetMainWindow()!);

            Assert.IsTrue(aAfter - aBefore >= 0.5 && positions.Master[^1] - positions.Master[0] >= 0.5,
                "The original A and master must keep playing during the observation; check for EOF or interrupted playback. " + details);
            Assert.IsTrue(positions.Source[^1] - positions.Source[0] >= 0.5,
                "DT-539: the newly added Linked B is not playing. " + details);
            // UIA читает счётчики последовательно; допускаем задержку UI, но не старт B отдельно с нуля.
            Assert.IsTrue(largestOffset <= 0.5,
                "DT-539: the newly added Linked B is not following the current master position. " + details);
        }

        /// <summary>DT-540: после восстановления A60 линейка отрисовывается без дополнительного seek, Play или zoom.</summary>
        [TestMethod, Timeout(180000)]
        [TestCategory("DT540")]
        public void RestoredSessionDrawsMasterRuler_DT540()
        {
            const string name = "QA_A_25fps_60s.mov";
            DPTestBase.InitializeApplication();
            LoadLinkedVideo(QaVideo(name));
            DPWrapper.Transport.Stop();
            DPWrapper.CloseApp();
            Assert.IsTrue(DPWrapper.WaitForExit(15000), "Direct Play did not exit before the session restore check.");

            Assert.IsNotNull(DPWrapper.LaunchDP(60000), "Direct Play did not restart.");
            DPWrapper.ContinueTrial();
            Assert.IsTrue(DPWrapper.Multiview.WaitForSources(1, 15000), "A60 was not restored from the last session.");
            DPTestBase.WaitForVideoLoad();
            CollectionAssert.AreEqual(new[] { name }, DPWrapper.Multiview.SourceNames, "The restored session must contain only A60.");
            WaitUntil(() => Math.Abs(DPWrapper.Timeline.GetLaneState(0).Duration - 60) < 0.05,
                "The restored source did not load its 60-second duration.");
            Assert.AreEqual(60, DPWrapper.Timeline.GetView().ViewSeconds, 0.05, "The restored ruler must fit A60.");
            Assert.AreEqual(0, ReadPosition(DPWrapper.Transport.MasterPosition), 0.001, "The restored session must remain stopped at zero.");
            Assert.IsTrue(DPWrapper.Require("timelineRuler").BoundingRectangle.Width >= 300,
                "The ruler is too narrow for the normal fitted timeline divisions.");

            // Не нажимаем Fit/Play и не меняем геометрию окна: дополнительная перерисовка может скрыть баг.
            // minorStep устанавливается внутри RenderRuler после проверки Duration; пустая линейка оставляет его равным 0.
            WaitUntil(() => ReadDrawnRulerMinorStep() > 0,
                () => $"DT-540: A60 is restored, but the master ruler has no rendered divisions (minorStep={ReadDrawnRulerMinorStep():0.######}).",
                5000);
            SaveUiCapture("DT540-restored-master-ruler.png", DPWrapper.GetMainWindow()!);
        }

        /// <summary>DT-541: выгрузка остановленного Independent B не прерывает обратный shuttle Independent A.</summary>
        [TestMethod, Timeout(180000)]
        [TestCategory("DT541")]
        public void RemovingStoppedIndependentKeepsOtherSourceShuttle_DT541()
        {
            DPTestBase.InitializeApplication();
            DPTestBase.AddVideo(QaVideo("QA_A_25fps_60s.mov"), QaVideo("QA_B_25fps_90s.mov"));
            if (DPWrapper.Timeline.SyncMode != "Align: off")
                DPWrapper.Timeline.ToggleSyncMode();

            // B остаётся на 0, пока A ещё Linked перемещается общей линейкой к 40 с.
            DPWrapper.SetChecked(DPWrapper.Timeline.GetLinkToggle(1), false);
            DPWrapper.Multiview.SelectSource(0);
            SeekLinkedPosition(40);
            DPWrapper.SetChecked(DPWrapper.Timeline.GetLinkToggle(0), false);
            DPWrapper.Multiview.SelectSource(0);
            Assert.IsFalse(DPWrapper.IsChecked(DPWrapper.Timeline.GetLinkToggle(0)) ||
                DPWrapper.IsChecked(DPWrapper.Timeline.GetLinkToggle(1)), "Both sources must be Independent.");

            // Центральный Play без Linked-источников отключён: фокусируем Fit, не нажимая его.
            DPWrapper.GetMainWindow()!.AsWindow().SetForeground();
            DPWrapper.Require("btnZoomFit").Focus();
            Keyboard.Type(FlaUI.Core.WindowsAPI.VirtualKeyShort.KEY_J);
            WaitUntil(() => DPWrapper.Transport.ShuttleState.Contains("◀") && DPWrapper.Transport.ShuttleState.Contains("1x"),
                () => $"A did not enter reverse 1x shuttle: '{DPWrapper.Transport.ShuttleState}'.");
            DPPositionSamples before = ObservePlaybackPositions();
            Assert.IsTrue(before.Source[0] - before.Source[^1] >= 0.5 && before.Source.All(position => position > 15),
                $"A must actually reverse well away from the file boundary before B is removed. {before}");
            Assert.AreEqual(0, ReadPosition(DPWrapper.Multiview.GetSourcePosition(1)), 0.002,
                "B must remain stopped at zero while A reverses.");
            SaveUiCapture("DT541-before-removing-B.png", DPWrapper.GetMainWindow()!);

            DPWrapper.Multiview.RemoveSource(1);
            WaitUntil(() => DPWrapper.Multiview.SourceCount == 1 && DPWrapper.Timeline.TrackCount == 1,
                "B was not removed from Multiview and Timeline.");
            CollectionAssert.AreEqual(new[] { "QA_A_25fps_60s.mov" }, DPWrapper.Multiview.SourceNames,
                "Only A must remain after removing B.");
            DPPositionSamples after = ObservePlaybackPositions();
            string wheel = DPWrapper.Transport.ShuttleState;
            string details = $"Before removing B: {before} After removing B: {after} Wheel: '{wheel}'.";
            Console.WriteLine("DT-541: " + details);
            File.WriteAllText(Path.Combine(DPTestBase.ArtifactsDirectory, "DT541-playback-positions.txt"), details);
            SaveUiCapture("DT541-after-removing-B.png", DPWrapper.GetMainWindow()!);
            Assert.IsTrue(after.Source.All(position => position > 1), "A reached its own boundary during the observation. " + details);
            Assert.IsTrue(after.Source[0] - after.Source[^1] >= 0.5 && wheel.Contains("◀") && wheel.Contains("1x"),
                "DT-541: removing stopped Independent B interrupted the reverse shuttle of Independent A. " + details);
        }

        /// <summary>DT-542: первый поиск после замены файла исключает запись, которая больше не соответствует фильтру TC.</summary>
        [TestMethod, Timeout(240000)]
        [TestCategory("DT542")]
        public void ArchiveReplacementRemovesResultOutsideTimecodeFilter_DT542()
        {
            DPTestBase.InitializeApplication();
            networkTestFolder = CreateNetworkTestFolder("DT542");
            string name = "DT542_Probe_" + Guid.NewGuid().ToString("N") + ".mov";
            string probe = Path.Combine(networkTestFolder, name);
            File.Copy(QaVideo("QA_A_25fps_60s_TC00000100.mov"), probe);
            long originalSize = new FileInfo(probe).Length;

            DPWrapper.Archive.OpenSearch();
            DPWrapper.SetText(DPWrapper.Archive.SearchBox, name);
            AutomationElement timecode = DPWrapper.Archive.TimecodeBox;
            timecode.Focus();
            Keyboard.Type("00000100");
            WaitUntil(() => ReadTextValue(timecode) == "00:00:01:00", "The old timecode filter was not entered.");
            DPWrapper.Archive.AddRoot(networkTestFolder);
            WaitForArchiveResults(name);
            Assert.AreEqual("00:00:01:00", DPWrapper.Archive.Results.Single().Timecode,
                "The initial QA copy must match the old timecode filter.");
            SaveUiCapture("DT542-before-replacement.png", DPWrapper.GetMainWindow()!);

            // Заменяем только собственную сетевую копию; не открываем её в Multiview.
            ReplaceNetworkTestVideo(QaVideo("QA_B_25fps_90s_TC00000500.mov"), probe);
            Assert.AreNotEqual(originalSize, new FileInfo(probe).Length, "The replacement must have a different file size.");
            // Новый пустой root обходит минутный кэш и сам запускает первый поиск после замены.
            string rescanFolder = Path.Combine(networkTestFolder, "rescan");
            Directory.CreateDirectory(rescanFolder);
            DPWrapper.Archive.AddRoot(rescanFolder); // Дополнительный Search уже скрывает баг.
            try
            {
                // Завершённый поиск с неправильным результатом должен сразу привести к assert, без ожидания 0.
                WaitForArchiveRefresh(name, "00:00:05:00");
                Assert.AreEqual("00:00:01:00", ReadTextValue(DPWrapper.Archive.TimecodeBox),
                    "The search must preserve the original timecode filter.");
                Assert.AreEqual(0, DPWrapper.Archive.ResultNames.Length,
                    "DT-542: Archive kept a result whose updated timecode does not match the filter 00:00:01:00.");
            }
            finally
            {
                // Сохраняем неправильную выдачу и при timeout; никаких дополнительных Search здесь нет.
                try
                {
                    string details = $"Probe: {probe}{Environment.NewLine}Filter: {ReadTextValue(DPWrapper.Archive.TimecodeBox)}" +
                        $"{Environment.NewLine}Status: {DPWrapper.GetText("txtStatus")}{Environment.NewLine}" +
                        string.Join(Environment.NewLine, DPWrapper.Archive.Results.Select(item => $"{item.Name}: {item.Timecode}"));
                    Console.WriteLine("DT-542: " + details);
                    File.WriteAllText(Path.Combine(DPTestBase.ArtifactsDirectory, "DT542-filter-results.txt"), details);
                    SaveUiCapture("DT542-first-search-after-replacement.png", DPWrapper.GetMainWindow()!);
                }
                catch (Exception error) { Console.WriteLine("DT-542: result capture failed: " + error.Message); }
            }
        }

        /// <summary>DT-543: быстрый переход Right → J не прерывает обратный shuttle таймером покадрового шага.</summary>
        [TestMethod, Timeout(180000)]
        [TestCategory("DT543")]
        public void ReverseShuttleKeepsPlayingAfterQuickRight_DT543()
        {
            DPTestBase.InitializeApplication();
            LoadLinkedVideo(QaVideo("QA_A_25fps_60s.mov"));
            if (DPWrapper.Timeline.SyncMode != "Align: off")
                DPWrapper.Timeline.ToggleSyncMode();
            SeekLinkedPosition(40);
            double before = ReadPosition(DPWrapper.Transport.MasterPosition);

            var input = StepForwardThenReverseShuttle();
            string inputDetails = $"Before Right {before:0.000} s; after Right {input.PositionAfterStep}; " +
                $"Right → J key-down interval: {input.InputMilliseconds:0.0} ms.";
            Console.WriteLine("DT-543: " + inputDetails);
            File.WriteAllText(Path.Combine(DPTestBase.ArtifactsDirectory, "DT543-input-timing.txt"), inputDetails);
            if (input.InputMilliseconds >= 300)
                Assert.Inconclusive($"DT-543 timing precondition was not met: {input.InputMilliseconds:0.0} ms. " +
                    "J must be sent within 300 ms to leave a margin before the 420 ms jog idle timer. " +
                    "This run cannot confirm or refute DT-543. " + inputDetails);
            Assert.AreEqual(before + 0.040, ReadPosition(input.PositionAfterStep), 0.002,
                "Right must advance the Linked source by one 25 fps frame before J.");

            // Пережидаем idle-таймер стрелки. K/Pause/Stop и дополнительные seek здесь скроют дефект.
            Thread.Sleep(700);
            DPPositionSamples reversing = ObservePlaybackPositions();
            string wheel = DPWrapper.Transport.ShuttleState;
            string details = $"Input {input.InputMilliseconds:0.0} ms; after Right {input.PositionAfterStep}; " +
                $"after the idle timer: {reversing} Wheel: '{wheel}'.";
            Console.WriteLine("DT-543: " + details);
            File.WriteAllText(Path.Combine(DPTestBase.ArtifactsDirectory, "DT543-step-shuttle-positions.txt"), details);
            SaveUiCapture("DT543-after-keyboard-idle-timer.png", DPWrapper.GetMainWindow()!);
            Assert.IsTrue(reversing.Source.All(position => position > 1),
                "The observation must finish before the source reaches its own beginning. " + details);
            Assert.IsTrue(reversing.Master[0] - reversing.Master[^1] >= 0.5 &&
                reversing.Source[0] - reversing.Source[^1] >= 0.5 && wheel.Contains("◀") && wheel.Contains("1x"),
                "DT-543: reverse shuttle stopped after a quick Right → J transition. " + details);
        }

        /// <summary>DT-544: полный scan импортирует JSON, появившийся после первой индексации видео.</summary>
        [TestMethod, Timeout(240000)]
        [TestCategory("DT544")]
        public void ArchiveImportsMetadataAddedAfterIndexing_DT544()
        {
            DPTestBase.InitializeApplication();
            networkTestFolder = CreateNetworkTestFolder("DT544");
            string prefix = "DT544_" + Guid.NewGuid().ToString("N") + "_";
            string lateName = prefix + "Late.mov";
            string controlName = prefix + "Control.mov";
            string late = Path.Combine(networkTestFolder, lateName);
            string control = Path.Combine(networkTestFolder, controlName);
            string sourceName = "QA_Metadata_" + Guid.NewGuid().ToString("N");
            const string newTimecode = "00:00:07:00";
            File.Copy(QaVideo("QA_A_25fps_60s_TC00000100.mov"), late);

            DPWrapper.Archive.OpenSearch();
            DPWrapper.SetText(DPWrapper.Archive.SearchBox, prefix);
            DPWrapper.Archive.AddRoot(networkTestFolder);
            WaitForArchiveResults(lateName);
            Assert.AreEqual("00:00:01:00", DPWrapper.Archive.Results.Single().Timecode,
                "The original QA copy must be indexed before its sidecar appears.");
            SaveUiCapture("DT544-before-sidecar.png", DPWrapper.GetMainWindow()!);

            WriteArchiveSidecar(late, sourceName, newTimecode);
            File.Copy(late, control);
            WriteArchiveSidecar(control, sourceName, newTimecode);
            string rescanFolder = Path.Combine(networkTestFolder, "rescan");
            Directory.CreateDirectory(rescanFolder);
            // Add root запускает полный scan без минутной паузы. Общий префикс находит обе записи при любых метаданных.
            DPWrapper.Archive.AddRoot(rescanFolder);
            string controlDisplayName = sourceName + " - " + controlName;
            WaitForArchiveRefresh(controlDisplayName, newTimecode);

            var results = DPWrapper.Archive.Results;
            string details = $"Folder: {networkTestFolder}; expected source: {sourceName}; expected TC: {newTimecode}." +
                Environment.NewLine + string.Join(Environment.NewLine, results.Select(item => $"{item.Name}: {item.Timecode}"));
            Console.WriteLine("DT-544: " + details);
            File.WriteAllText(Path.Combine(DPTestBase.ArtifactsDirectory, "DT544-sidecar-results.txt"), details);
            SaveUiCapture("DT544-after-full-scan.png", DPWrapper.GetMainWindow()!);
            Assert.IsTrue(results.Any(item => item.Name == controlDisplayName && item.Timecode == newTimecode),
                "The fresh control must import the same sidecar correctly. " + details);
            CollectionAssert.AreEquivalent(new[] { sourceName + " - " + lateName, controlDisplayName },
                results.Select(item => item.Name).ToArray(),
                "DT-544: Archive did not import the late sidecar's source name. " + details);
            Assert.IsTrue(results.All(item => item.Timecode == newTimecode),
                "DT-544: Archive did not import the late sidecar's timecode. " + details);
        }

        /// <summary>DT-545: локальные Pause → ожидание → Play продолжают Linked с удержанной позиции, а не с конца файла.</summary>
        [TestMethod, Timeout(180000)]
        [TestCategory("DT545")]
        public void LocalPlayResumesPausedLinkedSourceWithoutJumpingToEnd_DT545()
        {
            DPTestBase.InitializeApplication();
            LoadLinkedVideo(QaVideo("QA_A_25fps_60s.mov"));
            Assert.AreEqual(60, DPWrapper.Timeline.GetLaneState(0).Duration, 0.05,
                "DT-545 requires the 60-second, 25 fps QA fixture.");
            if (DPWrapper.Timeline.SyncMode != "Align: off")
                DPWrapper.Timeline.ToggleSyncMode();

            // Сразу готовим позицию около 20 с вместо ожидания первых секунд воспроизведения.
            SeekLinkedPosition(20);
            Assert.IsTrue(PlayAndWaitForMovement(), "Central Play must start the source and master before local Pause.");
            DPWrapper.Multiview.PauseSource(0);
            var pausedFor = Stopwatch.StartNew();
            DPPositionSamples paused = ObservePlaybackPositions();
            Assert.IsTrue(paused.SourceDrift <= 0.001 && paused.MasterDrift <= 0.001,
                $"Local Pause must hold both displayed positions. {paused}");
            double heldSource = paused.Source[^1];
            double heldMaster = paused.Master[^1];
            Assert.IsTrue(heldSource > 15 && heldSource < 35,
                $"The source must pause around 20 s, away from its end. {paused}");
            Assert.AreEqual(heldSource, heldMaster, 0.05, "The paused master and source must agree within one frame.");
            SaveUiCapture("DT545-local-pause.png", DPWrapper.GetMainWindow()!);

            // Не нажимаем общие Pause/Stop/K и не делаем seek: они могут остановить скрытые master-часы.
            WaitForElapsed(pausedFor, 60000);
            Assert.AreEqual(heldSource, ReadPosition(DPWrapper.Multiview.GetSourcePosition(0)), 0.001,
                "The source moved while locally paused.");
            Assert.AreEqual(heldMaster, ReadPosition(DPWrapper.Transport.MasterPosition), 0.001,
                "The displayed master moved while the source was locally paused.");
            double pausedSeconds = pausedFor.Elapsed.TotalSeconds;

            var resumedFor = Stopwatch.StartNew();
            DPWrapper.Multiview.PlaySource(0);
            DPPositionSamples resumed = ObservePlaybackPositions();
            double resumedSeconds = resumedFor.Elapsed.TotalSeconds;
            string wheel = DPWrapper.Transport.ShuttleState;
            string details = $"Local Pause: {paused} Wait: {pausedSeconds:0.000} s; " +
                $"after local Play ({resumedSeconds:0.000} s): {resumed} Wheel: '{wheel}'.";
            Console.WriteLine("DT-545: " + details);
            File.WriteAllText(Path.Combine(DPTestBase.ArtifactsDirectory, "DT545-local-resume-positions.txt"), details);
            SaveUiCapture("DT545-after-local-play.png", DPWrapper.GetMainWindow()!);

            // Допускаем только реально прошедшее после Play время и небольшой запас на округление счётчиков.
            Assert.IsTrue(resumed.Source.All(position => position >= heldSource - 0.05 && position <= heldSource + resumedSeconds + 0.2) &&
                resumed.Master.All(position => position >= heldMaster - 0.05 && position <= heldMaster + resumedSeconds + 0.2),
                "DT-545: local Play jumped away from the held position and included the time spent on pause. " + details);
            Assert.IsTrue(resumed.Source[^1] - resumed.Source[0] >= 0.5 &&
                resumed.Master[^1] - resumed.Master[0] >= 0.5 && wheel == "PLAY",
                "DT-545: local Play must resume actual playback from the held position. " + details);
        }

        /// <summary>DT-545 через REST (кнопки источника в дашборде): Pause и Play Linked-источника управляют общими часами.</summary>
        [TestMethod, Timeout(180000)]
        [TestCategory("DT545")]
        public void RestLocalPauseAndPlayFollowMasterClock_DT545()
        {
            DPTestBase.InitializeApplication();
            LoadLinkedVideo(QaVideo("QA_A_25fps_60s.mov"));
            var settings = DPWrapper.RestSettings.Open();
            string token = DPWrapper.RestSettings.TokenBox(settings).Patterns.Value.Pattern.Value.Value ?? "";
            DPWrapper.RestSettings.Close(settings);
            if (string.IsNullOrWhiteSpace(token))
                Assert.Inconclusive("The license of this build has no REST token.");

            using var http = new System.Net.Http.HttpClient { BaseAddress = new Uri("http://127.0.0.1:9532/api/") };
            http.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", token);
            void Put(string path) => http.PutAsync(path, null).GetAwaiter().GetResult().EnsureSuccessStatusCode();
            (double Master, double Source, bool ClockRunning, bool SourcePlaying) Read()
            {
                using var app = System.Text.Json.JsonDocument.Parse(http.GetStringAsync("app").GetAwaiter().GetResult());
                using var clip = System.Text.Json.JsonDocument.Parse(http.GetStringAsync("clips/0").GetAwaiter().GetResult());
                return (app.RootElement.GetProperty("masterPosition").GetDouble(), clip.RootElement.GetProperty("position").GetDouble(),
                    app.RootElement.GetProperty("clock").GetProperty("running").GetBoolean(),
                    clip.RootElement.GetProperty("isPlaying").GetBoolean() && !clip.RootElement.GetProperty("isPaused").GetBoolean());
            }

            Put("playback/sync-seek/20.000");
            Put("playback/sync-play");
            Thread.Sleep(1500);
            Assert.IsTrue(Read().ClockRunning, "The master clock must run after sync-play.");

            Put("clips/0/pause");
            Thread.Sleep(1000);
            var held = Read();
            Console.WriteLine($"DT-545 REST: after pause {held}");
            Assert.IsFalse(held.ClockRunning, $"Pause of a linked source must stop the master clock. {held}");
            Assert.AreEqual(held.Master, held.Source, 0.1, "The paused master and source must agree.");

            Thread.Sleep(8000);
            var waited = Read();
            Console.WriteLine($"DT-545 REST: after the wait {waited}");
            Assert.AreEqual(held.Master, waited.Master, 0.05, "The master moved while the linked source was paused.");
            Assert.AreEqual(held.Source, waited.Source, 0.05, "The source moved while it was paused.");

            Put("clips/0/play");
            Thread.Sleep(2000);
            var resumed = Read();
            Console.WriteLine($"DT-545 REST: after play {resumed}");
            Assert.IsTrue(resumed.ClockRunning && resumed.SourcePlaying, $"Play of a linked source must resume it with the master clock. {resumed}");
            Assert.IsTrue(resumed.Source > held.Source + 0.5 && resumed.Source < held.Source + 4,
                $"The source must continue from the held position, without the time spent on pause. Held {held}, resumed {resumed}");
            Assert.AreEqual(resumed.Master, resumed.Source, 0.2, "The source must stay on the master position after Play.");

            // Independent-источник по-прежнему управляется сам по себе
            Put("playback/sync-pause");
            Put("clips/0/unlink");
            Put("clips/0/play");
            Thread.Sleep(1000);
            Assert.IsTrue(Read().SourcePlaying, "Play must start an Independent source.");
            Put("clips/0/pause");
            Thread.Sleep(500);
            Assert.IsFalse(Read().SourcePlaying, "Pause must pause an Independent source.");
        }

        /// <summary>DT-558: перетаскивание OUT в ноль не превращает короткую вырезку в целый файл.</summary>
        [TestMethod, Timeout(120000)]
        [TestCategory("DT558")]
        public void DraggingTrackOutToZeroDoesNotQueueWholeFile_DT558()
        {
            DPTestBase.InitializeApplication();
            LoadLinkedVideo(QaVideo("QA_A_25fps_60s.mov"));
            Assert.AreEqual(60, DPWrapper.Timeline.GetLaneState(0).Duration, 0.05, "The scenario requires A60.");
            if (DPWrapper.Timeline.SyncMode != "Align: off")
                DPWrapper.Timeline.ToggleSyncMode();
            SeekLinkedPosition(5);
            Assert.AreEqual(0, ReadPosition(DPWrapper.CutInspector.MarkInText), 0.001, "IN must remain at zero.");
            DPWrapper.CutInspector.MarkOut();
            WaitUntil(() => TimecodeValue.TryParse(DPWrapper.CutInspector.MarkOutText, out double value) && value is > 4 and < 6,
                "The initial OUT was not set around 5 s.");
            double initialOut = ReadPosition(DPWrapper.CutInspector.MarkOutText);
            Assert.IsTrue(DPWrapper.Require("btnAddSelectedCut").IsEnabled, "The valid initial cut must be available.");

            // Контроль: захватывается именно OUT на дорожке, а не плейхед или ручка общей линейки.
            DPWrapper.Timeline.DragLane(0, initialOut, 2.5);
            WaitUntil(() => TimecodeValue.TryParse(DPWrapper.CutInspector.MarkOutText, out double value) && value is > 2 and < 3,
                "The control drag did not shorten the track OUT to around 2.5 s.");
            double beforeZero = ReadPosition(DPWrapper.CutInspector.MarkOutText);
            SaveUiCapture("DT558-before.png", DPWrapper.GetMainWindow()!);
            DPWrapper.Timeline.DragLane(0, beforeZero, 0);
            string details = $"Before drag: IN 0, OUT {beforeZero:0.000}; after drag: " +
                $"IN {DPWrapper.CutInspector.MarkInText}, OUT {DPWrapper.CutInspector.MarkOutText}, " +
                $"Cut duration {DPWrapper.CutInspector.CutDuration}.";
            Console.WriteLine("DT-558: " + details);
            File.WriteAllText(Path.Combine(DPTestBase.ArtifactsDirectory, "DT558-range.txt"), details);
            SaveUiCapture("DT558-after.png", DPWrapper.GetMainWindow()!);

            bool canAdd = DPWrapper.Require("btnAddSelectedCut").IsEnabled;
            string rejection = "";
            if (canAdd)
            {
                DPWrapper.CutInspector.AddSelectedCut();
                rejection = DPWrapper.OkForMessageWindow(1000);
                if (!string.IsNullOrEmpty(rejection))
                    Assert.IsTrue(new[] { "range", "after IN", "OUT point", "empty cut", "duration" }
                        .Any(word => rejection.Contains(word, StringComparison.OrdinalIgnoreCase)),
                        "Unexpected error instead of cut range validation: " + rejection);
            }

            DPWrapper.ExportList.Show();
            if (!canAdd || !string.IsNullOrEmpty(rejection))
            {
                Assert.AreEqual(0, DPWrapper.ExportList.JobCount, "A rejected empty cut must not enter the queue.");
                Console.WriteLine("Empty cut rejected: " + (canAdd ? rejection : "Add selected cut is disabled."));
                return;
            }

            WaitUntil(() => DPWrapper.ExportList.JobCount == 1, "The cut was neither rejected nor added to the queue.");
            var range = DPWrapper.ExportList.GetJobRange(0);
            Console.WriteLine($"Queued range: IN {range.In}, OUT {range.Out}, Duration {range.Duration}.");
            File.AppendAllText(Path.Combine(DPTestBase.ArtifactsDirectory, "DT558-range.txt"),
                $"{Environment.NewLine}Queued range: {range}.");
            SaveUiCapture("DT558-queue.png", DPWrapper.GetMainWindow()!);
            Assert.AreEqual(0, ReadPosition(range.In), 0.001, "Dragging OUT must not change IN.");
            double duration = ReadPosition(range.Duration);
            Assert.IsTrue(duration > 0 && duration <= beforeZero + 0.05,
                $"DT-558: dragging OUT to zero expanded the cut instead of limiting or rejecting it: {range}. {details}");
            Assert.AreEqual(ReadPosition(range.In) + duration, ReadPosition(range.Out), 0.002,
                "The queued OUT must agree with IN and Duration.");
        }

        /// <summary>DT-559: выбранная карточка компактного Archive не превращает drag ползунка в перенос записи.</summary>
        [TestMethod, Timeout(180000)]
        [TestCategory("DT559")]
        public void ArchiveScrollbarWorksWithSelectedRecording_DT559()
        {
            DPTestBase.InitializeApplication();
            OpenArchiveWithTestFiles();
            DPWrapper.MainMenu.ShowPane(DPWrapper.Pane.Multiview);
            Assert.AreEqual(0, DPWrapper.Multiview.SourceCount, "Multiview must be empty before the scrollbar check.");

            // Контроль без выделения: подтверждаем, что мышь действительно двигает тонкий ползунок.
            DPWrapper.Archive.PrepareNavigatorScroll(selectFirst: false);
            DPWrapper.Archive.DragNavigatorScrollThumbDown(Path.Combine(DPTestBase.ArtifactsDirectory, "DT559-control-scrollbar.png"));
            WaitUntil(() => DPWrapper.Archive.GetNavigatorScrollState().Percent > 5,
                "The control scrollbar drag without a selected card did not scroll the compact Archive.", 5000);
            var control = DPWrapper.Archive.GetNavigatorScrollState();
            Assert.AreEqual(0, control.SelectedCount, "The control drag must not select a recording card.");
            Assert.AreEqual(0, DPWrapper.Multiview.SourceCount, "The control drag must not load a source.");
            SaveUiCapture("DT559-control-without-selection.png", DPWrapper.GetMainWindow()!);

            DPWrapper.Archive.PrepareNavigatorScroll(selectFirst: true);
            var before = DPWrapper.Archive.GetNavigatorScrollState();
            Assert.IsTrue(before.Scrollable && before.Percent <= 0.1 && before.SelectedCount == 1,
                $"The compact Archive must be at the top with one selected card: {before}.");
            SaveUiCapture("DT559-before-selected-drag.png", DPWrapper.GetMainWindow()!);
            DPWrapper.Archive.DragNavigatorScrollThumbDown(Path.Combine(DPTestBase.ArtifactsDirectory, "DT559-selected-scrollbar.png"));
            // Не проверяем SourceCount сразу: ошибочный drop может поставить загрузку в очередь.
            Thread.Sleep(3000);
            var after = DPWrapper.Archive.GetNavigatorScrollState();
            int loaded = DPWrapper.Multiview.SourceCount;
            string details = $"Control without selection: {control}; selected before: {before}; after drag: {after}; loaded sources: {loaded}.";
            Console.WriteLine("DT-559: " + details);
            File.WriteAllText(Path.Combine(DPTestBase.ArtifactsDirectory, "DT559-scroll-state.txt"), details);
            SaveUiCapture("DT559-after-selected-drag.png", DPWrapper.GetMainWindow()!);
            Assert.IsTrue(after.Percent > before.Percent + 5,
                "DT-559: selecting an Archive card prevented the scrollbar thumb from scrolling the list. " + details);
            Assert.AreEqual(1, after.SelectedCount, "Dragging the scrollbar must preserve the recording selection.");
            Assert.AreEqual(0, loaded, "DT-559: dragging the scrollbar must not load a recording into Multiview.");
        }

        /// <summary>DT-560: Shift+End в Archive выделяет записи и не перематывает загруженное видео.</summary>
        [TestMethod, Timeout(180000)]
        [TestCategory("DT560")]
        public void ArchiveShiftEndDoesNotSeekLoadedVideo_DT560()
        {
            DPTestBase.InitializeApplication();
            LoadLinkedVideo(QaVideo("QA_A_25fps_60s.mov"));
            SeekLinkedPosition(20);
            DPPositionSamples before = ObservePlaybackPositions();
            Assert.IsTrue(before.MasterDrift <= 0.002 && before.SourceDrift <= 0.002,
                "The Linked source and master must be paused before selecting Archive records. " + before);
            double masterBefore = before.Master[^1];
            double sourceBefore = before.Source[^1];

            OpenArchiveWithTestFiles();
            DPWrapper.Archive.ClickFirstResult();
            var selectionBefore = DPWrapper.Archive.GetResultSelectionState();
            Assert.IsTrue(selectionBefore.Total >= 2 && selectionBefore.Selected == 1,
                $"Archive must contain several records with only the first selected: {selectionBefore}.");
            SaveUiCapture("DT560-before-shift-end.png", DPWrapper.GetMainWindow()!);

            // Не используем Transport.PressKey: он перенёс бы фокус с карточки на Play.
            Keyboard.TypeSimultaneously(FlaUI.Core.WindowsAPI.VirtualKeyShort.SHIFT,
                FlaUI.Core.WindowsAPI.VirtualKeyShort.END);
            WaitUntil(() => DPWrapper.Archive.GetResultSelectionState().Selected == selectionBefore.Total ||
                Math.Abs(ReadPosition(DPWrapper.Transport.MasterPosition) - masterBefore) > 0.002,
                "Shift+End neither selected the Archive range nor produced a visible response.", 5000);
            var selectionAfter = DPWrapper.Archive.GetResultSelectionState();
            double masterAfter = ReadPosition(DPWrapper.Transport.MasterPosition);
            SaveUiCapture("DT560-after-shift-end.png", DPWrapper.GetMainWindow()!);

            // У неактивного документа Multiview счётчик источника может отсутствовать в UIA.
            DPWrapper.MainMenu.ShowPane(DPWrapper.Pane.Multiview);
            DPPositionSamples after = ObservePlaybackPositions();
            string details = $"Before: {before} Selection: {selectionBefore} -> {selectionAfter}; " +
                $"master in Archive after Shift+End: {masterAfter:0.000}; after returning to Multiview: {after}";
            Console.WriteLine("DT-560: " + details);
            File.WriteAllText(Path.Combine(DPTestBase.ArtifactsDirectory, "DT560-shift-end.txt"), details);
            SaveUiCapture("DT560-source-after-shift-end.png", DPWrapper.GetMainWindow()!);

            var problems = new List<string>();
            if (selectionAfter.Total != selectionBefore.Total || selectionAfter.Selected != selectionBefore.Total)
                problems.Add("Shift+End did not select every record from the first to the last.");
            if (Math.Abs(masterAfter - masterBefore) > 0.002 ||
                after.Master.Any(position => Math.Abs(position - masterBefore) > 0.002))
                problems.Add("Shift+End changed the paused master position.");
            if (after.Source.Any(position => Math.Abs(position - sourceBefore) > 0.002))
                problems.Add("Shift+End changed the paused source position.");
            Assert.AreEqual(0, problems.Count, "DT-560: " + string.Join("; ", problems) + " " + details);
        }

        /// <summary>DT-567: узкое плавающее окно Export List сохраняет доступ к имени файла и Remove.</summary>
        [TestMethod, Timeout(120000)]
        [TestCategory("DT567")]
        public void NarrowFloatingExportListKeepsNameAndRemoveAccessible_DT567()
        {
            DPTestBase.InitializeApplication();
            string file = QaVideo("QA_A_25fps_60s.mov");
            LoadLinkedVideo(file);
            DPWrapper.CutInspector.AddSelectedCut();
            DPWrapper.ExportList.Show();
            WaitUntil(() => DPWrapper.ExportList.JobCount == 1, "The selected cut was not added to Export List.");

            var panel = DPWrapper.ExportList.Float();
            Window window = panel.Window;
            DPWrapper.ExportList.ResizeFloating(window, Math.Max(1180, window.BoundingRectangle.Width), 350);
            var wide = DPWrapper.ExportList.GetFloatingJobVisibility(panel);
            SaveUiCapture("DT567-wide.png", window);
            Assert.AreEqual(Path.GetFileName(file), wide.Name, "The floating window must contain the selected source job.");
            Assert.IsTrue(wide.NameVisible && wide.RemoveVisible,
                $"Control: the file name and Remove must be visible in the wide window. {wide}");

            DPWrapper.ExportList.ResizeFloating(window, 650, 350);
            DPWrapper.ExportList.ScrollFloatingJobs(panel, toEnd: false);
            var narrowLeft = DPWrapper.ExportList.GetFloatingJobVisibility(panel);
            SaveUiCapture("DT567-narrow-left.png", window);

            // Допускаем горизонтальную прокрутку или минимальную ширину окна как варианты исправления.
            bool scrolled = !narrowLeft.RemoveVisible && DPWrapper.ExportList.ScrollFloatingJobs(panel, toEnd: true);
            var narrowRight = DPWrapper.ExportList.GetFloatingJobVisibility(panel);
            SaveUiCapture("DT567-narrow-remove.png", window);
            string details = $"Wide: {wide}; requested width: 650 px, actual window: {window.BoundingRectangle}; " +
                $"left: {narrowLeft}; scrolled right: {scrolled}; right: {narrowRight}.";
            Console.WriteLine("DT-567: " + details);
            File.WriteAllText(Path.Combine(DPTestBase.ArtifactsDirectory, "DT567-export-list-layout.txt"), details);

            var problems = new List<string>();
            if (!narrowLeft.NameVisible || narrowLeft.Name != Path.GetFileName(file))
                problems.Add("The source file name disappears in the narrow Export List window.");
            if (!narrowRight.RemoveVisible)
                problems.Add("Remove is clipped and cannot be reached in the narrow Export List window.");
            if (narrowRight.RemoveVisible)
            {
                DPWrapper.ExportList.RemoveFloatingJobByMouse(panel);
                WaitUntil(() => DPWrapper.ExportList.FloatingJobCountLabel(panel) == "0 queued job(s)",
                    "Clicking visible Remove did not remove the queued job.");
            }
            Assert.AreEqual(0, problems.Count, "DT-567: " + string.Join("; ", problems) + " " + details);
        }

        /// <summary>DT-568: календарь Recorded Date закрывается внешним кликом и Escape, не меняя фильтр даты.</summary>
        [DataTestMethod, Timeout(120000)]
        [TestCategory("DT568")]
        [DataRow(false, DisplayName = "DT568: Recorded Date closes on outside click")]
        [DataRow(true, DisplayName = "DT568: Recorded Date closes on Escape")]
        public void ArchiveRecordedDateCalendarDismisses_DT568(bool pressEscape)
        {
            DPTestBase.InitializeApplication();
            DPWrapper.Archive.OpenSearch();
            string dateBefore = ReadTextValue(DPWrapper.Archive.DateBox);
            Assert.IsFalse(DPWrapper.Archive.RecordedDateCalendarIsOpen, "The calendar must be closed before this scenario.");
            DPWrapper.Archive.OpenRecordedDateCalendar();

            if (pressEscape)
                DPWrapper.Archive.PressRecordedDateCalendarEscape();
            else
                DPWrapper.Archive.ClickSearchOutsideRecordedDateCalendar();

            bool closed = DPWrapper.Archive.WaitForRecordedDateCalendarClosed();
            string dateAfter = ReadTextValue(DPWrapper.Archive.DateBox);
            string action = pressEscape ? "Escape" : "outside click in SEARCH";
            string artifact = pressEscape ? "escape" : "outside-click";
            string details = $"Action: {action}; calendar closed: {closed}; date: '{dateBefore}' -> '{dateAfter}'; " +
                $"SEARCH focused: {DPWrapper.Archive.SearchBox.Properties.HasKeyboardFocus.ValueOrDefault}.";
            Console.WriteLine("DT-568: " + details);
            File.WriteAllText(Path.Combine(DPTestBase.ArtifactsDirectory, $"DT568-{artifact}.txt"), details);
            // CaptureElement активирует окно: результат закрытия фиксируем до снятия скриншота.
            SaveUiCapture($"DT568-{artifact}.png", DPWrapper.GetMainWindow()!);

            var problems = new List<string>();
            if (!closed) problems.Add($"Recorded Date calendar remained open after {action}.");
            if (dateAfter != dateBefore) problems.Add("Dismissing the calendar changed the Recorded Date filter.");
            Assert.AreEqual(0, problems.Count, "DT-568: " + string.Join("; ", problems) + " " + details);
        }

        /// <summary>DT-569: первый поиск после замены файла сразу включает запись, соответствующую новому TC.</summary>
        [TestMethod, Timeout(240000)]
        [TestCategory("DT569")]
        public void FirstArchiveSearchFindsFileAfterTimecodeReplacement_DT569()
        {
            DPTestBase.InitializeApplication();
            networkTestFolder = CreateNetworkTestFolder("DT569");
            string name = "DT569_Probe_" + Guid.NewGuid().ToString("N") + ".mov";
            string probe = Path.Combine(networkTestFolder, name);
            File.Copy(QaVideo("QA_A_25fps_60s_TC00000100.mov"), probe);
            long originalSize = new FileInfo(probe).Length;

            DPWrapper.Archive.OpenSearch();
            DPWrapper.SetText(DPWrapper.Archive.SearchBox, name);
            DPWrapper.Archive.AddRoot(networkTestFolder);
            WaitForArchiveResults(name);
            Assert.AreEqual("00:00:01:00", DPWrapper.Archive.Results.Single().Timecode,
                "The initial QA copy must be indexed with timecode 00:00:01:00.");
            SaveUiCapture("DT569-before-replacement.png", DPWrapper.GetMainWindow()!);

            // Копия не загружается в Multiview; исходные сетевые видео не изменяются.
            ReplaceNetworkTestVideo(QaVideo("QA_B_25fps_90s_TC00000500.mov"), probe);
            long replacementSize = new FileInfo(probe).Length;
            Assert.AreNotEqual(originalSize, replacementSize, "The replacement fixture must have a different file size.");
            DPWrapper.SetText(DPWrapper.Archive.TimecodeBox, "00:00:05:00");
            WaitUntil(() => ReadTextValue(DPWrapper.Archive.TimecodeBox) == "00:00:05:00",
                "The new timecode filter was not entered.");

            // Новый пустой root меняет ключ кэша и сам запускает первый полный поиск после замены.
            string rescanFolder = Path.Combine(networkTestFolder, "rescan");
            Directory.CreateDirectory(rescanFolder);
            DPWrapper.Archive.AddRoot(rescanFolder);
            // Принимаем завершение с 0 или новой карточкой, чтобы отсутствие записи сразу привело к assert.
            WaitForArchiveRefresh(name, "00:00:05:00");
            var firstResults = DPWrapper.Archive.Results;
            string query = ReadTextValue(DPWrapper.Archive.SearchBox);
            string filter = ReadTextValue(DPWrapper.Archive.TimecodeBox);
            string details = $"Probe: {probe}; size: {originalSize} -> {replacementSize}; " +
                $"SEARCH: '{query}'; TIMECODE: '{filter}'; status: '{DPWrapper.GetText("txtStatus")}'; " +
                $"first results: [{string.Join("; ", firstResults.Select(item => $"{item.Name}: {item.Timecode}"))}].";
            Console.WriteLine("DT-569: " + details);
            File.WriteAllText(Path.Combine(DPTestBase.ArtifactsDirectory, "DT569-first-search.txt"), details);
            SaveUiCapture("DT569-first-search-after-replacement.png", DPWrapper.GetMainWindow()!);

            // Повторный Search уже скрывает баг. Проверяем только сохранённую первую выдачу.
            Assert.AreEqual(name, query, "The first search must preserve the file name filter.");
            Assert.AreEqual("00:00:05:00", filter, "The first search must preserve the new timecode filter.");
            Assert.AreEqual(1, firstResults.Length,
                "DT-569: the first completed search after replacement must find the file matching its new timecode. " + details);
            Assert.AreEqual(name, firstResults[0].Name, "The first search returned another recording.");
            Assert.AreEqual("00:00:05:00", firstResults[0].Timecode, "The first search returned the old timecode.");
        }

        /// <summary>DT-570: первое L у остановленного Independent не наследует разгон другого источника.</summary>
        [TestMethod, Timeout(180000)]
        [TestCategory("DT570")]
        public void FirstLOnStoppedIndependentStartsAtNormalSpeed_DT570()
        {
            DPTestBase.InitializeApplication();
            DPTestBase.AddVideo(QaVideo("QA_A_25fps_60s.mov"), QaVideo("QA_B_25fps_90s.mov"));
            DPWrapper.SetChecked(DPWrapper.Timeline.GetLinkToggle(0), false);
            DPWrapper.SetChecked(DPWrapper.Timeline.GetLinkToggle(1), false);
            Assert.IsFalse(DPWrapper.IsChecked(DPWrapper.Timeline.GetLinkToggle(0)) ||
                DPWrapper.IsChecked(DPWrapper.Timeline.GetLinkToggle(1)), "A and B must both be Independent.");
            Assert.AreEqual(0.0, ReadPosition(DPWrapper.Multiview.GetSourcePosition(0)), 0.002, "A must start at zero.");
            Assert.AreEqual(0.0, ReadPosition(DPWrapper.Multiview.GetSourcePosition(1)), 0.002, "B must start at zero.");

            DPWrapper.Multiview.SelectSource(0);
            DPWrapper.GetMainWindow()!.AsWindow().SetForeground();
            // Play отключён без Linked-источников; Fit даёт рабочий нетекстовый фокус для клавиш.
            DPWrapper.Require("btnZoomFit").Focus();
            Keyboard.Type(FlaUI.Core.WindowsAPI.VirtualKeyShort.KEY_L);
            WaitUntil(() =>
            {
                string state = DPWrapper.Transport.ShuttleState;
                return (state.Contains("1x") || state.Trim() == "PLAY") &&
                    ReadPosition(DPWrapper.Multiview.GetSourcePosition(0)) > 0;
            }, "The first L did not start A at 1x.");
            Keyboard.Type(FlaUI.Core.WindowsAPI.VirtualKeyShort.KEY_L);
            WaitUntil(() => DPWrapper.Transport.ShuttleState.Contains("2x"), "The second L did not set A to 2x.");
            DPPositionSamples movingA = ObservePlaybackPositions();
            Assert.IsTrue(movingA.Source[^1] - movingA.Source[0] >= 0.5 && movingA.Source[^1] < 40,
                "A must actually move at 2x well before its end before selecting B. " + movingA);

            DPWrapper.Multiview.SelectSource(1);
            DPWrapper.Require("btnZoomFit").Focus();
            Assert.AreEqual(1, DPWrapper.Multiview.SelectedSourceIndex, "B must be selected before its first L.");
            string heldB = DPWrapper.Multiview.GetSourcePosition(1);
            Assert.AreEqual(0.0, ReadPosition(heldB), 0.002, "B must remain stopped at zero while A plays.");
            double aBeforeB = ReadPosition(DPWrapper.Multiview.GetSourcePosition(0));
            Assert.IsTrue(aBeforeB < 50, "A reached its end too soon to exercise the source switch.");

            // Для B отправляется ровно одно L. K/Pause/Stop между A и B сбросили бы счётчик и скрыли баг.
            Keyboard.Type(FlaUI.Core.WindowsAPI.VirtualKeyShort.KEY_L);
            Assert.IsTrue(DPTestBase.WaitForPositionChange(() => DPWrapper.Multiview.GetSourcePosition(1), heldB),
                "The first L did not start B.");
            var observation = Stopwatch.StartNew();
            DPPositionSamples movingB = ObservePlaybackPositions(1);
            double elapsed = observation.Elapsed.TotalSeconds;
            string wheel = DPWrapper.Transport.ShuttleState;
            double advanced = movingB.Source[^1] - movingB.Source[0];
            string details = $"A at 2x: {movingA}; A before B's first L: {aBeforeB:0.000}; " +
                $"B before L: {heldB}; B after one L: {movingB}; observed for {elapsed:0.000} s; " +
                $"B advanced {advanced:0.000} s; wheel: '{wheel}'.";
            Console.WriteLine("DT-570: " + details);
            File.WriteAllText(Path.Combine(DPTestBase.ArtifactsDirectory, "DT570-independent-first-L.txt"), details);
            SaveUiCapture("DT570-B-after-one-L.png", DPWrapper.GetMainWindow()!);

            // Полное время наблюдения включает чтение UIA и начальную паузу helper; это запас для нормального 1x.
            Assert.IsTrue((wheel.Contains("1x") || wheel.Trim() == "PLAY") && advanced >= 0.5 && advanced <= elapsed + 0.2,
                "DT-570: one L on stopped Independent B must start it at 1x, without inheriting A's shuttle acceleration. " + details);
        }

        /// <summary>DT-571: Home/End раскрывают новую позицию Independent на увеличенном Timeline, сохраняя масштаб.</summary>
        [DataTestMethod, Timeout(180000)]
        [TestCategory("DT571")]
        [DataRow(true, DisplayName = "DT571: Independent End reveals the file end")]
        [DataRow(false, DisplayName = "DT571: Independent Home reveals the file start")]
        public void IndependentHomeEndRevealPosition_DT571(bool toEnd)
        {
            const double duration = 90, positionTolerance = 0.002, viewTolerance = 0.05;
            DPTestBase.InitializeApplication();
            LoadLinkedVideo(QaVideo("QA_B_25fps_90s.mov"));
            DPWrapper.Timeline.ZoomFit();
            WaitUntil(() => Math.Abs(DPWrapper.Timeline.GetView().ViewSeconds - duration) <= viewTolerance,
                "Fit did not show the whole 90-second file.");
            for (int step = 0; step < 3; step++)
            {
                double previous = DPWrapper.Timeline.GetView().ViewSeconds;
                DPWrapper.Timeline.ZoomIn();
                WaitUntil(() => DPWrapper.Timeline.GetView().ViewSeconds < previous, "Zoom in did not narrow the Timeline.");
            }

            // Linked-переход подготавливает нужный участок без зависимости от проверяемого Independent-пути.
            double startingPosition = toEnd ? 0 : duration;
            double target = toEnd ? duration : 0;
            string keyName = toEnd ? "End" : "Home";
            var main = DPWrapper.GetMainWindow()!.AsWindow();
            main.SetForeground();
            DPWrapper.Require("btnZoomFit").Focus();
            Keyboard.Type(toEnd ? FlaUI.Core.WindowsAPI.VirtualKeyShort.HOME : FlaUI.Core.WindowsAPI.VirtualKeyShort.END);
            WaitForLinkedPosition(startingPosition);
            WaitUntil(() =>
            {
                var view = DPWrapper.Timeline.GetView();
                return startingPosition >= view.ViewStart - viewTolerance && startingPosition <= view.ViewStart + view.ViewSeconds + viewTolerance;
            }, "The Linked setup did not reveal the starting position.");

            DPWrapper.SetChecked(DPWrapper.Timeline.GetLinkToggle(0), false);
            DPWrapper.Multiview.SelectSource(0);
            Assert.IsFalse(DPWrapper.IsChecked(DPWrapper.Timeline.GetLinkToggle(0)), "B must be Independent before Home/End.");
            var before = DPWrapper.Timeline.GetView();
            Assert.IsTrue(before.ViewSeconds > 0 && before.ViewSeconds < duration / 2 &&
                startingPosition >= before.ViewStart - viewTolerance && startingPosition <= before.ViewStart + before.ViewSeconds + viewTolerance &&
                (target < before.ViewStart - viewTolerance || target > before.ViewStart + before.ViewSeconds + viewTolerance),
                $"The zoomed view must contain the starting position and exclude {target:0.000} s: {before}.");
            Assert.AreEqual(startingPosition, ReadPosition(DPWrapper.Multiview.GetSourcePosition(0)), positionTolerance,
                "Unlink must preserve the starting source position.");
            SaveUiCapture($"DT571-{keyName}-before.png", main);

            // После Unlink не вызываем Zoom/Fit: это могло бы само переместить вид к master.
            DPWrapper.Require("btnZoomFit").Focus();
            Keyboard.Type(toEnd ? FlaUI.Core.WindowsAPI.VirtualKeyShort.END : FlaUI.Core.WindowsAPI.VirtualKeyShort.HOME);
            WaitUntil(() => Math.Abs(ReadPosition(DPWrapper.Multiview.GetSourcePosition(0)) - target) <= positionTolerance,
                $"Independent {keyName} did not move B to {target:0.000} s.");
            DPPositionSamples positions = ObservePlaybackPositions();
            var after = DPWrapper.Timeline.GetView();
            string details = $"Key: {keyName}; expected source: {target:0.000} s; {positions} " +
                $"view before: {before.ViewStart:0.000}..{before.ViewStart + before.ViewSeconds:0.000} s; " +
                $"view after: {after.ViewStart:0.000}..{after.ViewStart + after.ViewSeconds:0.000} s; " +
                $"zoom: {before.ViewSeconds:0.000} -> {after.ViewSeconds:0.000} s.";
            Console.WriteLine("DT-571: " + details);
            File.WriteAllText(Path.Combine(DPTestBase.ArtifactsDirectory, $"DT571-{keyName}-position-and-view.txt"), details);
            SaveUiCapture($"DT571-{keyName}-after.png", main);

            var problems = new List<string>();
            bool targetVisible = double.IsFinite(after.ViewStart) && double.IsFinite(after.ViewSeconds) && after.ViewSeconds > 0 &&
                target >= after.ViewStart - viewTolerance && target <= after.ViewStart + after.ViewSeconds + viewTolerance;
            if (!targetVisible)
                problems.Add($"Independent {keyName} left the source position outside the visible Timeline.");
            if (Math.Abs(after.ViewSeconds - before.ViewSeconds) > viewTolerance)
                problems.Add($"Independent {keyName} changed the Timeline zoom.");
            if (positions.Source.Any(position => Math.Abs(position - target) > positionTolerance))
                problems.Add($"B did not remain at the expected {target:0.000} s after {keyName}.");
            Assert.AreEqual(0, problems.Count, "DT-571: " + string.Join("; ", problems) + " " + details);
        }

        /// <summary>DT-572: недоступность всех roots не расширяет Archive до остальных папок общего индекса.</summary>
        [TestMethod, Timeout(240000)]
        [TestCategory("DT572")]
        public void ArchiveKeepsFolderScopeWhenConfiguredRootIsUnavailable_DT572()
        {
            DPTestBase.InitializeApplication();
            networkTestFolder = CreateNetworkTestFolder("DT572");
            string prefix = "DT572_" + Guid.NewGuid().ToString("N") + "_";
            string outsideName = prefix + "Outside.mov";
            string insideName = prefix + "Inside.mov";
            string outside = Path.Combine(networkTestFolder, outsideName);
            string archiveRoot = Path.Combine(networkTestFolder, "active");
            string unavailableRoot = Path.Combine(networkTestFolder, "active-away");
            Directory.CreateDirectory(archiveRoot);
            File.Copy(QaVideo("QA_A_25fps_60s_TC00000100.mov"), outside);
            File.Copy(outside, Path.Combine(archiveRoot, insideName));

            // Обе собственные копии гарантированно попадают в индекс, независимо от данных пользователя.
            DPWrapper.Archive.OpenSearch();
            DPWrapper.SetText(DPWrapper.Archive.SearchBox, prefix);
            DPWrapper.Archive.AddRoot(networkTestFolder);
            WaitForArchiveResults(outsideName, insideName);

            // Add root суммирует папки; только перезапуск убирает прежний root из памяти приложения.
            DPTestBase.RestartWithArchiveRoots(archiveRoot);
            DPWrapper.Archive.OpenSearch();
            DPWrapper.SetText(DPWrapper.Archive.SearchBox, prefix);
            DPWrapper.Archive.Search();
            WaitForArchiveResults(insideName);
            SaveUiCapture("DT572-before-root-unavailable.png", DPWrapper.GetMainWindow()!);

            // Переименовываем только созданную тестом подпапку внутри его собственного сетевого каталога.
            MoveNetworkTestSubfolder(archiveRoot, unavailableRoot);
            try
            {
                Assert.IsFalse(Directory.Exists(archiveRoot), "The only configured archive root must be unavailable.");
                Assert.IsTrue(File.Exists(outside), "The indexed control outside the configured root must remain accessible.");
                DPWrapper.Archive.Search();
                // Старая выдача содержит Inside. Ждём 0 либо Outside, чтобы не принять её за новый поиск.
                WaitForArchiveRefresh(outsideName, "00:00:01:00");
                var results = DPWrapper.Archive.Results;
                string query = ReadTextValue(DPWrapper.Archive.SearchBox);
                string details = $"Only configured root: {archiveRoot}; available: {Directory.Exists(archiveRoot)}; " +
                    $"accessible outside control: {outside}; SEARCH: '{query}'; status: '{DPWrapper.GetText("txtStatus")}'" +
                    $"; results: [{string.Join("; ", results.Select(item => $"{item.Name}: {item.Timecode}"))}].";
                Console.WriteLine("DT-572: " + details);
                File.WriteAllText(Path.Combine(DPTestBase.ArtifactsDirectory, "DT572-unavailable-root-results.txt"), details);
                SaveUiCapture("DT572-after-root-unavailable.png", DPWrapper.GetMainWindow()!);

                Assert.AreEqual(prefix, query, "The search must preserve the unique QA name filter.");
                Assert.AreEqual(0, results.Length,
                    "DT-572: Archive returned a recording outside its configured folder when that folder became unavailable. " + details);
            }
            finally
            {
                MoveNetworkTestSubfolder(unavailableRoot, archiveRoot);
            }
        }

        /// <summary>DT-574: Escape возвращает сетку Multiview, даже когда фокус в пустой строке AI-поиска.</summary>
        [TestMethod, Timeout(120000)]
        [TestCategory("DT574")]
        public void EscapeClosesEnlargedPreviewWithEmptySearchFocused_DT574()
        {
            const string sourceName = "QA_A_25fps_60s.mov";
            DPTestBase.InitializeApplication();
            LoadLinkedVideo(QaVideo(sourceName));
            DPWrapper.Multiview.FocusSource(0);
            Assert.AreEqual(sourceName, DPWrapper.Multiview.FocusedSourceName,
                "The source must be shown in the enlarged preview before Escape.");
            SaveUiCapture("DT574-before-Escape.png", DPWrapper.GetMainWindow()!);

            AutomationElement search = DPWrapper.Multiview.AiSearchBox;
            Assert.IsTrue(search.IsEnabled && !search.IsOffscreen, "The Multiview search field must be available.");
            Assert.AreEqual("", ReadTextValue(search), "The search must be empty: no text edit or AI search is in progress.");
            search.Focus();
            WaitUntil(() => search.Properties.HasKeyboardFocus.ValueOrDefault,
                "The empty Multiview search field must have keyboard focus before Escape.");

            // PressKey переводит фокус на транспорт и скрывает дефект: Escape отправляем с текущим фокусом.
            Keyboard.Type(FlaUI.Core.WindowsAPI.VirtualKeyShort.ESCAPE);
            bool closed = DPWrapper.Multiview.WaitForFocusedPreviewClosed();
            string focusedSource = DPWrapper.Multiview.FocusedSourceName;
            string[] sources = DPWrapper.Multiview.SourceNames;
            string details = $"Escape with empty Multiview search focused; enlarged preview closed: {closed}; " +
                $"focused source after Escape: '{focusedSource}'; grid sources: [{string.Join(", ", sources)}].";
            Console.WriteLine("DT-574: " + details);
            File.WriteAllText(Path.Combine(DPTestBase.ArtifactsDirectory, "DT574-Escape.txt"), details);
            // CaptureElement активирует окно: результат Escape фиксируем до снятия скриншота.
            SaveUiCapture("DT574-after-Escape.png", DPWrapper.GetMainWindow()!);

            Assert.IsTrue(closed, "DT-574: Escape must return to Multiview while the empty search field has focus. " + details);
            CollectionAssert.AreEqual(new[] { sourceName }, sources,
                "Closing the enlarged preview must keep the loaded source in the Multiview grid. " + details);
        }

        /// <summary>DP-575: Home/End выбранного Independent B не останавливают обратный shuttle Linked A.</summary>
        [DataTestMethod, Timeout(180000)]
        [TestCategory("DP575")]
        [DataRow(false, DisplayName = "DP575: Independent Home keeps linked reverse shuttle")]
        [DataRow(true, DisplayName = "DP575: Independent End keeps linked reverse shuttle")]
        public void IndependentHomeEndKeepLinkedReverseShuttle_DP575(bool toEnd)
        {
            DPTestBase.InitializeApplication();
            DPTestBase.AddVideo(QaVideo("QA_A_25fps_60s.mov"), QaVideo("QA_B_25fps_90s.mov"));
            if (DPWrapper.Timeline.SyncMode != "Align: off")
                DPWrapper.Timeline.ToggleSyncMode();

            // B остаётся около 10 с: и Home, и End должны действительно переместить его.
            SeekLinkedPosition(10);
            DPWrapper.SetChecked(DPWrapper.Timeline.GetLinkToggle(1), false);
            DPWrapper.Multiview.SelectSource(0);
            SeekLinkedPosition(45);
            Assert.IsTrue(DPWrapper.IsChecked(DPWrapper.Timeline.GetLinkToggle(0)), "A must remain Linked.");
            Assert.IsFalse(DPWrapper.IsChecked(DPWrapper.Timeline.GetLinkToggle(1)), "B must be Independent before shuttle starts.");
            double bBefore = ReadPosition(DPWrapper.Multiview.GetSourcePosition(1));
            Assert.IsTrue(bBefore > 5 && bBefore < 15, $"B must remain near 10 s, not follow A to 45 s: {bBefore:0.000} s.");

            DPWrapper.Transport.PressKey(FlaUI.Core.WindowsAPI.VirtualKeyShort.KEY_J);
            WaitUntil(() => DPWrapper.Transport.ShuttleState.Contains("◀") && DPWrapper.Transport.ShuttleState.Contains("1x"),
                () => $"A did not enter reverse 1x shuttle: '{DPWrapper.Transport.ShuttleState}'.");
            DPPositionSamples reversing = ObservePlaybackPositions();
            Assert.IsTrue(reversing.Source[0] - reversing.Source[^1] >= 0.5 &&
                reversing.Master[0] - reversing.Master[^1] >= 0.5 && reversing.Source.All(position => position > 20),
                $"Linked A and master must actually reverse away from the file boundary. {reversing}");

            // SelectSource нажимает имя дорожки, не выполняя seek по полосе видео.
            DPWrapper.Multiview.SelectSource(1);
            DPPositionSamples selected = ObservePlaybackPositions();
            Assert.IsTrue(selected.Source[0] - selected.Source[^1] >= 0.5 &&
                selected.Master[0] - selected.Master[^1] >= 0.5 && selected.Source.All(position => position > 15),
                $"Selecting Independent B alone must leave A reversing. {selected}");
            Assert.AreEqual(bBefore, ReadPosition(DPWrapper.Multiview.GetSourcePosition(1)), 0.002,
                "B must remain paused while A reverses.");
            string keyName = toEnd ? "End" : "Home";
            SaveUiCapture($"DP575-{keyName}-before.png", DPWrapper.GetMainWindow()!);

            DPWrapper.Transport.PressKey(toEnd ? FlaUI.Core.WindowsAPI.VirtualKeyShort.END : FlaUI.Core.WindowsAPI.VirtualKeyShort.HOME);
            double targetB = toEnd ? 90 : 0;
            WaitUntil(() => Math.Abs(ReadPosition(DPWrapper.Multiview.GetSourcePosition(1)) - targetB) <= 0.002,
                $"Independent {keyName} did not move B to {targetB:0.000} s.");
            DPPositionSamples after = ObservePlaybackPositions();
            double bAfter = ReadPosition(DPWrapper.Multiview.GetSourcePosition(1));
            string wheel = DPWrapper.Transport.ShuttleState;
            string details = $"Key: {keyName}; before selecting B: {reversing} after selecting B: {selected} " +
                $"after {keyName}: {after} B: {bBefore:0.000} -> {bAfter:0.000} s (expected {targetB:0.000}); wheel: '{wheel}'.";
            Console.WriteLine("DP-575: " + details);
            File.WriteAllText(Path.Combine(DPTestBase.ArtifactsDirectory, $"DP575-{keyName}-positions.txt"), details);
            SaveUiCapture($"DP575-{keyName}-after.png", DPWrapper.GetMainWindow()!);

            var problems = new List<string>();
            if (after.Source[0] - after.Source[^1] < 0.5 || selected.Source[^1] - after.Source[^1] < 0.5)
                problems.Add("Linked A stopped reversing after the key on Independent B.");
            if (after.Master[0] - after.Master[^1] < 0.5)
                problems.Add("The linked master stopped reversing.");
            if (!wheel.Contains("◀") || !wheel.Contains("1x"))
                problems.Add("The reverse 1x shuttle indicator was reset.");
            if (Math.Abs(bAfter - targetB) > 0.002)
                problems.Add($"B did not stay at the {keyName} position.");
            Assert.AreEqual(0, problems.Count, "DP-575: " + string.Join("; ", problems) + " " + details);
        }

        /// <summary>DT-576: Right/End в открытом View не управляют позицией видео.</summary>
        [DataTestMethod, Timeout(120000)]
        [TestCategory("DT576")]
        [DataRow(false, DisplayName = "DT576: Right in View opens Settings without stepping video")]
        [DataRow(true, DisplayName = "DT576: End in View does not seek video")]
        public void MenuNavigationKeysDoNotControlPlayback_DT576(bool pressEnd)
        {
            DPTestBase.InitializeApplication();
            LoadLinkedVideo(QaVideo("QA_A_25fps_60s.mov"));
            SeekLinkedPosition(10);
            DPPositionSamples before = ObservePlaybackPositions();
            Assert.IsTrue(before.SourceDrift <= 0.002 && before.MasterDrift <= 0.002 &&
                before.Source.All(position => position > 5 && position < 15),
                $"The source and master must remain paused near 10 s before menu navigation. {before}");
            string keyName = pressEnd ? "End" : "Right";
            // CaptureElement активирует окно и двигает мышь: снимаем исходное состояние до открытия меню.
            SaveUiCapture($"DT576-{keyName}-before.png", DPWrapper.GetMainWindow()!);
            DPWrapper.MainMenu.OpenTopMenuForKeyboard("miView");

            // Transport.PressKey фокусирует Play: здесь сохраняем фокус открытого меню.
            Keyboard.Type(pressEnd ? FlaUI.Core.WindowsAPI.VirtualKeyShort.END : FlaUI.Core.WindowsAPI.VirtualKeyShort.RIGHT);
            string expectedMenu = pressEnd ? "miView" : "miSettings";
            string? expectedItem = pressEnd ? null : "miRestApi";
            bool navigated = DPWrapper.MainMenu.WaitForKeyboardNavigation(expectedMenu, expectedItem);
            bool viewOpen = DPWrapper.MainMenu.IsTopMenuExpanded("miView");
            bool settingsOpen = DPWrapper.MainMenu.IsTopMenuExpanded("miSettings");
            DPPositionSamples after = ObservePlaybackPositions();
            string details = $"Key: {keyName}; before: {before} after: {after} " +
                $"View open: {viewOpen}; Settings open: {settingsOpen}; " +
                $"expected menu/item: {expectedMenu}/{expectedItem ?? "(not checked)"}; menu state correct: {navigated}.";
            Console.WriteLine("DT-576: " + details);
            File.WriteAllText(Path.Combine(DPTestBase.ArtifactsDirectory, $"DT576-{keyName}-positions.txt"), details);
            // Состояние меню и позиции уже зафиксированы: снимок не влияет на проверяемый результат.
            SaveUiCapture($"DT576-{keyName}-after.png", DPWrapper.GetMainWindow()!);

            var problems = new List<string>();
            if (!navigated)
                problems.Add(pressEnd ? "End closed the View menu." : "Right did not open Settings with keyboard focus on its first item.");
            if (after.Source.Any(position => Math.Abs(position - before.Source[^1]) > 0.002))
                problems.Add("Menu navigation changed the source position.");
            if (after.Master.Any(position => Math.Abs(position - before.Master[^1]) > 0.002))
                problems.Add("Menu navigation changed the master position.");
            Assert.AreEqual(0, problems.Count, "DT-576: " + string.Join("; ", problems) + " " + details);
        }

        /// <summary>DT-577: Step и IN/OUT соответствуют PTS кадров VFR, выбранная вырезка экспортируется.</summary>
        [TestMethod, Timeout(240000)]
        [TestCategory("DT577")]
        public void VfrStepsKeepPositionAndCutMarksAtActualFrames_DT577()
        {
            DPTestBase.InitializeApplication();
            networkTestFolder = CreateNetworkTestFolder("DT577");
            string video = PrepareVfrTestVideo(networkTestFolder);
            string destination = Path.Combine(networkTestFolder, "exports");
            Directory.CreateDirectory(destination);
            LoadLinkedVideo(video); // Включает обычное ожидание загрузки 3 с.
            DPWrapper.SetChecked(DPWrapper.Timeline.GetLinkToggle(0), false);
            DPWrapper.Multiview.SelectSource(0);

            // При единственном Independent центральный Play отключён: клавиши отправляем с фокусом на Fit.
            DPWrapper.GetMainWindow()!.AsWindow().SetForeground();
            DPWrapper.Require("btnZoomFit").Focus();
            Keyboard.Type(FlaUI.Core.WindowsAPI.VirtualKeyShort.HOME);
            WaitUntil(() => Math.Abs(ReadPosition(DPWrapper.Multiview.GetSourcePosition(0))) <= 0.002,
                "Home did not return the Independent source to zero.");
            Keyboard.TypeSimultaneously(FlaUI.Core.WindowsAPI.VirtualKeyShort.SHIFT, FlaUI.Core.WindowsAPI.VirtualKeyShort.RIGHT);
            WaitUntil(() => Math.Abs(ReadPosition(DPWrapper.Multiview.GetSourcePosition(0)) - 1) <= 0.002,
                "Shift+Right did not seek to 1.000 s (VFR frame 25).");

            DPWrapper.Multiview.StepSourceForward(0);
            // Не ждём правильного значения: на дефектной сборке продолжаем сценарий до экспорта.
            WaitUntil(() => ReadPosition(DPWrapper.Multiview.GetSourcePosition(0)) > 1.005,
                "The local Next frame did not move the source.");
            double localStep = ReadPosition(DPWrapper.Multiview.GetSourcePosition(0));
            DPWrapper.CutInspector.MarkIn();
            WaitUntil(() => Math.Abs(ReadPosition(DPWrapper.CutInspector.MarkInText) - localStep) <= 0.002,
                "Mark in did not capture the source position.");
            double markIn = ReadPosition(DPWrapper.CutInspector.MarkInText);
            SaveUiCapture("DT577-mark-in.png", DPWrapper.GetMainWindow()!);

            // Физическая Right: второй шаг именно из текущего кадра, без программной установки позиции.
            DPWrapper.Require("btnZoomFit").Focus();
            Keyboard.Type(FlaUI.Core.WindowsAPI.VirtualKeyShort.RIGHT);
            WaitUntil(() => ReadPosition(DPWrapper.Multiview.GetSourcePosition(0)) > localStep + 0.005,
                "The keyboard Right did not move the source.");
            double keyboardStep = ReadPosition(DPWrapper.Multiview.GetSourcePosition(0));
            DPWrapper.CutInspector.MarkOut();
            WaitUntil(() => TimecodeValue.TryParse(DPWrapper.CutInspector.MarkOutText, out double value) &&
                Math.Abs(value - keyboardStep) <= 0.002, "Mark out did not capture the source position.");
            double markOut = ReadPosition(DPWrapper.CutInspector.MarkOutText);
            double cutDuration = ReadPosition(DPWrapper.CutInspector.CutDuration);
            SaveUiCapture("DT577-mark-out.png", DPWrapper.GetMainWindow()!);

            DPWrapper.CutInspector.AddSelectedCut();
            DPWrapper.ExportList.Show();
            WaitUntil(() => DPWrapper.ExportList.JobCount == 1, "The VFR cut did not enter the export queue.");
            DPWrapper.SetChecked(DPWrapper.ExportList.GetJobCheckBox(0), true);
            DPWrapper.SetChecked(DPWrapper.ExportList.GetReencodeCheckBox(0), true);
            var container = DPWrapper.Require("cbReencodeContainer").AsComboBox();
            Assert.IsNotNull(container.Select("mp4"), "MP4 was not available for Re-encode.");
            WaitUntil(() => container.SelectedItem?.Name == "mp4", "MP4 was not selected.");
            DPWrapper.ExportList.SetDestination(destination);
            DPWrapper.ExportList.ExportSelectedJobs();
            WaitUntil(() => DPWrapper.ExportList.GetJobState(0).Status is "Done" or "Failed",
                () => $"The VFR export did not finish: {DPWrapper.ExportList.GetJobState(0)}.", 60000);
            var job = DPWrapper.ExportList.GetJobState(0);
            string[] files = Directory.GetFiles(destination, "*.mp4");
            string details = $"Local Next frame: {localStep:0.000} s (expected 1.040); " +
                $"Right: {keyboardStep:0.000} s (expected 1.080); IN/OUT: {markIn:0.000}..{markOut:0.000}; " +
                $"Cut duration: {cutDuration:0.000} s; job: {job}; files: [{string.Join(", ", files)}].";
            Console.WriteLine("DT-577: " + details);
            File.WriteAllText(Path.Combine(DPTestBase.ArtifactsDirectory, "DT577-result.txt"), details);
            SaveUiCapture("DT577-export-result.png", DPWrapper.GetMainWindow()!);

            var problems = new List<string>();
            if (Math.Abs(localStep - 1.040) > 0.002) problems.Add("Local Next frame does not show frame 26's actual position (1.040 s).");
            if (Math.Abs(keyboardStep - 1.080) > 0.002) problems.Add("Right does not show frame 27's actual position (1.080 s).");
            if (Math.Abs(markIn - 1.040) > 0.002 || Math.Abs(markOut - 1.080) > 0.002)
                problems.Add("IN/OUT do not match the selected VFR frames (1.040..1.080 s).");
            if (Math.Abs(cutDuration - 0.040) > 0.002) problems.Add("Cut duration is not 0.040 s.");
            if (Math.Abs(ReadPosition(job.In) - 1.040) > 0.002 || Math.Abs(ReadPosition(job.Out) - 1.080) > 0.002 ||
                Math.Abs(ReadPosition(job.Duration) - 0.040) > 0.002)
                problems.Add("The queued range does not match the selected VFR frames.");
            if (job.Status != "Done") problems.Add($"Re-encode did not succeed: {job.Status}; {job.Error}.");
            if (files.Length != 1 || new FileInfo(files[0]).Length == 0)
                problems.Add("Re-encode did not create one nonempty MP4 file.");
            Assert.AreEqual(0, problems.Count, "DT-577: " + string.Join("; ", problems) + " " + details);
        }

        /// <summary>DT-578: после Export cut поверх источника End, длительность и IN/OUT остаются согласованы.</summary>
        [TestMethod, Timeout(240000)]
        [TestCategory("DT578")]
        public void ExportOverOpenSourceKeepsPositionAndMarksConsistent_DT578()
        {
            DPTestBase.InitializeApplication();
            networkTestFolder = CreateNetworkTestFolder("DT578");
            string probe = Path.Combine(networkTestFolder, "DT578_Probe.mov");
            File.Copy(QaVideo("QA_A_25fps_60s.mov"), probe, false);
            byte[] originalHash = System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(probe));
            LoadLinkedVideo(probe); // Ожидание загрузки 3 с; общий QA_A никогда не перезаписываем.
            Assert.AreEqual(60, DPWrapper.Timeline.GetLaneState(0).Duration, 0.05,
                "DT-578 requires the 60-second QA source copy.");
            SeekLinkedPosition(10);
            DPWrapper.CutInspector.MarkIn();
            WaitUntil(() => ReadPosition(DPWrapper.CutInspector.MarkInText) is > 9 and < 11,
                "Mark in did not capture the position near 10 s.");
            double initialIn = ReadPosition(DPWrapper.CutInspector.MarkInText);
            DPWrapper.Require("btnPlay").Focus();
            for (int second = 1; second <= 2; second++)
            {
                Keyboard.TypeSimultaneously(FlaUI.Core.WindowsAPI.VirtualKeyShort.SHIFT, FlaUI.Core.WindowsAPI.VirtualKeyShort.RIGHT);
                WaitForLinkedPosition(initialIn + second);
            }
            DPWrapper.CutInspector.MarkOut();
            WaitUntil(() => TimecodeValue.TryParse(DPWrapper.CutInspector.MarkOutText, out double value) &&
                Math.Abs(value - initialIn - 2) <= 0.002, "Mark out did not capture the position two seconds after IN.");
            Assert.AreEqual(2, ReadPosition(DPWrapper.CutInspector.CutDuration), 0.002, "Select a two-second cut before replacement.");
            SaveUiCapture("DT578-before-export.png", DPWrapper.GetMainWindow()!);

            ExportCutOverOwnNetworkSource(probe);
            WaitUntil(() => DPWrapper.GetText("txtStatus").StartsWith("Cut exported:", StringComparison.Ordinal) ||
                DPWrapper.GetText("txtStatus").StartsWith("Export failed:", StringComparison.Ordinal),
                () => $"The direct export did not finish: '{DPWrapper.GetText("txtStatus")}'.", 60000);
            string exportStatus = DPWrapper.GetText("txtStatus");
            string rejection = DPWrapper.OkForMessageWindow(exportStatus.StartsWith("Export failed:", StringComparison.Ordinal) ? 5000 : 0);
            SaveUiCapture("DT578-after-export.png", DPWrapper.GetMainWindow()!);
            double fileDuration = ReadVideoDurationSeconds(probe);
            bool unchanged = originalHash.SequenceEqual(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(probe)));

            // Не переоткрываем источник и не нажимаем Stop: это могло бы скрыть устаревшее состояние reader.
            DPWrapper.Transport.PressKey(FlaUI.Core.WindowsAPI.VirtualKeyShort.END);
            DPPositionSamples positions = ObservePlaybackPositions();
            double shownDuration = DPWrapper.Timeline.GetLaneState(0).Duration;
            double markIn = ReadPosition(DPWrapper.CutInspector.MarkInText);
            string outText = DPWrapper.CutInspector.MarkOutText;
            bool hasOut = TimecodeValue.TryParse(outText, out double markOut);
            double effectiveOut = hasOut ? markOut : fileDuration;
            double cutDuration = ReadPosition(DPWrapper.CutInspector.CutDuration);
            string details = $"Source copy: {probe}; export: '{exportStatus}'; rejection: '{rejection}'; unchanged: {unchanged}; " +
                $"file video duration: {fileDuration:0.000} s; shown duration: {shownDuration:0.000} s; " +
                $"after End: {positions} IN: {markIn:0.000}; OUT: '{outText}'; Cut duration: {cutDuration:0.000}.";
            Console.WriteLine("DT-578: " + details);
            File.WriteAllText(Path.Combine(DPTestBase.ArtifactsDirectory, "DT578-result.txt"), details);
            SaveUiCapture("DT578-after-End.png", DPWrapper.GetMainWindow()!);

            var problems = new List<string>();
            if (exportStatus.StartsWith("Export failed:", StringComparison.Ordinal))
            {
                // Явный безопасный отказ экспортировать в используемый исходник — допустимое исправление.
                string error = exportStatus + " " + rejection;
                bool explainsSourceProtection = error.Contains("source", StringComparison.OrdinalIgnoreCase) &&
                    new[] { "same", "overwrit", "in use", "itself", "differ" }.Any(word => error.Contains(word, StringComparison.OrdinalIgnoreCase));
                if (!unchanged || !explainsSourceProtection)
                    problems.Add("Export failed without an explicit, non-destructive refusal to overwrite its source.");
            }
            else if (unchanged || fileDuration is < 1 or > 3)
                problems.Add("The successful export did not replace the source copy with the selected short cut.");
            if (Math.Abs(shownDuration - fileDuration) > 0.05)
                problems.Add("The displayed duration still belongs to the old source.");
            if (positions.Master.Any(position => Math.Abs(position - fileDuration) > 0.05) ||
                positions.Source.Any(position => Math.Abs(position - fileDuration) > 0.05))
                problems.Add("End did not leave both the linked master and source at the actual file boundary.");
            if ((!hasOut && outText != "--:--:--.---") || markIn < 0 || markIn > fileDuration + 0.002 ||
                effectiveOut < markIn || effectiveOut > fileDuration + 0.002)
                problems.Add("IN/OUT are invalid or remain outside the current source duration.");
            if (Math.Abs(cutDuration - Math.Max(0, effectiveOut - markIn)) > 0.002 || cutDuration > fileDuration + 0.002)
                problems.Add("Cut duration does not describe a valid range in the current file.");
            Assert.AreEqual(0, problems.Count, "DT-578: " + string.Join("; ", problems) + " " + details);
        }

        /// <summary>DT-579: центральные Play/Pause Linked-группы не прерывают обратный shuttle Independent B.</summary>
        [DataTestMethod, Timeout(180000)]
        [TestCategory("DT579")]
        [DataRow(true, DisplayName = "DT579: Linked Pause keeps Independent B reversing")]
        [DataRow(false, DisplayName = "DT579: Linked Play keeps Independent B reversing")]
        public void LinkedPlayPauseKeepIndependentReverseShuttle_DT579(bool pauseGroup)
        {
            DPTestBase.InitializeApplication();
            DPTestBase.AddVideo(QaVideo("QA_A_25fps_60s.mov"), QaVideo("QA_B_25fps_90s.mov"));
            Assert.AreEqual(60, DPWrapper.Timeline.GetLaneState(0).Duration, 0.05, "A must be the 60-second QA source.");
            Assert.AreEqual(90, DPWrapper.Timeline.GetLaneState(1).Duration, 0.05, "B must be the 90-second QA source.");
            if (DPWrapper.Timeline.SyncMode != "Align: off")
                DPWrapper.Timeline.ToggleSyncMode();

            // Готовим B около 70 с до любого Play. A при этом ограничен своей длиной 60 с.
            DPWrapper.Timeline.ZoomFit();
            DPWrapper.Timeline.ClickRuler(70);
            WaitUntil(() => ReadPosition(DPWrapper.Multiview.GetSourcePosition(1)) is > 69 and < 71,
                "B did not seek near 70 s before it was unlinked.");
            DPWrapper.SetChecked(DPWrapper.Timeline.GetLinkToggle(1), false);
            DPWrapper.Multiview.SelectSource(0);
            SeekLinkedPosition(10);
            Assert.IsTrue(DPWrapper.IsChecked(DPWrapper.Timeline.GetLinkToggle(0)), "A must remain Linked.");
            Assert.IsFalse(DPWrapper.IsChecked(DPWrapper.Timeline.GetLinkToggle(1)), "B must be Independent before playback starts.");
            Assert.IsTrue(ReadPosition(DPWrapper.Multiview.GetSourcePosition(1)) is > 69 and < 71,
                "Seeking Linked A must leave Independent B near 70 s.");
            if (pauseGroup)
                Assert.IsTrue(PlayAndWaitForMovement(), "A and master must start playing before the Pause scenario.");

            DPWrapper.Multiview.SelectSource(1); // Имя дорожки, без дополнительного seek.
            DPWrapper.Transport.PressKey(FlaUI.Core.WindowsAPI.VirtualKeyShort.KEY_J);
            WaitUntil(() => DPWrapper.Transport.ShuttleState.Contains("◀") && DPWrapper.Transport.ShuttleState.Contains("1x"),
                () => $"Independent B did not enter reverse 1x shuttle: '{DPWrapper.Transport.ShuttleState}'.");
            DPPositionSamples beforeA = ObservePlaybackPositions();
            DPPositionSamples beforeB = ObservePlaybackPositions(1);
            Assert.IsTrue(beforeB.Source[0] - beforeB.Source[^1] >= 0.5 && beforeB.Source.All(position => position > 20 && position < 80),
                $"B must actually reverse away from its boundaries before the central command. {beforeB}");
            Assert.IsTrue(pauseGroup
                ? beforeA.Source[^1] - beforeA.Source[0] >= 0.5 && beforeA.Master[^1] - beforeA.Master[0] >= 0.5 &&
                    beforeB.Master[^1] - beforeB.Master[0] >= 0.5 && beforeB.Master.All(position => position > 5 && position < 45)
                : beforeA.SourceDrift <= 0.002 && beforeA.MasterDrift <= 0.002 && beforeB.MasterDrift <= 0.002 &&
                    beforeA.Source.All(position => position > 9 && position < 11),
                $"Before the central command A must be {(pauseGroup ? "playing away from EOF" : "paused near 10 s")}. A: {beforeA} B: {beforeB}");
            string command = pauseGroup ? "Pause" : "Play";
            SaveUiCapture($"DT579-{command}-before.png", DPWrapper.GetMainWindow()!);

            // Именно центральные кнопки Linked-группы: Space при выбранном B имеет другую область управления.
            if (pauseGroup) DPWrapper.Transport.Pause();
            else DPWrapper.Transport.Play();
            DPPositionSamples afterB = ObservePlaybackPositions(1);
            DPPositionSamples afterA = ObservePlaybackPositions();
            string wheel = DPWrapper.Transport.ShuttleState;
            string details = $"Central {command}; before A: {beforeA} before B: {beforeB} " +
                $"after B: {afterB} after A: {afterA} wheel: '{wheel}'.";
            Console.WriteLine("DT-579: " + details);
            File.WriteAllText(Path.Combine(DPTestBase.ArtifactsDirectory, $"DT579-{command}-positions.txt"), details);
            SaveUiCapture($"DT579-{command}-after.png", DPWrapper.GetMainWindow()!);

            var problems = new List<string>();
            if (afterB.Source[0] - afterB.Source[^1] < 0.5 || beforeB.Source[^1] - afterB.Source[^1] < 0.5)
                problems.Add($"Central {command} stopped Independent B's reverse playback.");
            if (!wheel.Contains("◀") || !wheel.Contains("1x"))
                problems.Add("The Independent reverse 1x shuttle indicator was reset.");
            if (pauseGroup)
            {
                if (afterA.SourceDrift > 0.002 || afterA.MasterDrift > 0.002 || afterB.MasterDrift > 0.002 ||
                    afterA.Source[0] < beforeA.Source[^1] - 0.05)
                    problems.Add("Central Pause did not hold Linked A and master at the paused position.");
            }
            else if (afterA.Source[^1] - afterA.Source[0] < 0.5 || afterA.Master[^1] - afterA.Master[0] < 0.5 ||
                afterB.Master[^1] - afterB.Master[0] < 0.5)
                problems.Add("Central Play did not start Linked A and master.");
            Assert.AreEqual(0, problems.Count, "DT-579: " + string.Join("; ", problems) + " " + details);
        }

        /// <summary>DT-580: экспорт сохраняет ориентацию MOV с поворотом в метаданных.</summary>
        [DataTestMethod, Timeout(180000)]
        [TestCategory("DT580")]
        [DataRow(false, DisplayName = "DT580: Copy export keeps video orientation")]
        [DataRow(true, DisplayName = "DT580: Re-encode MP4 keeps video orientation")]
        public void ExportKeepsVideoOrientation_DT580(bool reencode)
        {
            DPTestBase.InitializeApplication();
            string video = QaVideo("QA_Rotate90_Metadata.mov");
            var source = ReadVideoOrientation(video);
            Assert.IsTrue(source.Width == 640 && source.Height == 360 && source.DisplayWidth == 360 && source.DisplayHeight == 640,
                $"DT-580 needs the fixture with encoded 640x360 and a quarter-turn in metadata. Source: {source}; file: {video}.");
            networkTestFolder = CreateNetworkTestFolder("DT580");
            string destination = Path.Combine(networkTestFolder, "exports");
            Directory.CreateDirectory(destination);
            LoadLinkedVideo(video); // Включает ожидание загрузки 3 с; IN/OUT остаются на весь файл.

            DPWrapper.CutInspector.AddSelectedCut();
            DPWrapper.ExportList.Show();
            WaitUntil(() => DPWrapper.ExportList.JobCount == 1, "The rotation test cut did not enter Export List.");
            Assert.IsTrue(string.Equals(video, DPWrapper.ExportList.GetJobSources(0), StringComparison.OrdinalIgnoreCase),
                "The queued job must contain QA_Rotate90_Metadata.mov.");
            DPWrapper.SetChecked(DPWrapper.ExportList.GetJobCheckBox(0), true);
            DPWrapper.SetChecked(DPWrapper.ExportList.GetReencodeCheckBox(0), reencode);
            if (reencode)
            {
                var container = DPWrapper.Require("cbReencodeContainer").AsComboBox();
                Assert.IsNotNull(container.Select("mp4"), "MP4 was not available for Re-encode.");
                WaitUntil(() => container.SelectedItem?.Name == "mp4", "MP4 was not selected.");
            }
            DPWrapper.ExportList.SetDestination(destination);
            DPWrapper.ExportList.ExportSelectedJobs();
            DPWrapper.ExportList.WaitForDone(0, 60000);

            string[] files = Directory.GetFiles(destination, reencode ? "*.mp4" : "*.mov");
            Assert.AreEqual(1, files.Length, $"DT-580: expected one exported file in {destination}.");
            Assert.IsTrue(new FileInfo(files[0]).Length > 0, $"DT-580: export is empty: {files[0]}.");
            var exported = ReadVideoOrientation(files[0]);
            string details = $"Re-encode: {reencode}; source: {source}; export: {exported}; file: {files[0]}.";
            Console.WriteLine("DT-580: " + details);
            File.WriteAllText(Path.Combine(DPTestBase.ArtifactsDirectory, "DT580-orientation.txt"), details);
            SaveUiCapture("DT580-export-result.png", DPWrapper.GetMainWindow()!);

            // Допускаем как сохранённый Rotation, так и физический поворот кадра с обменом ширины и высоты.
            Assert.AreEqual((source.DisplayWidth, source.DisplayHeight), (exported.DisplayWidth, exported.DisplayHeight),
                "DT-580: export changed the displayed video orientation. " + details);
            if (source.Width == exported.Width && source.Height == exported.Height)
                Assert.AreEqual(source.Rotation, exported.Rotation, 0.01,
                    "DT-580: export changed rotation metadata without changing the encoded dimensions. " + details);
        }

        /// <summary>DT-581: выгрузка длинного Linked B завершает Play, если оставшийся A уже достиг конца.</summary>
        [TestMethod, Timeout(180000)]
        [TestCategory("DT581")]
        public void RemovingLongerLinkedSourceStopsTransportAtRemainingEnd_DT581()
        {
            DPTestBase.InitializeApplication();
            DPTestBase.AddVideo(QaVideo("QA_A_25fps_60s.mov"), QaVideo("QA_B_25fps_90s.mov"));
            CollectionAssert.AreEqual(new[] { "QA_A_25fps_60s.mov", "QA_B_25fps_90s.mov" },
                DPWrapper.Multiview.SourceNames, "The scenario needs A60 followed by B90.");
            double remainingDuration = DPWrapper.Timeline.GetLaneState(0).Duration;
            Assert.AreEqual(60, remainingDuration, 0.05, "A must be the 60-second QA source.");
            Assert.AreEqual(90, DPWrapper.Timeline.GetLaneState(1).Duration, 0.05, "B must be the 90-second QA source.");
            Assert.IsTrue(DPWrapper.IsChecked(DPWrapper.Timeline.GetLinkToggle(0)) &&
                DPWrapper.IsChecked(DPWrapper.Timeline.GetLinkToggle(1)), "Both sources must remain Linked.");
            if (DPWrapper.Timeline.SyncMode != "Align: off")
                DPWrapper.Timeline.ToggleSyncMode();

            // Общая линейка: A уже закончился, а B ещё находится внутри своего файла.
            DPWrapper.Multiview.SelectSource(1);
            DPWrapper.Timeline.ZoomFit();
            DPWrapper.Timeline.ClickRuler(70);
            WaitUntil(() => ReadPosition(DPWrapper.Transport.MasterPosition) is > 69 and < 71 &&
                ReadPosition(DPWrapper.Multiview.GetSourcePosition(1)) is > 69 and < 71 &&
                Math.Abs(ReadPosition(DPWrapper.Multiview.GetSourcePosition(0)) - remainingDuration) <= 0.05,
                "Master and B must seek near 70 s while A holds its end position.");
            DPWrapper.Transport.Play();
            DPPositionSamples before = ObservePlaybackPositions(1);
            Assert.IsTrue(before.Source[^1] - before.Source[0] >= 0.5 &&
                before.Master[^1] - before.Master[0] >= 0.5 &&
                before.Source.All(position => position > 60 && position < 85),
                $"B and master must actually play beyond A's end, away from B's EOF, before removal. {before}");
            Assert.AreEqual(remainingDuration, ReadPosition(DPWrapper.Multiview.GetSourcePosition(0)), 0.05,
                "A must already hold its last frame while B plays.");
            SaveUiCapture("DT581-before-removing-B.png", DPWrapper.GetMainWindow()!);

            // Крестик B в Multiview, без Pause/Stop и без удаления самого файла.
            DPWrapper.Multiview.RemoveSource(1);
            WaitUntil(() => DPWrapper.Multiview.SourceCount == 1 && DPWrapper.Timeline.TrackCount == 1,
                "B was not unloaded from Multiview and Timeline.");
            CollectionAssert.AreEqual(new[] { "QA_A_25fps_60s.mov" }, DPWrapper.Multiview.SourceNames,
                "Only the shorter A must remain after unloading B.");
            Assert.IsTrue(DPWrapper.IsChecked(DPWrapper.Timeline.GetLinkToggle(0)), "A must remain Linked.");
            Thread.Sleep(1000); // Даём асинхронной выгрузке и состоянию транспорта завершиться.
            DPPositionSamples after = ObservePlaybackPositions();
            string wheel = DPWrapper.Transport.ShuttleState;
            string details = $"Before removing B: {before} After removing B: {after} " +
                $"remaining duration: {remainingDuration:0.000} s; wheel: '{wheel}'.";
            Console.WriteLine("DT-581: " + details);
            File.WriteAllText(Path.Combine(DPTestBase.ArtifactsDirectory, "DT581-positions.txt"), details);
            SaveUiCapture("DT581-after-removing-B.png", DPWrapper.GetMainWindow()!);

            var problems = new List<string>();
            if (after.Master.Any(position => Math.Abs(position - remainingDuration) > 0.002) ||
                after.Source.Any(position => Math.Abs(position - remainingDuration) > 0.002))
                problems.Add("The remaining source and master must hold the new 60-second boundary.");
            if (wheel != "STOP")
                problems.Add("Transport remains active after unloading the only Linked source that was still playing.");
            Assert.AreEqual(0, problems.Count, "DT-581: " + string.Join("; ", problems) + " " + details);
        }

        /// <summary>DT-582: экспорт H.264 без Re-encode не сокращает выбранный диапазон между ключевыми кадрами.</summary>
        [TestMethod, Timeout(180000)]
        [TestCategory("DT582")]
        public void H264CopyExportDoesNotTruncateSelectedRange_DT582()
        {
            DPTestBase.InitializeApplication();
            string video = QaVideo(Path.Combine("Export", "H264_LongGOP", "QA_H264_LongGop.mov"));
            Assert.IsTrue(File.Exists(video), $"DT-582 test video is unavailable: {video}");
            // Нужен именно H.264 с ключевыми кадрами на 0 и 4 с; All-Intra скрывает дефект.
            using (var hash = System.Security.Cryptography.SHA256.Create())
            using (var stream = File.OpenRead(video))
                Assert.AreEqual("245DBCD1735E04838A8389B453CC36B6730ED38BB90892F13A5F589F1636CE45",
                    Convert.ToHexString(hash.ComputeHash(stream)), "DT-582 requires the verified long-GOP fixture.");
            LoadLinkedVideo(video); // Обычное ожидание загрузки 3 с.
            Assert.AreEqual(8, DPWrapper.Timeline.GetLaneState(0).Duration, 0.002, "The source must be 8 seconds long.");
            networkTestFolder = CreateNetworkTestFolder("DT582-H264-LongGOP");
            string destination = Path.Combine(networkTestFolder, "exports");
            Directory.CreateDirectory(destination);

            SeekLinkedFrame(1.200, 25);
            DPWrapper.CutInspector.MarkIn();
            WaitUntil(() => Math.Abs(ReadPosition(DPWrapper.CutInspector.MarkInText) - 1.200) <= 0.002,
                "Mark in did not capture 1.200 s.");
            SeekLinkedFrame(5.200, 25);
            DPWrapper.CutInspector.MarkOut();
            WaitUntil(() => TimecodeValue.TryParse(DPWrapper.CutInspector.MarkOutText, out double value) &&
                Math.Abs(value - 5.200) <= 0.002, "Mark out did not capture 5.200 s.");
            Assert.AreEqual(4, ReadPosition(DPWrapper.CutInspector.CutDuration), 0.002,
                "Cut duration must show the selected 4-second range.");

            DPWrapper.CutInspector.AddSelectedCut();
            DPWrapper.ExportList.Show();
            WaitUntil(() => DPWrapper.ExportList.JobCount == 1, "The long-GOP cut did not enter Export List.");
            Assert.IsTrue(string.Equals(video, DPWrapper.ExportList.GetJobSources(0), StringComparison.OrdinalIgnoreCase),
                "The queued job must contain the long-GOP source.");
            var range = DPWrapper.ExportList.GetJobRange(0);
            Assert.AreEqual(1.200, ReadPosition(range.In), 0.002, "The queued IN must remain 1.200 s.");
            Assert.AreEqual(5.200, ReadPosition(range.Out), 0.002, "The queued OUT must remain 5.200 s.");
            Assert.AreEqual(4, ReadPosition(range.Duration), 0.002, "The queued duration must remain 4 seconds.");
            DPWrapper.SetChecked(DPWrapper.ExportList.GetJobCheckBox(0), true);
            DPWrapper.SetChecked(DPWrapper.ExportList.GetReencodeCheckBox(0), false);
            DPWrapper.ExportList.SetDestination(destination);
            SaveUiCapture("DT582-selected-range.png", DPWrapper.GetMainWindow()!);
            DPWrapper.ExportList.ExportSelectedJobs();
            WaitUntil(() => DPWrapper.ExportList.GetJobState(0).Status is "Done" or "Failed",
                () => $"DT-582: export did not finish: {DPWrapper.ExportList.GetJobState(0)}.", 60000);
            var job = DPWrapper.ExportList.GetJobState(0);
            SaveUiCapture("DT582-export-result.png", DPWrapper.GetMainWindow()!);
            Assert.AreEqual("Done", job.Status, $"DT-582: export failed: {job.Error}");

            string[] files = Directory.GetFiles(destination, "*.mov");
            Assert.AreEqual(1, files.Length, $"DT-582: expected one MOV in {destination}.");
            Assert.IsTrue(new FileInfo(files[0]).Length > 0, $"DT-582: exported file is empty: {files[0]}.");
            double duration = ReadVideoDurationSeconds(files[0]);
            long frames = ReadVideoFrameCount(files[0]);
            string details = $"Source: {video}; job: {job}; exported video: {duration:0.000} s / {frames} frames; " +
                $"expected: 4.000 s / 100 frames at 25 fps; file: {files[0]}.";
            Console.WriteLine("DT-582: " + details);
            File.WriteAllText(Path.Combine(DPTestBase.ArtifactsDirectory, "DT582-export-media.txt"), details);

            var problems = new List<string>();
            if (Math.Abs(duration - 4) > 0.002)
                problems.Add("The exported video duration does not match the selected 4-second range.");
            if (frames != 100)
                problems.Add("The exported video does not contain the selected 100 frames.");
            Assert.AreEqual(0, problems.Count, "DT-582: " + string.Join("; ", problems) + " " + details);
        }

        /// <summary>DT-583: экспорт полного файла сохраняет обе отдельные аудиодорожки.</summary>
        [DataTestMethod, Timeout(180000)]
        [TestCategory("DT583")]
        [DataRow(false, DisplayName = "DT583: Copy export keeps both audio tracks")]
        [DataRow(true, DisplayName = "DT583: Re-encode MP4 keeps both audio tracks")]
        public void ExportKeepsBothAudioTracks_DT583(bool reencode)
        {
            DPTestBase.InitializeApplication();
            string video = QaVideo(Path.Combine("Export", "AudioTracks", "QA_TwoStereoAudioTracks.mov"));
            Assert.IsTrue(File.Exists(video), $"DT-583 test video is unavailable: {video}");
            var source = ReadExportMediaInfo(video);
            Assert.AreEqual(1, source.VideoStreams, "The fixture must contain one video stream.");
            Assert.AreEqual(2, source.AudioStreams, "DT-583 requires the fixture with two separate stereo audio tracks.");
            LoadLinkedVideo(video); // Обычное ожидание загрузки 3 с; вырезка на весь файл.
            networkTestFolder = CreateNetworkTestFolder("DT583-AudioTracks");
            string destination = Path.Combine(networkTestFolder, "exports");
            Directory.CreateDirectory(destination);

            DPWrapper.CutInspector.AddSelectedCut();
            DPWrapper.ExportList.Show();
            WaitUntil(() => DPWrapper.ExportList.JobCount == 1, "The audio-track test cut did not enter Export List.");
            Assert.IsTrue(string.Equals(video, DPWrapper.ExportList.GetJobSources(0), StringComparison.OrdinalIgnoreCase),
                "The queued job must contain QA_TwoStereoAudioTracks.mov.");
            var range = DPWrapper.ExportList.GetJobRange(0);
            Assert.AreEqual(0, ReadPosition(range.In), 0.002, "The full-file cut must start at zero.");
            Assert.AreEqual(4, ReadPosition(range.Out), 0.002, "The full-file cut must end at 4 seconds.");
            Assert.AreEqual(4, ReadPosition(range.Duration), 0.002, "The queued duration must be 4 seconds.");
            DPWrapper.SetChecked(DPWrapper.ExportList.GetJobCheckBox(0), true);
            DPWrapper.SetChecked(DPWrapper.ExportList.GetReencodeCheckBox(0), reencode);
            if (reencode)
            {
                var container = DPWrapper.Require("cbReencodeContainer").AsComboBox();
                Assert.IsNotNull(container.Select("mp4"), "MP4 was not available for Re-encode.");
                WaitUntil(() => container.SelectedItem?.Name == "mp4", "MP4 was not selected.");
            }
            DPWrapper.ExportList.SetDestination(destination);
            DPWrapper.ExportList.ExportSelectedJobs();
            DPWrapper.ExportList.WaitForDone(0, 60000);

            string mode = reencode ? "Reencode-MP4" : "Copy-MOV";
            SaveUiCapture($"DT583-{mode}-result.png", DPWrapper.GetMainWindow()!);
            string[] files = Directory.GetFiles(destination, reencode ? "*.mp4" : "*.mov");
            Assert.AreEqual(1, files.Length, $"DT-583: expected one exported file in {destination}.");
            Assert.IsTrue(new FileInfo(files[0]).Length > 0, $"DT-583: exported file is empty: {files[0]}.");
            var exported = ReadExportMediaInfo(files[0]);
            string details = $"Mode: {mode}; source audio streams: {source.AudioStreams}; " +
                $"exported audio streams: {exported.AudioStreams}; exported video streams: {exported.VideoStreams}; " +
                $"job: {DPWrapper.ExportList.GetJobState(0)}; source: {video}; file: {files[0]}.";
            Console.WriteLine("DT-583: " + details);
            File.WriteAllText(Path.Combine(DPTestBase.ArtifactsDirectory, $"DT583-{mode}-audio-tracks.txt"), details);

            Assert.AreEqual(1, exported.VideoStreams, "DT-583: export lost the video stream. " + details);
            Assert.AreEqual(source.AudioStreams, exported.AudioStreams,
                "DT-583: export must preserve both separate audio tracks. " + details);
        }

        /// <summary>DT-584: Copy-экспорт MKV и TS создаёт файл в исходном контейнере без ошибки.</summary>
        [DataTestMethod, Timeout(180000)]
        [TestCategory("DT584")]
        [DataRow("mkv", DisplayName = "DT584: MKV copy export succeeds")]
        [DataRow("ts", DisplayName = "DT584: TS copy export succeeds")]
        public void MkvAndTsCopyExportSucceeds_DT584(string extension)
        {
            DPTestBase.InitializeApplication();
            string video = QaVideo(Path.Combine("Export", "Containers", $"QA_H264_25fps_4s.{extension}"));
            Assert.IsTrue(File.Exists(video), $"DT-584 test video is unavailable: {video}");
            var source = ReadExportMediaInfo(video);
            Assert.AreEqual(1, source.VideoStreams, "The fixture must contain one video stream.");
            Assert.AreEqual(1, source.AudioStreams, "The fixture must contain one audio stream.");
            LoadLinkedVideo(video); // Обычное ожидание загрузки 3 с; IN/OUT не устанавливаем.
            double sourceDuration = DPWrapper.Timeline.GetLaneState(0).Duration;
            Assert.IsTrue(sourceDuration is > 3.9 and < 4.1, "The fixture must be the short 4-second source.");
            networkTestFolder = CreateNetworkTestFolder($"DT584-Containers-{extension.ToUpperInvariant()}");
            string destination = Path.Combine(networkTestFolder, "exports");
            Directory.CreateDirectory(destination);

            DPWrapper.CutInspector.AddSelectedCut();
            DPWrapper.ExportList.Show();
            WaitUntil(() => DPWrapper.ExportList.JobCount == 1, "The container test cut did not enter Export List.");
            Assert.IsTrue(string.Equals(video, DPWrapper.ExportList.GetJobSources(0), StringComparison.OrdinalIgnoreCase),
                "The queued job must contain the selected MKV/TS source.");
            var range = DPWrapper.ExportList.GetJobRange(0);
            Assert.AreEqual(0, ReadPosition(range.In), 0.002, "The full-file cut must start at zero.");
            Assert.AreEqual(sourceDuration, ReadPosition(range.Out), 0.002, "The full-file cut must end at the source boundary.");
            DPWrapper.SetChecked(DPWrapper.ExportList.GetJobCheckBox(0), true);
            DPWrapper.SetChecked(DPWrapper.ExportList.GetReencodeCheckBox(0), false);
            DPWrapper.ExportList.SetDestination(destination);
            DPWrapper.ExportList.ExportSelectedJobs();
            // Failed — результат проверяемого сценария: сохраняем диагностику до утверждения об успехе.
            WaitUntil(() => DPWrapper.ExportList.GetJobState(0).Status is "Done" or "Failed",
                () => $"DT-584: export did not finish: {DPWrapper.ExportList.GetJobState(0)}.", 60000);
            var job = DPWrapper.ExportList.GetJobState(0);
            string[] files = Directory.GetFiles(destination);
            string details = $"Copy-{extension.ToUpperInvariant()}; source: {video}; job: {job}; " +
                $"destination: {destination}; files: [{string.Join(", ", files)}].";
            string artifactName = $"DT584-Copy-{extension.ToUpperInvariant()}";
            Console.WriteLine("DT-584: " + details);
            File.WriteAllText(Path.Combine(DPTestBase.ArtifactsDirectory, artifactName + ".txt"), details);
            SaveUiCapture(artifactName + ".png", DPWrapper.GetMainWindow()!);

            Assert.AreEqual("Done", job.Status, "DT-584: Copy export must succeed. " + details);
            Assert.IsTrue(string.IsNullOrWhiteSpace(job.Error), "DT-584: successful export must not report an error. " + details);
            Assert.AreEqual(1, files.Length, "DT-584: expected one exported file. " + details);
            Assert.IsTrue(string.Equals(Path.GetExtension(video), Path.GetExtension(files[0]), StringComparison.OrdinalIgnoreCase),
                "DT-584: Copy export must keep the original file extension. " + details);
            Assert.IsTrue(new FileInfo(files[0]).Length > 0, "DT-584: the exported file is empty. " + details);
            var exported = ReadExportMediaInfo(files[0]);
            Console.WriteLine($"DT-584: source media: {source}; exported media: {exported}.");
            Assert.AreEqual(source.Format, exported.Format, "DT-584: Copy export changed the container. " + details);
            Assert.AreEqual(source.VideoStreams, exported.VideoStreams, "DT-584: export lost the video stream. " + details);
            Assert.AreEqual(source.AudioStreams, exported.AudioStreams, "DT-584: export lost the audio stream. " + details);
        }

        /// <summary>DT-587: после перехода в Multiview видимое выделение Archive соответствует загружаемым файлам.</summary>
        [TestMethod, Timeout(180000)]
        [TestCategory("DT587")]
        public void ArchiveSelectionSurvivesSwitchToMultiview_DT587()
        {
            DPTestBase.InitializeApplication();
            string folder = QaVideo(Path.Combine("Playback", "AspectRatio"));
            string[] names = { "QA_SquarePixel_1024x576_Control.mov", "QA_Anamorphic_720x576_SAR64-45.mov" };
            foreach (string name in names)
                Assert.IsTrue(File.Exists(Path.Combine(folder, name)), $"DT-587 test video is unavailable: {Path.Combine(folder, name)}");
            Assert.AreEqual(0, DPWrapper.Multiview.SourceCount, "Multiview must be empty before loading from Archive.");
            DPWrapper.Archive.OpenSearch();
            DPWrapper.Archive.AddRoot(folder);
            WaitForArchiveResults(names);

            DPWrapper.Archive.SelectResult(names[0]);
            DPWrapper.Archive.AddResultToSelection(names[1]);
            WaitUntil(() => DPWrapper.Archive.GetResultSelectionState().Selected == names.Length,
                "Both central Archive cards must be selected before switching to Multiview.");
            var fullSelection = DPWrapper.Archive.GetResultSelectionState();
            SaveUiCapture("DT587-full-archive-selection.png", DPWrapper.GetMainWindow()!);

            DPWrapper.MainMenu.ShowPane(DPWrapper.Pane.Multiview);
            WaitUntil(() => !DPWrapper.Require("lstArchive").IsOffscreen && DPWrapper.Require("btnLoadSelected").IsEnabled,
                "The compact Archive must be visible and ready after switching to Multiview.");
            Thread.Sleep(300); // Даём завершиться layout/binding; ожидаемое количество выбранных карточек здесь не ждём.
            // Не кликаем карточки и не вызываем подготовку прокрутки: это сбросило бы скрытый выбор и замаскировало баг.
            int compactSelected = DPWrapper.Archive.GetNavigatorSelectionCount();
            SaveUiCapture("DT587-compact-archive-selection.png", DPWrapper.GetMainWindow()!);
            DPWrapper.Archive.LoadNavigatorSelected();
            bool loadedBoth = DPWrapper.Multiview.WaitForSources(names.Length, 20000);
            Thread.Sleep(3000); // Обычное ожидание загрузки видео после открытия из Archive.
            string[] loaded = DPWrapper.Multiview.SourceNames;
            string details = $"Full Archive selection: {fullSelection}; compact selected before Load selected: {compactSelected}; " +
                $"expected: [{string.Join(", ", names)}]; loaded: [{string.Join(", ", loaded)}]; " +
                $"both sources appeared: {loadedBoth}; status: '{DPWrapper.GetText("txtStatus")}'.";
            Console.WriteLine("DT-587: " + details);
            File.WriteAllText(Path.Combine(DPTestBase.ArtifactsDirectory, "DT587-archive-selection.txt"), details);
            SaveUiCapture("DT587-loaded-sources.png", DPWrapper.GetMainWindow()!);

            var problems = new List<string>();
            if (compactSelected != names.Length)
                problems.Add("Switching to Multiview did not preserve both visibly selected Archive cards.");
            if (!loadedBoth || !names.OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
                .SequenceEqual(loaded.OrderBy(name => name, StringComparer.OrdinalIgnoreCase), StringComparer.OrdinalIgnoreCase))
                problems.Add("Load selected did not open exactly the two previously selected recordings.");
            if (compactSelected != loaded.Length)
                problems.Add("The number of opened recordings does not match the compact Archive selection.");
            Assert.AreEqual(0, problems.Count, "DT-587: " + string.Join("; ", problems) + " " + details);
        }

        /// <summary>DT-588: Align timecode учитывает Drop Frame при переходе через границу минуты.</summary>
        [TestMethod, Timeout(180000)]
        [TestCategory("DT588")]
        public void DropFrameTimecodeAlignmentKeepsOneFrameOffset_DT588()
        {
            const double frameSeconds = 1001.0 / 30000;
            const double tolerance = 0.002; // Счётчики UI округлены до миллисекунд.
            string folder = QaVideo(Path.Combine("Playback", "DropFrame"));
            string[] names = { "QA_DF_2997_A_Start_00-00-59-29.mov", "QA_DF_2997_B_Start_00-01-00-02.mov" };

            DPTestBase.InitializeApplication();
            DPTestBase.AddVideo(names.Select(name => Path.Combine(folder, name)).ToArray());
            CollectionAssert.AreEqual(names, DPWrapper.Multiview.SourceNames, "The Drop Frame sources must be loaded in A/B order.");
            for (int source = 0; source < names.Length; source++)
                DPWrapper.SetChecked(DPWrapper.Timeline.GetLinkToggle(source), true);
            DPWrapper.Multiview.SelectSource(0);
            if (!DPWrapper.Timeline.SyncMode.Contains("timecode", StringComparison.OrdinalIgnoreCase))
                DPWrapper.Timeline.ToggleSyncMode();
            WaitUntil(() => DPWrapper.Timeline.SyncMode.Contains("timecode", StringComparison.OrdinalIgnoreCase),
                "Align: timecode was not enabled.");

            SeekLinkedPosition(2); // Приблизительный клик: 2 с не являются точной границей кадра 30000/1001 FPS.
            WaitUntil(() => ReadPosition(DPWrapper.Multiview.GetSourcePosition(1)) > 1.5 &&
                ReadPosition(DPWrapper.Multiview.GetSourcePosition(1)) < 2.5,
                "Source B did not seek near two seconds before the frame step.");
            double beforeA = ReadPosition(DPWrapper.Multiview.GetSourcePosition(0));
            double beforeB = ReadPosition(DPWrapper.Multiview.GetSourcePosition(1));
            DPWrapper.Transport.StepForward();
            WaitForLinkedPosition(beforeA + frameSeconds);
            WaitUntil(() => ReadPosition(DPWrapper.Multiview.GetSourcePosition(1)) > beforeB + 0.005,
                "Source B did not advance after the central Step forward.");

            double positionA = ReadPosition(DPWrapper.Multiview.GetSourcePosition(0));
            double positionB = ReadPosition(DPWrapper.Multiview.GetSourcePosition(1));
            double offset = positionA - positionB;
            // В DF после 00:00:59;29 идёт 00:01:00;02: старт B позже старта A ровно на один реальный кадр.
            // Проверяем разницу счётчиков, не требуя точного времени клика или распознавания номера кадра в превью.
            string details = $"A start TC: 00:00:59;29; B start TC: 00:01:00;02; rate: 30000/1001 FPS; " +
                $"master: {DPWrapper.Transport.MasterPosition}; A: {positionA:0.000} s; B: {positionB:0.000} s; " +
                $"A-B: {offset:0.000000} s; expected: {frameSeconds:0.000000} s; tolerance: {tolerance:0.000} s; " +
                $"fixtures: {folder}.";
            Console.WriteLine("DT-588: " + details);
            File.WriteAllText(Path.Combine(DPTestBase.ArtifactsDirectory, "DT588-drop-frame-alignment.txt"), details);
            SaveUiCapture("DT588-drop-frame-alignment.png", DPWrapper.GetMainWindow()!);

            Assert.AreEqual(frameSeconds, offset, tolerance,
                "DT-588: Align timecode must keep a one-frame offset across the Drop Frame minute boundary. " + details);
        }

        /// <summary>DT-589: Re-encode в MXF преобразует звук 44,1 кГц в поддерживаемые 48 кГц.</summary>
        [TestMethod, Timeout(180000)]
        [TestCategory("DT589")]
        public void MxfReencodeSupports44100HzAudio_DT589()
        {
            DPTestBase.InitializeApplication();
            string video = QaVideo(Path.Combine("Export", "MXF_AudioRates", "QA_720p25_Audio44100.mov"));
            Assert.IsTrue(File.Exists(video), $"DT-589 test video is unavailable: {video}");
            var source = Helpers.GetMediaInfo(video);
            Assert.AreEqual("44100", source.audioSamplingRate, "DT-589 requires the fixture with 44.1 kHz audio.");
            Assert.AreEqual("2", source.audioChannels, "The test fixture must contain stereo audio.");
            LoadLinkedVideo(video); // Обычное ожидание загрузки 3 с; вырезка на весь файл.
            networkTestFolder = CreateNetworkTestFolder("DT589-MXF-Audio44100");
            string destination = Path.Combine(networkTestFolder, "exports");
            Directory.CreateDirectory(destination);

            DPWrapper.CutInspector.AddSelectedCut();
            DPWrapper.ExportList.Show();
            WaitUntil(() => DPWrapper.ExportList.JobCount == 1, "The 44.1 kHz test cut did not enter Export List.");
            Assert.IsTrue(string.Equals(video, DPWrapper.ExportList.GetJobSources(0), StringComparison.OrdinalIgnoreCase),
                "The queued job must contain the selected 44.1 kHz source.");
            var range = DPWrapper.ExportList.GetJobRange(0);
            Assert.AreEqual(0, ReadPosition(range.In), 0.002, "The full-file cut must start at zero.");
            Assert.AreEqual(4, ReadPosition(range.Out), 0.002, "The full-file cut must end at 4 seconds.");
            Assert.AreEqual(4, ReadPosition(range.Duration), 0.002, "The queued duration must be 4 seconds.");
            DPWrapper.SetChecked(DPWrapper.ExportList.GetJobCheckBox(0), true);
            DPWrapper.SetChecked(DPWrapper.ExportList.GetReencodeCheckBox(0), true);
            var container = DPWrapper.Require("cbReencodeContainer").AsComboBox();
            Assert.IsNotNull(container.Select("mxf"), "MXF was not available for Re-encode.");
            WaitUntil(() => container.SelectedItem?.Name == "mxf", "MXF was not selected.");
            DPWrapper.ExportList.SetDestination(destination);
            DPWrapper.ExportList.ExportSelectedJobs();
            // Failed — проверяемый дефект; фиксируем результат до утверждения об успехе.
            WaitUntil(() => DPWrapper.ExportList.GetJobState(0).Status is "Done" or "Failed",
                () => $"DT-589: export did not finish: {DPWrapper.ExportList.GetJobState(0)}.", 60000);

            var job = DPWrapper.ExportList.GetJobState(0);
            string[] files = Directory.GetFiles(destination);
            string details = $"Re-encode MXF; source audio: {source.audioSamplingRate} Hz / {source.audioChannels} channels; " +
                $"source: {video}; job: {job}; destination: {destination}; files: [{string.Join(", ", files)}].";
            string artifact = Path.Combine(DPTestBase.ArtifactsDirectory, "DT589-MXF-Audio44100.txt");
            Console.WriteLine("DT-589: " + details);
            File.WriteAllText(artifact, details);
            SaveUiCapture("DT589-MXF-Audio44100.png", DPWrapper.GetMainWindow()!);

            Assert.AreEqual("Done", job.Status, "DT-589: MXF Re-encode must succeed for 44.1 kHz input audio. " + details);
            Assert.IsTrue(string.IsNullOrWhiteSpace(job.Error), "DT-589: successful export must not report an error. " + details);
            Assert.AreEqual(1, files.Length, "DT-589: expected one exported MXF file. " + details);
            Assert.IsTrue(string.Equals(".mxf", Path.GetExtension(files[0]), StringComparison.OrdinalIgnoreCase),
                "DT-589: the export must use the selected MXF extension. " + details);
            Assert.IsTrue(new FileInfo(files[0]).Length > 0, "DT-589: the exported MXF is empty. " + details);
            var exported = ReadExportMediaInfo(files[0]);
            var outputAudio = Helpers.GetMediaInfo(files[0]);
            string mediaDetails = $"Exported media: {exported}; audio: {outputAudio.audioSamplingRate} Hz / {outputAudio.audioChannels} channels.";
            Console.WriteLine("DT-589: " + mediaDetails);
            File.AppendAllText(artifact, Environment.NewLine + mediaDetails);
            Assert.AreEqual("MXF", exported.Format, "DT-589: the exported file must be an MXF container. " + details);
            Assert.AreEqual(1, exported.VideoStreams, "DT-589: export lost the video stream. " + details);
            Assert.AreEqual(1, exported.AudioStreams, "DT-589: export lost the audio stream. " + details);
            Assert.AreEqual(4000, exported.DurationMilliseconds, 40, "DT-589: export must preserve the full 4-second range. " + details);
            Assert.AreEqual("48000", outputAudio.audioSamplingRate, "DT-589: MXF audio must be converted to 48 kHz. " + mediaDetails);
            Assert.AreEqual("2", outputAudio.audioChannels, "DT-589: export must preserve stereo audio. " + mediaDetails);
        }

        /// <summary>DT-591: Re-encode MP4 сохраняет цвета исходного SD-видео с матрицей BT.709.</summary>
        [TestMethod, Timeout(180000)]
        [TestCategory("DT591")]
        public void Mp4ReencodeKeepsSourceColors_DT591()
        {
            DPTestBase.InitializeApplication();
            string video = QaVideo(Path.Combine("Export", "ColorRange", "QA_BT709_ColorBars_SD.mov"));
            Assert.IsTrue(File.Exists(video), $"DT-591 test video is unavailable: {video}");
            // Координаты плашек относятся к проверенному статичному SD-источнику BT.709.
            using (var hash = System.Security.Cryptography.SHA256.Create())
            using (var stream = File.OpenRead(video))
                Assert.AreEqual("AA4F5250DFEC4AAF647BB81758D83F8A254563C92B27FE5F04A871EBD6AEF2F9",
                    Convert.ToHexString(hash.ComputeHash(stream)), "DT-591 requires the verified BT.709 color-bars fixture.");
            using Bitmap original = DecodeVideoFrame(video, 1, "DT591-original-frame.png");
            Assert.AreEqual((640, 360), (original.Width, original.Height), "The color-bars fixture must be 640x360.");
            LoadLinkedVideo(video); // Включает ожидание загрузки 3 с; диапазон на весь файл.
            networkTestFolder = CreateNetworkTestFolder("DT591-MP4-Colors");
            string destination = Path.Combine(networkTestFolder, "exports");
            Directory.CreateDirectory(destination);

            DPWrapper.CutInspector.AddSelectedCut();
            DPWrapper.ExportList.Show();
            WaitUntil(() => DPWrapper.ExportList.JobCount == 1, "The color-bars cut did not enter Export List.");
            var range = DPWrapper.ExportList.GetJobRange(0);
            Assert.AreEqual(0, ReadPosition(range.In), 0.002, "The full-file cut must start at zero.");
            Assert.AreEqual(4, ReadPosition(range.Out), 0.002, "The full-file cut must end at 4 seconds.");
            DPWrapper.SetChecked(DPWrapper.ExportList.GetJobCheckBox(0), true);
            DPWrapper.SetChecked(DPWrapper.ExportList.GetReencodeCheckBox(0), true);
            var container = DPWrapper.Require("cbReencodeContainer").AsComboBox();
            Assert.IsNotNull(container.Select("mp4"), "MP4 was not available for Re-encode.");
            WaitUntil(() => container.SelectedItem?.Name == "mp4", "MP4 was not selected.");
            DPWrapper.ExportList.SetDestination(destination);
            DPWrapper.ExportList.ExportSelectedJobs();
            DPWrapper.ExportList.WaitForDone(0, 60000);
            SaveUiCapture("DT591-export-result.png", DPWrapper.GetMainWindow()!);

            string[] files = Directory.GetFiles(destination, "*.mp4");
            Assert.AreEqual(1, files.Length, $"DT-591: expected one exported MP4 in {destination}.");
            Assert.IsTrue(new FileInfo(files[0]).Length > 0, $"DT-591: exported MP4 is empty: {files[0]}.");
            using Bitmap exported = DecodeVideoFrame(files[0], 1, "DT591-exported-frame.png");
            Assert.AreEqual((original.Width, original.Height), (exported.Width, exported.Height),
                "DT-591: export changed the frame dimensions.");

            // Сравниваем только внутренние участки полос. Допуск учитывает потери сжатия;
            // известная ошибка матрицы даёт до 36 уровней, а не обычные 1–2 уровня.
            const int tolerance = 8;
            var patches = new (string Name, int X)[] { ("White", 45), ("Yellow", 137), ("Cyan", 229),
                ("Green", 321), ("Magenta", 413), ("Red", 505), ("Blue", 597) };
            var measurements = new List<string>();
            int maximumDifference = 0;
            foreach (var patch in patches)
            {
                Color before = ReadMeanPatchColor(original, patch.X, 100);
                Color after = ReadMeanPatchColor(exported, patch.X, 100);
                int difference = Math.Max(Math.Abs(before.R - after.R),
                    Math.Max(Math.Abs(before.G - after.G), Math.Abs(before.B - after.B)));
                maximumDifference = Math.Max(maximumDifference, difference);
                measurements.Add($"{patch.Name}: RGB ({before.R},{before.G},{before.B}) -> " +
                    $"({after.R},{after.G},{after.B}), max difference {difference}.");
            }
            string details = $"Source: {video}; export: {files[0]}; frame at 1 s; mean RGB of 9x9 patches; " +
                $"maximum component difference: {maximumDifference}; tolerance: {tolerance}/255.{Environment.NewLine}" +
                string.Join(Environment.NewLine, measurements);
            Console.WriteLine("DT-591: " + details);
            File.WriteAllText(Path.Combine(DPTestBase.ArtifactsDirectory, "DT591-color-comparison.txt"), details);
            Assert.IsTrue(maximumDifference <= tolerance,
                "DT-591: Re-encode MP4 changed the source colors beyond the compression tolerance. " + details);
        }

        /// <summary>DT-592: после очистки интервала режим One picture per shot сохраняется с любой вкладки Settings.</summary>
        [DataTestMethod, Timeout(120000)]
        [TestCategory("DT592")]
        [DataRow(false, DisplayName = "DT592: One picture per shot saves after clearing the interval")]
        [DataRow(true, DisplayName = "DT592: disabled AI interval does not block saving Decoding")]
        public void ShotSamplingSavesAfterClearingInterval_DT592(bool saveFromDecoding)
        {
            DPTestBase.InitializeApplication();
            try
            {
                AutomationElement settings = DPWrapper.MainMenu.OpenAiSettings();
                var sampling = DPWrapper.Require("cbAiIndexingMode", settings).AsComboBox();
                string licenseStatus = DPWrapper.FindById("txtAiLicenseStatus", settings)?.Name ?? "";
                if (!sampling.IsEnabled && licenseStatus.Contains("AI Search edition license", StringComparison.OrdinalIgnoreCase))
                    Assert.Inconclusive("DT-592 requires a license that allows editing AI Search settings. " + licenseStatus);
                Assert.IsTrue(sampling.IsEnabled, "AI sampling must be editable before starting DT-592.");
                Assert.IsNotNull(sampling.Select("Every N seconds"), "The interval sampling mode was not available.");
                WaitUntil(() => sampling.SelectedItem?.Name == "Every N seconds", "Every N seconds was not selected.");

                AutomationElement interval = DPWrapper.Require("tbAiSampleInterval", settings);
                Assert.IsTrue(interval.IsEnabled, "Picture every, seconds must be editable in interval mode.");
                DPWrapper.SetText(interval, "");
                WaitUntil(() => ReadTextValue(interval) == "", "The picture interval was not cleared.");
                Assert.IsNotNull(sampling.Select("One picture per shot"), "The shot sampling mode was not available.");
                WaitUntil(() => sampling.SelectedItem?.Name == "One picture per shot" && !interval.IsEnabled,
                    "One picture per shot must disable the unused picture interval.");
                // Допускаем исправление, которое подставит число при смене режима: проверяем успешный Save, а не способ исправления.
                string disabledInterval = ReadTextValue(interval);
                bool? expectedHardwareDecoding = null;
                if (saveFromDecoding)
                {
                    DPWrapper.Invoke(DPWrapper.Require("tabDecoding", settings));
                    AutomationElement gpu = DPWrapper.Require("chkHardwareDecoding", settings);
                    expectedHardwareDecoding = !DPWrapper.IsChecked(gpu);
                    DPWrapper.SetChecked(gpu, expectedHardwareDecoding.Value);
                }
                string variant = saveFromDecoding ? "Decoding" : "AI-Search";
                SaveUiCapture($"DT592-{variant}-before-save.png", settings);
                DPWrapper.Invoke(DPWrapper.Require("btnSaveSettings", settings));
                var result = WaitForSettingsSaveResult();
                string details = $"Save from: {variant}; Sampling: One picture per shot; disabled interval: '{disabledInterval}'; " +
                    $"Settings closed: {result.Closed}; heading: '{result.Heading}'; message: '{result.Message}'.";
                Console.WriteLine("DT-592: " + details);
                File.WriteAllText(Path.Combine(DPTestBase.ArtifactsDirectory, $"DT592-{variant}-save-result.txt"), details);
                SaveUiCapture($"DT592-{variant}-after-save.png",
                    DPWrapper.WaitForWindow("Settings", 0) ?? DPWrapper.GetMainWindow()!);
                Assert.IsTrue(result.Closed,
                    "DT-592: the disabled AI interval must not block saving One picture per shot or another Settings tab. " + details);

                Assert.IsTrue(File.Exists(DPWrapper.SettingsFile), "Save closed Settings without writing its configuration.");
                using var saved = System.Text.Json.JsonDocument.Parse(File.ReadAllText(DPWrapper.SettingsFile));
                Assert.AreEqual("scene", saved.RootElement.GetProperty("AiSearchIndexingMode").GetString(),
                    "DT-592: One picture per shot was not saved. " + details);
                if (expectedHardwareDecoding.HasValue)
                    Assert.AreEqual(expectedHardwareDecoding.Value,
                        saved.RootElement.GetProperty("IsHardwareDecodingEnabled").GetBoolean(),
                        "DT-592: the Decoding change was not saved together with the shot sampling mode. " + details);
            }
            finally { CloseSettingsAfterTest(); }
        }

        /// <summary>DT-593: закрытие во время восстановления не сокращает ранее сохранённую сессию.</summary>
        [TestMethod, Timeout(240000)]
        [TestCategory("DT593")]
        public void InterruptedSessionRestoreKeepsAllSources_DT593()
        {
            DPTestBase.InitializeApplication();
            networkTestFolder = CreateNetworkTestFolder("DT593-Session-Restore");
            string video = QaVideo(@"Export\AudioTracks\QA_TwoStereoAudioTracks.mov");
            Assert.IsTrue(File.Exists(video), "The short session-restore test video is not available: " + video);
            var expected = Enumerable.Range(1, 40).Select(number => new DPSessionSource(
                Path.Combine(networkTestFolder, $"Camera_{number:00}_4s.mov"), number % 2 == 1)).ToArray();
            foreach (DPSessionSource source in expected)
                File.Copy(video, source.FilePath);

            // Подготовка; решающий перезапуск ниже использует сессию, сохранённую самим приложением.
            CloseSessionWindowAndWait();
            ConfigureSessionForRestore(expected);
            Assert.IsNotNull(DPWrapper.LaunchDP(), "Direct Play did not open the prepared session.");
            DPWrapper.ContinueTrial();
            WaitForSessionRestore(expected.Length);
            DPTestBase.WaitForVideoLoad();
            CloseSessionWindowAndWait();
            DPSessionSource[] before = ReadSavedSession("DT593-session-before-interrupted-restore.json");
            CollectionAssert.AreEquivalent(expected, before, "The control session must save all 40 sources and their Link states.");

            string? statusAtClose = RestartAndCloseDuringSessionRestore();
            if (statusAtClose == null)
                Assert.Inconclusive("DT-593: the session finished loading before the test could close it. The interrupted restore was not exercised.");
            DPSessionSource[] after = ReadSavedSession("DT593-session-after-interrupted-restore.json");
            Assert.IsTrue(expected.All(source => File.Exists(source.FilePath)),
                "Every test video must remain available; missing network files invalidate this scenario.");

            Assert.IsNotNull(DPWrapper.LaunchDP(), "Direct Play did not start after the interrupted restore.");
            DPWrapper.ContinueTrial();
            // Ждём фактически сохранённый состав: потеря источников должна дать содержательный assert, а не timeout ожидания 40.
            WaitForSessionRestore(after.Length);
            DPTestBase.WaitForVideoLoad();
            var restored = DPWrapper.Multiview.SourceNames.Select((name, index) => new DPSessionSource(
                Path.Combine(networkTestFolder, name), DPWrapper.IsChecked(DPWrapper.Timeline.GetLinkToggle(index)))).ToArray();
            string details = $"Status before Close: '{statusAtClose}'; before: {before.Length}; saved after Close: {after.Length}; " +
                $"restored: {restored.Length}; missing or changed Link: [{string.Join(", ", before.Except(after).Select(source => Path.GetFileName(source.FilePath)))}].";
            Console.WriteLine("DT-593: " + details);
            File.WriteAllText(Path.Combine(DPTestBase.ArtifactsDirectory, "DT593-session-restore-result.txt"), details);
            SaveUiCapture("DT593-session-restored-after-interruption.png", DPWrapper.GetMainWindow()!);

            CollectionAssert.AreEquivalent(before, after,
                "DT-593: closing during restore must retain every previously saved source and its Link state. " + details);
            CollectionAssert.AreEquivalent(before, restored,
                "DT-593: the next launch must restore the complete original session and its Link states. " + details);
        }

        /// <summary>DT-594: отказ первого Linked-источника не мешает общему Stop сбросить исправный B.</summary>
        [TestMethod, Timeout(180000)]
        [TestCategory("DT594")]
        public void BrokenLinkedSourceDoesNotBlockStopForHealthySource_DT594()
        {
            DPTestBase.InitializeApplication();
            networkTestFolder = CreateNetworkTestFolder("DT594-Source-Recovery");
            string probeA = Path.Combine(networkTestFolder, "DT594_A_25fps_60s.mov");
            string probeB = Path.Combine(networkTestFolder, "DT594_B_25fps_90s.mov");
            File.Copy(QaVideo("QA_A_25fps_60s.mov"), probeA);
            File.Copy(QaVideo("QA_B_25fps_90s.mov"), probeB);
            byte[] intactA = File.ReadAllBytes(probeA);
            DPTestBase.AddVideo(probeA); // A должен стоять первым в цикле общего Stop.
            DPTestBase.AddVideo(probeB);
            CollectionAssert.AreEqual(new[] { Path.GetFileName(probeA), Path.GetFileName(probeB) }, DPWrapper.Multiview.SourceNames,
                "A must be the first source and B the second.");
            Assert.IsTrue(DPWrapper.IsChecked(DPWrapper.Timeline.GetLinkToggle(0)) &&
                DPWrapper.IsChecked(DPWrapper.Timeline.GetLinkToggle(1)), "Both sources must be Linked.");

            SeekLinkedPosition(15);
            WaitUntil(() => ReadPosition(DPWrapper.Multiview.GetSourcePosition(1)) > 10 &&
                Math.Abs(ReadPosition(DPWrapper.Multiview.GetSourcePosition(1)) -
                    ReadPosition(DPWrapper.Multiview.GetSourcePosition(0))) <= 0.05,
                "Both healthy sources must seek together before damaging A.");
            try
            {
                WriteOwnNetworkVideo(probeA, Array.Empty<byte>());
                Assert.AreEqual(0L, new FileInfo(probeA).Length, "Only this test's A copy must be truncated.");
                DPWrapper.Transport.Stop();
                // Сообщение об отказе A допустимо; проверяем, что оно не сорвало Stop исправного B.
                DPWrapper.OkForMessageWindow(3000);
                WaitUntil(() => DPWrapper.GetMainWindow()!.IsEnabled, "The Stop error message must be closed before checking B.");
                Thread.Sleep(500);
                int indexB = Array.IndexOf(DPWrapper.Multiview.SourceNames, Path.GetFileName(probeB));
                Assert.IsTrue(indexB >= 0, "DT-594: Stop must not unload the healthy B source.");
                string afterB = DPWrapper.Multiview.GetSourcePosition(indexB);
                string master = DPWrapper.Transport.MasterPosition;
                Assert.AreEqual(0, ReadPosition(afterB), 0.001, "DT-594: the healthy B source must rewind to zero after central Stop.");
                Assert.AreEqual(0, ReadPosition(master), 0.001, "DT-594: the master must rewind to zero after central Stop.");
            }
            finally
            {
                // Только возвращаем свою копию и закрываем modal; повторный Stop скрыл бы результат сценария.
                try { WriteOwnNetworkVideo(probeA, intactA); }
                finally { DPWrapper.OkForMessageWindow(0); }
            }
        }

        /// <summary>DT-595: неполный JSON не скрывает встроенный таймкод и не исключает запись из поиска Archive.</summary>
        [TestMethod, Timeout(240000)]
        [TestCategory("DT595")]
        public void ArchiveKeepsEmbeddedTimecodeWithPartialSidecar_DT595()
        {
            DPTestBase.InitializeApplication();
            networkTestFolder = CreateNetworkTestFolder("DT595-Partial-Metadata");
            string prefix = "DT595_" + Guid.NewGuid().ToString("N") + "_";
            string controlName = prefix + "Control.mov";
            string partialName = prefix + "Partial.mov";
            string control = Path.Combine(networkTestFolder, controlName);
            string partial = Path.Combine(networkTestFolder, partialName);
            string video = QaVideo("QA_A_25fps_60s_TC00000100.mov");
            File.Copy(video, control);
            File.Copy(video, partial);
            const string sourceName = "QA_Partial_Metadata";
            const string timecode = "00:00:01:00";
            // JSON существует до первого импорта; поле StartTimecode намеренно отсутствует.
            File.WriteAllText(partial + ".directtake.json",
                System.Text.Json.JsonSerializer.Serialize(new { SourceName = sourceName, FrameRate = 25 }));
            string partialDisplayName = sourceName + " - " + partialName;

            DPWrapper.Archive.OpenSearch();
            DPWrapper.SetText(DPWrapper.Archive.SearchBox, prefix);
            DPWrapper.Archive.AddRoot(networkTestFolder);
            WaitForArchiveResults(controlName, partialDisplayName);
            var initial = DPWrapper.Archive.Results;
            Assert.AreEqual(timecode, initial.Single(item => item.Name == controlName).Timecode,
                "The control copy must expose its embedded timecode before checking DT-595.");
            string partialTimecode = initial.Single(item => item.Name == partialDisplayName).Timecode;

            // Нулевая контрольная выдача отделяет результат нового поиска от прежних двух карточек.
            DPWrapper.SetText(DPWrapper.Archive.SearchBox, "no_match_" + Guid.NewGuid().ToString("N"));
            DPWrapper.Archive.Search();
            WaitForArchiveResults();
            DPWrapper.SetText(DPWrapper.Archive.SearchBox, prefix);
            DPWrapper.SetText(DPWrapper.Archive.TimecodeBox, timecode);
            WaitUntil(() => ReadTextValue(DPWrapper.Archive.TimecodeBox) == timecode, "The timecode filter was not entered.");
            DPWrapper.Archive.Search();
            var filtered = WaitForArchiveSearchContaining(controlName, timecode);

            Assert.AreEqual(timecode, partialTimecode,
                "DT-595: a JSON without StartTimecode must preserve the video's embedded timecode.");
            CollectionAssert.AreEquivalent(new[] { controlName, partialDisplayName }, filtered.Select(item => item.Name).ToArray(),
                "DT-595: the timecode filter must find both identical videos, including the copy with partial metadata.");
            Assert.IsTrue(filtered.All(item => item.Timecode == timecode), "DT-595: both filtered cards must show the embedded timecode.");
        }

        /// <summary>DT-495: при Re-encode вырезка в один кадр имеет длительность одного кадра.</summary>
        [TestMethod, Timeout(120000)]
        [TestCategory("DT495")]
        public void OneFrameReencodedCutMatchesDisplayedDuration_DT495()
        {
            DPTestBase.InitializeApplication();
            LoadLinkedVideo(QaVideo("QA_B_25fps_90s.mov"));
            networkTestFolder = CreateNetworkTestFolder("DT495-One-Frame");
            string destination = Path.Combine(networkTestFolder, "exports");
            Directory.CreateDirectory(destination);

            Assert.AreEqual(0, ReadPosition(DPWrapper.Multiview.GetSourcePosition(0)), 0.001,
                "The source must start at zero.");
            DPWrapper.CutInspector.MarkIn();
            Assert.AreEqual(0, ReadPosition(DPWrapper.CutInspector.MarkInText), 0.001);
            DPWrapper.Transport.PressKey(FlaUI.Core.WindowsAPI.VirtualKeyShort.RIGHT);
            WaitUntil(() => Math.Abs(ReadPosition(DPWrapper.Multiview.GetSourcePosition(0)) - 0.040) <= 0.002,
                "Right must move the source forward by one frame (0.040 s at 25 FPS).", 5000);
            DPWrapper.CutInspector.MarkOut();
            Assert.AreEqual(0.040, ReadPosition(DPWrapper.CutInspector.MarkOutText), 0.002);
            Assert.AreEqual(0.040, ReadPosition(DPWrapper.CutInspector.CutDuration), 0.002);

            DPWrapper.CutInspector.AddSelectedCut();
            DPWrapper.ExportList.Show();
            WaitUntil(() => DPWrapper.ExportList.JobCount == 1, "The cut was not added to Export List.");
            var range = DPWrapper.ExportList.GetJobRange(0);
            Assert.AreEqual(0.040, ReadPosition(range.Duration), 0.002, "The queued duration must be one frame.");
            DPWrapper.SetChecked(DPWrapper.ExportList.GetJobCheckBox(0), true);
            DPWrapper.SetChecked(DPWrapper.ExportList.GetReencodeCheckBox(0), true);
            var container = DPWrapper.Require("cbReencodeContainer").AsComboBox();
            Assert.IsNotNull(container.Select("mp4"), "MP4 must be available for Re-encode.");
            WaitUntil(() => container.SelectedItem?.Name == "mp4", "MP4 was not selected.");
            DPWrapper.ExportList.SetDestination(destination);
            DPWrapper.ExportList.ExportSelectedJobs();
            WaitUntil(() => DPWrapper.ExportList.GetJobState(0).Status is "Done" or "Failed",
                "The export did not finish.", 60000);
            var job = DPWrapper.ExportList.GetJobState(0);
            Assert.AreEqual("Done", job.Status, $"The export failed: {job.Error}");
            string[] files = Directory.GetFiles(destination, "*.mp4");
            Assert.AreEqual(1, files.Length, "The export must create one MP4 file.");
            double duration = ReadVideoDurationSeconds(files[0]);
            long frames = ReadVideoFrameCount(files[0]);
            Assert.AreEqual(0.040, duration, 0.002,
                $"DT-495: the exported video duration must match Cut duration. Video: {duration:0.000} s; frames: {frames}; file: {files[0]}.");
            Assert.AreEqual(1L, frames, "DT-495: the exported video must contain exactly one frame.");
        }

        /// <summary>DT-494: нулевой таймкод участвует в выравнивании как действительное значение.</summary>
        [TestMethod, Timeout(120000)]
        [TestCategory("DT494")]
        public void ZeroStartTimecodeAlignsLinkedSources_DT494()
        {
            DPTestBase.InitializeApplication();
            string first = QaVideo("QA_A_25fps_60s_TC00000000.mov");
            string second = QaVideo(Path.Combine("Playback", "Timecode", "QA_B_25fps_90s_TC00001000.mov"));
            DPTestBase.AddVideo(first, second);
            CollectionAssert.AreEqual(new[] { Path.GetFileName(first), Path.GetFileName(second) },
                DPWrapper.Multiview.SourceNames, "The timecode sources must be loaded in A/B order.");
            DPWrapper.SetChecked(DPWrapper.Timeline.GetLinkToggle(0), true);
            DPWrapper.SetChecked(DPWrapper.Timeline.GetLinkToggle(1), true);
            DPWrapper.Multiview.SelectSource(0);
            if (DPWrapper.Timeline.SyncMode != "Align: timecode")
                DPWrapper.Timeline.ToggleSyncMode();
            Assert.AreEqual("Align: timecode", DPWrapper.Timeline.SyncMode);

            // В общей позиции 20 с A показывает 20 с, а B с началом TC 00:00:10:00 — 10 с.
            SeekLinkedPosition(20);
            WaitUntil(() => ReadPosition(DPWrapper.Multiview.GetSourcePosition(1)) > 5,
                "Source B did not reach the overlapping part of the recording.", 5000);
            double a = ReadPosition(DPWrapper.Multiview.GetSourcePosition(0));
            double b = ReadPosition(DPWrapper.Multiview.GetSourcePosition(1));
            Assert.AreEqual(10, a - b, 0.08,
                $"DT-494: zero start timecode must align B ten seconds after A. A: {a:0.000} s; B: {b:0.000} s; status: {DPWrapper.GetText("txtStatus")}.");
        }

        /// <summary>DT-493: после перехода назад во время общего Play источник продолжает воспроизведение.</summary>
        [TestMethod, Timeout(120000)]
        [TestCategory("DT493")]
        public void LinkedPlayContinuesAfterSeekingBackward_DT493()
        {
            DPTestBase.InitializeApplication();
            LoadLinkedVideo(QaVideo("QA_A_25fps_60s.mov"));
            if (DPWrapper.Timeline.SyncMode != "Align: off")
                DPWrapper.Timeline.ToggleSyncMode();
            DPWrapper.Timeline.ZoomFit();
            Assert.IsTrue(PlayAndWaitForMovement(), "Linked playback must start before seeking backward.");
            WaitUntil(() => ReadPosition(DPWrapper.Multiview.GetSourcePosition(0)) >= 10,
                "The linked source must reach approximately 10 seconds before seeking backward.", 30000);

            DPWrapper.Timeline.ClickLane(0, 5);
            var elapsed = Stopwatch.StartNew();
            WaitUntil(() =>
            {
                double position = ReadPosition(DPWrapper.Multiview.GetSourcePosition(0));
                return position >= 4 && position <= 6 + elapsed.Elapsed.TotalSeconds;
            }, () => $"DT-493: the source did not seek back near 5 seconds. Source: {DPWrapper.Multiview.GetSourcePosition(0)}.", 3000);

            DPPositionSamples first = ObservePlaybackPositions();
            Assert.IsTrue(first.Source[^1] - first.Source[0] >= 0.5 && first.Source[^1] > first.Source[^2],
                $"DT-493: the source stopped after seeking backward. Positions: {first}.");
            // Дефект мог проявляться задержкой около 10 секунд и последующим скачком.
            Thread.Sleep(10000);
            DPPositionSamples later = ObservePlaybackPositions();
            double expectedMaximum = 5 + elapsed.Elapsed.TotalSeconds + 2;
            Assert.IsTrue(later.Source[^1] - later.Source[0] >= 0.5 &&
                later.Source[^1] <= expectedMaximum && later.Source[0] > first.Source[^1] + 7,
                $"DT-493: playback must continue from the new position without a long freeze or jump. First: {first}; later: {later}; elapsed: {elapsed.Elapsed.TotalSeconds:0.0} s.");
        }

        /// <summary>DT-492: Home и клик по дорожке перемещают источник во время локального Play.</summary>
        [DataTestMethod, Timeout(120000)]
        [TestCategory("DT492")]
        [DataRow(true, DisplayName = "DT492: Home during local Play")]
        [DataRow(false, DisplayName = "DT492: Track seek during local Play")]
        public void SeekDuringLocalPlayKeepsNewPosition_DT492(bool home)
        {
            DPTestBase.InitializeApplication();
            LoadLinkedVideo(QaVideo("QA_A_25fps_60s.mov"));
            if (DPWrapper.Timeline.SyncMode != "Align: off")
                DPWrapper.Timeline.ToggleSyncMode();
            SeekLinkedPosition(20);
            DPWrapper.Multiview.PlaySource(0);
            DPPositionSamples before = ObservePlaybackPositions();
            Assert.IsTrue(before.Source[^1] - before.Source[0] >= 0.5,
                "The source must be playing before the seek.");

            double target = home ? 0 : 40;
            var elapsed = Stopwatch.StartNew();
            if (home)
                DPWrapper.Transport.PressKey(FlaUI.Core.WindowsAPI.VirtualKeyShort.HOME);
            else
                DPWrapper.Timeline.ClickLane(0, target);

            WaitUntil(() =>
            {
                double position = ReadPosition(DPWrapper.Multiview.GetSourcePosition(0));
                return position >= target - 1 && position <= target + elapsed.Elapsed.TotalSeconds + 2;
            }, () => $"DT-492: {(home ? "Home" : "track seek")} did not move the playing source near {target:0.000} s; source: {DPWrapper.Multiview.GetSourcePosition(0)}.", 5000);
            DPPositionSamples after = ObservePlaybackPositions();
            double upper = target + elapsed.Elapsed.TotalSeconds + 2;
            Assert.IsTrue(after.Source.All(position => position >= target - 1 && position <= upper) &&
                after.Source[^1] - after.Source[0] >= 0.5,
                $"DT-492: playback must continue from the new position without returning to the old one. Before: {before}; after: {after}.");
        }

        /// <summary>DT-491: общий Pause не останавливает источник, отключённый от Link во время Play.</summary>
        [TestMethod, Timeout(120000)]
        [TestCategory("DT491")]
        public void UnlinkedSourceKeepsPlayingAfterLinkedPause_DT491()
        {
            DPTestBase.InitializeApplication();
            DPTestBase.AddVideo(QaVideo("QA_A_25fps_60s.mov"), QaVideo("QA_B_25fps_90s.mov"));
            if (DPWrapper.Timeline.SyncMode != "Align: off")
                DPWrapper.Timeline.ToggleSyncMode();
            Assert.IsTrue(DPWrapper.IsChecked(DPWrapper.Timeline.GetLinkToggle(0)) &&
                DPWrapper.IsChecked(DPWrapper.Timeline.GetLinkToggle(1)), "Both sources must initially be linked.");
            Assert.IsTrue(PlayAndWaitForMovement(), "Linked playback must start before Unlink.");
            DPPositionSamples before = ObservePlaybackPositions(1);
            Assert.IsTrue(before.Source[^1] - before.Source[0] >= 0.5, "B must be playing before Unlink.");

            DPWrapper.SetChecked(DPWrapper.Timeline.GetLinkToggle(1), false);
            Assert.IsFalse(DPWrapper.IsChecked(DPWrapper.Timeline.GetLinkToggle(1)), "B must be Independent before linked Pause.");
            DPPositionSamples unlinked = ObservePlaybackPositions(1);
            Assert.IsTrue(unlinked.Source[^1] - unlinked.Source[0] >= 0.5, "B must continue playing after Unlink and before Pause.");
            DPWrapper.Transport.Pause();
            DPPositionSamples afterB = ObservePlaybackPositions(1);
            DPPositionSamples afterA = ObservePlaybackPositions(0);
            Assert.IsTrue(afterA.Source.Max() - afterA.Source.Min() <= 0.05 &&
                afterA.Master.Max() - afterA.Master.Min() <= 0.05,
                "Linked A and master must remain paused after linked Pause.");
            Assert.IsTrue(afterB.Source[^1] - afterB.Source[0] >= 0.5 && afterB.Source[^1] > afterB.Source[^2],
                $"DT-491: linked Pause stopped Independent B after Unlink. Before Pause: {unlinked}; after Pause: {afterB}.");
        }

        /// <summary>DT-490: Stop в превью возвращает источник в начало перед следующим Play.</summary>
        [TestMethod, Timeout(120000)]
        [TestCategory("DT490")]
        public void PreviewStopRewindsBeforeNextPlay_DT490()
        {
            DPTestBase.InitializeApplication();
            DPTestBase.AddVideo(QaVideo("QA_A_25fps_60s.mov"));
            DPWrapper.Multiview.PlaySource(0);
            WaitUntil(() => ReadPosition(DPWrapper.Multiview.GetSourcePosition(0)) >= 10,
                "The source must play for approximately 10 seconds before Stop.", 30000);

            double beforeStop = ReadPosition(DPWrapper.Multiview.GetSourcePosition(0));
            DPWrapper.Multiview.StopSource(0);
            WaitUntil(() => ReadPosition(DPWrapper.Multiview.GetSourcePosition(0)) <= 0.001,
                () => $"DT-490: preview Stop did not rewind the source. Before Stop: {beforeStop:0.000} s; after Stop: {DPWrapper.Multiview.GetSourcePosition(0)}.", 5000);
            Assert.AreEqual(0, ReadPosition(DPWrapper.CutInspector.SelectedSourcePosition), 0.001,
                "DT-490: the Cut inspector counter must return to zero after preview Stop.");

            DPWrapper.Multiview.PlaySource(0);
            WaitUntil(() => ReadPosition(DPWrapper.Multiview.GetSourcePosition(0)) > 0.2,
                "The source did not resume after preview Play.", 5000);
            double resumed = ReadPosition(DPWrapper.Multiview.GetSourcePosition(0));
            Assert.IsTrue(resumed < beforeStop - 3,
                $"DT-490: Play must start near the beginning after Stop. Before Stop: {beforeStop:0.000} s; after Play: {resumed:0.000} s.");
        }

        /// <summary>DT-598: поздние метаданные обновляют дату уже показанной карточки в первом поиске.</summary>
        [TestMethod, Timeout(240000)]
        [TestCategory("DT598")]
        public void ArchiveRefreshesDateWhenLateMetadataIsImported_DT598()
        {
            DPTestBase.InitializeApplication();
            networkTestFolder = CreateNetworkTestFolder("DT598-Archive-Date");
            string prefix = "DT598_" + Guid.NewGuid().ToString("N") + "_";
            string lateName = prefix + "Late.mov";
            string controlName = prefix + "Control.mov";
            string late = Path.Combine(networkTestFolder, lateName);
            string control = Path.Combine(networkTestFolder, controlName);
            string sourceName = "QA_Camera_" + Guid.NewGuid().ToString("N");
            const string timecode = "02:00:00:00";
            DateTime createdUtc = new DateTime(2020, 6, 15, 10, 20, 30, DateTimeKind.Utc);
            string expectedDate = createdUtc.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
            File.Copy(QaVideo("QA_A_25fps_60s_TC00000100.mov"), late);
            DPWrapper.Archive.OpenSearch();
            DPWrapper.SetText(DPWrapper.Archive.SearchBox, prefix);
            DPWrapper.Archive.AddRoot(networkTestFolder);
            WaitForArchiveResults(lateName);
            Assert.AreNotEqual(expectedDate, DPWrapper.Archive.GetResultDate(lateName), "The initial file date must differ from the sidecar date.");

            void WriteMetadata(string path) => File.WriteAllText(path + ".directtake.json",
                System.Text.Json.JsonSerializer.Serialize(new
                {
                    SourceName = sourceName, DestinationName = "QA_Target", CreatedUtc = createdUtc,
                    RecordingStartedLocal = createdUtc.ToLocalTime(), StartTimecode = timecode,
                    FrameRate = 25, FileSize = new FileInfo(path).Length
                }));
            WriteMetadata(late);
            File.Copy(late, control);
            WriteMetadata(control);
            string rescan = Path.Combine(networkTestFolder, "rescan");
            Directory.CreateDirectory(rescan);
            DPWrapper.Archive.AddRoot(rescan);
            string lateDisplay = sourceName + " - " + lateName;
            string controlDisplay = sourceName + " - " + controlName;
            WaitForArchiveResults(lateDisplay, controlDisplay);
            Assert.IsTrue(DPWrapper.Archive.Results.All(item => item.Timecode == timecode), "Both cards must import the new timecode.");
            Assert.AreEqual(expectedDate, DPWrapper.Archive.GetResultDate(controlDisplay), "The fresh control must show the sidecar date.");
            string firstDate = DPWrapper.Archive.GetResultDate(lateDisplay);

            // Повторный поиск показывает дату из уже обновлённого индекса.
            DPWrapper.Archive.Search();
            WaitUntil(() => DPWrapper.Require("btnArchiveSearch").IsEnabled &&
                DPWrapper.Archive.ResultNames.Contains(lateDisplay) &&
                DPWrapper.Archive.GetResultDate(lateDisplay) == expectedDate,
                "The repeated search did not show the sidecar date.", 30000);
            Assert.AreEqual(expectedDate, firstDate, "DT-598: the first completed search imported the name and timecode but left the old date on the existing card.");
        }

        /// <summary>DT-597: ошибка применения REST-порта не отключает прежний сервер.</summary>
        [TestMethod, Timeout(120000)]
        [TestCategory("DT597")]
        public void InvalidRestPortKeepsPreviousServerRunning_DT597()
        {
            DPTestBase.InitializeApplication();
            try
            {
                var settings = DPWrapper.RestSettings.Open();
                if (string.IsNullOrWhiteSpace(ReadTextValue(DPWrapper.RestSettings.TokenBox(settings))))
                    Assert.Inconclusive("DT-597 requires a license with REST API access.");

                DPWrapper.SetChecked(DPWrapper.RestSettings.EnableCheckBox(settings), true);
                DPWrapper.SetText(DPWrapper.RestSettings.PrefixBox(settings), "http://+:9532/");
                DPWrapper.Invoke(DPWrapper.Require("btnSaveSettings", settings));
                var setup = WaitForSettingsSaveResult();
                Assert.IsTrue(setup.Closed, $"Could not enable REST API: {setup.Heading} {setup.Message}");

                using var http = new System.Net.Http.HttpClient { Timeout = TimeSpan.FromSeconds(3) };
                bool Responds()
                {
                    try
                    {
                        using var response = http.GetAsync("http://127.0.0.1:9532/api/app").GetAwaiter().GetResult();
                        return response.StatusCode == System.Net.HttpStatusCode.Unauthorized;
                    }
                    catch (System.Net.Http.HttpRequestException) { return false; }
                    catch (TaskCanceledException) { return false; }
                }

                WaitUntil(Responds, "REST API must respond on port 9532 before changing the address.", 5000);
                settings = DPWrapper.RestSettings.Open();
                DPWrapper.SetText(DPWrapper.RestSettings.PrefixBox(settings), "http://+:65536/");
                DPWrapper.Invoke(DPWrapper.Require("btnSaveSettings", settings));
                var rejected = WaitForSettingsSaveResult();
                Assert.IsFalse(rejected.Closed, "The invalid port must not be saved.");
                Assert.IsFalse(string.IsNullOrWhiteSpace(rejected.Heading), "An invalid REST address must show an error.");
                DPWrapper.Invoke(DPWrapper.Require("btnOk", settings));
                bool afterError = Responds();

                DPWrapper.SetText(DPWrapper.RestSettings.PrefixBox(settings), "http://+:9532/");
                DPWrapper.Invoke(DPWrapper.Require("btnSaveSettings", settings));
                var restored = WaitForSettingsSaveResult();
                Assert.IsTrue(restored.Closed, $"Saving the original address failed: {restored.Heading} {restored.Message}");
                bool afterRestore = Responds();
                Assert.IsTrue(afterError && afterRestore,
                    $"DT-597: the original REST server must remain available after an invalid port is rejected and after saving the original address. After error: {afterError}; after restoring: {afterRestore}.");
            }
            finally { CloseSettingsAfterTest(); }
        }

        /// <summary>DT-596: остановленный B после включения Link и общего seek продолжает Play вместе с A.</summary>
        [TestMethod, Timeout(180000)]
        [TestCategory("DT596")]
        public void RelinkedStoppedSourcePlayingGroup_DT596()
        {
            DPTestBase.InitializeApplication();
            DPTestBase.AddVideo(QaVideo("QA_A_25fps_60s.mov"), QaVideo("QA_B_25fps_90s.mov"));
            if (DPWrapper.Timeline.SyncMode != "Align: off")
                DPWrapper.Timeline.ToggleSyncMode();
            Assert.AreEqual("Align: off", DPWrapper.Timeline.SyncMode);
            DPWrapper.SetChecked(DPWrapper.Timeline.GetLinkToggle(1), false);
            DPWrapper.Multiview.StopSource(1);
            DPWrapper.Multiview.SelectSource(0);
            DPWrapper.Timeline.ZoomFit();
            Assert.IsTrue(PlayAndWaitForMovement(), "A and master must already be playing before B is relinked.");
            Assert.AreEqual(0, ReadPosition(DPWrapper.Multiview.GetSourcePosition(1)), 0.001,
                "Independent B must remain stopped at zero before Link is enabled.");

            DPWrapper.Multiview.SelectSource(1);
            DPWrapper.SetChecked(DPWrapper.Timeline.GetLinkToggle(1), true);
            Assert.IsTrue(DPWrapper.IsChecked(DPWrapper.Timeline.GetLinkToggle(0)) &&
                DPWrapper.IsChecked(DPWrapper.Timeline.GetLinkToggle(1)), "Both sources must be Linked before the master seek.");
            DPWrapper.Timeline.ClickRuler(20);
            WaitUntil(() => ReadPosition(DPWrapper.Transport.MasterPosition) >= 18 &&
                ReadPosition(DPWrapper.Multiview.GetSourcePosition(1)) >= 18,
                "The common seek must move the master and B near 20 seconds.", 5000);

            // Наблюдаем Play без повторных Play/Pause: они могли бы запустить B и скрыть дефект.
            DPPositionSamples b = ObservePlaybackPositions(1);
            DPPositionSamples a = ObservePlaybackPositions(0);
            Assert.IsTrue(a.Source[^1] - a.Source[0] >= 0.5 && a.Source[^1] > a.Source[^2],
                "A must keep playing while the relinked B is observed.");
            Assert.IsTrue(b.Master[^1] - b.Master[0] >= 0.5 && b.Master[^1] > b.Master[^2],
                "The master must keep advancing after the common seek.");
            int advances = b.Source.Zip(b.Source.Skip(1), (before, after) => after - before >= 0.02).Count(moved => moved);
            Assert.IsTrue(b.Source[^1] - b.Source[0] >= 0.5 && advances >= 3 && b.Source[^1] - b.Source[^2] >= 0.02,
                $"DT-596: the relinked B must keep playing after the common seek. B: {b.Source[0]:0.000} -> {b.Source[^1]:0.000} s.");
            double largestOffset = b.Master.Zip(b.Source, (master, source) => Math.Abs(master - source)).Max();
            Assert.IsTrue(largestOffset <= 0.5,
                $"DT-596: B must follow the linked master. Maximum observed offset: {largestOffset:0.000} s.");
        }

        /// <summary>DT-573: локальный Stop сбрасывает обе аудиошкалы остановленного Independent.</summary>
        [TestMethod, Timeout(180000)]
        [TestCategory("DT573")]
        public void LocalStopClearsIndependentAudioMeters_DT573()
        {
            DPTestBase.InitializeApplication();
            LoadLinkedVideo(QaVideo("QA_A_25fps_60s.mov"));
            SeekLinkedPosition(10);
            DPWrapper.SetChecked(DPWrapper.Timeline.GetLinkToggle(0), false);
            string beforePlay = DPWrapper.Multiview.GetSourcePosition(0);
            DPWrapper.Multiview.PlaySource(0);
            Assert.IsTrue(DPTestBase.WaitForPositionChange(() => DPWrapper.Multiview.GetSourcePosition(0), beforePlay),
                "The Independent source must actually play before Stop.");
            (double Left, double Right) playing = default;
            WaitUntil(() =>
            {
                playing = ReadSourceAudioMeterFill("DT573-playing");
                return playing.Left > 0.05 && playing.Right > 0.05;
            }, () => $"Both audio meters must have visible signal before Stop. Left: {playing.Left:P1}; right: {playing.Right:P1}.");

            DPWrapper.Multiview.StopSource(0);
            WaitUntil(() => ReadPosition(DPWrapper.Multiview.GetSourcePosition(0)) == 0,
                "Local Stop must rewind the source to 00:00:00.000.");
            Thread.Sleep(1500); // Даём UI время сбросить уровни после Stop.
            var stopped = ReadSourceAudioMeterFill("DT573-after-stop");
            Thread.Sleep(500);
            var later = ReadSourceAudioMeterFill("DT573-after-stop-later");
            string position = DPWrapper.Multiview.GetSourcePosition(0);
            string details = $"Playing L/R: {playing.Left:P1}/{playing.Right:P1}; " +
                $"after Stop: {stopped.Left:P1}/{stopped.Right:P1}; later: {later.Left:P1}/{later.Right:P1}; source: {position}.";
            Console.WriteLine("DT-573: " + details);
            File.WriteAllText(Path.Combine(DPTestBase.ArtifactsDirectory, "DT573-audio-meter-fill.txt"), details);

            Assert.AreEqual(0, ReadPosition(position), 0.001, "The stopped source must remain at zero. " + details);
            Assert.IsTrue(stopped.Left <= 0.01 && stopped.Right <= 0.01 && later.Left <= 0.01 && later.Right <= 0.01,
                "DT-573: the audio meters remain filled after local Stop. " + details);
        }
    }
}
