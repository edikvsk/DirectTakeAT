using MPLATFORMLib;

namespace DTRest.Tests
{
    [Collection(DirectTakeCollection.Name)]

    public class ScenarioRTPStreaming : RestTestBase
    {
        private readonly ITestOutputHelper output;

        public ScenarioRTPStreaming(ITestOutputHelper output, DirectTakeStand stand) : base(stand, output)
        {
            this.output = output;
        }

        [DirectTakeFact(new[] { "MEDIA_FILE", "RTP_URL" }, Media = true)]
        public async Task rtpStreaming()
        {
            // Arrange
                        bool isVideoFormatCorrect = false;
            // Create mp://mplaylist source
            MLiveClass myLive = TrackMedia(new MLiveClass(), item => item.ObjectClose());
            MPlaylistClass myPlaylist = TrackMedia(new MPlaylistClass(), item => item.ObjectClose());

            myPlaylist.FileNameSet(Data.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("rtpstreaming");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://rtpstreaming", "");
            myLive.ObjectStart(null);

            MFileClass _myFile = TrackMedia(new MFileClass(), item => item.ObjectClose());
            // Act
            try
            {
                string resultSourceAdding = await Api.CreateNewSourceAsync(Data.rtpstreaming);
                string resultPresetAdding = await Api.CreatePresetAsync(Data.rtpMp4Mp2);
                string resultAddingDest = await Api.CreateDestinationAsync(Data.destRtpMp4Mp2);
                string resultChannelSetting = await Api.SetSourceForChannelAsync(0, Data.rtpstreaming.Name);
                string resultDestSetting = await Api.SetDestToChannelAsync(0, Data.destRtpMp4Mp2.Name);
                string resultStartRec = await Api.StartRecordAsync(0);
                await Task.Delay(10000);

                string pathToFile = Data.urlRTP;
                _myFile.FileNameSet(pathToFile, "");
                await Task.Delay(2000);
                _myFile.FilePlayStart();
                await Task.Delay(10000);
                (_myFile as IMProps).PropsGet("stat::video", out string result);
                output.WriteLine("video format: " + result);
                isVideoFormatCorrect = result.Contains("1920");
                await Task.Delay(5000);
                string result_stop_rec = await Api.StopRecordAsync(0);


                CloseMedia(_myFile);
                CloseMedia(myLive);
                CloseMedia(myPlaylist);

                output.WriteLine("\nSource adding result: " + resultSourceAdding);
                output.WriteLine("\nPreset adding result: " + resultPresetAdding);
                output.WriteLine("\nDestination adding result: " + resultAddingDest);
            }
            catch (Exception ex)
            {
                output.WriteLine(ex.ToString());
                throw;
            }

            //Assert
            Assert.True(isVideoFormatCorrect);
        }
    }
}
