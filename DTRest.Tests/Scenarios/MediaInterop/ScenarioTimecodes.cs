using Microsoft.VisualStudio.TestPlatform.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediaInfoLib;
using Newtonsoft.Json.Linq;
using DTRest.Models;
using MPLATFORMLib;

namespace DTRest.Tests
{
    [Collection(DirectTakeCollection.Name)]

    public class ScenarioTimecodes : RestTestBase
    {
        private readonly ITestOutputHelper output;

        public ScenarioTimecodes(ITestOutputHelper output, DirectTakeStand stand) : base(stand, output)
        {
            this.output = output;
        }

        [DirectTakeFact(new[] { "MEDIA_FILE" }, Media = true)]
        public async Task recUseEmbeddedTimecode()
        {
            // Act
            string addSource = await Api.CreateNewSourceAsync(Data.webcamSource);
            string addPreset = await Api.CreatePresetAsync(Data.mxfmpeg2UseEmbeddedTimecode);
            string addDest = await Api.CreateDestinationAsync(Data.destMxfmpeg2UseEmbeddedTimecode);
            string setSource = await Api.SetSourceForChannelAsync(0, Data.webcamSource.Name);
            string setDest = await Api.SetDestToChannelAsync(0, Data.destMxfmpeg2UseEmbeddedTimecode.Name);
            string startRec = await Api.StartRecordAsync(0);
            DateTime startTime = DateTime.Now;

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            await Task.Delay(10000);
            string stopRec = await Api.StopRecordAsync(0);
            DateTime stopTime = DateTime.Now;

            await Task.Delay(5000);

            string pathToFile = Data.destMxfmpeg2UseEmbeddedTimecode.Location + $"\\{Data.webcamSource.Name}-{Data.destMxfmpeg2UseEmbeddedTimecode.Name}.mxf";
            string editedPathToFile = Data.destMxfmpeg2UseEmbeddedTimecode.Location + $"\\recUseEmbeddedTimecode_{date}_{Data.webcamSource.Name}_{Data.destMxfmpeg2UseEmbeddedTimecode.Name}.mxf";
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

                await Task.Delay(5000);

                fileInfo.MoveTo(editedPathToFile);
            }
            else
            {
                output.WriteLine("File doesn`t exist!");
            }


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

