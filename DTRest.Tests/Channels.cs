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
    }
}
