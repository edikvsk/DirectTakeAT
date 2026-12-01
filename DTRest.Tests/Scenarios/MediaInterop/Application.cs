using DTRest.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using MPLATFORMLib;

namespace DTRest.Tests
{
    [Collection(DirectTakeCollection.Name)]

    public class Application : RestTestBase
    {
        private readonly ITestOutputHelper output;

        public Application(ITestOutputHelper output, DirectTakeStand stand) : base(stand, output)
        {
            this.output = output;
        }

        [DirectTakeFact(new[] { "MEDIA_FILE" }, Media = true)]
        public async Task AppState()
        {
            // Arrange

            // Create mp://mplaylist source
            MLiveClass myLive = TrackMedia(new MLiveClass(), item => item.ObjectClose());
            MPlaylistClass myPlaylist = TrackMedia(new MPlaylistClass(), item => item.ObjectClose());

            myPlaylist.FileNameSet(Data.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("appstate");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://appstate", "");
            myLive.ObjectStart(null);

            // Act
            string resultSourceAdding = await Api.CreateNewSourceAsync(Data.appstate);
            string resultPresetAdding = await Api.CreatePresetAsync(Data.mp4H265Aac);
            string resultAddingDest = await Api.CreateDestinationAsync(Data.destinationMp4H265Aac);
            string resultChannelSetting = await Api.SetSourceForChannelAsync(0, Data.appstate.Name);
            string resultDestSetting = await Api.SetDestToChannelAsync(0, Data.destinationMp4H265Aac.Name);
            string dataAppStateResult = await Api.GetAppStateAsync();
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
                throw;
            }


            CloseMedia(myPlaylist);
            CloseMedia(myLive);

            //Assert
            Assert.True(isTypeEqual);

        }


        [DirectTakeFact(new[] { "MEDIA_FILE" }, Media = true)]
        public async Task StartNewProject()
        {
            // Arrange

            // Create mp://mplaylist source
            MLiveClass myLive = TrackMedia(new MLiveClass(), item => item.ObjectClose());
            MPlaylistClass myPlaylist = TrackMedia(new MPlaylistClass(), item => item.ObjectClose());

            myPlaylist.FileNameSet(Data.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("startnewproject");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://startnewproject", "");
            myLive.ObjectStart(null);

            bool isFormatCorrect = false;

            // Act
            string sourceAddingResult = await Api.CreateNewSourceAsync(Data.startnewproject);
            string sourceSettingToChannel = await Api.SetSourceForChannelAsync(0, Data.startnewproject.Name);
            string presetAddingResult = await Api.CreatePresetAsync(Data.my_preset);
            string destinationAddingResult = await Api.CreateDestinationAsync(Data.destination);
            string destinationSettingToChannel = await Api.SetDestToChannelAsync(0, Data.destination.Name);
            string setConversionResult = await Api.SetConversionSettingsAsync(Data.conversionDefault);
            string setScheduleResult = await Api.SetScheduleParametersAsync(Data.scheduleAllChannels);
            string startNewProjectResult = await Api.StartProjectAsync();

            string sourcesList = await Api.GetSourcesAsync();
            string destList = await Api.GetDestinationsAsync();
            string convConfig = await Api.GetConversionConfigAsync();
            string schConfig = await Api.GetScheduleInfoAsync();

            ConversionSettings? conversionConfig = JsonSerializer.Deserialize<ConversionSettings>(convConfig);
            ScheduleRequest? scheduleConfig = JsonSerializer.Deserialize<ScheduleRequest>(schConfig);
            bool result = false;
            if (sourcesList == "[]" & destList == "[]" & conversionConfig.IsEnabled == false & scheduleConfig.IsEnabled == false)
            {
                result = true;
            }


            CloseMedia(myPlaylist);
            CloseMedia(myLive);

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

        [DirectTakeFact(new[] { "MEDIA_FILE" }, Media = true)]
        public async Task SaveProject()
        {
            // Arrange

            // Create mp://mplaylist source
            MLiveClass myLive = TrackMedia(new MLiveClass(), item => item.ObjectClose());
            MPlaylistClass myPlaylist = TrackMedia(new MPlaylistClass(), item => item.ObjectClose());

            myPlaylist.FileNameSet(Data.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("saveproject");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://saveproject", "");
            myLive.ObjectStart(null);

            bool isFormatCorrect = false;

            // Act
            string sourceAddingResult = await Api.CreateNewSourceAsync(Data.saveproject);
            string sourceSettingToChannel = await Api.SetSourceForChannelAsync(0, Data.saveproject.Name);
            string presetAddingResult = await Api.CreatePresetAsync(Data.my_preset);
            string destinationAddingResult = await Api.CreateDestinationAsync(Data.destination);
            string destinationSettingToChannel = await Api.SetDestToChannelAsync(0, Data.destination.Name);
            string setConversionResult = await Api.SetConversionSettingsAsync(Data.conversionDefault);
            string setScheduleResult = await Api.SetScheduleParametersAsync(Data.scheduleAllChannels);
            string saveProject = await Api.SaveProjectAsync(Data.project);

            bool result = false;
            FileInfo project = new FileInfo(Data.urlSaveProject);
            if (project.Exists)
            {
                result = true;
            }


            CloseMedia(myPlaylist);
            CloseMedia(myLive);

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

        [DirectTakeFact(new[] { "MEDIA_FILE" }, Media = true)]
        public async Task LoadProject()
        {
            // Arrange

            // Create mp://mplaylist source
            MLiveClass myLive = TrackMedia(new MLiveClass(), item => item.ObjectClose());
            MPlaylistClass myPlaylist = TrackMedia(new MPlaylistClass(), item => item.ObjectClose());

            myPlaylist.FileNameSet(Data.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("loadproject");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://loadproject", "");
            myLive.ObjectStart(null);

            bool isFormatCorrect = false;

            // Act
            string sourceAddingResult = await Api.CreateNewSourceAsync(Data.loadproject);
            string sourceSettingToChannel = await Api.SetSourceForChannelAsync(0, Data.loadproject.Name);
            string presetAddingResult = await Api.CreatePresetAsync(Data.my_preset);
            string destinationAddingResult = await Api.CreateDestinationAsync(Data.destination);
            string destinationSettingToChannel = await Api.SetDestToChannelAsync(0, Data.destination.Name);
            string setConversionResult = await Api.SetConversionSettingsAsync(Data.conversionDefault);
            string setScheduleResult = await Api.SetScheduleParametersAsync(Data.scheduleAllChannels);
            string saveProject = await Api.SaveProjectAsync(Data.project);
            string startNewProject = await Api.StartProjectAsync();
            string loadProject = await Api.LoadProjectAsync(Data.project);

            string sources = await Api.GetSourceAsync(0);
            string dests = await Api.GetDestinationAsync(0);
            string convConfig = await Api.GetConversionConfigAsync();
            string schConfig = await Api.GetScheduleInfoAsync();

            Source? s = JsonSerializer.Deserialize<Source>(sources);
            DestinationRequest? d = JsonSerializer.Deserialize<DestinationRequest>(dests);
            ConversionSettings? c = JsonSerializer.Deserialize<ConversionSettings>(convConfig);
            ScheduleRequest? sch = JsonSerializer.Deserialize<ScheduleRequest>(schConfig);

            bool result = false;
            if (s.Name == Data.loadproject.Name & d.Name == Data.destination.Name & c.Interlace == Data.conversionDefault.Interlace & sch.ScheduleType == Data.scheduleAllChannels.ScheduleType)
            {
                result = true;
            }


            CloseMedia(myPlaylist);
            CloseMedia(myLive);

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
