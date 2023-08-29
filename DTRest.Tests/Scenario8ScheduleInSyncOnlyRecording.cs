using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XUnit.Project.Attributes;
using Xunit;
using Xunit.Abstractions;
using MediaInfoLib;
using MPLATFORMLib;

namespace DTRest.Tests
{
    public class Scenario8ScheduleInSyncOnlyRecording
    {
        private readonly ITestOutputHelper output;

        public Scenario8ScheduleInSyncOnlyRecording(ITestOutputHelper output)
        {
            this.output = output;
        }

        [Fact, TestPriority(8)]
        public async Task scheduleInSyncOnlyRecording()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);

            // Act
            string resultSource1Adding = await RestApiMethods.CreateNewSource(Environment.bmdSource);
            string resultSource2Adding = await RestApiMethods.CreateNewSource(Environment.bmdSource2);
            string resultPresetAdding = await RestApiMethods.CreatePreset(Environment.mp4mpeg2mp2);
            string resultAddingDest = await RestApiMethods.CreateDestination(Environment.destMp4mpeg2mp2);
            string resultChannel1Setting = await RestApiMethods.SetSourceForChannel(0, Environment.bmdSource.Name);
            string resultChannel2Setting = await RestApiMethods.SetSourceForChannel(1, Environment.bmdSource2.Name);
            string resultDest1Setting = await RestApiMethods.SetDestToChannel(0, Environment.destMp4mpeg2mp2.Name);
            string resultDest2Setting = await RestApiMethods.SetDestToChannel(1, Environment.destMp4mpeg2mp2.Name);
            string resultInsync1Setting = await RestApiMethods.EnableInSync(0);
            string resultInsync2Setting = await RestApiMethods.EnableInSync(1);
            string resultSetSchedule = await RestApiMethods.SetScheduleParameters(Environment.scheduleInSyncOnly);

            Thread.Sleep(130000);

            await Utils.ClearAllEntities();

            output.WriteLine("\nFirst source adding result: " + resultSource1Adding); 
            output.WriteLine("\nSecond source adding result: " + resultChannel2Setting);
            output.WriteLine("\nPreset adding result: " + resultPresetAdding);
            output.WriteLine("\nDestination adding result: " + resultAddingDest);
            output.WriteLine("\nFirst channel setting result: " + resultChannel1Setting);
            output.WriteLine("\nSecond channel setting result: " + resultChannel2Setting);
            output.WriteLine("\nDestination to first channel setting result: " + resultDest1Setting);
            output.WriteLine("\nDestination to second channel setting result: " + resultDest2Setting);
            output.WriteLine("\nEnabling <in sync> flag to first channel result: " + resultInsync1Setting);
            output.WriteLine("\nEnabling <in sync> flag to second channel result: " + resultInsync2Setting);
            output.WriteLine("\nSchedule setting result: " + resultSetSchedule);

            //Assert
            Assert.Equal("OK", resultSetSchedule);
        }
    }
}
