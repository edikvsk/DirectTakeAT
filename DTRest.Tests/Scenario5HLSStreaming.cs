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
            string resultSourceAdding = await RestApiMethods.CreateNewSource(Environment.bmdSource);
            string resultPresetAdding = await RestApiMethods.CreatePreset(Environment.hlsHevcAtsc);
            string resultAddingDest = await RestApiMethods.CreateDestination(Environment.destHlsHevcAtsc);
            string resultChannelSetting = await RestApiMethods.SetSourceForChannel(0, Environment.bmdSource.Name);
            string resultDestSetting = await RestApiMethods.SetDestToChannel(0, Environment.destHlsHevcAtsc.Name);
            string resultStartRec = await RestApiMethods.StartRecord(0);
            Thread.Sleep(30000);
            string resultStopRec = await RestApiMethods.StopRecord(0);
            
            output.WriteLine("\nSource adding result:" + resultSourceAdding);
            output.WriteLine("\nPreset adding result:" + resultPresetAdding);
            output.WriteLine("\nDestination adding result" + resultAddingDest);

            await Utils.ClearAllEntities();
            
            //Assert 
            Assert.Equal("OK", resultStopRec);
        }
    }
}