        [DirectTakeFact(new[] { "MEDIA_FILE" }, Media = true)]
        public async Task recTimecodeUseSystemTime()
        {
            // Arrange

            // Create mp://mplaylist source
            MLiveClass myLive = TrackMedia(new MLiveClass(), item => item.ObjectClose());
            MPlaylistClass myPlaylist = TrackMedia(new MPlaylistClass(), item => item.ObjectClose());

            myPlaylist.FileNameSet(Data.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("rectimecodeusesystemtime");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://rectimecodeusesystemtime", "");
            myLive.ObjectStart(null);

            // Act
            string addSource = await Api.CreateNewSourceAsync(Data.rectimecodeusesystemtime);
            string addPreset = await Api.CreatePresetAsync(Data.movMpeg4TimecodeSystemTime);
            string addDest = await Api.CreateDestinationAsync(Data.destMovMpeg4TimecodeSystemTime);
            string setSource = await Api.SetSourceForChannelAsync(0, Data.rectimecodeusesystemtime.Name);
            string setDest = await Api.SetDestToChannelAsync(0, Data.destMovMpeg4TimecodeSystemTime.Name);
            string startRec = await Api.StartRecordAsync(0);

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            DateTime startTime = DateTime.Now;
            await Task.Delay(10000);
            string stopRec = await Api.StopRecordAsync(0);
            DateTime stopTime = DateTime.Now;

            await Task.Delay(2000);

            string pathToFile = Data.destMovMpeg4TimecodeSystemTime.Location + $"\\{Data.rectimecodeusesystemtime.Name}-{Data.destMovMpeg4TimecodeSystemTime.Name}.mov";
            string editedPathToFile = Data.destMovMpeg4TimecodeSystemTime.Location + $"\\recTimecodeUseSystemTime_{date}_{Data.destMovMpeg4TimecodeSystemTime.Name}.mov";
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

                await Task.Delay(5000);

                fileInfo.MoveTo(editedPathToFile);
            }
            else
            {
                output.WriteLine("File doesn`t exist!");
            }


            CloseMedia(myPlaylist);
            CloseMedia(myLive);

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

        [DirectTakeFact(new[] { "MEDIA_FILE" }, Media = true)]
        public async Task recManualTimeCode()
        {
            // Arrange

            // Create mp://mplaylist source
            MLiveClass myLive = TrackMedia(new MLiveClass(), item => item.ObjectClose());
            MPlaylistClass myPlaylist = TrackMedia(new MPlaylistClass(), item => item.ObjectClose());

            myPlaylist.FileNameSet(Data.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("recmanualtimecode");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://recmanualtimecode", "");
            myLive.ObjectStart(null);

            // Act
            string addSource = await Api.CreateNewSourceAsync(Data.recmanualtimecode);
            string addPreset = await Api.CreatePresetAsync(Data.movCiscoTimecodeManual);
            string addDest = await Api.CreateDestinationAsync(Data.destMovCiscoTimecodeManual);
            string setSource = await Api.SetSourceForChannelAsync(0, Data.recmanualtimecode.Name);
            string setDest = await Api.SetDestToChannelAsync(0, Data.destMovCiscoTimecodeManual.Name);
            string startRec = await Api.StartRecordAsync(0);

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            int rec_duration = 15000;
            int duration = rec_duration / 1000;
            await Task.Delay(rec_duration);

            string stopRec = await Api.StopRecordAsync(0);

            await Task.Delay(3000);

            string pathToFile = Data.destMovCiscoTimecodeManual.Location + $"\\{Data.recmanualtimecode.Name}-{Data.destMovCiscoTimecodeManual.Name}.mov";
            string editedPathToFile = Data.destMovCiscoTimecodeManual.Location + $"\\recManualTimeCode_{date}_{Data.destMovCiscoTimecodeManual.Name}.mov";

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

                await Task.Delay(5000);

                fileInfo.MoveTo(editedPathToFile);
            }
            else
            {
                output.WriteLine("File doesn`t exist!");
            }


            CloseMedia(myPlaylist);
            CloseMedia(myLive);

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

        [DirectTakeFact(new[] { "MEDIA_FILE" }, Media = true)]
        public async Task recDisableTimeCode()
        {
            // Arrange

            // Create mp://mplaylist source
            MLiveClass myLive = TrackMedia(new MLiveClass(), item => item.ObjectClose());
            MPlaylistClass myPlaylist = TrackMedia(new MPlaylistClass(), item => item.ObjectClose());

            myPlaylist.FileNameSet(Data.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("recdisabletimecode");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://recdisabletimecode", "");
            myLive.ObjectStart(null);

            // Act
            string addSource = await Api.CreateNewSourceAsync(Data.recdisabletimecode);
            string addPreset = await Api.CreatePresetAsync(Data.mp4CiscoTimecodeDisable);
            string addDest = await Api.CreateDestinationAsync(Data.destMp4CiscoTimecodeDisable);
            string setSource = await Api.SetSourceForChannelAsync(0, Data.recdisabletimecode.Name);
            string setDest = await Api.SetDestToChannelAsync(0, Data.destMp4CiscoTimecodeDisable.Name);
            string startRec = await Api.StartRecordAsync(0);

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            int rec_duration = 15000;
            await Task.Delay(rec_duration);

            string stopRec = await Api.StopRecordAsync(0);

            await Task.Delay(5000);

            string pathToFile = Data.destMp4CiscoTimecodeDisable.Location + $"\\{Data.recdisabletimecode.Name}-{Data.destMp4CiscoTimecodeDisable.Name}.mp4";
            string editedPathToFile = Data.destMp4CiscoTimecodeDisable.Location + $"\\recDisableTimeCode_{date}_{Data.destMp4CiscoTimecodeDisable.Name}.mp4";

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

                await Task.Delay(5000);

                fileInfo.MoveTo(editedPathToFile);
            }
            else
            {
                output.WriteLine("File doesn`t exist!");
            }


            CloseMedia(myPlaylist);
            CloseMedia(myLive);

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
