using XUnit.Project.Attributes;
using Xunit.Abstractions;
using MPLATFORMLib;

namespace DTRest.Tests
{
    public class ScenarioRTPStreaming
    {
        private readonly ITestOutputHelper output;

        public ScenarioRTPStreaming(ITestOutputHelper output)
        {
            this.output = output;
        }

        [Fact, TestPriority(49)]
        public async void rtpStreaming()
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
                string resultSourceAdding = await RestApiMethods.CreateNewSource(Environment.mplink_source);
                string resultPresetAdding = await RestApiMethods.CreatePreset(Environment.rtpMp4Mp2);
                string resultAddingDest = await RestApiMethods.CreateDestination(Environment.destRtpMp4Mp2);
                string resultChannelSetting = await RestApiMethods.SetSourceForChannel(0, Environment.mplink_source.Name);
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
                bool isVideoFormatCorrect = result.Contains("1920");
                Thread.Sleep(5000);
                string result_stop_rec = await RestApiMethods.StopRecord(0);

                await Utils.ClearAllEntities();

                //Assert
                Assert.True(isVideoFormatCorrect);

                output.WriteLine("\nSource adding result: " + resultSourceAdding);
                output.WriteLine("\nPreset adding result: " + resultPresetAdding);
                output.WriteLine("\nDestination adding result: " + resultAddingDest);
            }
            catch (Exception ex)
            {
                output.WriteLine(ex.ToString());
            }

        }
    }
}

