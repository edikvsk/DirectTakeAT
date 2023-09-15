using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;
using MediaInfoLib;
using MPLATFORMLib;

namespace DTRest.Tests
{
    [Collection("Sequential")]

    public class ScenarioSyncRecording
    {
        private readonly ITestOutputHelper output;

        public ScenarioSyncRecording(ITestOutputHelper output)
        {
            this.output = output;
        }

        [Fact]
        public async Task SyncRecording()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            bool isTimecodesEqual = false;

            // Play file
            MFileClass mFile = new MFileClass();
            mFile.FileNameSet(Environment.dirFileToPlay, "");
            Thread.Sleep(2000);
            mFile.FilePlayStart();
            mFile.PropsSet("loop", "true");
            // Create an instance of MRenderer object
            MRendererClass pRender = new MRendererClass();
            //Enumerate devices
            int devices = 0;

            pRender.DeviceGetCount(0, "renderer", out devices);

            List<string> renderersList = new List<string>();
            for (int i = 0; i < devices; i++)
            {
                string strName;
                string strXML;
                pRender.DeviceGetByIndex(0, "renderer", i, out strName, out strXML);
                renderersList.Add(strName);
            }

            pRender.DeviceSet("renderer", Environment.bmd_renderer, "");
            // Set output line
            int nCount = 0;
            try
            {
                pRender.DeviceGetCount(0, "renderer::line-out", out nCount);

            }
            catch { }

            List<string> myLinesList = new List<string>();
            if (nCount > 0)
            {
                for (int i = 0; i < nCount; i++)
                {
                    string strName;
                    string strDesc;
                    pRender.DeviceGetByIndex(0, "renderer::line-out", i, out strName, out strDesc);
                    myLinesList.Add(strName);
                    Console.WriteLine(myLinesList);
                }
            }

            // Act
            string resultSource1Adding = await RestApiMethods.CreateNewSource(Environment.bmdSource); 
            string resultSource2Adding = await RestApiMethods.CreateNewSource(Environment.webcamSource); 
            string resultPresetAdding = await RestApiMethods.CreatePreset(Environment.movMpeg4TimecodeSystemTime);
            string resultAddingDest = await RestApiMethods.CreateDestination(Environment.destMovMpeg4TimecodeSystemTime);
            string resultChannel1Setting = await RestApiMethods.SetSourceForChannel(0, Environment.bmdSource.Name); 
            string resultChannel2Setting = await RestApiMethods.SetSourceForChannel(1, Environment.webcamSource.Name); 
            string resultDest1Setting = await RestApiMethods.SetDestToChannel(0, Environment.destMovMpeg4TimecodeSystemTime.Name);
            string resultDest2Setting = await RestApiMethods.SetDestToChannel(1, Environment.destMovMpeg4TimecodeSystemTime.Name);
            string resultSetConversion = await RestApiMethods.SetConversionSettings(Environment.conversionProgressive);
            string resultInsync1Setting = await RestApiMethods.EnableInSync(0);
            string resultInsync2Setting = await RestApiMethods.EnableInSync(1);
            string resultStartSyncrec = await RestApiMethods.SyncRecStart();

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            Thread.Sleep(30000);
            string resultStopRec = await RestApiMethods.SyncRecStop();

            Thread.Sleep(3000);

            string pathToFirstFile = Environment.destMovMpeg4TimecodeSystemTime.Location + $"\\{Environment.bmdSource.Name}-{Environment.destMovMpeg4TimecodeSystemTime.Name}.mov";
            string editedPathToFirstFile = Environment.destMovMpeg4TimecodeSystemTime.Location + $"\\ScenarioSyncRecording_{date}_{Environment.bmdSource.Name}-{Environment.destMovMpeg4TimecodeSystemTime.Name}.mov";
            string pathToSecondFile = Environment.destMovMpeg4TimecodeSystemTime.Location + $"\\{Environment.webcamSource.Name}-{Environment.destMovMpeg4TimecodeSystemTime.Name}.mov";
            string editedPathToSecondFile = Environment.destMovMpeg4TimecodeSystemTime.Location + $"\\ScenarioSyncRecording_{date}_{Environment.webcamSource.Name}-{Environment.destMovMpeg4TimecodeSystemTime.Name}.mov";

            TimeSpan startTimeSpan;
            TimeSpan stopTimeSpan;
            DateTime startTimeCode = DateTime.Today;
            DateTime stopTimeCode = DateTime.Today;
            DateTime v1firstFrameTimeCode = new DateTime();
            DateTime v1lastFrameTimeCode = new DateTime();
            DateTime v2firstFrameTimeCode = new DateTime();
            DateTime v2lastFrameTimeCode = new DateTime();
            int ffTimecodesDiff;
            int lfTimecodesDiff;

            FileInfo firstFile = new FileInfo(pathToFirstFile);
            FileInfo secondFile = new FileInfo(pathToSecondFile);

