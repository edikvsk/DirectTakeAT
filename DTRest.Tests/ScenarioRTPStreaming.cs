using Xunit.Abstractions;
using MPLATFORMLib;

namespace DTRest.Tests
{
    [Collection("Sequential")]

    public class ScenarioRTPStreaming
    {
        private readonly ITestOutputHelper output;

        public ScenarioRTPStreaming(ITestOutputHelper output)
        {
            this.output = output;
        }

        [Fact]
        public async void rtpStreaming()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            bool isVideoFormatCorrect = false;
            // Create mp://mplaylist source
            MLiveClass myLive = new MLiveClass();
            MPlaylistClass myPlaylist = new MPlaylistClass();

            myPlaylist.FileNameSet(Environment.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("rtpstreaming");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://rtpstreaming", "");
            myLive.ObjectStart(null);

            MFileClass _myFile = new MFileClass();
            // Act
            try
            {
                string resultSourceAdding = await RestApiMethods.CreateNewSource(Environment.rtpstreaming);
                string resultPresetAdding = await RestApiMethods.CreatePreset(Environment.rtpMp4Mp2);
                string resultAddingDest = await RestApiMethods.CreateDestination(Environment.destRtpMp4Mp2);
                string resultChannelSetting = await RestApiMethods.SetSourceForChannel(0, Environment.rtpstreaming.Name);
                string resultDestSetting = await RestApiMethods.SetDestToChannel(0, Environment.destRtpMp4Mp2.Name);
                string resultStartRec = await RestApiMethods.StartRecord(0);
                Thread.Sleep(10000);

                string pathToFile = Environment.urlRTP;
                _myFile.FileNameSet(pathToFile, "");
                Thread.Sleep(2000);
                _myFile.FilePlayStart();
                Thread.Sleep(10000);
                (_myFile as IMProps).PropsGet("stat::video", out string result);
                output.WriteLine("video format: " + result);
                isVideoFormatCorrect = result.Contains("1920");
                Thread.Sleep(5000);
                string result_stop_rec = await RestApiMethods.StopRecord(0);

                await Utils.ClearAllEntities();

                _myFile.ObjectClose();
                myLive.ObjectClose();
                myPlaylist.ObjectClose();

                output.WriteLine("\nSource adding result: " + resultSourceAdding);
                output.WriteLine("\nPreset adding result: " + resultPresetAdding);
                output.WriteLine("\nDestination adding result: " + resultAddingDest);
            }
            catch (Exception ex)
            {
                output.WriteLine(ex.ToString());
            }

            //Assert
            Assert.True(isVideoFormatCorrect);
        }
    }
}

