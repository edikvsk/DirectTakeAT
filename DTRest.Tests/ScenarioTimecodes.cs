using Microsoft.VisualStudio.TestPlatform.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit.Abstractions;
using MediaInfoLib;
using Newtonsoft.Json.Linq;
using XUnit.Project.Attributes;

namespace DTRest.Tests
{
    public class ScenarioTimecodes
    {
        private readonly ITestOutputHelper output;

        public ScenarioTimecodes(ITestOutputHelper output)
        {
            this.output = output;
        }

        [Fact, TestPriority(19)]
        public async void recUseEmbeddedTimecode()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            try
            {
                string result_source_adding = await RestApiMethods.CreateNewSource(Environment.logitech_brio_source);
                string result_preset_adding = await RestApiMethods.CreatePreset(Environment.mxfmpeg2UseEmbeddedTimecode);
                string result_adding_dest = await RestApiMethods.CreateDestination(Environment.destMxfmpeg2UseEmbeddedTimecode);
                string result_channel_setting = await RestApiMethods.SetSourceForChannel(0, "logitech_brio_source");
                string result_dest_setting = await RestApiMethods.SetDestToChannel(0, "destMxfmpeg2UseEmbeddedTimecode");
                string result_start_rec = await RestApiMethods.StartRecord(0);
                DateTime startTime = DateTime.Now;
                Thread.Sleep(10000);
                string result_stop_rec = await RestApiMethods.StopRecord(0);
                DateTime stopTime = DateTime.Now;

                Thread.Sleep(5000);

                MediaInfo mediainfo = new MediaInfo();
                mediainfo.Open(Environment.destMxfmpeg2UseEmbeddedTimecode.Location + "\\logitech_brio_source-destMxfmpeg2UseEmbeddedTimecode.mxf");

                string timecodeFF = "";
                string timecodeLF = "";
                timecodeFF += mediainfo.Get(StreamKind.Other, 0, "TimeCode_FirstFrame");
                timecodeLF += mediainfo.Get(StreamKind.Other, 0, "TimeCode_LastFrame");
                TimeSpan startTimeSpan;
                TimeSpan stopTimeSpan;
                DateTime startTimeCode = DateTime.Today;
                DateTime stopTimeCode = DateTime.Today;
                DateTime firstTimeCode = new DateTime();
                DateTime lastTimeCode = new DateTime();

                int startTimeGap;
                int stopTimeGap;

                if (timecodeFF != "" && timecodeFF.Length >= 8)
                {
                    timecodeFF = timecodeFF.Substring(0, 8);
                    startTimeSpan = TimeSpan.Parse(timecodeFF);
                    firstTimeCode = startTimeCode.Add(startTimeSpan);
                }

                startTimeGap = Convert.ToInt32(firstTimeCode.Subtract(startTime).TotalSeconds);
                if (startTimeGap > 1 | startTimeGap < -1) 
                { 
                    Assert.Fail("Time code of first frame " + timecodeFF + " doesn`t match with Start Time " + startTime); 
                }

                if (timecodeLF != "" && timecodeLF.Length >= 8)
                {
                    timecodeLF = timecodeLF.Substring(0, 8);
                    stopTimeSpan = TimeSpan.Parse(timecodeLF);
                    lastTimeCode = stopTimeCode.Add(stopTimeSpan);
                }

                stopTimeGap = Convert.ToInt32(lastTimeCode.Subtract(stopTime).TotalSeconds);
                if (stopTimeGap > 1 | stopTimeGap < -1) { Assert.Fail("Time code of last frame " + timecodeLF + " doesn`t match with Stop Time " + stopTime); }

                //Assert
                output.WriteLine("\nStart time: " + startTime);
                output.WriteLine("\nTime code of first frame: " + timecodeFF);
                output.WriteLine("\nStop time: " + stopTime);
                output.WriteLine("\nTime code of last frame: " + timecodeLF);
                output.WriteLine("\nStartTimeGap: " + startTimeGap);
                output.WriteLine("\nStopTimeGap: " + stopTimeGap);

                mediainfo.Close();

            }
            catch (Exception ex)
            {
                output.WriteLine(ex.ToString());
                Assert.Fail(ex.ToString());
            }
            await Utils.ClearAllEntities();

        }

