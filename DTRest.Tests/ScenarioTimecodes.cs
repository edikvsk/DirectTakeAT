using Microsoft.VisualStudio.TestPlatform.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit.Abstractions;
using MediaInfoLib;
using Newtonsoft.Json.Linq;
using DTRest.Models;
using MPLATFORMLib;

namespace DTRest.Tests
{
    [Collection("Sequential")]

    public class ScenarioTimecodes
    {
        private readonly ITestOutputHelper output;

        public ScenarioTimecodes(ITestOutputHelper output)
        {
            this.output = output;
        }

        [Fact]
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
            string addSource = await RestApiMethods.CreateNewSource(Environment.webcamSource); 
            string addPreset = await RestApiMethods.CreatePreset(Environment.mxfmpeg2UseEmbeddedTimecode);
            string addDest = await RestApiMethods.CreateDestination(Environment.destMxfmpeg2UseEmbeddedTimecode);
            string setSource = await RestApiMethods.SetSourceForChannel(0, Environment.webcamSource.Name); 
            string setDest = await RestApiMethods.SetDestToChannel(0, Environment.destMxfmpeg2UseEmbeddedTimecode.Name);
            string startRec = await RestApiMethods.StartRecord(0);
            DateTime startTime = DateTime.Now;

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            Thread.Sleep(10000);
            string stopRec = await RestApiMethods.StopRecord(0);
            DateTime stopTime = DateTime.Now;

            Thread.Sleep(5000);

            string pathToFile = Environment.destMxfmpeg2UseEmbeddedTimecode.Location + $"\\{Environment.webcamSource.Name}-{Environment.destMxfmpeg2UseEmbeddedTimecode.Name}.mxf";
            string editedPathToFile = Environment.destMxfmpeg2UseEmbeddedTimecode.Location + $"\\recUseEmbeddedTimecode_{date}_{Environment.webcamSource.Name}_{Environment.destMxfmpeg2UseEmbeddedTimecode.Name}.mxf";
            string timecodeFF = "";
            string timecodeLF = "";

            TimeSpan startTimeSpan;
            TimeSpan stopTimeSpan;
            DateTime startTimeCode = DateTime.Today;
            DateTime stopTimeCode = DateTime.Today;
            DateTime firstTimeCode = new DateTime();
            DateTime lastTimeCode = new DateTime();
            int startTimeGap = 0;
            int stopTimeGap = 0;

            bool isTimecodesEqual = false;

            FileInfo fileInfo = new FileInfo(pathToFile);

            if (fileInfo.Exists)
            {
                MediaInfo mediainfo = new MediaInfo();
                mediainfo.Open(pathToFile);

                timecodeFF += mediainfo.Get(StreamKind.Other, 0, "TimeCode_FirstFrame");
                timecodeLF += mediainfo.Get(StreamKind.Other, 0, "TimeCode_LastFrame");

                if (timecodeFF != "" && timecodeFF.Length >= 8)
                {
                    timecodeFF = timecodeFF.Substring(0, 8);
                    startTimeSpan = TimeSpan.Parse(timecodeFF);
                    firstTimeCode = startTimeCode.Add(startTimeSpan);
                }

                startTimeGap = Convert.ToInt32(firstTimeCode.Subtract(startTime).TotalSeconds);

                if (timecodeLF != "" && timecodeLF.Length >= 8)
                {
                    timecodeLF = timecodeLF.Substring(0, 8);
                    stopTimeSpan = TimeSpan.Parse(timecodeLF);
                    lastTimeCode = stopTimeCode.Add(stopTimeSpan);
                }

                stopTimeGap = Convert.ToInt32(lastTimeCode.Subtract(stopTime).TotalSeconds);

                if (startTimeGap <= 1 & startTimeGap >= -1 & stopTimeGap <= 1 & stopTimeGap >= -1)
                {
                    isTimecodesEqual = true;
                }

                mediainfo.Close();

                Thread.Sleep(5000);

                fileInfo.MoveTo(editedPathToFile);
            }
            else
            {
                output.WriteLine("File doesn`t exist!");
            }

            await Utils.ClearAllEntities();

