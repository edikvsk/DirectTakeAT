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
    public class Scenario4YoutubeRecording
    {
        private readonly ITestOutputHelper output;

        public Scenario4YoutubeRecording(ITestOutputHelper output)
        {
            this.output = output;
        }

        [Fact, TestPriority(4)]
        public async void youtubeSourceRecording()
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
                string result_source_adding = await RestApiMethods.CreateNewSource(Environment.youtubeSource);
                Thread.Sleep(10000);
                string result_preset_adding = await RestApiMethods.CreatePreset(Environment.movRawvideoPcm32);
                string result_adding_dest = await RestApiMethods.CreateDestination(Environment.destMovRawvideoPcm32);
                string result_channel_setting = await RestApiMethods.SetSourceForChannel(0, "youtubeSource");
                string result_dest_setting = await RestApiMethods.SetDestToChannel(0, "destMovRawvideoPcm32");
                string result_start_rec = await RestApiMethods.StartRecord(0);
                Thread.Sleep(10000);
                string result_stop_rec = await RestApiMethods.StopRecord(0);
                output.WriteLine("\nSource adding result:" + result_source_adding);
                output.WriteLine("\nPreset adding result:" + result_preset_adding);
                output.WriteLine("\nDestination adding result" + result_adding_dest);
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
