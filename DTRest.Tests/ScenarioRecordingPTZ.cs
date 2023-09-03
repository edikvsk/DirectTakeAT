using MediaInfoLib;
using MPLATFORMLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit.Abstractions;
using XUnit.Project.Attributes;

namespace DTRest.Tests
{
    public class ScenarioRecordingPTZ
    {
        private readonly ITestOutputHelper output;

        public ScenarioRecordingPTZ(ITestOutputHelper output)
        {
            this.output = output;
        }

        [Fact, TestPriority(50)]
        public async void ptzSourceRecording()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            bool isFormatCorrect = false;

            // Act
            try
            {
                string resultSourceAdding = await RestApiMethods.CreateNDISource(Environment.ndiSourcePTZ);
                string resultPresetAdding = await RestApiMethods.CreatePreset(Environment.mp4H265Aac);
                string resultAddingDest = await RestApiMethods.CreateDestination(Environment.destinationMp4H265Aac);
                string resultChannelSetting = await RestApiMethods.SetSourceForChannel(0, Environment.ndiSourcePTZ.Name);
                string resultDestSetting = await RestApiMethods.SetDestToChannel(0, Environment.destinationMp4H265Aac.Name);
                string resultStartRec = await RestApiMethods.StartRecord(0);

                DateTime dateTime = DateTime.Now;
                string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

                Thread.Sleep(10000);
                string resultStopRec = await RestApiMethods.StopRecord(0);

                Thread.Sleep(3000);

                string pathToFile = Environment.destinationMp4H265Aac.Location + $"\\{Environment.ndiSourcePTZ.Name}-{Environment.destinationMp4H265Aac.Name}.mp4";
                string editedPathToFile = Environment.destinationMp4H265Aac.Location + $"\\ScenarioRecordingPTZ_{date}_{Environment.ndiSourcePTZ.Name}_{Environment.destinationMp4H265Aac.Name}.mp4";

                string format = "";

                FileInfo file = new FileInfo(pathToFile);
                if (file.Exists)
                {
                    MediaInfo mediainfo = new MediaInfo();
                    mediainfo.Open(pathToFile);

                    format += mediainfo.Get(StreamKind.General, 0, "Format");

                    if (format == "MPEG-4")
                    {
                        isFormatCorrect = true;
                    }
                    mediainfo.Close();

                    Thread.Sleep(2000);

                    file.MoveTo(editedPathToFile);
                }

                output.WriteLine("Expected and actual formats are equal: " + format);
                output.WriteLine("\nSource adding result: " + resultSourceAdding);
                output.WriteLine("\nPreset adding result: " + resultPresetAdding);
                output.WriteLine("\nDestination adding result: " + resultAddingDest);
                output.WriteLine("\nSetting source to channel result: " + resultChannelSetting);
                output.WriteLine("\nSetting destination to channel result: " + resultDestSetting);
                output.WriteLine("\nStart of recording result: " + resultStartRec);
                output.WriteLine("\nStop of recording result: " + resultStopRec);
                output.WriteLine("\nExpected format: MPEG-4. Actual format: " + format);

            }
            catch (Exception ex)
            {
                output.WriteLine(ex.ToString());
            }

            await Utils.ClearAllEntities();


            //Assert
            Assert.True(isFormatCorrect);
        }
            
    }
}