            output.WriteLine("\nAdding source result: " + addSource);
            output.WriteLine("\nAdding preset rsult: " + addPreset);
            output.WriteLine("\nAdding destination result: " + addDest);
            output.WriteLine("\nSetting source to channel result: " + setSource);
            output.WriteLine("\nSetting destination to channel result: " + setDest);
            output.WriteLine("\nStart recording result: " + startRec);
            output.WriteLine("\nStop recording result: " + stopRec);
            output.WriteLine("\nStart time: " + startTime);
            output.WriteLine("\nTime code of first frame: " + timecodeFF);
            output.WriteLine("\nStop time: " + stopTime);
            output.WriteLine("\nTime code of last frame: " + timecodeLF);
            output.WriteLine("\nStartTimeGap: " + startTimeGap);
            output.WriteLine("\nStopTimeGap: " + stopTimeGap);

            //Assert
            Assert.True(isTimecodesEqual);
        }

        [Fact]
        public async void recTimecodeUseSystemTime()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);

            // Create mp://mplaylist source
            MLiveClass myLive = new MLiveClass();
            MPlaylistClass myPlaylist = new MPlaylistClass();

            myPlaylist.FileNameSet(Environment.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("rectimecodeusesystemtime");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://rectimecodeusesystemtime", "");
            myLive.ObjectStart(null);

            // Act
            string addSource = await RestApiMethods.CreateNewSource(Environment.rectimecodeusesystemtime); 
            string addPreset = await RestApiMethods.CreatePreset(Environment.movMpeg4TimecodeSystemTime); 
            string addDest = await RestApiMethods.CreateDestination(Environment.destMovMpeg4TimecodeSystemTime); 
            string setSource = await RestApiMethods.SetSourceForChannel(0, Environment.rectimecodeusesystemtime.Name); 
            string setDest = await RestApiMethods.SetDestToChannel(0, Environment.destMovMpeg4TimecodeSystemTime.Name);
            string startRec = await RestApiMethods.StartRecord(0);

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            DateTime startTime = DateTime.Now;
            Thread.Sleep(10000);
            string stopRec = await RestApiMethods.StopRecord(0);
            DateTime stopTime = DateTime.Now;

            Thread.Sleep(2000);

            string pathToFile = Environment.destMovMpeg4TimecodeSystemTime.Location + $"\\{Environment.rectimecodeusesystemtime.Name}-{Environment.destMovMpeg4TimecodeSystemTime.Name}.mov";
            string editedPathToFile = Environment.destMovMpeg4TimecodeSystemTime.Location + $"\\recTimecodeUseSystemTime_{date}_{Environment.destMovMpeg4TimecodeSystemTime.Name}.mov";
            string timecodeFF = "";
            string timecodeLF = "";

            TimeSpan startTimeSpan;
            TimeSpan stopTimeSpan;
            DateTime startTimeCode = DateTime.Today;
            DateTime stopTimeCode = DateTime.Today;
            DateTime firstTimeCode = new DateTime();
            DateTime lastTimeCode = new DateTime();
            int startTimeGap = 0;
            int stopTimeGap = 0;

            bool isTimecodesEqual = false;

            FileInfo fileInfo = new FileInfo(pathToFile);
            
            if (fileInfo.Exists)
            {
                MediaInfo mediainfo = new MediaInfo();
                mediainfo.Open(pathToFile);

                timecodeFF += mediainfo.Get(StreamKind.Other, 0, "TimeCode_FirstFrame");
                timecodeLF += mediainfo.Get(StreamKind.Other, 0, "TimeCode_LastFrame");

                if (timecodeFF != "" && timecodeFF.Length >= 8)
                {
                    timecodeFF = timecodeFF.Substring(0, 8);
                    startTimeSpan = TimeSpan.Parse(timecodeFF);
                    firstTimeCode = startTimeCode.Add(startTimeSpan);
                }

                startTimeGap = Convert.ToInt32(firstTimeCode.Subtract(startTime).TotalSeconds);

                if (timecodeLF != "" && timecodeLF.Length >= 8)
                {
                    timecodeLF = timecodeLF.Substring(0, 8);
                    stopTimeSpan = TimeSpan.Parse(timecodeLF);
                    lastTimeCode = stopTimeCode.Add(stopTimeSpan);
                }

                stopTimeGap = Convert.ToInt32(lastTimeCode.Subtract(stopTime).TotalSeconds);

                if (startTimeGap <= 1 & startTimeGap >= -1 & stopTimeGap <= 1 & stopTimeGap >= -1)
                {
                    isTimecodesEqual = true;
                }

                mediainfo.Close();

                Thread.Sleep(1000);
                
                fileInfo.MoveTo(editedPathToFile);
            }
            else
            {
                output.WriteLine("File doesn`t exist!");
            }

            await Utils.ClearAllEntities();

            myPlaylist.ObjectClose();
            myLive.ObjectClose();

            output.WriteLine("\nAdding source result: " + addSource);
            output.WriteLine("\nAdding preset rsult: " + addPreset);
            output.WriteLine("\nAdding destination result: " + addDest);
            output.WriteLine("\nSetting source to channel result: " + setSource);
            output.WriteLine("\nSetting destination to channel result: " + setDest);
            output.WriteLine("\nStart recording result: " + startRec);
            output.WriteLine("\nStop recording result: " + stopRec);
            output.WriteLine("\nStart time: " + startTime);
            output.WriteLine("\nTime code of first frame: " + timecodeFF);
            output.WriteLine("\nStop time: " + stopTime);
            output.WriteLine("\nTime code of last frame: " + timecodeLF);
            output.WriteLine("\nStartTimeGap: " + startTimeGap);
            output.WriteLine("\nStopTimeGap: " + stopTimeGap);

            //Assert
            Assert.True(isTimecodesEqual);
        }

        [Fact]
        public async void recManualTimeCode()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);

            // Create mp://mplaylist source
            MLiveClass myLive = new MLiveClass();
            MPlaylistClass myPlaylist = new MPlaylistClass();

            myPlaylist.FileNameSet(Environment.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("recmanualtimecode");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://recmanualtimecode", "");
            myLive.ObjectStart(null);

            // Act
            string addSource = await RestApiMethods.CreateNewSource(Environment.recmanualtimecode); 
            string addPreset = await RestApiMethods.CreatePreset(Environment.movCiscoTimecodeManual); 
            string addDest = await RestApiMethods.CreateDestination(Environment.destMovCiscoTimecodeManual); 
            string setSource = await RestApiMethods.SetSourceForChannel(0, Environment.recmanualtimecode.Name);
            string setDest = await RestApiMethods.SetDestToChannel(0, Environment.destMovCiscoTimecodeManual.Name);
            string startRec = await RestApiMethods.StartRecord(0);

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            int rec_duration = 15000;
            int duration = rec_duration / 1000;
            Thread.Sleep(rec_duration);

            string stopRec = await RestApiMethods.StopRecord(0);

            Thread.Sleep(3000);

            string pathToFile = Environment.destMovCiscoTimecodeManual.Location + $"\\{Environment.recmanualtimecode.Name}-{Environment.destMovCiscoTimecodeManual.Name}.mov";
            string editedPathToFile = Environment.destMovCiscoTimecodeManual.Location + $"\\recManualTimeCode_{date}_{Environment.destMovCiscoTimecodeManual.Name}.mov";

            string timecodeFF = "";
            string timecodeLF = "";
            TimeSpan manualStartTimeCode = new TimeSpan(00, 00, 00);
            TimeSpan firstFrameTimeCode = new TimeSpan(00, 00, 00);
            TimeSpan lastFrameTimeCode = new TimeSpan(00, 00, 00);

            int startTimeGap = 0;
            int stopTimeGap = 0;

            bool isTimecodeEqualManual = false;

            FileInfo fileInfo = new FileInfo(pathToFile);

            if (fileInfo.Exists)
            {
                MediaInfo mediainfo = new MediaInfo();
                mediainfo.Open(pathToFile);

                timecodeFF += mediainfo.Get(StreamKind.Other, 0, "TimeCode_FirstFrame");
                timecodeLF += mediainfo.Get(StreamKind.Other, 0, "TimeCode_LastFrame");
               
                if (timecodeFF != "" && timecodeFF.Length >= 8)
                {
                    timecodeFF = timecodeFF.Substring(0, 8);
                    firstFrameTimeCode = TimeSpan.Parse(timecodeFF);
                }
                startTimeGap = Convert.ToInt32(firstFrameTimeCode.Subtract(manualStartTimeCode).TotalSeconds);

                if (timecodeLF != "" && timecodeLF.Length >= 8)
                {
                    timecodeLF = timecodeLF.Substring(0, 8);
                    lastFrameTimeCode = TimeSpan.Parse(timecodeLF);
                }
                stopTimeGap = Convert.ToInt32(lastFrameTimeCode.Subtract(firstFrameTimeCode).TotalSeconds);
                
                if (startTimeGap < 1 & startTimeGap > -1 & stopTimeGap < (duration + 1) & stopTimeGap >= (duration - 1))
                {
                    isTimecodeEqualManual = true;
                }
                mediainfo.Close();

                while (!fileInfo.Exists)
                {
                    Thread.Sleep(1000);
                }

                fileInfo.MoveTo(editedPathToFile);
            }
            else
            {
                output.WriteLine("File doesn`t exist!");
            }

            await Utils.ClearAllEntities();

            myPlaylist.ObjectClose();
            myLive.ObjectClose();

            output.WriteLine("\nAdding source result: " + addSource);
            output.WriteLine("\nAdding preset rsult: " + addPreset);
            output.WriteLine("\nAdding destination result: " + addDest);
            output.WriteLine("\nSetting source to channel result: " + setSource);
            output.WriteLine("\nSetting destination to channel result: " + setDest);
            output.WriteLine("\nStart recording result: " + startRec);
            output.WriteLine("\nStop recording result: " + stopRec);
            output.WriteLine("\nStart time: " + manualStartTimeCode);
            output.WriteLine("\nTime code of first frame: " + timecodeFF);
            output.WriteLine("\nDuration of recording: " + duration);
            output.WriteLine("\nTime code of last frame: " + timecodeLF);
            output.WriteLine("\nStartTimeGap: " + startTimeGap);
            output.WriteLine("\nStopTimeGap: " + stopTimeGap);
            
            //Assert
            Assert.True(isTimecodeEqualManual);
        }

        [Fact]
        public async void recDisableTimeCode()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);

            // Create mp://mplaylist source
            MLiveClass myLive = new MLiveClass();
            MPlaylistClass myPlaylist = new MPlaylistClass();

            myPlaylist.FileNameSet(Environment.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("recdisabletimecode");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://recdisabletimecode", "");
            myLive.ObjectStart(null);

            // Act
            string addSource = await RestApiMethods.CreateNewSource(Environment.recdisabletimecode); 
            string addPreset = await RestApiMethods.CreatePreset(Environment.mp4CiscoTimecodeDisable);
            string addDest = await RestApiMethods.CreateDestination(Environment.destMp4CiscoTimecodeDisable);
            string setSource = await RestApiMethods.SetSourceForChannel(0, Environment.recdisabletimecode.Name);
            string setDest = await RestApiMethods.SetDestToChannel(0, Environment.destMp4CiscoTimecodeDisable.Name);
            string startRec = await RestApiMethods.StartRecord(0);

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            int rec_duration = 15000;
            Thread.Sleep(rec_duration);

            string stopRec = await RestApiMethods.StopRecord(0);

            Thread.Sleep(5000);

            string pathToFile = Environment.destMp4CiscoTimecodeDisable.Location + $"\\{Environment.recdisabletimecode.Name}-{Environment.destMp4CiscoTimecodeDisable.Name}.mp4";
            string editedPathToFile = Environment.destMp4CiscoTimecodeDisable.Location + $"\\recDisableTimeCode_{date}_{Environment.destMp4CiscoTimecodeDisable.Name}.mp4";

            string timecodeFF = "";
            string timecodeLF = "";
            bool isTimecodesDisabled = false;

            FileInfo fileInfo = new FileInfo(pathToFile);

            if (fileInfo.Exists)
            {
                MediaInfo mediainfo = new MediaInfo();
                mediainfo.Open(pathToFile);
                
                timecodeFF += mediainfo.Get(StreamKind.Other, 0, "TimeCode_FirstFrame");
                timecodeLF += mediainfo.Get(StreamKind.Other, 0, "TimeCode_LastFrame");

                if (timecodeFF == "" & timecodeLF == "")
                {
                    isTimecodesDisabled = true;
                }
                mediainfo.Close();

                while (!fileInfo.Exists)
                {
                    Thread.Sleep(1000);
                }

                fileInfo.MoveTo(editedPathToFile);
            }
            else
            {
                output.WriteLine("File doesn`t exist!");
            }
            
            await Utils.ClearAllEntities();

            myPlaylist.ObjectClose();
            myLive.ObjectClose();

            output.WriteLine("\nAdding source result: " + addSource);
            output.WriteLine("\nAdding preset rsult: " + addPreset);
            output.WriteLine("\nAdding destination result: " + addDest);
            output.WriteLine("\nSetting source to channel result: " + setSource);
            output.WriteLine("\nSetting destination to channel result: " + setDest);
            output.WriteLine("\nStart recording result: " + startRec);
            output.WriteLine("\nStop recording result: " + stopRec);
            output.WriteLine("\nExpected time code of first fame is empty. Time code of first frame: " + timecodeFF);
            output.WriteLine("\nExpected time code of last frame is empty. Time code of last frame: " + timecodeLF);

            //Assert
            Assert.True(isTimecodesDisabled);
        }
    }
}