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
            bool isCodecCorrect = false;
            // Act
            try
            {
                string result_source_adding = await RestApiMethods.CreateNewSource(Environment.webcam_source); // logitech_brio_source
                string result_preset_adding = await RestApiMethods.CreatePreset(Environment.mp4_nvidiah265_aac); // mp4_h265_aac
                string result_adding_dest = await RestApiMethods.CreateDestination(Environment.destination_mp4_nvidiah265_aac); // destination_mp4_h265_aac
                string result_channel_setting = await RestApiMethods.SetSourceForChannel(0, Environment.webcam_source.Name); // logitech_brio_source
                string result_dest_setting = await RestApiMethods.SetDestToChannel(0, Environment.destination_mp4_nvidiah265_aac.Name);
                string result_start_rec = await RestApiMethods.StartRecord(0);
                Thread.Sleep(10000);
                string result_stop_rec = await RestApiMethods.StopRecord(0);

                Thread.Sleep(3000);

                MediaInfo mediainfo = new MediaInfo();
                mediainfo.Open(Environment.destination_mp4_nvidiah265_aac.Location + $"\\{Environment.webcam_source.Name}-{Environment.destination_mp4_nvidiah265_aac.Name}.mp4");

                string codecId = "";
                codecId += mediainfo.Get(StreamKind.Video, 0, "CodecID");

                if (codecId == "hev1")
                {
                    isCodecCorrect = true;
                }
                output.WriteLine("\nSource adding result: " + result_source_adding);
                output.WriteLine("\nPreset adding result: " + result_preset_adding);
                output.WriteLine("\nDestination adding result: " + result_adding_dest);
                output.WriteLine("\nExpected CodecID: hev1. Actual CodecID" + codecId);
                
            }
            catch (Exception ex)
            {
                output.WriteLine(ex.ToString());
            }

            Assert.True(isCodecCorrect);

            await Utils.ClearAllEntities();
        }
    }
}
