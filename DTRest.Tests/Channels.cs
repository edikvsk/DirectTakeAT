using DTRest.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using Xunit.Abstractions;
using MPLATFORMLib;
using System.Threading.Channels;
using MediaInfoLib;

namespace DTRest.Tests
{
    [Collection("Sequential")]

    public class Channels
    {
        private readonly ITestOutputHelper output;

        public Channels(ITestOutputHelper output)
        {
            this.output = output;
        }

        [Fact]
        public async void GetPreview()
        {
            //Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);

            bool isImageExists = false;

            // Create mp://mplaylist source
            MLiveClass myLive = new MLiveClass();
            MPlaylistClass myPlaylist = new MPlaylistClass();

            myPlaylist.FileNameSet(Environment.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("getpreview");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://getpreview", "");
            myLive.ObjectStart(null);

            //Act
            string result = await RestApiMethods.CreateNewSource(Environment.getpreview);
            string setSource = await RestApiMethods.SetSourceForChannel(0, Environment.getpreview.Name);
            string getPreview = await RestApiMethods.GetPreview(0);

            var bytes = Convert.FromBase64String(getPreview);
            using (var imageFile = new FileStream(Environment.urlSaveImage, FileMode.Create))
            {
                imageFile.Write(bytes, 0, bytes.Length);
                imageFile.Flush();
            }

            FileInfo image = new FileInfo(Environment.urlSaveImage);
            if (image.Exists)
            {
                isImageExists = true;
            }

            await Utils.ClearAllEntities();

            myPlaylist.ObjectClose();
            myLive.ObjectClose();

            output.WriteLine("\nCreate new source result: " + result);
            output.WriteLine("\nSetting to channel result: " + setSource);
            output.WriteLine("\nGetting preview result: " + getPreview);
            
            //Assert
            Assert.True(isImageExists);
        }

        [Fact]
        public async void SetGridSizeOneCell()
        {
            //Arrange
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
            myPlaylist.ObjectNameSet("setgridsizeonecell");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://setgridsizeonecell", "");
            myLive.ObjectStart(null);

            bool isChannelNotSetted = true;
            
            //Act
            string result = await RestApiMethods.SetGridSize(1);
            string addSourceResult = await RestApiMethods.CreateNewSource(Environment.setgridsizeonecell);
            string addSourceToChannel = await RestApiMethods.SetSourceForChannel(1, Environment.setgridsizeonecell.Name);
            
            if (addSourceToChannel == "OK")
            {
                isChannelNotSetted = false;
            }

            string setDefaultGridSize = await RestApiMethods.SetGridSize(4);

            output.WriteLine("\nSetting grid size 1 cell result: " + result);
            output.WriteLine("\nAdding source result: " + addSourceResult);
            output.WriteLine("\nAdding source to channel result: " + addSourceResult);
            
            await Utils.ClearAllEntities();

            myPlaylist.ObjectClose();
            myLive.ObjectClose();

            //Assert
            Assert.True(isChannelNotSetted);
        }

        [Fact]
        public async void SetGridSizeNineCells()
        {
            //Arrange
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
            myPlaylist.ObjectNameSet("setgridsizeninecells");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://setgridsizeninecells", "");
            myLive.ObjectStart(null);

            bool isGridSizeSetted = false;

            //Act
            string result = await RestApiMethods.SetGridSize(9);
            string addSourceResult = await RestApiMethods.CreateNewSource(Environment.setgridsizeninecells);
            string addSourceToLastCell = await RestApiMethods.SetSourceForChannel(8, Environment.setgridsizeninecells.Name);
            Thread.Sleep(2000);
            string removeSourceFromChannelResult = await RestApiMethods.RemoveSourceFromChannel(8);
            string addSourceToNonExistentCell = await RestApiMethods.SetSourceForChannel(9, Environment.setgridsizeninecells.Name);
            string setDefaultGridSize = await RestApiMethods.SetGridSize(4);

            if (addSourceToLastCell == "OK" & addSourceToNonExistentCell == "NotFound")
            {
                isGridSizeSetted = true;
            }

            output.WriteLine("\nSetting grid size 9 cells result: " + result);
            output.WriteLine("\nAdding source result: " + addSourceResult);
            output.WriteLine("\nAdding source to last cell of preview: " + addSourceToLastCell);
            output.WriteLine("\nRemoving source from cell of preview result: " + removeSourceFromChannelResult);
            output.WriteLine("\nAdding source to non-existant cell: " + addSourceToNonExistentCell);
            output.WriteLine("\nSetting default grid size result: " + setDefaultGridSize);

            await Utils.ClearAllEntities();

            myPlaylist.ObjectClose();
            myLive.ObjectClose();

            //Assert
            Assert.True(isGridSizeSetted);
        }

        [Fact]
        public async void SetGridSizeSixteenCells()
        {
            //Arrange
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
            myPlaylist.ObjectNameSet("setgridsizesixteencells");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://setgridsizesixteencells", "");
            myLive.ObjectStart(null);

            bool isGridSizeSetted = false;

            //Act
            string result = await RestApiMethods.SetGridSize(16);
            string addSourceResult = await RestApiMethods.CreateNewSource(Environment.setgridsizesixteencells);
            string addSourceToLastCell = await RestApiMethods.SetSourceForChannel(15, Environment.setgridsizesixteencells.Name);
            Thread.Sleep(2000);
            string removeSourceFromChannelResult = await RestApiMethods.RemoveSourceFromChannel(15);
            string addSourceToNonExistentCell = await RestApiMethods.SetSourceForChannel(16, Environment.setgridsizesixteencells.Name);
            string setDefaultGridSize = await RestApiMethods.SetGridSize(4);
            
            if (addSourceToLastCell == "OK" & addSourceToNonExistentCell == "NotFound")
            {
                isGridSizeSetted = true;
            }

            output.WriteLine("\nSetting grid size 16 cells result: " + result);
            output.WriteLine("\nAdding source result: " + addSourceResult);
            output.WriteLine("\nAdding source to last cell of preview: " + addSourceToLastCell);
            output.WriteLine("\nRemoving source from cell of preview result: " + removeSourceFromChannelResult);
            output.WriteLine("\nAdding source to non-existant cell: " + addSourceToNonExistentCell);
            output.WriteLine("\nSetting default grid size result: " + setDefaultGridSize);

            await Utils.ClearAllEntities();

            myPlaylist.ObjectClose();
            myLive.ObjectClose();

            //Assert
            Assert.True(isGridSizeSetted);
        }

        [Fact]
        public async void SetSourceForChannel()
        {
            //Arrange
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
            myPlaylist.ObjectNameSet("setsourceforchannel");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://setsourceforchannel", "");
            myLive.ObjectStart(null);

            //Act
            string addSource = await RestApiMethods.CreateNewSource(Environment.setsourceforchannel);
            string addSourceToChannel = await RestApiMethods.SetSourceForChannel(2, Environment.setsourceforchannel.Name);

            await Utils.ClearAllEntities();

            myPlaylist.ObjectClose();
            myLive.ObjectClose();

            output.WriteLine("\nAdding source result: " + addSource);
            output.WriteLine("\nAdding source to channel result: " + addSourceToChannel);

            //Assert
            Assert.Equal(addSourceToChannel, "OK");
        }

        [Fact]
        public async void RemoveSourceFromChannel()
        {
            //Arrange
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
            myPlaylist.ObjectNameSet("removesourcefromchannel");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://removesourcefromchannel", "");
            myLive.ObjectStart(null);

            //Act
            string addSource = await RestApiMethods.CreateNewSource(Environment.removesourcefromchannel);
            string addSourceToChannel = await RestApiMethods.SetSourceForChannel(2, Environment.removesourcefromchannel.Name);
            string removeSourceFromChannel = await RestApiMethods.RemoveSourceFromChannel(2);

            await Utils.ClearAllEntities();

            myPlaylist.ObjectClose();
            myLive.ObjectClose();

            output.WriteLine("\nAdding source result: " + addSource);
            output.WriteLine("\nAdding source to channel result: " + addSourceToChannel);
            output.WriteLine("\nRemoving source from channel result: " + removeSourceFromChannel);

            //Assert
            Assert.Equal(removeSourceFromChannel, "OK");
        }

        [Fact]
        public async void AddDestToChannel()
        {
            //Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);

            //Act
            string addPreset = await RestApiMethods.CreatePreset(Environment.my_preset);
            string addDest = await RestApiMethods.CreateDestination(Environment.destination);
            string addDestToChannel = await RestApiMethods.SetDestToChannel(0, Environment.destination.Name);

            await Utils.ClearAllEntities();

            output.WriteLine("\nAdding preset result: " + addPreset);
            output.WriteLine("\nAdding destination result: " + addDest);
            output.WriteLine("\nAdding destination to channel result: " + addDestToChannel);

            //Assert
            Assert.Equal(addDestToChannel, "OK");
        }

        [Fact]
        public async void DeleteDestFromChannel()
        {
            //Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);

            //Act
            string addPreset = await RestApiMethods.CreatePreset(Environment.my_preset);
            string addDest = await RestApiMethods.CreateDestination(Environment.destination);
            string addDestToChannel = await RestApiMethods.SetDestToChannel(0, Environment.destination.Name);
            string deleteDest = await RestApiMethods.DeleteDestinationFromChannel(0, Environment.destination.Name);

            await Utils.ClearAllEntities();


            output.WriteLine("\nAdding preset result: " + addPreset);
            output.WriteLine("\nAdding destination result: " + addDest);
            output.WriteLine("\nAdding destination to channel result: " + addDestToChannel);
            output.WriteLine("\nDeleting destination from channel result: " + deleteDest);

            //Assert
            Assert.Equal(deleteDest, "OK");
        }

        [Fact]
        public async void EnableInSyncForChannel()
        {
            //Arrange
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
            myPlaylist.ObjectNameSet("enableinsyncforchannel");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://enableinsyncforchannel", "");
            myLive.ObjectStart(null);

            //Act
            string addSourceResult = await RestApiMethods.CreateNewSource(Environment.enableinsyncforchannel);
            string addSourceToChannel = await RestApiMethods.SetSourceForChannel(1, Environment.enableinsyncforchannel.Name);
            string setInSync = await RestApiMethods.EnableInSync(1);

            await Utils.ClearAllEntities();

            myPlaylist.ObjectClose();
            myLive.ObjectClose();

            output.WriteLine("\nAdding source result: " + addSourceResult);
            output.WriteLine("\nAdding source to channel result: " + addSourceToChannel);
            output.WriteLine("\nSetting channel in sync result: " + setInSync);

            //Assert
            Assert.Equal(setInSync, "OK");
        }

        [Fact]
        public async void DisableInSyncForChannel()
        {
            //Arrange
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
            myPlaylist.ObjectNameSet("disableinsyncforchannel");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://disableinsyncforchannel", "");
            myLive.ObjectStart(null);

            //Act
            string addSourceResult = await RestApiMethods.CreateNewSource(Environment.disableinsyncforchannel);
            string addSourceToChannel = await RestApiMethods.SetSourceForChannel(1, Environment.disableinsyncforchannel.Name);
            string setInSync = await RestApiMethods.EnableInSync(1);
            string disableInSync = await RestApiMethods.DisableInSync(1);

            await Utils.ClearAllEntities();

            myPlaylist.ObjectClose();
            myLive.ObjectClose();

            output.WriteLine("\nAdding source result: " + addSourceResult);
            output.WriteLine("\nAdding source to channel result: " + addSourceToChannel);
            output.WriteLine("\nSetting channel in sync result: " + setInSync);
            output.WriteLine("\nDisabling channel in sync result: " + setInSync);

            //Assert
            Assert.Equal(disableInSync, "OK");
        }

        [Fact]
        public async void StartRecordingForChannel()
        {
            //Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            bool isParametersCorrect = false;

            // Create mp://mplaylist source
            MLiveClass myLive = new MLiveClass();
            MPlaylistClass myPlaylist = new MPlaylistClass();

            myPlaylist.FileNameSet(Environment.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("startrecordingforchannel");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://startrecordingforchannel", "");
            myLive.ObjectStart(null);

            //Act
            string addSourceResult = await RestApiMethods.CreateNewSource(Environment.startrecordingforchannel);
            string addSourceToChannel = await RestApiMethods.SetSourceForChannel(0, Environment.startrecordingforchannel.Name);
            string addPreset = await RestApiMethods.CreatePreset(Environment.my_preset);
            string addDest = await RestApiMethods.CreateDestination(Environment.destination);
            string addDestToChannel = await RestApiMethods.SetDestToChannel(0, Environment.destination.Name);
            string startRec = await RestApiMethods.StartRecord(0);

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            Thread.Sleep(10000);
            string stopRec = await RestApiMethods.StopRecord(0);

            Thread.Sleep(3000);

            string pathToFile = Environment.destination.Location + $"\\{Environment.startrecordingforchannel.Name}-{Environment.destination.Name}.asf";
            string editedPathToFile = Environment.destination.Location + $"\\StartRecordingForChannel_{date}_{Environment.destination.Name}.asf";

            string format = "";
            string videoCodec = "";
            string audioCodec = "";

            FileInfo file = new FileInfo(pathToFile);
            if (file.Exists)
            {
                MediaInfo mediainfo = new MediaInfo();
                mediainfo.Open(pathToFile);

                format += mediainfo.Get(StreamKind.General, 0, "Format");
                videoCodec += mediainfo.Get(StreamKind.Video, 0, "Format");
                audioCodec += mediainfo.Get(StreamKind.Audio, 0, "Format");

                if (format == "Windows Media" & videoCodec == "AVC" & audioCodec.Contains("MPEG Audio"))
                {
                    isParametersCorrect = true;
                }
                mediainfo.Close();

                Thread.Sleep(5000);

                file.MoveTo(editedPathToFile);
            }

            await Utils.ClearAllEntities();

            myPlaylist.ObjectClose();
            myLive.ObjectClose();

            output.WriteLine("\nAdding source result: " + addSourceResult);
            output.WriteLine("\nAdding source to channel result: " + addSourceToChannel);
            output.WriteLine("\nAdding preset result: " + addPreset);
            output.WriteLine("\nAdding destination result: " + addDest);
            output.WriteLine("\nAdding destination to channel result: " + addDestToChannel);
            output.WriteLine("\nStarting channel recording result: " + startRec);
            output.WriteLine("\nStoping channel recording result: " + stopRec);
            output.WriteLine("\nExpected format: Windows Media. Actual format: " + format);
            output.WriteLine("\nExpected video codec: AVC. Actual video codec: " + videoCodec);
            output.WriteLine("\nExpected audio codec: MPEG Audio. Actual audio codec: " + audioCodec);

            //Assert
            Assert.True(isParametersCorrect);
        }

        [Fact]
        public async void PauseRecordingForChannel()
        {
            //Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            bool isParametersCorrect = false;

            // Create mp://mplaylist source
            MLiveClass myLive = new MLiveClass();
            MPlaylistClass myPlaylist = new MPlaylistClass();

            myPlaylist.FileNameSet(Environment.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("pauserecordingforchannel");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://pauserecordingforchannel", "");
            myLive.ObjectStart(null);

            //Act
            string addSourceResult = await RestApiMethods.CreateNewSource(Environment.pauserecordingforchannel);
            string addSourceToChannel = await RestApiMethods.SetSourceForChannel(0, Environment.pauserecordingforchannel.Name);
            string addPreset = await RestApiMethods.CreatePreset(Environment.my_preset);
            string addDest = await RestApiMethods.CreateDestination(Environment.destination);
            string addDestToChannel = await RestApiMethods.SetDestToChannel(0, Environment.destination.Name);
            string startRec = await RestApiMethods.StartRecord(0);

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            Thread.Sleep(1000);
            string pause = await RestApiMethods.PauseRecord(0);
            Thread.Sleep(1000);
            string stopRec = await RestApiMethods.StopRecord(0);

            Thread.Sleep(3000);

            string pathToFile = Environment.destination.Location + $"\\{Environment.pauserecordingforchannel.Name}-{Environment.destination.Name}.asf";
            string editedPathToFile = Environment.destination.Location + $"\\PauseRecordingForChannel_{date}_{Environment.destination.Name}.asf";

            string format = "";
            string videoCodec = "";
            string audioCodec = "";

            FileInfo file = new FileInfo(pathToFile);
            if (file.Exists)
            {
                MediaInfo mediainfo = new MediaInfo();
                mediainfo.Open(pathToFile);

                format += mediainfo.Get(StreamKind.General, 0, "Format");
                videoCodec += mediainfo.Get(StreamKind.Video, 0, "Format");
                audioCodec += mediainfo.Get(StreamKind.Audio, 0, "Format");

                if (format == "Windows Media" & videoCodec == "AVC" & audioCodec.Contains("MPEG Audio"))
                {
                    isParametersCorrect = true;
                }
                mediainfo.Close();

                Thread.Sleep(5000);

                file.MoveTo(editedPathToFile);
            }

            await Utils.ClearAllEntities();

            myPlaylist.ObjectClose();
            myLive.ObjectClose();

            output.WriteLine("\nAdding source result: " + addSourceResult);
            output.WriteLine("\nAdding source to channel result: " + addSourceToChannel);
            output.WriteLine("\nAdding preset result: " + addPreset);
            output.WriteLine("\nAdding destination result: " + addDest);
            output.WriteLine("\nAdding destination to channel result: " + addDestToChannel);
            output.WriteLine("\nStarting channel recording result: " + startRec);
            output.WriteLine("\nChannel recording pause result: " + pause);
            output.WriteLine("\nStoping channel recording result: " + stopRec);
            output.WriteLine("\nExpected format: Windows Media. Actual format: " + format);
            output.WriteLine("\nExpected video codec: AVC. Actual video codec: " + videoCodec);
            output.WriteLine("\nExpected audio codec: MPEG Audio. Actual audio codec: " + audioCodec);

            //Assert
            Assert.True(isParametersCorrect);
            Assert.Equal(pause, "OK");
        }


        [Fact]
        public async void StopRecordingForChannel()
        {
            //Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            bool isParametersCorrect = false;

            // Create mp://mplaylist source
            MLiveClass myLive = new MLiveClass();
            MPlaylistClass myPlaylist = new MPlaylistClass();

            myPlaylist.FileNameSet(Environment.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("stoprecordingforchannel");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://stoprecordingforchannel", "");
            myLive.ObjectStart(null);

            //Act
            string addSourceResult = await RestApiMethods.CreateNewSource(Environment.stoprecordingforchannel);
            string addSourceToChannel = await RestApiMethods.SetSourceForChannel(0, Environment.stoprecordingforchannel.Name);
            string addPreset = await RestApiMethods.CreatePreset(Environment.my_preset);
            string addDest = await RestApiMethods.CreateDestination(Environment.destination);
            string addDestToChannel = await RestApiMethods.SetDestToChannel(0, Environment.destination.Name);
            string startRec = await RestApiMethods.StartRecord(0);

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            Thread.Sleep(10000);
            string stopRec = await RestApiMethods.StopRecord(0);

            Thread.Sleep(3000);

            string pathToFile = Environment.destination.Location + $"\\{Environment.stoprecordingforchannel.Name}-{Environment.destination.Name}.asf";
            string editedPathToFile = Environment.destination.Location + $"\\StopRecordingForChannel_{date}_{Environment.destination.Name}.asf";

            string format = "";
            string videoCodec = "";
            string audioCodec = "";

            FileInfo file = new FileInfo(pathToFile);
            if (file.Exists)
            {
                MediaInfo mediainfo = new MediaInfo();
                mediainfo.Open(pathToFile);

                format += mediainfo.Get(StreamKind.General, 0, "Format");
                videoCodec += mediainfo.Get(StreamKind.Video, 0, "Format");
                audioCodec += mediainfo.Get(StreamKind.Audio, 0, "Format");

                if (format == "Windows Media" & videoCodec == "AVC" & audioCodec.Contains("MPEG Audio"))
                {
                    isParametersCorrect = true;
                }

                mediainfo.Close();

                Thread.Sleep(5000);

                file.MoveTo(editedPathToFile);
            }

            await Utils.ClearAllEntities();

            myPlaylist.ObjectClose();
            myLive.ObjectClose();

            output.WriteLine("\nAdding source result: " + addSourceResult);
            output.WriteLine("\nAdding source to channel result: " + addSourceToChannel);
            output.WriteLine("\nAdding preset result: " + addPreset);
            output.WriteLine("\nAdding destination result: " + addDest);
            output.WriteLine("\nAdding destination to channel result: " + addDestToChannel);
            output.WriteLine("\nStarting channel recording result: " + startRec);
            output.WriteLine("\nStoping channel recording result: " + stopRec);
            output.WriteLine("\nExpected format: Windows Media. Actual format: " + format);
            output.WriteLine("\nExpected video codec: AVC. Actual video codec: " + videoCodec);
            output.WriteLine("\nExpected audio codec: MPEG Audio. Actual audio codec: " + audioCodec);

            //Assert
            Assert.True(isParametersCorrect);
            Assert.Equal(stopRec, "OK");
        }

        [Fact]
        public async void StartSynchronousRecording()
        {
            //Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);

            bool isParametersCorrect = false;



            // Create mp://mplaylist source
            MLiveClass myLive = new MLiveClass();
            MPlaylistClass myPlaylist = new MPlaylistClass();

            myPlaylist.FileNameSet(Environment.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("startsynchronousrecording");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://startsynchronousrecording", "");
            myLive.ObjectStart(null);

            //Act
            string addSourceResult = await RestApiMethods.CreateNewSource(Environment.startsynchronousrecording);
            string addSecondSource = await RestApiMethods.CreateNewSource(Environment.webcamSource);
            string addSourceToChannel = await RestApiMethods.SetSourceForChannel(0, Environment.startsynchronousrecording.Name);
            string addSecondSourceToChannel = await RestApiMethods.SetSourceForChannel(1, Environment.webcamSource.Name);
            string addPreset = await RestApiMethods.CreatePreset(Environment.my_preset);
            string addDest = await RestApiMethods.CreateDestination(Environment.destination);
            string addDestToChannel = await RestApiMethods.SetDestToChannel(0, Environment.destination.Name);
            string addDestToSecondChannel = await RestApiMethods.SetDestToChannel(1, Environment.destination.Name);
            string enableInSyncFirstCh = await RestApiMethods.EnableInSync(0);
            string enableInSyncSecondCh = await RestApiMethods.EnableInSync(1);
            string startSyncRec = await RestApiMethods.SyncRecStart();

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            Thread.Sleep(1000);
            string stopSyncRec = await RestApiMethods.SyncRecStop();
            string disableInSyncFirstCh = await RestApiMethods.DisableInSync(0);
            string disableInSyncSecondCh = await RestApiMethods.DisableInSync(1);

            Thread.Sleep(3000);

            string pathToFirstFile = Environment.destination.Location + $"\\{Environment.startsynchronousrecording.Name}-{Environment.destination.Name}.asf";
            string editedPathToFirstFile = Environment.destination.Location + $"\\StartSynchronousRecording_{date}_{Environment.destination.Name}.asf";
            string pathToSecondFile = Environment.destination.Location + $"\\{Environment.webcamSource.Name}-{Environment.destination.Name}.asf";
            string editedPathToSecondFile = Environment.destination.Location + $"\\StartSynchronousRecording_{date}_{Environment.webcamSource.Name}_{Environment.destination.Name}.asf";

            string formatFirstFile = "";
            string videoCodecFirstFile = "";
            string audioCodecFirstFile = "";
            string formatSecondFile = "";
            string videoCodecSecondFile = "";
            string audioCodecSecondFile = "";

            FileInfo firstFile = new FileInfo(pathToFirstFile);
            FileInfo secondFile = new FileInfo(pathToSecondFile);

            if (firstFile.Exists && secondFile.Exists)
            {
                MediaInfo mediainfo1 = new MediaInfo();
                MediaInfo mediainfo2 = new MediaInfo();

                mediainfo1.Open(pathToFirstFile);

                formatFirstFile += mediainfo1.Get(StreamKind.General, 0, "Format");
                videoCodecFirstFile += mediainfo1.Get(StreamKind.Video, 0, "Format");
                audioCodecFirstFile += mediainfo1.Get(StreamKind.Audio, 0, "Format");

                mediainfo2.Open(pathToSecondFile);

                formatSecondFile += mediainfo2.Get(StreamKind.General, 0, "Format");
                videoCodecSecondFile += mediainfo2.Get(StreamKind.Video, 0, "Format");
                audioCodecSecondFile += mediainfo2.Get(StreamKind.Audio, 0, "Format");

                if (formatFirstFile == "Windows Media" & videoCodecFirstFile == "AVC" & audioCodecFirstFile.Contains("MPEG Audio") &
                    formatSecondFile == "Windows Media" & videoCodecSecondFile == "AVC" & audioCodecSecondFile.Contains("MPEG Audio"))
                {
                    isParametersCorrect = true;
                } 

                mediainfo1.Close();
                mediainfo2.Close();

                Thread.Sleep(5000);

                firstFile.MoveTo(editedPathToFirstFile);
                secondFile.MoveTo(editedPathToSecondFile);
            }         

            await Utils.ClearAllEntities();

            myPlaylist.ObjectClose();
            myLive.ObjectClose();

            output.WriteLine("\nAdding source result: " + addSourceResult);
            output.WriteLine("\nAdding second source result: " + addSecondSource);
            output.WriteLine("\nAdding source to channel result: " + addSourceToChannel);
            output.WriteLine("\nAdding second source to channel result: " + addSecondSourceToChannel); 
            output.WriteLine("\nAdding preset result: " + addPreset);
            output.WriteLine("\nAdding destination result: " + addDest);
            output.WriteLine("\nAdding destination to channel result: " + addDestToChannel);
            output.WriteLine("\nAdding destination to second channel result: " + addDestToSecondChannel);
            output.WriteLine("\nEnabling <in sync> flag to first channel result: " + enableInSyncFirstCh);
            output.WriteLine("\nEnabling <in sync> flag to second channel result: " + enableInSyncSecondCh);
            output.WriteLine("\nStarting synchronous recording result: " + startSyncRec);
            output.WriteLine("\nStoping sync recording result: " + stopSyncRec);
            output.WriteLine("\nDisabling <in sync> flag to first channel result: " + disableInSyncFirstCh);
            output.WriteLine("\nDisabling <in sync> flag to second channel result: " + disableInSyncSecondCh);
            output.WriteLine("\nExpected format of first file: Windows Media. Actual format: " + formatFirstFile);
            output.WriteLine("\nExpected video codec of first file: AVC. Actual video codec: " + videoCodecFirstFile);
            output.WriteLine("\nExpected audio codec of first file: MPEG Audio. Actual audio codec: " + audioCodecFirstFile);
            output.WriteLine("\nExpected format of second file: Windows Media. Actual format: " + formatSecondFile);
            output.WriteLine("\nExpected video codec of second file: AVC. Actual video codec: " + videoCodecSecondFile);
            output.WriteLine("\nExpected audio codec of second file: MPEG Audio. Actual audio codec: " + audioCodecSecondFile);


            //Assert
            Assert.True(isParametersCorrect);
            Assert.Equal(startSyncRec, "OK");
        }

        [Fact]
        public async void PauseSynchronousRecording()
        {
            //Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);

            bool isParametersCorrect = false;

            // Create mp://mplaylist source
            MLiveClass myLive = new MLiveClass();
            MPlaylistClass myPlaylist = new MPlaylistClass();

            myPlaylist.FileNameSet(Environment.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("pausesynchronousrecording");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://pausesynchronousrecording", "");
            myLive.ObjectStart(null);

            //Act
            string addSourceResult = await RestApiMethods.CreateNewSource(Environment.pausesynchronousrecording);
            string addSecondSource = await RestApiMethods.CreateNewSource(Environment.webcamSource);
            string addSourceToChannel = await RestApiMethods.SetSourceForChannel(0, Environment.pausesynchronousrecording.Name);
            string addSecondSourceToChannel = await RestApiMethods.SetSourceForChannel(1, Environment.webcamSource.Name);
            string addPreset = await RestApiMethods.CreatePreset(Environment.my_preset);
            string addDest = await RestApiMethods.CreateDestination(Environment.destination);
            string addDestToChannel = await RestApiMethods.SetDestToChannel(0, Environment.destination.Name);
            string addDestToSecondChannel = await RestApiMethods.SetDestToChannel(1, Environment.destination.Name);
            string enableInSyncFirstCh = await RestApiMethods.EnableInSync(0);
            string enableInSyncSecondCh = await RestApiMethods.EnableInSync(1);
            string startSyncRec = await RestApiMethods.SyncRecStart();

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            Thread.Sleep(1000);
            string pause = await RestApiMethods.SyncRecPause();
            Thread.Sleep(1000);
            string stopSyncRec = await RestApiMethods.SyncRecStop();
            string disableInSyncFirstCh = await RestApiMethods.DisableInSync(0);
            string disableInSyncSecondCh = await RestApiMethods.DisableInSync(1);

            Thread.Sleep(3000);

            string pathToFirstFile = Environment.destination.Location + $"\\{Environment.pausesynchronousrecording.Name}-{Environment.destination.Name}.asf";
            string editedPathToFirstFile = Environment.destination.Location + $"\\PauseSynchronousRecording_{date}_{Environment.destination.Name}.asf";
            string pathToSecondFile = Environment.destination.Location + $"\\{Environment.webcamSource.Name}-{Environment.destination.Name}.asf";
            string editedPathToSecondFile = Environment.destination.Location + $"\\PauseSynchronousRecording_{date}_{Environment.webcamSource.Name}_{Environment.destination.Name}.asf";

            string formatFirstFile = "";
            string videoCodecFirstFile = "";
            string audioCodecFirstFile = "";
            string formatSecondFile = "";
            string videoCodecSecondFile = "";
            string audioCodecSecondFile = "";

            FileInfo firstFile = new FileInfo(pathToFirstFile);
            FileInfo secondFile = new FileInfo(pathToSecondFile);

            if (firstFile.Exists && secondFile.Exists)
            {
                MediaInfo mediainfo1 = new MediaInfo();
                MediaInfo mediainfo2 = new MediaInfo();

                mediainfo1.Open(pathToFirstFile);

                formatFirstFile += mediainfo1.Get(StreamKind.General, 0, "Format");
                videoCodecFirstFile += mediainfo1.Get(StreamKind.Video, 0, "Format");
                audioCodecFirstFile += mediainfo1.Get(StreamKind.Audio, 0, "Format");

                mediainfo2.Open(pathToSecondFile);

                formatSecondFile += mediainfo2.Get(StreamKind.General, 0, "Format");
                videoCodecSecondFile += mediainfo2.Get(StreamKind.Video, 0, "Format");
                audioCodecSecondFile += mediainfo2.Get(StreamKind.Audio, 0, "Format");

                if (formatFirstFile == "Windows Media" & videoCodecFirstFile == "AVC" & audioCodecFirstFile.Contains("MPEG Audio") &
                    formatSecondFile == "Windows Media" & videoCodecSecondFile == "AVC" & audioCodecSecondFile.Contains("MPEG Audio"))
                {
                    isParametersCorrect = true;
                }

                mediainfo1.Close();
                mediainfo2.Close();

                Thread.Sleep(5000);

                firstFile.MoveTo(editedPathToFirstFile);
                secondFile.MoveTo(editedPathToSecondFile);
            }

            await Utils.ClearAllEntities();

            myPlaylist.ObjectClose();
            myLive.ObjectClose();

            output.WriteLine("\nAdding source result: " + addSourceResult);
            output.WriteLine("\nAdding second source result: " + addSecondSource);
            output.WriteLine("\nAdding source to channel result: " + addSourceToChannel);
            output.WriteLine("\nAdding second source to channel result: " + addSecondSourceToChannel);
            output.WriteLine("\nAdding preset result: " + addPreset);
            output.WriteLine("\nAdding destination result: " + addDest);
            output.WriteLine("\nAdding destination to channel result: " + addDestToChannel);
            output.WriteLine("\nAdding destination to second channel result: " + addDestToSecondChannel);
            output.WriteLine("\nEnabling <in sync> flag to first channel result: " + enableInSyncFirstCh);
            output.WriteLine("\nEnabling <in sync> flag to second channel result: " + enableInSyncSecondCh);
            output.WriteLine("\nStarting synchronous recording result: " + startSyncRec);
            output.WriteLine("\nСhannel sync pause result: " + pause);
            output.WriteLine("\nStoping sync recording result: " + stopSyncRec);
            output.WriteLine("\nDisabling <in sync> flag to first channel result: " + disableInSyncFirstCh);
            output.WriteLine("\nDisabling <in sync> flag to second channel result: " + disableInSyncSecondCh);
            output.WriteLine("\nExpected format of first file: Windows Media. Actual format: " + formatFirstFile);
            output.WriteLine("\nExpected video codec of first file: AVC. Actual video codec: " + videoCodecFirstFile);
            output.WriteLine("\nExpected audio codec of first file: MPEG Audio. Actual audio codec: " + audioCodecFirstFile);
            output.WriteLine("\nExpected format of second file: Windows Media. Actual format: " + formatSecondFile);
            output.WriteLine("\nExpected video codec of second file: AVC. Actual video codec: " + videoCodecSecondFile);
            output.WriteLine("\nExpected audio codec of second file: MPEG Audio. Actual audio codec: " + audioCodecSecondFile);

            //Assert
            Assert.True(isParametersCorrect);
            Assert.Equal(pause, "OK");
        }

        [Fact]
        public async void StopSynchronousRecording()
        {
            //Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            bool isParametersCorrect = false;

            // Create mp://mplaylist source
            MLiveClass myLive = new MLiveClass();
            MPlaylistClass myPlaylist = new MPlaylistClass();

            myPlaylist.FileNameSet(Environment.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("stopsynchronousrecording");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://stopsynchronousrecording", "");
            myLive.ObjectStart(null);

            //Act
            string addSourceResult = await RestApiMethods.CreateNewSource(Environment.stopsynchronousrecording);
            string addSecondSource = await RestApiMethods.CreateNewSource(Environment.webcamSource);
            string addSourceToChannel = await RestApiMethods.SetSourceForChannel(0, Environment.stopsynchronousrecording.Name);
            string addSecondSourceToChannel = await RestApiMethods.SetSourceForChannel(1, Environment.webcamSource.Name);
            string addPreset = await RestApiMethods.CreatePreset(Environment.my_preset);
            string addDest = await RestApiMethods.CreateDestination(Environment.destination);
            string addDestToChannel = await RestApiMethods.SetDestToChannel(0, Environment.destination.Name);
            string addDestToSecondChannel = await RestApiMethods.SetDestToChannel(1, Environment.destination.Name);
            string enableInSyncFirstCh = await RestApiMethods.EnableInSync(0);
            string enableInSyncSecondCh = await RestApiMethods.EnableInSync(1);
            string startSyncRec = await RestApiMethods.SyncRecStart();

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            Thread.Sleep(1000);
            string stopSyncRec = await RestApiMethods.SyncRecStop();
            string disableInSyncFirstCh = await RestApiMethods.DisableInSync(0);
            string disableInSyncSecondCh = await RestApiMethods.DisableInSync(1);

            Thread.Sleep(3000);

            string pathToFirstFile = Environment.destination.Location + $"\\{Environment.stopsynchronousrecording.Name}-{Environment.destination.Name}.asf";
            string editedPathToFirstFile = Environment.destination.Location + $"\\StopSynchronousRecording_{date}_{Environment.destination.Name}.asf";
            string pathToSecondFile = Environment.destination.Location + $"\\{Environment.webcamSource.Name}-{Environment.destination.Name}.asf";
            string editedPathToSecondFile = Environment.destination.Location + $"\\StopSynchronousRecording_{date}_{Environment.webcamSource.Name}_{Environment.destination.Name}.asf";

            string formatFirstFile = "";
            string videoCodecFirstFile = "";
            string audioCodecFirstFile = "";
            string formatSecondFile = "";
            string videoCodecSecondFile = "";
            string audioCodecSecondFile = "";

            FileInfo firstFile = new FileInfo(pathToFirstFile);
            FileInfo secondFile = new FileInfo(pathToSecondFile);

            if (firstFile.Exists && secondFile.Exists)
            {
                MediaInfo mediainfo1 = new MediaInfo();
                MediaInfo mediainfo2 = new MediaInfo();

                mediainfo1.Open(pathToFirstFile);

                formatFirstFile += mediainfo1.Get(StreamKind.General, 0, "Format");
                videoCodecFirstFile += mediainfo1.Get(StreamKind.Video, 0, "Format");
                audioCodecFirstFile += mediainfo1.Get(StreamKind.Audio, 0, "Format");

                mediainfo2.Open(pathToSecondFile);

                formatSecondFile += mediainfo2.Get(StreamKind.General, 0, "Format");
                videoCodecSecondFile += mediainfo2.Get(StreamKind.Video, 0, "Format");
                audioCodecSecondFile += mediainfo2.Get(StreamKind.Audio, 0, "Format");

                if (formatFirstFile == "Windows Media" & videoCodecFirstFile == "AVC" & audioCodecFirstFile.Contains("MPEG Audio") &
                    formatSecondFile == "Windows Media" & videoCodecSecondFile == "AVC" & audioCodecSecondFile.Contains("MPEG Audio"))
                {
                    isParametersCorrect = true;
                }

                mediainfo1.Close();
                mediainfo2.Close();

                Thread.Sleep(5000);

                firstFile.MoveTo(editedPathToFirstFile);
                secondFile.MoveTo(editedPathToSecondFile);
            }

            await Utils.ClearAllEntities();

            myPlaylist.ObjectClose();
            myLive.ObjectClose();

            output.WriteLine("\nAdding source result: " + addSourceResult);
            output.WriteLine("\nAdding second source result: " + addSecondSource);
            output.WriteLine("\nAdding source to channel result: " + addSourceToChannel);
            output.WriteLine("\nAdding second source to channel result: " + addSecondSourceToChannel);
            output.WriteLine("\nAdding preset result: " + addPreset);
            output.WriteLine("\nAdding destination result: " + addDest);
            output.WriteLine("\nAdding destination to channel result: " + addDestToChannel);
            output.WriteLine("\nAdding destination to second channel result: " + addDestToSecondChannel);
            output.WriteLine("\nEnabling <in sync> flag to first channel result: " + enableInSyncFirstCh);
            output.WriteLine("\nEnabling <in sync> flag to second channel result: " + enableInSyncSecondCh);
            output.WriteLine("\nStarting synchronous recording result: " + startSyncRec);
            output.WriteLine("\nStoping sync recording result: " + stopSyncRec);
            output.WriteLine("\nDisabling <in sync> flag to first channel result: " + disableInSyncFirstCh);
            output.WriteLine("\nDisabling <in sync> flag to second channel result: " + disableInSyncSecondCh);
            output.WriteLine("\nExpected format of first file: Windows Media. Actual format: " + formatFirstFile);
            output.WriteLine("\nExpected video codec of first file: AVC. Actual video codec: " + videoCodecFirstFile);
            output.WriteLine("\nExpected audio codec of first file: MPEG Audio. Actual audio codec: " + audioCodecFirstFile);
            output.WriteLine("\nExpected format of second file: Windows Media. Actual format: " + formatSecondFile);
            output.WriteLine("\nExpected video codec of second file: AVC. Actual video codec: " + videoCodecSecondFile);
            output.WriteLine("\nExpected audio codec of second file: MPEG Audio. Actual audio codec: " + audioCodecSecondFile);

            //Assert
            Assert.True(isParametersCorrect);
            Assert.Equal(stopSyncRec, "OK");
        }

        [Fact]
        public async void GetChannels()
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
            myPlaylist.ObjectNameSet("getchannels");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://getchannels", "");
            myLive.ObjectStart(null);

            // Act
            string resultSourceAdding = await RestApiMethods.CreateNewSource(Environment.getchannels);
            string resultSource2Adding = await RestApiMethods.CreateNewSource(Environment.bmdSource);
            string resultPresetAdding = await RestApiMethods.CreatePreset(Environment.mp4MjpegMp3lame);
            string resultAddingDest = await RestApiMethods.CreateDestination(Environment.destinationMp4MjpegMp3lame);
            string resultChannelSetting = await RestApiMethods.SetSourceForChannel(0, Environment.getchannels.Name);
            string resultChannel2Setting = await RestApiMethods.SetSourceForChannel(1, Environment.bmdSource.Name);
            string resultDestSetting = await RestApiMethods.SetDestToChannel(0, Environment.destinationMp4MjpegMp3lame.Name);
            string resultGettingChannels = await RestApiMethods.GetAllChannels();
            bool isTypeEqual = false;
            try
            {
                List<ChannelRequest>? channels = JsonSerializer.Deserialize<List<ChannelRequest>>(resultGettingChannels);
                isTypeEqual = true;;
                output.WriteLine($"\nResponse:" + resultGettingChannels);
            }

            catch (Exception e)
            {
                output.WriteLine($"{e.Message} + getting all channels: " + resultGettingChannels);
                Console.WriteLine("Get channels error: " + e);
            }

            await Utils.ClearAllEntities();

            myPlaylist.ObjectClose();
            myLive.ObjectClose();

            //Assert
            Assert.True(isTypeEqual);
        }

        [Fact]
        public async void GetChannel()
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
            myPlaylist.ObjectNameSet("getchannel");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://getchannel", "");
            myLive.ObjectStart(null);

            // Act
            string resultSourceAdding = await RestApiMethods.CreateNewSource(Environment.getchannel);
            string resultPresetAdding = await RestApiMethods.CreatePreset(Environment.mp4MjpegMp3lame); 
            string resultAddingDest = await RestApiMethods.CreateDestination(Environment.destinationMp4MjpegMp3lame); 
            string resultChannelSetting = await RestApiMethods.SetSourceForChannel(0, Environment.getchannel.Name);
            string resultDestSetting = await RestApiMethods.SetDestToChannel(0, Environment.destinationMp4MjpegMp3lame.Name);
            string resultGettingChannel = await RestApiMethods.GetChannelStat(0);

            bool isEqual = false;

            try
            {
                ChannelRequest? channels = JsonSerializer.Deserialize<ChannelRequest>(resultGettingChannel);
                output.WriteLine($"\nResponse: " + resultGettingChannel);
                if (channels.SourceName == Environment.getchannel.Name && channels.Destinations.Contains(Environment.destinationMp4MjpegMp3lame.Name))
                {
                    isEqual = true;
                }
            }

            catch (Exception e)
            {
                output.WriteLine($"{e.Message} + getting channel: " + resultGettingChannel);
                Console.WriteLine("Get channel error: " + e);
            }
            
            await Utils.ClearAllEntities();

            myPlaylist.ObjectClose();
            myLive.ObjectClose();

            //Assert
            Assert.True(isEqual);
        }
    }
}
