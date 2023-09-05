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

            string pathToFile = Environment.destinationMp4H265Aac.Location + $"\\{Environment.bmdSource.Name}-{Environment.destinationMp4H265Aac.Name}.mp4";
            string editedPathToFile = Environment.destinationMp4H265Aac.Location + $"\\Scenario8ScheduleSyncOnlyRecording_{date}_{Environment.bmdSource.Name}_{Environment.destinationMp4H265Aac.Name}.mp4";
            string pathToFile2 = Environment.destinationMp4H265Aac.Location + $"\\{Environment.mplink_source.Name}-{Environment.destinationMp4H265Aac.Name}.mp4";
            string editedPathToFile2 = Environment.destinationMp4H265Aac.Location + $"\\Scenario8ScheduleSyncOnlyRecording_{date}_{Environment.mplink_source.Name}_{Environment.destinationMp4H265Aac.Name}.mp4";

            string format = "";
            string videoCodec = "";
            string audioCodec = "";

            FileInfo file = new FileInfo(pathToFile);
            FileInfo file2 = new FileInfo(pathToFile2);
            if (file.Exists)
            {
                MediaInfo mediainfo = new MediaInfo();
                mediainfo.Open(pathToFile);
                mediainfo.Open(pathToFile2);

                format += mediainfo.Get(StreamKind.General, 0, "Format");
                videoCodec += mediainfo.Get(StreamKind.Video, 0, "Format");
                audioCodec += mediainfo.Get(StreamKind.Audio, 0, "Format");

                if (format == "MPEG-4" & videoCodec == "HEVC" & audioCodec.Contains("AAC"))
                {
                    isParametersCorrect = true;
                }
                mediainfo.Close();

                Thread.Sleep(2000);

                file.MoveTo(editedPathToFile);
                file2.MoveTo(editedPathToFile2);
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
            output.WriteLine("\nExpected format: MPEG-4. Actual format: " + format);
            output.WriteLine("\nExpected video codec: HEVC. Actual video codec: " + videoCodec);
            output.WriteLine("\nExpected audio codec: AAC. Actual audio codec: " + audioCodec);

            //Assert
            Assert.True(isParametersCorrect);
        }
    }
}
