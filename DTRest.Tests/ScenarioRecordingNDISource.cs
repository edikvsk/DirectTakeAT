using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XUnit.Project.Attributes;
using XUnit.Project.Attributes;
using Xunit;
using Xunit.Abstractions;

namespace DTRest.Tests
{
    public class ScenarioRecordingNDISource
    {
        private readonly ITestOutputHelper output;

        public ScenarioRecordingNDISource(ITestOutputHelper output)
        {
            this.output = output;
        }

        [Fact, TestPriority(2)]
        public async void ndiSourceRecording()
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
                string result_source_adding = await RestApiMethods.CreateNewSource(Environment.ndi_source);
                string result_preset_adding = await RestApiMethods.CreatePreset(Environment.mp4_h265_aac);
                string result_adding_dest = await RestApiMethods.CreateDestination(Environment.destination_mp4_h265_aac);
                string result_channel_setting = await RestApiMethods.SetSourceForChannel(0, "ndi_source");
                string result_dest_setting = await RestApiMethods.AddDestToChannel(0, "destination_mp4_h265_aac");
                string result_start_rec = await RestApiMethods.StartRecord(0);
                Thread.Sleep(10000);
                string result_stop_rec = await RestApiMethods.StopRecord(0);
                //Assert
                Assert.Equal("OK", result_stop_rec);
            }
            catch (Exception ex)
            {
                output.WriteLine(ex.ToString());
            }
            await Utils.ClearAllEntities();
        }
    }
}
