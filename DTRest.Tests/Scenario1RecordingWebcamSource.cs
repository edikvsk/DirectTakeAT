using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XUnit.Project.Attributes;
using Xunit;
using Xunit.Abstractions;
using MediaInfoLib;

namespace DTRest.Tests
{
    public class Scenario1RecordingWebcamSource
    {
        private readonly ITestOutputHelper output;

        public Scenario1RecordingWebcamSource(ITestOutputHelper output)
        {
            this.output = output;
        }

        [Fact, TestPriority(1)]
        public async void oneSourceRecording()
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
            try
            {
                string addSource = await RestApiMethods.CreateNewSource(Environment.webcamSource); // logitech_brio_source
                string addPreset = await RestApiMethods.CreatePreset(Environment.mp4H265Aac);
                string addDest = await RestApiMethods.CreateDestination(Environment.destinationMp4H265Aac); 
                string setSource = await RestApiMethods.SetSourceForChannel(0, Environment.webcamSource.Name); // logitech_brio_source
                string setDest = await RestApiMethods.SetDestToChannel(0, Environment.destinationMp4H265Aac.Name);
                string startRec = await RestApiMethods.StartRecord(0);

                DateTime dateTime = DateTime.Now;
                string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

                Thread.Sleep(10000);
                string stopRec = await RestApiMethods.StopRecord(0);

                Thread.Sleep(3000);

                string pathToFile = Environment.destinationMp4H265Aac.Location + $"\\{Environment.webcamSource.Name}-{Environment.destinationMp4H265Aac.Name}.mp4";
                string editedPathToFile = Environment.destinationMp4H265Aac.Location + $"\\Scenario1RecordingWebcamSource_{date}_{Environment.webcamSource.Name}_{Environment.destinationMp4H265Aac.Name}.mp4";

                string format = "";
                string codecId = "";
                string videoCodec = "";
                string audioCodec = "";

                FileInfo file = new FileInfo(pathToFile);
                if (file.Exists)
                {
                    MediaInfo mediainfo = new MediaInfo();
                    mediainfo.Open(pathToFile);

                    format += mediainfo.Get(StreamKind.General, 0, "Format");
                    codecId += mediainfo.Get(StreamKind.Video, 0, "CodecID");
                    videoCodec += mediainfo.Get(StreamKind.Video, 0, "Format");
                    audioCodec += mediainfo.Get(StreamKind.Audio, 0, "Format");

                    if (format == "MPEG-4" & codecId == "hev1" & videoCodec == "HEVC" & audioCodec.Contains("AAC"))
                    {
                        isParametersCorrect = true;
                    }
                    mediainfo.Close();

                    Thread.Sleep(2000);

                    file.MoveTo(editedPathToFile);
                }
                
                output.WriteLine("\nSource adding result: " + addSource);
                output.WriteLine("\nPreset adding result: " + addPreset);
                output.WriteLine("\nDestination adding result: " + addDest);
                output.WriteLine("\nSetting source to channel result: " + setSource);
                output.WriteLine("\nSetting destination to channel result: " + setDest);
                output.WriteLine("\nStart of recording result: " + startRec);
                output.WriteLine("\nStop of recording result: " + stopRec);
                output.WriteLine("\nExpected format: MPEG-4. Actual format: " + format);
                output.WriteLine("\nExpected CodecID: hev1. Actual CodecID: " + codecId);
                output.WriteLine("\nExpected video codec: HEVC. Actual video codec: " + videoCodec);
                output.WriteLine("\nExpected audio codec: AAC. Actual audio codec: " + audioCodec);
            }

            catch (Exception ex)
            {
                output.WriteLine(ex.ToString());
            }

            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isParametersCorrect);
        }
    }
}
