using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;
using MPLATFORMLib;
using System.Runtime.CompilerServices;

namespace DTRest.Tests
{
    [Collection("Sequential")]

    public class ScenarioUDPStreaming
    {
        private readonly ITestOutputHelper output;

        public ScenarioUDPStreaming(ITestOutputHelper output)
        {
            this.output = output;
        }

        [Fact]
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

            // Create mp://mplaylist source
            MLiveClass myLive = new MLiveClass();
            MPlaylistClass myPlaylist = new MPlaylistClass();

            myPlaylist.FileNameSet(Environment.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("udpstreaming");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://udpstreaming", "");
            myLive.ObjectStart(null);

            // Act
            string result_source_adding = await RestApiMethods.CreateNewSource(Environment.udpstreaming);  
            string result_preset_adding = await RestApiMethods.CreatePreset(Environment.udpIntelQuickSyncHevcAac); 
            string result_adding_dest = await RestApiMethods.CreateDestination(Environment.destUdpIntelQuickSyncHevcAac); 
            string result_channel_setting = await RestApiMethods.SetSourceForChannel(0, Environment.udpstreaming.Name);
            string result_dest_setting = await RestApiMethods.SetDestToChannel(0, Environment.destUdpIntelQuickSyncHevcAac.Name); 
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

            await Utils.ClearAllEntities();

            _myFile.ObjectClose();
            myPlaylist.ObjectClose();
            myLive.ObjectClose();

            output.WriteLine("\nSource adding result: " + result_source_adding);
            output.WriteLine("\nPreset adding result: " + result_preset_adding);
            output.WriteLine("\nDestination adding result: " + result_adding_dest);

            //Assert
            Assert.True(isVideoFormatCorrect);
        }
    }
}
