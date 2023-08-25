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
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://mplaylist", "");
            myLive.ObjectStart(null);

            //Act
            string result = await RestApiMethods.CreateNewSource(Environment.mplink_source);
            string setSource = await RestApiMethods.SetSourceForChannel(0, Environment.mplink_source.Name);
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
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://mplaylist", "");
            myLive.ObjectStart(null);

            bool isChannelNotSetted = true;
            
            //Act
            string result = await RestApiMethods.SetGridSize(1);
            string addSourceResult = await RestApiMethods.CreateNewSource(Environment.mplink_source);
            string addSourceToChannel = await RestApiMethods.SetSourceForChannel(1, Environment.mplink_source.Name);
            
            if (addSourceToChannel == "OK")
            {
                isChannelNotSetted = false;
            }
            string setDefaultGridSize = await RestApiMethods.SetGridSize(4);

            output.WriteLine("\nSetting grid size 1 cell result: " + result);
            output.WriteLine("\nAdding source result: " + addSourceResult);
            output.WriteLine("\nAdding source to channel result: " + addSourceResult);
            
            await Utils.ClearAllEntities();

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
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://mplaylist", "");
            myLive.ObjectStart(null);

            bool isGridSizeSetted = false;

            //Act
            string result = await RestApiMethods.SetGridSize(9);
            string addSourceResult = await RestApiMethods.CreateNewSource(Environment.mplink_source);
            string addSourceToLastCell = await RestApiMethods.SetSourceForChannel(8, Environment.mplink_source.Name);
            Thread.Sleep(2000);
            string removeSourceFromChannelResult = await RestApiMethods.RemoveSourceFromChannel(8);
            string addSourceToNonExistentCell = await RestApiMethods.SetSourceForChannel(9, Environment.webcamSource.Name);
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
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://mplaylist", "");
            myLive.ObjectStart(null);

            bool isGridSizeSetted = false;

            //Act
            string result = await RestApiMethods.SetGridSize(16);
            string addSourceResult = await RestApiMethods.CreateNewSource(Environment.mplink_source);
            string addSourceToLastCell = await RestApiMethods.SetSourceForChannel(15, Environment.mplink_source.Name);
            Thread.Sleep(2000);
            string removeSourceFromChannelResult = await RestApiMethods.RemoveSourceFromChannel(15);
            string addSourceToNonExistentCell = await RestApiMethods.SetSourceForChannel(16, Environment.mplink_source.Name);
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
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://mplaylist", "");
            myLive.ObjectStart(null);

            //Act
            string addSource = await RestApiMethods.CreateNewSource(Environment.mplink_source);
            string addSourceToChannel = await RestApiMethods.SetSourceForChannel(2, Environment.mplink_source.Name);

            await Utils.ClearAllEntities();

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
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://mplaylist", "");
            myLive.ObjectStart(null);

            //Act
            string addSource = await RestApiMethods.CreateNewSource(Environment.mplink_source);
            string addSourceToChannel = await RestApiMethods.SetSourceForChannel(2, Environment.mplink_source.Name);
            string removeSourceFromChannel = await RestApiMethods.RemoveSourceFromChannel(2);

            await Utils.ClearAllEntities();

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
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://mplaylist", "");
            myLive.ObjectStart(null);

            //Act
            string addSourceResult = await RestApiMethods.CreateNewSource(Environment.mplink_source);
            string addSourceToChannel = await RestApiMethods.SetSourceForChannel(1, Environment.mplink_source.Name);
            string setInSync = await RestApiMethods.EnableInSync(1);

            await Utils.ClearAllEntities();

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
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://mplaylist", "");
            myLive.ObjectStart(null);

            //Act
            string addSourceResult = await RestApiMethods.CreateNewSource(Environment.mplink_source);
            string addSourceToChannel = await RestApiMethods.SetSourceForChannel(1, Environment.mplink_source.Name);
            string setInSync = await RestApiMethods.EnableInSync(1);
            string disableInSync = await RestApiMethods.DisableInSync(1);

            await Utils.ClearAllEntities();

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

            //Act
            string addSourceResult = await RestApiMethods.CreateNewSource(Environment.mplink_source);
            string addSourceToChannel = await RestApiMethods.SetSourceForChannel(0, Environment.mplink_source.Name);
            string addPreset = await RestApiMethods.CreatePreset(Environment.my_preset);
            string addDest = await RestApiMethods.CreateDestination(Environment.destination);
            string addDestToChannel = await RestApiMethods.SetDestToChannel(0, Environment.destination.Name);
            string startRec = await RestApiMethods.StartRecord(0);
            Thread.Sleep(1000);
            string stopRec = await RestApiMethods.StopRecord(0);

            await Utils.ClearAllEntities();

            output.WriteLine("\nAdding source result: " + addSourceResult);
            output.WriteLine("\nAdding source to channel result: " + addSourceToChannel);
            output.WriteLine("\nAdding preset result: " + addPreset);
            output.WriteLine("\nAdding destination result: " + addDest);
            output.WriteLine("\nAdding destination to channel result: " + addDestToChannel);
            output.WriteLine("\nStarting channel recording result: " + startRec);
            output.WriteLine("\nStoping channel recording result: " + stopRec);

            //Assert
            Assert.Equal(startRec, "OK");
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

            //Act
            string addSourceResult = await RestApiMethods.CreateNewSource(Environment.mplink_source);
            string addSourceToChannel = await RestApiMethods.SetSourceForChannel(0, Environment.mplink_source.Name);
            string addPreset = await RestApiMethods.CreatePreset(Environment.my_preset);
            string addDest = await RestApiMethods.CreateDestination(Environment.destination);
            string addDestToChannel = await RestApiMethods.SetDestToChannel(0, Environment.destination.Name);
            string startRec = await RestApiMethods.StartRecord(0);
            Thread.Sleep(1000);
            string pause = await RestApiMethods.PauseRecord(0);
            Thread.Sleep(1000);
            string stopRec = await RestApiMethods.StopRecord(0);

            await Utils.ClearAllEntities();

            output.WriteLine("\nAdding source result: " + addSourceResult);
            output.WriteLine("\nAdding source to channel result: " + addSourceToChannel);
            output.WriteLine("\nAdding preset result: " + addPreset);
            output.WriteLine("\nAdding destination result: " + addDest);
            output.WriteLine("\nAdding destination to channel result: " + addDestToChannel);
            output.WriteLine("\nStarting channel recording result: " + startRec);
            output.WriteLine("\nChannel recording pause result: " + pause);
            output.WriteLine("\nStoping channel recording result: " + stopRec);

            //Assert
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

            //Act
            string addSourceResult = await RestApiMethods.CreateNewSource(Environment.mplink_source);
            string addSourceToChannel = await RestApiMethods.SetSourceForChannel(0, Environment.mplink_source.Name);
            string addPreset = await RestApiMethods.CreatePreset(Environment.my_preset);
            string addDest = await RestApiMethods.CreateDestination(Environment.destination);
            string addDestToChannel = await RestApiMethods.SetDestToChannel(0, Environment.destination.Name);
            string startRec = await RestApiMethods.StartRecord(0);
            Thread.Sleep(1000);
            string stopRec = await RestApiMethods.StopRecord(0);

            await Utils.ClearAllEntities();

            output.WriteLine("\nAdding source result: " + addSourceResult);
            output.WriteLine("\nAdding source to channel result: " + addSourceToChannel);
            output.WriteLine("\nAdding preset result: " + addPreset);
            output.WriteLine("\nAdding destination result: " + addDest);
            output.WriteLine("\nAdding destination to channel result: " + addDestToChannel);
            output.WriteLine("\nStarting channel recording result: " + startRec);
            output.WriteLine("\nStoping channel recording result: " + stopRec);

            //Assert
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

            //Act
            string addSourceResult = await RestApiMethods.CreateNewSource(Environment.mplink_source);
            string addSecondSource = await RestApiMethods.CreateNewSource(Environment.webcamSource);
            string addSourceToChannel = await RestApiMethods.SetSourceForChannel(0, Environment.mplink_source.Name);
            string addSecondSourceToChannel = await RestApiMethods.SetSourceForChannel(1, Environment.webcamSource.Name);
            string addPreset = await RestApiMethods.CreatePreset(Environment.my_preset);
            string addDest = await RestApiMethods.CreateDestination(Environment.destination);
            string addDestToChannel = await RestApiMethods.SetDestToChannel(0, Environment.destination.Name);
            string addDestToSecondChannel = await RestApiMethods.SetDestToChannel(1, Environment.destination.Name);
            string enableInSyncFirstCh = await RestApiMethods.EnableInSync(0);
            string enableInSyncSecondCh = await RestApiMethods.EnableInSync(1);
            string startSyncRec = await RestApiMethods.SyncRecStart();
            Thread.Sleep(1000);
            string stopSyncRec = await RestApiMethods.SyncRecStop();
            string disableInSyncFirstCh = await RestApiMethods.DisableInSync(0);
            string disableInSyncSecondCh = await RestApiMethods.DisableInSync(1);

            await Utils.ClearAllEntities();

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


            //Assert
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

            //Act
            string addSourceResult = await RestApiMethods.CreateNewSource(Environment.mplink_source);
            string addSecondSource = await RestApiMethods.CreateNewSource(Environment.webcamSource);
            string addSourceToChannel = await RestApiMethods.SetSourceForChannel(0, Environment.mplink_source.Name);
            string addSecondSourceToChannel = await RestApiMethods.SetSourceForChannel(1, Environment.webcamSource.Name);
            string addPreset = await RestApiMethods.CreatePreset(Environment.my_preset);
            string addDest = await RestApiMethods.CreateDestination(Environment.destination);
            string addDestToChannel = await RestApiMethods.SetDestToChannel(0, Environment.destination.Name);
            string addDestToSecondChannel = await RestApiMethods.SetDestToChannel(1, Environment.destination.Name);
            string enableInSyncFirstCh = await RestApiMethods.EnableInSync(0);
            string enableInSyncSecondCh = await RestApiMethods.EnableInSync(1);
            string startSyncRec = await RestApiMethods.SyncRecStart();
            Thread.Sleep(1000);
            string pause = await RestApiMethods.SyncRecPause();
            Thread.Sleep(1000);
            string stopSyncRec = await RestApiMethods.SyncRecStop();
            string disableInSyncFirstCh = await RestApiMethods.DisableInSync(0);
            string disableInSyncSecondCh = await RestApiMethods.DisableInSync(1);

            await Utils.ClearAllEntities();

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

            //Assert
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

            //Act
            string addSourceResult = await RestApiMethods.CreateNewSource(Environment.mplink_source);
            string addSecondSource = await RestApiMethods.CreateNewSource(Environment.webcamSource);
            string addSourceToChannel = await RestApiMethods.SetSourceForChannel(0, Environment.mplink_source.Name);
            string addSecondSourceToChannel = await RestApiMethods.SetSourceForChannel(1, Environment.webcamSource.Name);
            string addPreset = await RestApiMethods.CreatePreset(Environment.my_preset);
            string addDest = await RestApiMethods.CreateDestination(Environment.destination);
            string addDestToChannel = await RestApiMethods.SetDestToChannel(0, Environment.destination.Name);
            string addDestToSecondChannel = await RestApiMethods.SetDestToChannel(1, Environment.destination.Name);
            string enableInSyncFirstCh = await RestApiMethods.EnableInSync(0);
            string enableInSyncSecondCh = await RestApiMethods.EnableInSync(1);
            string startSyncRec = await RestApiMethods.SyncRecStart();
            Thread.Sleep(1000);
            string stopSyncRec = await RestApiMethods.SyncRecStop();
            string disableInSyncFirstCh = await RestApiMethods.DisableInSync(0);
            string disableInSyncSecondCh = await RestApiMethods.DisableInSync(1);

            await Utils.ClearAllEntities();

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

            //Assert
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
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://mplaylist", "");
            myLive.ObjectStart(null);

            // Act
            string resultSourceAdding = await RestApiMethods.CreateNewSource(Environment.mplink_source);
            string resultSource2Adding = await RestApiMethods.CreateNewSource(Environment.bmdSource);
            string resultPresetAdding = await RestApiMethods.CreatePreset(Environment.mp4H265Aac);
            string resultAddingDest = await RestApiMethods.CreateDestination(Environment.destinationMp4H265Aac);
            string resultChannelSetting = await RestApiMethods.SetSourceForChannel(0, "mplink_source");
            string resultChannel2Setting = await RestApiMethods.SetSourceForChannel(1, "bmdQuad2Source");
            string resultDestSetting = await RestApiMethods.SetDestToChannel(0, Environment.destinationMp4H265Aac.Name);
            string resultGettingChannels = await RestApiMethods.GetAllChannels();
            string[] channelsStates =
            {
                "mplink_source",
                "bmdQuad2Source",
                "destination_mp4_nvidiah265_aac"
            };

            bool isEqual = true;
            try
            {
                List<ChannelState>? channels = JsonSerializer.Deserialize<List<ChannelState>>(resultGettingChannels);
                foreach (string state in channelsStates)
                {
                    if (!resultGettingChannels.Contains(state))
                    {
                        isEqual = false;
                        break;
                    }
                }

                output.WriteLine($"Source and Destination:\n{string.Join(",\n", channelsStates)}");
                output.WriteLine($"\nResponse:\n{string.Join(", ", resultGettingChannels)}");
            }

            catch (Exception e)
            {
                output.WriteLine($"{e.Message} + getting all channels: " + resultGettingChannels);
                Console.WriteLine("Get channels error: " + e);
            }

            await Utils.ClearAllEntities();

            //Assert
            Assert.True(isEqual);   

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
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://mplaylist", "");
            myLive.ObjectStart(null);

            // Act
            string resultSourceAdding = await RestApiMethods.CreateNewSource(Environment.mplink_source);
            string resultPresetAdding = await RestApiMethods.CreatePreset(Environment.mp4H265Aac);
            string resultAddingDest = await RestApiMethods.CreateDestination(Environment.destinationMp4H265Aac);
            string resultChannelSetting = await RestApiMethods.SetSourceForChannel(0, "mplink_source");
            string resultDestSetting = await RestApiMethods.SetDestToChannel(0, Environment.destinationMp4H265Aac.Name);
            string resultGettingChannel = await RestApiMethods.GetChannelStat(0);
            string[] channelStates =
            {
                "mplink_source",
                "destination_mp4_nvidiah265_aac"
            };

            bool isEqual = true;
            try
            {
                List<ChannelState>? channels = JsonSerializer.Deserialize<List<ChannelState>>(resultGettingChannel);
                foreach (string state in channelStates)
                {
                    if (!resultGettingChannel.Contains(state))
                    {
                        isEqual = false;
                        break;
                    }
                }

                output.WriteLine($"Source and Destination:\n{string.Join(",\n", channelStates)}");
                output.WriteLine($"\nResponse:\n{string.Join(", ", resultGettingChannel)}");
            }

            catch (Exception e)
            {
                output.WriteLine($"{e.Message} + getting all channels: " + resultGettingChannel);
                Console.WriteLine("Get channels error: " + e);
            }
            //Assert
            Assert.True(isEqual);
            await Utils.ClearAllEntities();
        }


    }
}
