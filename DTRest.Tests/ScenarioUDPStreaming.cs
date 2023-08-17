using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XUnit.Project.Attributes;
using Xunit;
using Xunit.Abstractions;
using MPLATFORMLib;
using System.Runtime.CompilerServices;

namespace DTRest.Tests
{
    public class ScenarioUDPStreaming
    {
        private readonly ITestOutputHelper output;

        public ScenarioUDPStreaming(ITestOutputHelper output)
        {
            this.output = output;
        }

        [Fact, TestPriority(23)]
        public async void udpStreaming()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            MFileClass _myFile = new MFileClass();
            // Act
            try 
            { 
                string result_source_adding = await RestApiMethods.CreateNewSource(Environment.mplink_source); // bmd8kProSource 
                string result_preset_adding = await RestApiMethods.CreatePreset(Environment.udpIntelQuickSyncHevcAac); // udpHevcAac для AMD-машины
                string result_adding_dest = await RestApiMethods.CreateDestination(Environment.destUdpIntelQuickSyncHevcAac); // destUdpHevcAac для AMD-машины
                string result_channel_setting = await RestApiMethods.SetSourceForChannel(0, Environment.mplink_source.Name);
                string result_dest_setting = await RestApiMethods.SetDestToChannel(0, "destUdpIntelQuickSyncHevcAac"); // destUdpHevcAac для AMD-машины
                string result_start_rec = await RestApiMethods.StartRecord(0);
                Thread.Sleep(10000);

                string pathToFile = Environment.urlUDP;
                _myFile.FileNameSet(pathToFile, "");
                Thread.Sleep(2000);
                _myFile.FilePlayStart();
                Thread.Sleep(10000);
                (_myFile as IMProps).PropsGet("stat::video", out string result);
                output.WriteLine("video format: " + result);
                bool isVideoFormatCorrect = result.Contains("1920");
                Thread.Sleep(5000);
                string result_stop_rec = await RestApiMethods.StopRecord(0);

                //Assert
                Assert.True(isVideoFormatCorrect);
                
                output.WriteLine("\nSource adding result: " + result_source_adding);
                output.WriteLine("\nPreset adding result: " + result_preset_adding);
                output.WriteLine("\nDestination adding result: " + result_adding_dest);
            }
            catch (Exception ex)
            {
                output.WriteLine(ex.ToString());
            }

            await Utils.ClearAllEntities();
        }
    }
}
