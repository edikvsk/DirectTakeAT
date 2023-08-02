using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XUnit.Project.Attributes;
using Xunit;
using Xunit.Abstractions;

namespace DTRest.Tests
{
    public class Scenario7ScheduleAllChannelsRecording
    {
        private readonly ITestOutputHelper output;

        public Scenario7ScheduleAllChannelsRecording(ITestOutputHelper output)
        {
            this.output = output;
        }

        [Fact, TestPriority(7)]
        public async void scheduleRecording()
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
                string result_channel_setting = await RestApiMethods.SetSourceForChannel(0, "bmd8kProSource");
                string result_dest_setting = await RestApiMethods.SetDestToChannel(0, "destinationMxfMpeg2PCM16"); 
                string result_set_schedule = await RestApiMethods.SetScheduleParameters(Environment.scheduleAllChannels);

                //Assert
                Assert.Equal("OK", result_set_schedule);
            }
            catch (Exception ex)
            {
                output.WriteLine(ex.ToString());
            }

            Thread.Sleep(180000);
            await Utils.ClearAllEntities();
        }
    }
}
