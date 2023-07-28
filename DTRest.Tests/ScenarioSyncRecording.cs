using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;
using XUnit.Project.Attributes;

namespace DTRest.Tests
{
    public class ScenarioSyncRecording
    {
        [Fact]
        public async Task SyncRecording()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string resultSource1Adding = await RestApiMethods.CreateNewSource(Environment.bmd8kProSource);
            string resultSource2Adding = await RestApiMethods.CreateNewSource(Environment.bmd8kProSource2);
            string resultPresetAdding = await RestApiMethods.CreatePreset(Environment.mp4_h265_aac);
            string resultAddingDest = await RestApiMethods.CreateDestination(Environment.destination_mp4_h265_aac);
            string resultChannel1Setting = await RestApiMethods.SetSourceForChannel(0, "bmd8kProSource");
            string resultChannel2Setting = await RestApiMethods.SetSourceForChannel(1, "bmd8kProSource2");
            string resultDest1Setting = await RestApiMethods.SetDestToChannel(0, "destination_mp4_h265_aac");
            string resultDest2Setting = await RestApiMethods.SetDestToChannel(1, "destination_mp4_h265_aac");
            string resultInsync1Setting = await RestApiMethods.EnableInSync(0);
            string resultInsync2Setting = await RestApiMethods.EnableInSync(1);
            string resultStartSyncrec = await RestApiMethods.SyncRecStart();
            Thread.Sleep(30000);
            string resultStopRec = await RestApiMethods.SyncRecStop();
            //Assert
            Assert.Equal("OK", resultStopRec);

            await Utils.ClearAllEntities();

        }

    }
}