            if (firstFile.Exists)
            {
                MediaInfo mediainfo1 = new MediaInfo();
                mediainfo1.Open(pathToFirstFile);

                string timecodeFF1 = "";
                string timecodeLF1 = "";
                timecodeFF1 += mediainfo1.Get(StreamKind.Other, 0, "TimeCode_FirstFrame");
                timecodeLF1 += mediainfo1.Get(StreamKind.Other, 0, "TimeCode_LastFrame");

                if (timecodeFF1 != "" && timecodeFF1.Length >= 8)
                {
                    timecodeFF1 = timecodeFF1.Substring(0, 8);
                    startTimeSpan = TimeSpan.Parse(timecodeFF1);
                    v1firstFrameTimeCode = startTimeCode.Add(startTimeSpan);
                }

                if (timecodeLF1 != "" && timecodeLF1.Length >= 8)
                {
                    timecodeLF1 = timecodeLF1.Substring(0, 8);
                    stopTimeSpan = TimeSpan.Parse(timecodeLF1);
                    v1lastFrameTimeCode = stopTimeCode.Add(stopTimeSpan);
                }

                mediainfo1.Close();

                Thread.Sleep(5000);

                firstFile.MoveTo(editedPathToFirstFile);
            }

            if (secondFile.Exists) 
            {
                MediaInfo mediainfo2 = new MediaInfo();
                mediainfo2.Open(pathToSecondFile);

                string timecodeFF2 = "";
                string timecodeLF2 = "";
                timecodeFF2 += mediainfo2.Get(StreamKind.Other, 0, "TimeCode_FirstFrame");
                timecodeLF2 += mediainfo2.Get(StreamKind.Other, 0, "TimeCode_LastFrame");

                if (timecodeFF2 != "" && timecodeFF2.Length >= 8)
                {
                    timecodeFF2 = timecodeFF2.Substring(0, 8);
                    startTimeSpan = TimeSpan.Parse(timecodeFF2);
                    v2firstFrameTimeCode = startTimeCode.Add(startTimeSpan);
                }

                if (timecodeLF2 != "" && timecodeLF2.Length >= 8)
                {
                    timecodeLF2 = timecodeLF2.Substring(0, 8);
                    stopTimeSpan = TimeSpan.Parse(timecodeLF2);
                    v2lastFrameTimeCode = stopTimeCode.Add(stopTimeSpan);
                }

                mediainfo2.Close();

                Thread.Sleep(5000);

                secondFile.MoveTo(editedPathToSecondFile);
            }

            ffTimecodesDiff = Convert.ToInt32(v1firstFrameTimeCode.Subtract(v2firstFrameTimeCode).TotalSeconds);
            lfTimecodesDiff = Convert.ToInt32(v1lastFrameTimeCode.Subtract(v2lastFrameTimeCode).TotalSeconds);
           
            if(ffTimecodesDiff <= 1 & ffTimecodesDiff >= -1 & lfTimecodesDiff <= 1 & lfTimecodesDiff >= -1)
            {
                isTimecodesEqual = true;
            }
            
            await Utils.ClearAllEntities();

            pRender.ObjectClose();
            mFile.ObjectClose();

            output.WriteLine("\nFirst Source adding result: " + resultSource1Adding);
            output.WriteLine("\nSecond Source adding result: " + resultSource2Adding);
            output.WriteLine("\nPreset adding result: " + resultPresetAdding);
            output.WriteLine("\nDestination adding result: " + resultAddingDest);
            output.WriteLine("\nFirst Channel Adding to Preview result: " + resultChannel1Setting);
            output.WriteLine("\nSecond Channel Adding to Preview result: " + resultChannel2Setting);
            output.WriteLine("\nDestination Adding to First Channel result: " + resultDest1Setting);
            output.WriteLine("\nDestination Adding to Second Channel result: " + resultDest2Setting);
            output.WriteLine("\nSetting InSync flag to First Channel result: " + resultInsync1Setting);
            output.WriteLine("\nSetting InSync flag to Second Channel result: " + resultInsync2Setting);
            output.WriteLine("\nStarting Sync Rec result: " + resultStartSyncrec);
            output.WriteLine("\nStoping Sync Rec result: " + resultStopRec);
            output.WriteLine("\nTimecode of first frame for first file: " + v1firstFrameTimeCode);
            output.WriteLine("\nTimecode of first frame for second file: " + v2firstFrameTimeCode);
            output.WriteLine("\nTimecode of last frame for first file: " + v1lastFrameTimeCode);
            output.WriteLine("\nTimecode of last frame for second file: " + v2lastFrameTimeCode);
            output.WriteLine("\nDifference between timecodes of first frame: " + ffTimecodesDiff);
            output.WriteLine("\nDifference between timecodes of last frame: " + lfTimecodesDiff);

            //Assert
            Assert.True(isTimecodesEqual);
        }
    }
}
