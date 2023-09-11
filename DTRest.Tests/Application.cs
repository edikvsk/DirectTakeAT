using DTRest.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using Xunit.Abstractions;
using XUnit.Project;
using XUnit.Project.Attributes;
using XUnit.Project.Orderers;
using MPLATFORMLib;

namespace DTRest.Tests
{
    [Collection("Sequential")]

    public class Application
    {
        private readonly ITestOutputHelper output;

        public Application(ITestOutputHelper output)
        {
            this.output = output;
        }

        [Fact]
        public async void AppState()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);

            // Create mp://mplaylist source
            MLiveClass myLive = new MLiveClass();
            MPlaylistClass myPlaylist = new MPlaylistClass();

            myPlaylist.FileNameSet(Environment.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://mplaylist", "");
            myLive.ObjectStart(null);

            // Act
            string resultSourceAdding = await RestApiMethods.CreateNewSource(Environment.mplink_source);
            string resultPresetAdding = await RestApiMethods.CreatePreset(Environment.mp4H265Aac);
            string resultAddingDest = await RestApiMethods.CreateDestination(Environment.destinationMp4H265Aac);
            string resultChannelSetting = await RestApiMethods.SetSourceForChannel(0, Environment.mplink_source.Name);
            string resultDestSetting = await RestApiMethods.SetDestToChannel(0, Environment.destinationMp4H265Aac.Name);
            string dataAppStateResult = await RestApiMethods.GetAppState();
            bool isTypeEqual = false;


            try
            {
                AppStateItem? appStateItem = JsonSerializer.Deserialize<AppStateItem>(dataAppStateResult);
                isTypeEqual = true;
                output.WriteLine($"\nResponse:" + dataAppStateResult);
            }

            catch (Exception e)
            {
                output.WriteLine($"{e.Message} + getting all states: " + dataAppStateResult);
                Console.WriteLine("Get state error: " + e);
            }

            await Utils.ClearAllEntities();

            //Assert
            Assert.True(isTypeEqual);

        }




