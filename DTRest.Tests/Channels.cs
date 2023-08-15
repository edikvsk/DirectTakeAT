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
            string setToChannel = await RestApiMethods.SetSourceForChannel(0, Environment.mplink_source.Name);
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
            output.WriteLine("Getting preview result: " + getPreview);
            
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

            output.WriteLine("Setting grid size 1 cell result: " + result);
            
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
            string addSourceToChannel = await RestApiMethods.SetSourceForChannel(9, Environment.webcam_source.Name);
            string setDefaultGridSize = await RestApiMethods.SetGridSize(4);
            if (addSourceToLastCell == "OK" & addSourceToChannel == "NotFound")
            {
                isGridSizeSetted = true;
            }

            output.WriteLine("Setting grid size 9 cells result: " + result);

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
            string addSourceToChannel = await RestApiMethods.SetSourceForChannel(16, Environment.mplink_source.Name);
            string setDefaultGridSize = await RestApiMethods.SetGridSize(4);
            if (addSourceToLastCell == "OK" & addSourceToChannel == "NotFound")
            {
                isGridSizeSetted = true;
            }

            output.WriteLine("Setting grid size 16 cells result: " + result);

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
            output.WriteLine("Adding source to channel result: " + addSourceToChannel);
            //Assert
            Assert.Equal(addSourceToChannel, "OK");
        }

        [Fact]
        public async void RemoveSourceForChannel()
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
            Thread.Sleep(2000);
            string removeSourceFromChannel = await RestApiMethods.RemoveSourceFromChannel(2);
            Thread.Sleep(2000);

            await Utils.ClearAllEntities();
            output.WriteLine("Removing source from channel result: " + removeSourceFromChannel);
            //Assert
            Assert.Equal(removeSourceFromChannel, "OK");
        }
    }
}
