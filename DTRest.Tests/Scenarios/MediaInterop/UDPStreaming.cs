using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using MPLATFORMLib;
using System.Runtime.CompilerServices;

namespace DTRest.Tests
{
    [Collection(DirectTakeCollection.Name)]

    public class UDPStreaming : RestTestBase
    {
        private readonly ITestOutputHelper output;

        public UDPStreaming(ITestOutputHelper output, DirectTakeStand stand) : base(stand, output)
        {
            this.output = output;
        }

        [DirectTakeFact(new[] { "MEDIA_FILE", "UDP_URL" }, Media = true)]
        public async Task udpStreaming()
        {
            // Arrange

            MFileClass _myFile = TrackMedia(new MFileClass(), item => item.ObjectClose());

            // Create mp://mplaylist source
            MLiveClass myLive = TrackMedia(new MLiveClass(), item => item.ObjectClose());
            MPlaylistClass myPlaylist = TrackMedia(new MPlaylistClass(), item => item.ObjectClose());

            myPlaylist.FileNameSet(Data.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("udpstreaming");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://udpstreaming", "");
            myLive.ObjectStart(null);

            bool isVideoFormatCorrect = false;

            // Act
            string result_source_adding = await Api.CreateNewSourceAsync(Data.udpstreaming);
            string result_preset_adding = await Api.CreatePresetAsync(Data.udpSwh264Aac);
            string result_adding_dest = await Api.CreateDestinationAsync(Data.destUdpSwh264Aac);
            string result_channel_setting = await Api.SetSourceForChannelAsync(0, Data.udpstreaming.Name);
            string result_dest_setting = await Api.SetDestToChannelAsync(0, Data.destUdpSwh264Aac.Name);
            string result_start_rec = await Api.StartRecordAsync(0);
            await Task.Delay(10000);

            string pathToFile = Data.urlUDP;

            try
            {
                _myFile.FileNameSet(pathToFile, "");
                await Task.Delay(2000);
                _myFile.FilePlayStart();
                await Task.Delay(10000);
                (_myFile as IMProps).PropsGet("stat::video", out string result);

                output.WriteLine("video format: " + result);

                if (result.Contains("1920"))
                {
                    isVideoFormatCorrect = true;
                }
            }
            catch (Exception ex) { output.WriteLine(ex.ToString()); };

            await Task.Delay(5000);

            string result_stop_rec = await Api.StopRecordAsync(0);


            CloseMedia(_myFile);
            CloseMedia(myPlaylist);
            CloseMedia(myLive);

            output.WriteLine("\nSource adding result: " + result_source_adding);
            output.WriteLine("\nPreset adding result: " + result_preset_adding);
            output.WriteLine("\nDestination adding result: " + result_adding_dest);

            //Assert
            Assert.True(isVideoFormatCorrect);
        }
    }
}