        [Fact, TestPriority(41)]
        public async void StartNewProject()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);

            // Create mp://mplaylist source
            MLiveClass myLive = new MLiveClass();
            MPlaylistClass myPlaylist = new MPlaylistClass();

            myPlaylist.FileNameSet(Environment.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://mplaylist", "");
            myLive.ObjectStart(null);

            bool isFormatCorrect = false;

            // Act
            string sourceAddingResult = await RestApiMethods.CreateNewSource(Environment.mplink_source);
            string sourceSettingToChannel = await RestApiMethods.SetSourceForChannel(0, Environment.mplink_source.Name);
            string presetAddingResult = await RestApiMethods.CreatePreset(Environment.my_preset);
            string destinationAddingResult = await RestApiMethods.CreateDestination(Environment.destination);
            string destinationSettingToChannel = await RestApiMethods.SetDestToChannel(0, Environment.destination.Name);
            string setConversionResult = await RestApiMethods.SetConversionSettings(Environment.conversionDefault);
            string setScheduleResult = await RestApiMethods.SetScheduleParameters(Environment.scheduleAllChannels);
            string startNewProjectResult = await RestApiMethods.StartProject();

            string sourcesList = await RestApiMethods.GetSources();
            string destList = await RestApiMethods.GetDestinations();
            string convConfig = await RestApiMethods.GetConversionConfig();
            string schConfig = await RestApiMethods.GetScheduleInfo();

            ConversionSettings? conversionConfig = JsonSerializer.Deserialize<ConversionSettings>(convConfig);
            ScheduleRequest? scheduleConfig = JsonSerializer.Deserialize<ScheduleRequest>(schConfig);
            bool result = false;
            if (sourcesList == "[]" & destList == "[]" & conversionConfig.IsEnabled == false & scheduleConfig.IsEnabled == false)
            {
                result = true;
            }
            await Utils.ClearAllEntities();

            output.WriteLine("Source adding result: " + sourceAddingResult);
            output.WriteLine("Source setting to channel result: " + sourceSettingToChannel);
            output.WriteLine("Preset adding result: " + presetAddingResult);
            output.WriteLine("Destination adding result: " + destinationAddingResult);
            output.WriteLine("Destination setting to channel result: " + destinationSettingToChannel);
            output.WriteLine("Set conversion settings result: " + setConversionResult);
            output.WriteLine("Set schedule result: " + setScheduleResult);
            output.WriteLine("Starting new project result: " + startNewProjectResult);

            //Assert
            Assert.True(result);
        }

        [Fact, TestPriority(42)]
        public async void SaveProject()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);

            // Create mp://mplaylist source
            MLiveClass myLive = new MLiveClass();
            MPlaylistClass myPlaylist = new MPlaylistClass();

            myPlaylist.FileNameSet(Environment.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://mplaylist", "");
            myLive.ObjectStart(null);

            bool isFormatCorrect = false;

            // Act
            string sourceAddingResult = await RestApiMethods.CreateNewSource(Environment.mplink_source);
            string sourceSettingToChannel = await RestApiMethods.SetSourceForChannel(0, Environment.mplink_source.Name);
            string presetAddingResult = await RestApiMethods.CreatePreset(Environment.my_preset);
            string destinationAddingResult = await RestApiMethods.CreateDestination(Environment.destination);
            string destinationSettingToChannel = await RestApiMethods.SetDestToChannel(0, Environment.destination.Name);
            string setConversionResult = await RestApiMethods.SetConversionSettings(Environment.conversionDefault);
            string setScheduleResult = await RestApiMethods.SetScheduleParameters(Environment.scheduleAllChannels);
            string saveProject = await RestApiMethods.SaveProject();

            bool result = false;
            FileInfo project = new FileInfo(Environment.urlSaveProject);
            if (project.Exists)
            {
                result = true;
            }

            await Utils.ClearAllEntities();

            output.WriteLine("Source adding result: " + sourceAddingResult);
            output.WriteLine("Source setting to channel result: " + sourceSettingToChannel);
            output.WriteLine("Preset adding result: " + presetAddingResult);
            output.WriteLine("Destination adding result: " + destinationAddingResult);
            output.WriteLine("Destination setting to channel result: " + destinationSettingToChannel);
            output.WriteLine("Set conversion settings result: " + setConversionResult);
            output.WriteLine("Set schedule result: " + setScheduleResult);
            output.WriteLine("Saving project result: " + saveProject);

            //Assert
            Assert.True(result);
        }

        [Fact, TestPriority(43)]
        public async void LoadProject()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);

            // Create mp://mplaylist source
            MLiveClass myLive = new MLiveClass();
            MPlaylistClass myPlaylist = new MPlaylistClass();

            myPlaylist.FileNameSet(Environment.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://mplaylist", "");
            myLive.ObjectStart(null);

            bool isFormatCorrect = false;

            // Act
            string sourceAddingResult = await RestApiMethods.CreateNewSource(Environment.mplink_source);
            string sourceSettingToChannel = await RestApiMethods.SetSourceForChannel(0, Environment.mplink_source.Name); //"mplink_source"
            string presetAddingResult = await RestApiMethods.CreatePreset(Environment.my_preset);
            string destinationAddingResult = await RestApiMethods.CreateDestination(Environment.destination);
            string destinationSettingToChannel = await RestApiMethods.SetDestToChannel(0, Environment.destination.Name);
            string setConversionResult = await RestApiMethods.SetConversionSettings(Environment.conversionDefault);
            string setScheduleResult = await RestApiMethods.SetScheduleParameters(Environment.scheduleAllChannels);
            string saveProject = await RestApiMethods.SaveProject();
            string startNewProject = await RestApiMethods.StartProject();
            string loadProject = await RestApiMethods.LoadProject();

            string sources = await RestApiMethods.GetSource(0);
            string dests = await RestApiMethods.GetDestination(0);
            string convConfig = await RestApiMethods.GetConversionConfig();
            string schConfig = await RestApiMethods.GetScheduleInfo();

            Source? s = JsonSerializer.Deserialize<Source>(sources);
            DestinationRequest? d = JsonSerializer.Deserialize<DestinationRequest>(dests);
            ConversionSettings? c = JsonSerializer.Deserialize<ConversionSettings>(convConfig);
            ScheduleRequest? sch = JsonSerializer.Deserialize<ScheduleRequest>(schConfig);

            bool result = false;
            if (s.Name == Environment.mplink_source.Name & d.Name == Environment.destination.Name & c.Interlace == Environment.conversionDefault.Interlace & sch.ScheduleType == Environment.scheduleAllChannels.ScheduleType)
            {
                result = true;
            }

            await Utils.ClearAllEntities();

            output.WriteLine("Source adding result: " + sourceAddingResult);
            output.WriteLine("Source setting to channel result: " + sourceSettingToChannel);
            output.WriteLine("Preset adding result: " + presetAddingResult);
            output.WriteLine("Destination adding result: " + destinationAddingResult);
            output.WriteLine("Destination setting to channel result: " + destinationSettingToChannel);
            output.WriteLine("Set conversion settings result: " + setConversionResult);
            output.WriteLine("Set schedule result: " + setScheduleResult);
            output.WriteLine("Saving project result: " + saveProject);
            output.WriteLine("Starting new project result: " + startNewProject);
            output.WriteLine("Loading project result: " + loadProject);

            //Assert
            Assert.True(result);

            
        }

    }
}