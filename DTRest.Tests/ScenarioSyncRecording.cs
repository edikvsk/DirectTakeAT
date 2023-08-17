using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;
using XUnit.Project.Attributes;
using MediaInfoLib;

namespace DTRest.Tests
{
    public class ScenarioSyncRecording
    {
        private readonly ITestOutputHelper output;

        public ScenarioSyncRecording(ITestOutputHelper output)
        {
            this.output = output;
        }

        [Fact, TestPriority(18)]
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
            
            // Act
            string resultSource1Adding = await RestApiMethods.CreateNewSource(Environment.mplink_source); // bmd8kProSource
            string resultSource2Adding = await RestApiMethods.CreateNewSource(Environment.webcam_source); // bmd8kProSource2
            string resultPresetAdding = await RestApiMethods.CreatePreset(Environment.movMpeg4TimecodeSystemTime); //mp4_h265_aac
            string resultAddingDest = await RestApiMethods.CreateDestination(Environment.destMovMpeg4TimecodeSystemTime); //destination_mp4_h265_aac
            string resultChannel1Setting = await RestApiMethods.SetSourceForChannel(0, Environment.mplink_source.Name); // Environment.bmd8kProSource.Name
            string resultChannel2Setting = await RestApiMethods.SetSourceForChannel(1, Environment.webcam_source.Name); // Environment.bmd8kProSource2.Name
            string resultDest1Setting = await RestApiMethods.SetDestToChannel(0, Environment.destMovMpeg4TimecodeSystemTime.Name);
            string resultDest2Setting = await RestApiMethods.SetDestToChannel(1, Environment.destMovMpeg4TimecodeSystemTime.Name);
            string resultSetConversion = await RestApiMethods.SetConversionSettings(Environment.conversionProgressive);
            string resultInsync1Setting = await RestApiMethods.EnableInSync(0);
            string resultInsync2Setting = await RestApiMethods.EnableInSync(1);
            string resultStartSyncrec = await RestApiMethods.SyncRecStart();
            Thread.Sleep(30000);
            string resultStopRec = await RestApiMethods.SyncRecStop();

            Thread.Sleep(3000);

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

            MediaInfo mediainfo1 = new MediaInfo();
            mediainfo1.Open(Environment.destMovMpeg4TimecodeSystemTime.Location + $"\\{Environment.mplink_source.Name}-{Environment.destMovMpeg4TimecodeSystemTime.Name}.mp4");
            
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

            MediaInfo mediainfo2 = new MediaInfo();
            mediainfo2.Open(Environment.destination_mp4_nvidiah265_aac.Location + $"\\{Environment.webcam_source.Name}-{Environment.destination_mp4_nvidiah265_aac.Name}.mp4");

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

            ffTimecodesDiff = Convert.ToInt32(v1firstFrameTimeCode.Subtract(v2firstFrameTimeCode).TotalSeconds);
            /*if (ffTimecodesDiff > 1 | ffTimecodesDiff < -1)
            {
                isTimecodesEqual = false;
            } */

            lfTimecodesDiff = Convert.ToInt32(v1lastFrameTimeCode.Subtract(v2lastFrameTimeCode).TotalSeconds);
            /*if (lfTimecodesDiff > 1 | lfTimecodesDiff < -1)
            {
                isTimecodesEqual = false;
            } */
            if(ffTimecodesDiff <= 1 & ffTimecodesDiff >= -1 & lfTimecodesDiff <= 1 & lfTimecodesDiff >= -1)
            {
                isTimecodesEqual = true;
            }
            mediainfo2.Close();

            await Utils.ClearAllEntities();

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
            output.WriteLine("\nTimecode of first frame for " + $"{Environment.mplink_source.Name}-{Environment.destination_mp4_nvidiah265_aac.Name}.mp4: " + v1firstFrameTimeCode);
            output.WriteLine("\nTimecode of first frame for " + $"{Environment.webcam_source.Name}-{Environment.destination_mp4_nvidiah265_aac.Name}.mp4: " + v2firstFrameTimeCode);
            output.WriteLine("\nTimecode of last frame for " + $"{Environment.mplink_source.Name}-{Environment.destination_mp4_nvidiah265_aac.Name}.mp4: " + v1lastFrameTimeCode);
            output.WriteLine("\nTimecode of last frame for " + $"{Environment.webcam_source.Name}-{Environment.destination_mp4_nvidiah265_aac.Name}.mp4: " + v2lastFrameTimeCode);
            output.WriteLine("\nDifference between timecodes of first frame: " + ffTimecodesDiff);
            output.WriteLine("\nDifference between timecodes of last frame: " + lfTimecodesDiff);

            //Assert
            Assert.True(isTimecodesEqual);
        }
    }
}
