using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XUnit.Project.Attributes;
using Xunit;
using Xunit.Abstractions;
using MediaInfoLib;
using MPLATFORMLib;

namespace DTRest.Tests
{
    [Collection("Sequential")]

    public class Scenario8ScheduleInSyncOnlyRecording
    {
        private readonly ITestOutputHelper output;

        public Scenario8ScheduleInSyncOnlyRecording(ITestOutputHelper output)
        {
            this.output = output;
        }

        [Fact, TestPriority(8)]
        public async Task scheduleInSyncOnlyRecording()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            bool isParametersCorrect = false;

            // Act
            string resultSource1Adding = await RestApiMethods.CreateNewSource(Environment.bmdSource);
            string resultSource2Adding = await RestApiMethods.CreateNewSource(Environment.mplink_source);
            string resultPresetAdding = await RestApiMethods.CreatePreset(Environment.mp4H265Aac);
            string resultAddingDest = await RestApiMethods.CreateDestination(Environment.destinationMp4H265Aac);
            string resultChannel1Setting = await RestApiMethods.SetSourceForChannel(0, Environment.bmdSource.Name);
            string resultChannel2Setting = await RestApiMethods.SetSourceForChannel(1, Environment.mplink_source.Name);
            string resultDest1Setting = await RestApiMethods.SetDestToChannel(0, Environment.destinationMp4H265Aac.Name);
            string resultDest2Setting = await RestApiMethods.SetDestToChannel(1, Environment.destinationMp4H265Aac.Name);
            string resultInsync1Setting = await RestApiMethods.EnableInSync(0);
            string resultInsync2Setting = await RestApiMethods.EnableInSync(1);
            string resultSetSchedule = await RestApiMethods.SetScheduleParameters(Environment.scheduleInSyncOnly);

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            Thread.Sleep(130000);

            string pathToFirstFile = Environment.destinationMp4H265Aac.Location + $"\\{Environment.bmdSource.Name}-{Environment.destinationMp4H265Aac.Name}.mp4";
            string editedPathToFirstFile = Environment.destinationMp4H265Aac.Location + $"\\Scenario8ScheduleSyncOnlyRecording_{date}_{Environment.bmdSource.Name}_{Environment.destinationMp4H265Aac.Name}.mp4";
            string pathToSecondFile = Environment.destinationMp4H265Aac.Location + $"\\{Environment.mplink_source.Name}-{Environment.destinationMp4H265Aac.Name}.mp4";
            string editedPathToSecondFile = Environment.destinationMp4H265Aac.Location + $"\\Scenario8ScheduleSyncOnlyRecording_{date}_{Environment.mplink_source.Name}_{Environment.destinationMp4H265Aac.Name}.mp4";

            string formatFirstFile = "";
            string videoCodecFirstFile = "";
            string audioCodecFirstFile = "";
            string formatSecondFile = "";
            string videoCodecSecondFile = "";
            string audioCodecSecondFile = "";

            FileInfo firstFile = new FileInfo(pathToFirstFile);
            FileInfo secondFile = new FileInfo(pathToSecondFile);

            if (firstFile.Exists && secondFile.Exists)
            {
                MediaInfo mediainfo1 = new MediaInfo();
                MediaInfo mediainfo2 = new MediaInfo();

                mediainfo1.Open(pathToFirstFile);

                formatFirstFile += mediainfo1.Get(StreamKind.General, 0, "Format");
                videoCodecFirstFile += mediainfo1.Get(StreamKind.Video, 0, "Format");
                audioCodecFirstFile += mediainfo1.Get(StreamKind.Audio, 0, "Format");

                mediainfo2.Open(pathToSecondFile);

                formatSecondFile += mediainfo2.Get(StreamKind.General, 0, "Format");
                videoCodecSecondFile += mediainfo2.Get(StreamKind.Video, 0, "Format");
                audioCodecSecondFile += mediainfo2.Get(StreamKind.Audio, 0, "Format");

                if (formatFirstFile == "MPEG-4" & videoCodecFirstFile == "HEVC" & audioCodecFirstFile.Contains("AAC") &
                    formatSecondFile == "MPEG-4" & videoCodecSecondFile == "HEVC" & audioCodecSecondFile.Contains("AAC"))
                {
                    isParametersCorrect = true;
                }

                mediainfo1.Close();
                mediainfo2.Close();

                Thread.Sleep(2000);

                firstFile.MoveTo(editedPathToFirstFile);
                secondFile.MoveTo(editedPathToSecondFile);
            }

            await Utils.ClearAllEntities();

            output.WriteLine("\nFirst source adding result: " + resultSource1Adding);
            output.WriteLine("\nSecond source adding result: " + resultChannel2Setting);
            output.WriteLine("\nPreset adding result: " + resultPresetAdding);
            output.WriteLine("\nDestination adding result: " + resultAddingDest);
            output.WriteLine("\nFirst channel setting result: " + resultChannel1Setting);
            output.WriteLine("\nSecond channel setting result: " + resultChannel2Setting);
            output.WriteLine("\nDestination to first channel setting result: " + resultDest1Setting);
            output.WriteLine("\nDestination to second channel setting result: " + resultDest2Setting);
            output.WriteLine("\nEnabling <in sync> flag to first channel result: " + resultInsync1Setting);
            output.WriteLine("\nEnabling <in sync> flag to second channel result: " + resultInsync2Setting);
            output.WriteLine("\nSchedule setting result: " + resultSetSchedule);
            output.WriteLine("\nExpected format of first file: MPEG-4. Actual format: " + formatFirstFile);
            output.WriteLine("\nExpected video codec of first file: HEVC. Actual video codec: " + videoCodecFirstFile);
            output.WriteLine("\nExpected audio codec of first file: AAC. Actual audio codec: " + audioCodecFirstFile);
            output.WriteLine("\nExpected format of second file: MPEG-4. Actual format: " + formatSecondFile);
            output.WriteLine("\nExpected video codec of second file: HEVC. Actual video codec: " + videoCodecSecondFile);
            output.WriteLine("\nExpected audio codec of second file: AAC. Actual audio codec: " + audioCodecSecondFile);

            //Assert
            Assert.True(isParametersCorrect);
        }
    }
}