        [Fact, TestPriority(20)]
        public async void recTimecodeUseSystemTime()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            try
            {
                string result_source_adding = await RestApiMethods.CreateNewSource(Environment.bmd8kProSource);
                string result_preset_adding = await RestApiMethods.CreatePreset(Environment.mp4HevcTimecodeSystemTime);
                string result_adding_dest = await RestApiMethods.CreateDestination(Environment.destMp4HevcTimecodeSystemTime);
                string result_channel_setting = await RestApiMethods.SetSourceForChannel(0, "bmd8kProSource");
                string result_dest_setting = await RestApiMethods.SetDestToChannel(0, "destMp4HevcTimecodeSystemTime");
                string result_start_rec = await RestApiMethods.StartRecord(0);
                DateTime startTime = DateTime.Now;
                Thread.Sleep(10000);
                string result_stop_rec = await RestApiMethods.StopRecord(0);
                DateTime stopTime = DateTime.Now;

                Thread.Sleep(5000);

                MediaInfo mediainfo = new MediaInfo();
                mediainfo.Open(Environment.destMp4HevcTimecodeSystemTime.Location + "\\bmd8kProSource-destMp4HevcTimecodeSystemTime.mp4");
                
                string timecodeFF = "";
                string timecodeLF = "";
                timecodeFF += mediainfo.Get(StreamKind.Other, 0, "TimeCode_FirstFrame");
                timecodeLF += mediainfo.Get(StreamKind.Other, 0, "TimeCode_LastFrame");
                TimeSpan startTimeSpan;
                TimeSpan stopTimeSpan;
                DateTime startTimeCode = DateTime.Today;
                DateTime stopTimeCode = DateTime.Today;
                DateTime firstTimeCode = new DateTime();
                DateTime lastTimeCode = new DateTime();

                int startTimeGap;
                int stopTimeGap;

                if (timecodeFF != "" && timecodeFF.Length >= 8)
                { 
                    timecodeFF = timecodeFF.Substring(0, 8);
                    startTimeSpan = TimeSpan.Parse(timecodeFF);
                    firstTimeCode = startTimeCode.Add(startTimeSpan); 
                }
                
                startTimeGap =  Convert.ToInt32(firstTimeCode.Subtract(startTime).TotalSeconds);
                if (startTimeGap > 1 | startTimeGap < -1) { Assert.Fail("Time code of first frame " + timecodeFF + " doesn`t match with Start Time " + startTime); }

                if (timecodeLF != "" && timecodeLF.Length >= 8)
                {
                    timecodeLF = timecodeLF.Substring(0, 8);
                    stopTimeSpan = TimeSpan.Parse(timecodeLF);
                    lastTimeCode = stopTimeCode.Add(stopTimeSpan);
                }

                stopTimeGap = Convert.ToInt32(lastTimeCode.Subtract(stopTime).TotalSeconds);
                if (stopTimeGap > 1 | stopTimeGap < -1) { Assert.Fail("Time code of last frame " + timecodeLF + " doesn`t match with Stop Time " + stopTime); }
               
                //Assert
                output.WriteLine("\nStart time: " + startTime);
                output.WriteLine("\nTime code of first frame: " + timecodeFF);
                output.WriteLine("\nStop time: " + stopTime);
                output.WriteLine("\nTime code of last frame: " + timecodeLF);
                output.WriteLine("\nStartTimeGap: " + startTimeGap);
                output.WriteLine("\nStopTimeGap: " + stopTimeGap);

                mediainfo.Close();

            }
            catch (Exception ex)
            {
                output.WriteLine(ex.ToString());
                Assert.Fail(ex.ToString());
            }
            await Utils.ClearAllEntities();

        }

        [Fact, TestPriority(21)]
        public async void recManualTimeCode()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            try
            {
                string result_source_adding = await RestApiMethods.CreateNewSource(Environment.bmd8kProSource);
                string result_preset_adding = await RestApiMethods.CreatePreset(Environment.movH264TimecodeManual);
                string result_adding_dest = await RestApiMethods.CreateDestination(Environment.destMovH264TimecodeManual);
                string result_channel_setting = await RestApiMethods.SetSourceForChannel(0, "bmd8kProSource");
                string result_dest_setting = await RestApiMethods.SetDestToChannel(0, "destMovH264TimecodeManual");
                string result_start_rec = await RestApiMethods.StartRecord(0);

                int rec_duration = 15000;
                int duration = rec_duration / 1000;
                Thread.Sleep(rec_duration);

                string result_stop_rec = await RestApiMethods.StopRecord(0);
                
                Thread.Sleep(5000);

                MediaInfo mediainfo = new MediaInfo();
                mediainfo.Open(Environment.destMovH264TimecodeManual.Location + "\\bmd8kProSource-destMovH264TimecodeManual.mov");

                string timecodeFF = "";
                string timecodeLF = "";
                timecodeFF += mediainfo.Get(StreamKind.Other, 0, "TimeCode_FirstFrame");
                timecodeLF += mediainfo.Get(StreamKind.Other, 0, "TimeCode_LastFrame");
                TimeSpan manualStartTimeCode = new TimeSpan(00, 00, 00);
                //TimeOnly lastTimeCode = new DateTime();
                TimeSpan firstFrameTimeCode = new TimeSpan(00, 00, 00);
                TimeSpan lastFrameTimeCode = new TimeSpan(00, 00, 00);

                int startTimeGap;
                int stopTimeGap;

                if (timecodeFF != "" && timecodeFF.Length >= 8)
                {
                    timecodeFF = timecodeFF.Substring(0, 8);
                    firstFrameTimeCode = TimeSpan.Parse(timecodeFF);

                }

                startTimeGap = Convert.ToInt32(firstFrameTimeCode.Subtract(manualStartTimeCode).TotalSeconds);
                if (startTimeGap > 1 | startTimeGap < -1)
                {
                    Assert.Fail("Time code of first frame " + timecodeFF + " doesn`t match with Start Time " + manualStartTimeCode);
                }

                if (timecodeLF != "" && timecodeLF.Length >= 8)
                {
                    timecodeLF = timecodeLF.Substring(0, 8);
                    lastFrameTimeCode = TimeSpan.Parse(timecodeLF);

                }
                stopTimeGap = Convert.ToInt32(lastFrameTimeCode.Subtract(firstFrameTimeCode).TotalSeconds);
                if (stopTimeGap > duration | stopTimeGap < (duration - 1))
                {
                    Assert.Fail("Time code of last frame " + timecodeLF + " doesn`t match with duration: " + duration);
                }

                //Assert
                output.WriteLine("\nStart time: " + manualStartTimeCode);
                output.WriteLine("\nTime code of first frame: " + timecodeFF);
                output.WriteLine("\nDuration of recording: " + duration);
                output.WriteLine("\nTime code of last frame: " + timecodeLF);
                output.WriteLine("\nStartTimeGap: " + startTimeGap);
                output.WriteLine("\nStopTimeGap: " + stopTimeGap);

                mediainfo.Close();

            }
            catch (Exception ex)
            {
                output.WriteLine(ex.ToString());
                Assert.Fail(ex.ToString());
            }
            await Utils.ClearAllEntities();
        }

        [Fact, TestPriority(22)]
        public async void recDisableTimeCode()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            try
            {
                string result_source_adding = await RestApiMethods.CreateNewSource(Environment.bmd8kProSource);
                string result_preset_adding = await RestApiMethods.CreatePreset(Environment.mp4H265TimecodeDisable);
                string result_adding_dest = await RestApiMethods.CreateDestination(Environment.destMp4H265TimecodeDisable);
                string result_channel_setting = await RestApiMethods.SetSourceForChannel(0, "bmd8kProSource");
                string result_dest_setting = await RestApiMethods.SetDestToChannel(0, "destMp4H265TimecodeDisable");
                string result_start_rec = await RestApiMethods.StartRecord(0);

                int rec_duration = 15000;
                Thread.Sleep(rec_duration);

                string result_stop_rec = await RestApiMethods.StopRecord(0);

                Thread.Sleep(5000);

                MediaInfo mediainfo = new MediaInfo();
                mediainfo.Open(Environment.destMp4H265TimecodeDisable.Location + "\\bmd8kProSource-destMp4H265TimecodeDisable.mp4");

                string timecodeFF = "";
                string timecodeLF = "";
                timecodeFF += mediainfo.Get(StreamKind.Other, 0, "TimeCode_FirstFrame");
                timecodeLF += mediainfo.Get(StreamKind.Other, 0, "TimeCode_LastFrame");

                //Assert
                Assert.Equal(timecodeFF, "");
                Assert.Equal(timecodeLF, "");
                output.WriteLine("Time code of first frame: " + timecodeFF);
                output.WriteLine("Time code of last frame: " + timecodeLF);

                mediainfo.Close();

            }
            catch (Exception ex)
            {
                output.WriteLine(ex.ToString());
                Assert.Fail(ex.ToString());
            }
            await Utils.ClearAllEntities();
        }
    }
}
