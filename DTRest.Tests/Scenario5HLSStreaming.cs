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
    public class Scenario5HLSStreaming
    {
        private readonly ITestOutputHelper output;

        public Scenario5HLSStreaming(ITestOutputHelper output)
        {
            this.output = output;
        }

        [Fact, TestPriority(5)]
        public async void hlsStreaming()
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
                string result_preset_adding = await RestApiMethods.CreatePreset(Environment.hlsHevcAtsc);
                string result_adding_dest = await RestApiMethods.CreateDestination(Environment.destHlsHevcAtsc);
                string result_channel_setting = await RestApiMethods.SetSourceForChannel(0, "bmd8kProSource");
                string result_dest_setting = await RestApiMethods.SetDestToChannel(0, "destHlsHevcAtsc");
                string result_start_rec = await RestApiMethods.StartRecord(0);
                Thread.Sleep(30000);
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
