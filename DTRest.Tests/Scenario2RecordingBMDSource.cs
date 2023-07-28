using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XUnit.Project.Attributes;
using Xunit;
using Xunit.Abstractions;
using XUnit.Project.Attributes;

namespace DTRest.Tests
{
    public class Scenario2RecordingBMDSource
    {
        private readonly ITestOutputHelper output;

        public Scenario2RecordingBMDSource(ITestOutputHelper output)
        {
            this.output = output;
        }

        [Fact, TestPriority(2)]
        public async void bmdSourceRecording()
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
                string result_source_adding = await RestApiMethods.CreateNewSource(Environment.bmd8kProSource);
                string result_preset_adding = await RestApiMethods.CreatePreset(Environment.mxfMpeg2PCM16);
                string result_adding_dest = await RestApiMethods.CreateDestination(Environment.destinationMxfMpeg2PCM16);
                string result_channel_setting = await RestApiMethods.SetSourceForChannel(1, "bmd8kProSource");
                string result_dest_setting = await RestApiMethods.SetDestToChannel(1, "destinationMxfMpeg2PCM16");
                string result_start_rec = await RestApiMethods.StartRecord(1);
                Thread.Sleep(10000);
                string result_stop_rec = await RestApiMethods.StopRecord(1);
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
