using DTRest.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using MPLATFORMLib;
using System.Threading.Channels;
using MediaInfoLib;

namespace DTRest.Tests
{
    [Collection(DirectTakeCollection.Name)]

    public class Channels : RestTestBase
    {
        private readonly ITestOutputHelper output;

        public Channels(ITestOutputHelper output, DirectTakeStand stand) : base(stand, output)
        {
            this.output = output;
        }

        [DirectTakeFact(new[] { "MEDIA_FILE" }, Media = true)]
        public async Task GetPreview()
        {
            //Arrange

            bool isImageExists = false;

            // Create mp://mplaylist source
            MLiveClass myLive = TrackMedia(new MLiveClass(), item => item.ObjectClose());
            MPlaylistClass myPlaylist = TrackMedia(new MPlaylistClass(), item => item.ObjectClose());

            myPlaylist.FileNameSet(Data.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("getpreview");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://getpreview", "");
            myLive.ObjectStart(null);

            //Act
            string result = await Api.CreateNewSourceAsync(Data.getpreview);
            string setSource = await Api.SetSourceForChannelAsync(0, Data.getpreview.Name);
            string getPreview = await Api.GetPreviewAsync(0);

            var bytes = Convert.FromBase64String(getPreview);
            using (var imageFile = new FileStream(Data.urlSaveImage, FileMode.Create))
            {
                imageFile.Write(bytes, 0, bytes.Length);
                imageFile.Flush();
            }

            FileInfo image = new FileInfo(Data.urlSaveImage);
            if (image.Exists)
            {
                isImageExists = true;
            }


            CloseMedia(myPlaylist);
            CloseMedia(myLive);

            output.WriteLine("\nCreate new source result: " + result);
            output.WriteLine("\nSetting to channel result: " + setSource);
            output.WriteLine("\nGetting preview result: " + getPreview);

            //Assert
            Assert.True(isImageExists);
        }

        [DirectTakeFact(new[] { "MEDIA_FILE" }, Media = true)]
        public async Task SetGridSizeOneCell()
        {
            //Arrange

            // Create mp://mplaylist source
            MLiveClass myLive = TrackMedia(new MLiveClass(), item => item.ObjectClose());
            MPlaylistClass myPlaylist = TrackMedia(new MPlaylistClass(), item => item.ObjectClose());

            myPlaylist.FileNameSet(Data.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("setgridsizeonecell");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://setgridsizeonecell", "");
            myLive.ObjectStart(null);

            bool isChannelNotSetted = true;

            //Act
            string result = await Api.SetGridSizeAsync(1);
            string addSourceResult = await Api.CreateNewSourceAsync(Data.setgridsizeonecell);
            string addSourceToChannel = await Api.SetSourceForChannelAsync(1, Data.setgridsizeonecell.Name);

            if (addSourceToChannel == "OK")
            {
                isChannelNotSetted = false;
            }

            string setDefaultGridSize = await Api.SetGridSizeAsync(4);

            output.WriteLine("\nSetting grid size 1 cell result: " + result);
            output.WriteLine("\nAdding source result: " + addSourceResult);
            output.WriteLine("\nAdding source to channel result: " + addSourceResult);


            CloseMedia(myPlaylist);
            CloseMedia(myLive);

            //Assert
            Assert.True(isChannelNotSetted);
        }

        [DirectTakeFact(new[] { "MEDIA_FILE" }, Media = true)]
        public async Task SetGridSizeNineCells()
        {
            //Arrange

            // Create mp://mplaylist source
            MLiveClass myLive = TrackMedia(new MLiveClass(), item => item.ObjectClose());
            MPlaylistClass myPlaylist = TrackMedia(new MPlaylistClass(), item => item.ObjectClose());

            myPlaylist.FileNameSet(Data.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("setgridsizeninecells");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://setgridsizeninecells", "");
            myLive.ObjectStart(null);

            bool isGridSizeSetted = false;

            //Act
            string result = await Api.SetGridSizeAsync(9);
            string addSourceResult = await Api.CreateNewSourceAsync(Data.setgridsizeninecells);
            string addSourceToLastCell = await Api.SetSourceForChannelAsync(8, Data.setgridsizeninecells.Name);
            await Task.Delay(2000);
            string removeSourceFromChannelResult = await Api.RemoveSourceFromChannelAsync(8);
            string addSourceToNonExistentCell = await Api.SetSourceForChannelAsync(9, Data.setgridsizeninecells.Name);
            string setDefaultGridSize = await Api.SetGridSizeAsync(4);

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


            CloseMedia(myPlaylist);
            CloseMedia(myLive);

            //Assert
            Assert.True(isGridSizeSetted);
        }

        [DirectTakeFact(new[] { "MEDIA_FILE" }, Media = true)]
        public async Task SetGridSizeSixteenCells()
        {
            //Arrange

            // Create mp://mplaylist source
            MLiveClass myLive = TrackMedia(new MLiveClass(), item => item.ObjectClose());
            MPlaylistClass myPlaylist = TrackMedia(new MPlaylistClass(), item => item.ObjectClose());

            myPlaylist.FileNameSet(Data.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("setgridsizesixteencells");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://setgridsizesixteencells", "");
            myLive.ObjectStart(null);

            bool isGridSizeSetted = false;

            //Act
            string result = await Api.SetGridSizeAsync(16);
            string addSourceResult = await Api.CreateNewSourceAsync(Data.setgridsizesixteencells);
            string addSourceToLastCell = await Api.SetSourceForChannelAsync(15, Data.setgridsizesixteencells.Name);
            await Task.Delay(2000);
            string removeSourceFromChannelResult = await Api.RemoveSourceFromChannelAsync(15);
            string addSourceToNonExistentCell = await Api.SetSourceForChannelAsync(16, Data.setgridsizesixteencells.Name);
            string setDefaultGridSize = await Api.SetGridSizeAsync(4);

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


            CloseMedia(myPlaylist);
            CloseMedia(myLive);

            //Assert
            Assert.True(isGridSizeSetted);
        }

        [DirectTakeFact(new[] { "MEDIA_FILE" }, Media = true)]
        public async Task SetSourceForChannel()
        {
            //Arrange

            // Create mp://mplaylist source
            MLiveClass myLive = TrackMedia(new MLiveClass(), item => item.ObjectClose());
            MPlaylistClass myPlaylist = TrackMedia(new MPlaylistClass(), item => item.ObjectClose());

            myPlaylist.FileNameSet(Data.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("setsourceforchannel");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://setsourceforchannel", "");
            myLive.ObjectStart(null);

            //Act
            string addSource = await Api.CreateNewSourceAsync(Data.setsourceforchannel);
            string addSourceToChannel = await Api.SetSourceForChannelAsync(2, Data.setsourceforchannel.Name);


            CloseMedia(myPlaylist);
            CloseMedia(myLive);

            output.WriteLine("\nAdding source result: " + addSource);
            output.WriteLine("\nAdding source to channel result: " + addSourceToChannel);

            //Assert
            Assert.Equal("OK", addSourceToChannel);
        }

        [DirectTakeFact(new[] { "MEDIA_FILE" }, Media = true)]
        public async Task RemoveSourceFromChannel()
        {
            //Arrange

            // Create mp://mplaylist source
            MLiveClass myLive = TrackMedia(new MLiveClass(), item => item.ObjectClose());
            MPlaylistClass myPlaylist = TrackMedia(new MPlaylistClass(), item => item.ObjectClose());

            myPlaylist.FileNameSet(Data.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("removesourcefromchannel");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://removesourcefromchannel", "");
            myLive.ObjectStart(null);

            //Act
            string addSource = await Api.CreateNewSourceAsync(Data.removesourcefromchannel);
            string addSourceToChannel = await Api.SetSourceForChannelAsync(2, Data.removesourcefromchannel.Name);
            string removeSourceFromChannel = await Api.RemoveSourceFromChannelAsync(2);


            CloseMedia(myPlaylist);
            CloseMedia(myLive);

            output.WriteLine("\nAdding source result: " + addSource);
            output.WriteLine("\nAdding source to channel result: " + addSourceToChannel);
            output.WriteLine("\nRemoving source from channel result: " + removeSourceFromChannel);

            //Assert
            Assert.Equal("OK", removeSourceFromChannel);
        }

        [DirectTakeFact(new[] { "MEDIA_FILE" }, Media = true)]
        public async Task AddDestToChannel()
        {
            //Arrange

            //Act
            string addPreset = await Api.CreatePresetAsync(Data.my_preset);
            string addDest = await Api.CreateDestinationAsync(Data.destination);
            string addDestToChannel = await Api.SetDestToChannelAsync(0, Data.destination.Name);


            output.WriteLine("\nAdding preset result: " + addPreset);
            output.WriteLine("\nAdding destination result: " + addDest);
            output.WriteLine("\nAdding destination to channel result: " + addDestToChannel);

            //Assert
            Assert.Equal("OK", addDestToChannel);
        }

        [DirectTakeFact(new[] { "MEDIA_FILE" }, Media = true)]
        public async Task DeleteDestFromChannel()
        {
            //Arrange

            //Act
            string addPreset = await Api.CreatePresetAsync(Data.my_preset);
            string addDest = await Api.CreateDestinationAsync(Data.destination);
            string addDestToChannel = await Api.SetDestToChannelAsync(0, Data.destination.Name);
            string deleteDest = await Api.DeleteDestinationFromChannelAsync(0, Data.destination.Name);


            output.WriteLine("\nAdding preset result: " + addPreset);
            output.WriteLine("\nAdding destination result: " + addDest);
            output.WriteLine("\nAdding destination to channel result: " + addDestToChannel);
            output.WriteLine("\nDeleting destination from channel result: " + deleteDest);

            //Assert
            Assert.Equal("OK", deleteDest);
        }

        [DirectTakeFact(new[] { "MEDIA_FILE" }, Media = true)]
        public async Task EnableInSyncForChannel()
        {
            //Arrange

            // Create mp://mplaylist source
            MLiveClass myLive = TrackMedia(new MLiveClass(), item => item.ObjectClose());
            MPlaylistClass myPlaylist = TrackMedia(new MPlaylistClass(), item => item.ObjectClose());

            myPlaylist.FileNameSet(Data.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("enableinsyncforchannel");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://enableinsyncforchannel", "");
            myLive.ObjectStart(null);

            //Act
            string addSourceResult = await Api.CreateNewSourceAsync(Data.enableinsyncforchannel);
            string addSourceToChannel = await Api.SetSourceForChannelAsync(1, Data.enableinsyncforchannel.Name);
            string setInSync = await Api.EnableInSyncAsync(1);


            CloseMedia(myPlaylist);
            CloseMedia(myLive);

            output.WriteLine("\nAdding source result: " + addSourceResult);
            output.WriteLine("\nAdding source to channel result: " + addSourceToChannel);
            output.WriteLine("\nSetting channel in sync result: " + setInSync);

            //Assert
            Assert.Equal("OK", setInSync);
        }

        [DirectTakeFact(new[] { "MEDIA_FILE" }, Media = true)]
        public async Task DisableInSyncForChannel()
        {
            //Arrange

            // Create mp://mplaylist source
            MLiveClass myLive = TrackMedia(new MLiveClass(), item => item.ObjectClose());
            MPlaylistClass myPlaylist = TrackMedia(new MPlaylistClass(), item => item.ObjectClose());

            myPlaylist.FileNameSet(Data.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("disableinsyncforchannel");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://disableinsyncforchannel", "");
            myLive.ObjectStart(null);

            //Act
            string addSourceResult = await Api.CreateNewSourceAsync(Data.disableinsyncforchannel);
            string addSourceToChannel = await Api.SetSourceForChannelAsync(1, Data.disableinsyncforchannel.Name);
            string setInSync = await Api.EnableInSyncAsync(1);
            string disableInSync = await Api.DisableInSyncAsync(1);


            CloseMedia(myPlaylist);
            CloseMedia(myLive);

            output.WriteLine("\nAdding source result: " + addSourceResult);
            output.WriteLine("\nAdding source to channel result: " + addSourceToChannel);
            output.WriteLine("\nSetting channel in sync result: " + setInSync);
            output.WriteLine("\nDisabling channel in sync result: " + setInSync);

            //Assert
            Assert.Equal("OK", disableInSync);
        }

        [DirectTakeFact(new[] { "MEDIA_FILE" }, Media = true)]
        public async Task StartRecordingForChannel()
        {
            //Arrange
                        bool isParametersCorrect = false;

            // Create mp://mplaylist source
            MLiveClass myLive = TrackMedia(new MLiveClass(), item => item.ObjectClose());
            MPlaylistClass myPlaylist = TrackMedia(new MPlaylistClass(), item => item.ObjectClose());

            myPlaylist.FileNameSet(Data.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("startrecordingforchannel");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://startrecordingforchannel", "");
            myLive.ObjectStart(null);

            //Act
            string addSourceResult = await Api.CreateNewSourceAsync(Data.startrecordingforchannel);
            string addSourceToChannel = await Api.SetSourceForChannelAsync(0, Data.startrecordingforchannel.Name);
            string addPreset = await Api.CreatePresetAsync(Data.my_preset);
            string addDest = await Api.CreateDestinationAsync(Data.destination);
            string addDestToChannel = await Api.SetDestToChannelAsync(0, Data.destination.Name);
            string startRec = await Api.StartRecordAsync(0);

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            await Task.Delay(10000);
            string stopRec = await Api.StopRecordAsync(0);

            await Task.Delay(3000);

            string pathToFile = Data.destination.Location + $"\\{Data.startrecordingforchannel.Name}-{Data.destination.Name}.asf";
            string editedPathToFile = Data.destination.Location + $"\\StartRecordingForChannel_{date}_{Data.destination.Name}.asf";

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

                await Task.Delay(5000);

                file.MoveTo(editedPathToFile);
            }


            CloseMedia(myPlaylist);
            CloseMedia(myLive);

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

        [DirectTakeFact(new[] { "MEDIA_FILE" }, Media = true)]
        public async Task PauseRecordingForChannel()
        {
            //Arrange
                        bool isParametersCorrect = false;

            // Create mp://mplaylist source
            MLiveClass myLive = TrackMedia(new MLiveClass(), item => item.ObjectClose());
            MPlaylistClass myPlaylist = TrackMedia(new MPlaylistClass(), item => item.ObjectClose());

            myPlaylist.FileNameSet(Data.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("pauserecordingforchannel");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://pauserecordingforchannel", "");
            myLive.ObjectStart(null);

            //Act
            string addSourceResult = await Api.CreateNewSourceAsync(Data.pauserecordingforchannel);
            string addSourceToChannel = await Api.SetSourceForChannelAsync(0, Data.pauserecordingforchannel.Name);
            string addPreset = await Api.CreatePresetAsync(Data.my_preset);
            string addDest = await Api.CreateDestinationAsync(Data.destination);
            string addDestToChannel = await Api.SetDestToChannelAsync(0, Data.destination.Name);
            string startRec = await Api.StartRecordAsync(0);

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            await Task.Delay(1000);
            string pause = await Api.PauseRecordAsync(0);
            await Task.Delay(1000);
            string stopRec = await Api.StopRecordAsync(0);

            await Task.Delay(3000);

            string pathToFile = Data.destination.Location + $"\\{Data.pauserecordingforchannel.Name}-{Data.destination.Name}.asf";
            string editedPathToFile = Data.destination.Location + $"\\PauseRecordingForChannel_{date}_{Data.destination.Name}.asf";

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

                await Task.Delay(5000);

                file.MoveTo(editedPathToFile);
            }


            CloseMedia(myPlaylist);
            CloseMedia(myLive);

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
            Assert.Equal("OK", pause);
        }


        [DirectTakeFact(new[] { "MEDIA_FILE" }, Media = true)]
        public async Task StopRecordingForChannel()
        {
            //Arrange
                        bool isParametersCorrect = false;

            // Create mp://mplaylist source
            MLiveClass myLive = TrackMedia(new MLiveClass(), item => item.ObjectClose());
            MPlaylistClass myPlaylist = TrackMedia(new MPlaylistClass(), item => item.ObjectClose());

            myPlaylist.FileNameSet(Data.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("stoprecordingforchannel");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://stoprecordingforchannel", "");
            myLive.ObjectStart(null);

            //Act
            string addSourceResult = await Api.CreateNewSourceAsync(Data.stoprecordingforchannel);
            string addSourceToChannel = await Api.SetSourceForChannelAsync(0, Data.stoprecordingforchannel.Name);
            string addPreset = await Api.CreatePresetAsync(Data.my_preset);
            string addDest = await Api.CreateDestinationAsync(Data.destination);
            string addDestToChannel = await Api.SetDestToChannelAsync(0, Data.destination.Name);
            string startRec = await Api.StartRecordAsync(0);

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            await Task.Delay(10000);
            string stopRec = await Api.StopRecordAsync(0);

            await Task.Delay(3000);

            string pathToFile = Data.destination.Location + $"\\{Data.stoprecordingforchannel.Name}-{Data.destination.Name}.asf";
            string editedPathToFile = Data.destination.Location + $"\\StopRecordingForChannel_{date}_{Data.destination.Name}.asf";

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

                await Task.Delay(5000);

                file.MoveTo(editedPathToFile);
            }


            CloseMedia(myPlaylist);
            CloseMedia(myLive);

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
            Assert.Equal("OK", stopRec);
        }

        [DirectTakeFact(new[] { "MEDIA_FILE" }, Media = true)]
        public async Task StartSynchronousRecording()
        {
            //Arrange

            bool isParametersCorrect = false;


            // Create mp://mplaylist source
            MLiveClass myLive = TrackMedia(new MLiveClass(), item => item.ObjectClose());
            MPlaylistClass myPlaylist = TrackMedia(new MPlaylistClass(), item => item.ObjectClose());

            myPlaylist.FileNameSet(Data.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("startsynchronousrecording");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://startsynchronousrecording", "");
            myLive.ObjectStart(null);

            //Act
            string addSourceResult = await Api.CreateNewSourceAsync(Data.startsynchronousrecording);
            string addSecondSource = await Api.CreateNewSourceAsync(Data.webcamSource);
            string addSourceToChannel = await Api.SetSourceForChannelAsync(0, Data.startsynchronousrecording.Name);
            string addSecondSourceToChannel = await Api.SetSourceForChannelAsync(1, Data.webcamSource.Name);
            string addPreset = await Api.CreatePresetAsync(Data.my_preset);
            string addDest = await Api.CreateDestinationAsync(Data.destination);
            string addDestToChannel = await Api.SetDestToChannelAsync(0, Data.destination.Name);
            string addDestToSecondChannel = await Api.SetDestToChannelAsync(1, Data.destination.Name);
            string enableInSyncFirstCh = await Api.EnableInSyncAsync(0);
            string enableInSyncSecondCh = await Api.EnableInSyncAsync(1);
            string startSyncRec = await Api.SyncRecStartAsync();

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            await Task.Delay(1000);
            string stopSyncRec = await Api.SyncRecStopAsync();
            string disableInSyncFirstCh = await Api.DisableInSyncAsync(0);
            string disableInSyncSecondCh = await Api.DisableInSyncAsync(1);

            await Task.Delay(3000);

            string pathToFirstFile = Data.destination.Location + $"\\{Data.startsynchronousrecording.Name}-{Data.destination.Name}.asf";
            string editedPathToFirstFile = Data.destination.Location + $"\\StartSynchronousRecording_{date}_{Data.destination.Name}.asf";
            string pathToSecondFile = Data.destination.Location + $"\\{Data.webcamSource.Name}-{Data.destination.Name}.asf";
            string editedPathToSecondFile = Data.destination.Location + $"\\StartSynchronousRecording_{date}_{Data.webcamSource.Name}_{Data.destination.Name}.asf";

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

                await Task.Delay(5000);

                firstFile.MoveTo(editedPathToFirstFile);
                secondFile.MoveTo(editedPathToSecondFile);
            }


            CloseMedia(myPlaylist);
            CloseMedia(myLive);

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
            Assert.Equal("OK", startSyncRec);
        }

        [DirectTakeFact(new[] { "MEDIA_FILE" }, Media = true)]
        public async Task PauseSynchronousRecording()
        {
            //Arrange

            bool isParametersCorrect = false;

            // Create mp://mplaylist source
            MLiveClass myLive = TrackMedia(new MLiveClass(), item => item.ObjectClose());
            MPlaylistClass myPlaylist = TrackMedia(new MPlaylistClass(), item => item.ObjectClose());

            myPlaylist.FileNameSet(Data.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("pausesynchronousrecording");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://pausesynchronousrecording", "");
            myLive.ObjectStart(null);

            //Act
            string addSourceResult = await Api.CreateNewSourceAsync(Data.pausesynchronousrecording);
            string addSecondSource = await Api.CreateNewSourceAsync(Data.webcamSource);
            string addSourceToChannel = await Api.SetSourceForChannelAsync(0, Data.pausesynchronousrecording.Name);
            string addSecondSourceToChannel = await Api.SetSourceForChannelAsync(1, Data.webcamSource.Name);
            string addPreset = await Api.CreatePresetAsync(Data.my_preset);
            string addDest = await Api.CreateDestinationAsync(Data.destination);
            string addDestToChannel = await Api.SetDestToChannelAsync(0, Data.destination.Name);
            string addDestToSecondChannel = await Api.SetDestToChannelAsync(1, Data.destination.Name);
            string enableInSyncFirstCh = await Api.EnableInSyncAsync(0);
            string enableInSyncSecondCh = await Api.EnableInSyncAsync(1);
            string startSyncRec = await Api.SyncRecStartAsync();

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            await Task.Delay(1000);
            string pause = await Api.SyncRecPauseAsync();
            await Task.Delay(1000);
            string stopSyncRec = await Api.SyncRecStopAsync();
            string disableInSyncFirstCh = await Api.DisableInSyncAsync(0);
            string disableInSyncSecondCh = await Api.DisableInSyncAsync(1);

            await Task.Delay(3000);

            string pathToFirstFile = Data.destination.Location + $"\\{Data.pausesynchronousrecording.Name}-{Data.destination.Name}.asf";
            string editedPathToFirstFile = Data.destination.Location + $"\\PauseSynchronousRecording_{date}_{Data.destination.Name}.asf";
            string pathToSecondFile = Data.destination.Location + $"\\{Data.webcamSource.Name}-{Data.destination.Name}.asf";
            string editedPathToSecondFile = Data.destination.Location + $"\\PauseSynchronousRecording_{date}_{Data.webcamSource.Name}_{Data.destination.Name}.asf";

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

                await Task.Delay(5000);

                firstFile.MoveTo(editedPathToFirstFile);
                secondFile.MoveTo(editedPathToSecondFile);
            }


            CloseMedia(myPlaylist);
            CloseMedia(myLive);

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
            Assert.Equal("OK", pause);
        }

        [DirectTakeFact(new[] { "MEDIA_FILE" }, Media = true)]
        public async Task StopSynchronousRecording()
        {
            //Arrange
                        bool isParametersCorrect = false;

            // Create mp://mplaylist source
            MLiveClass myLive = TrackMedia(new MLiveClass(), item => item.ObjectClose());
            MPlaylistClass myPlaylist = TrackMedia(new MPlaylistClass(), item => item.ObjectClose());

            myPlaylist.FileNameSet(Data.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("stopsynchronousrecording");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://stopsynchronousrecording", "");
            myLive.ObjectStart(null);

            //Act
            string addSourceResult = await Api.CreateNewSourceAsync(Data.stopsynchronousrecording);
            string addSecondSource = await Api.CreateNewSourceAsync(Data.webcamSource);
            string addSourceToChannel = await Api.SetSourceForChannelAsync(0, Data.stopsynchronousrecording.Name);
            string addSecondSourceToChannel = await Api.SetSourceForChannelAsync(1, Data.webcamSource.Name);
            string addPreset = await Api.CreatePresetAsync(Data.my_preset);
            string addDest = await Api.CreateDestinationAsync(Data.destination);
            string addDestToChannel = await Api.SetDestToChannelAsync(0, Data.destination.Name);
            string addDestToSecondChannel = await Api.SetDestToChannelAsync(1, Data.destination.Name);
            string enableInSyncFirstCh = await Api.EnableInSyncAsync(0);
            string enableInSyncSecondCh = await Api.EnableInSyncAsync(1);
            string startSyncRec = await Api.SyncRecStartAsync();

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            await Task.Delay(1000);
            string stopSyncRec = await Api.SyncRecStopAsync();
            string disableInSyncFirstCh = await Api.DisableInSyncAsync(0);
            string disableInSyncSecondCh = await Api.DisableInSyncAsync(1);

            await Task.Delay(3000);

            string pathToFirstFile = Data.destination.Location + $"\\{Data.stopsynchronousrecording.Name}-{Data.destination.Name}.asf";
            string editedPathToFirstFile = Data.destination.Location + $"\\StopSynchronousRecording_{date}_{Data.destination.Name}.asf";
            string pathToSecondFile = Data.destination.Location + $"\\{Data.webcamSource.Name}-{Data.destination.Name}.asf";
            string editedPathToSecondFile = Data.destination.Location + $"\\StopSynchronousRecording_{date}_{Data.webcamSource.Name}_{Data.destination.Name}.asf";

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

                await Task.Delay(5000);

                firstFile.MoveTo(editedPathToFirstFile);
                secondFile.MoveTo(editedPathToSecondFile);
            }


            CloseMedia(myPlaylist);
            CloseMedia(myLive);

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
            Assert.Equal("OK", stopSyncRec);
        }

        [DirectTakeFact(new[] { "MEDIA_FILE" }, Media = true)]
        public async Task GetChannels()
        {
            // Arrange

            // Create mp://mplaylist source
            MLiveClass myLive = TrackMedia(new MLiveClass(), item => item.ObjectClose());
            MPlaylistClass myPlaylist = TrackMedia(new MPlaylistClass(), item => item.ObjectClose());

            myPlaylist.FileNameSet(Data.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("getchannels");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://getchannels", "");
            myLive.ObjectStart(null);

            // Act
            string resultSourceAdding = await Api.CreateNewSourceAsync(Data.getchannels);
            string resultSource2Adding = await Api.CreateNewSourceAsync(Data.bmdSource);
            string resultPresetAdding = await Api.CreatePresetAsync(Data.mp4MjpegMp3lame);
            string resultAddingDest = await Api.CreateDestinationAsync(Data.destinationMp4MjpegMp3lame);
            string resultChannelSetting = await Api.SetSourceForChannelAsync(0, Data.getchannels.Name);
            string resultChannel2Setting = await Api.SetSourceForChannelAsync(1, Data.bmdSource.Name);
            string resultDestSetting = await Api.SetDestToChannelAsync(0, Data.destinationMp4MjpegMp3lame.Name);
            string resultGettingChannels = await Api.GetAllChannelsAsync();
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
                throw;
            }


            CloseMedia(myPlaylist);
            CloseMedia(myLive);

            //Assert
            Assert.True(isTypeEqual);
        }

        [DirectTakeFact(new[] { "MEDIA_FILE" }, Media = true)]
        public async Task GetChannel()
        {
            // Arrange

            // Create mp://mplaylist source
            MLiveClass myLive = TrackMedia(new MLiveClass(), item => item.ObjectClose());
            MPlaylistClass myPlaylist = TrackMedia(new MPlaylistClass(), item => item.ObjectClose());

            myPlaylist.FileNameSet(Data.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("getchannel");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://getchannel", "");
            myLive.ObjectStart(null);

            // Act
            string resultSourceAdding = await Api.CreateNewSourceAsync(Data.getchannel);
            string resultPresetAdding = await Api.CreatePresetAsync(Data.mp4MjpegMp3lame);
            string resultAddingDest = await Api.CreateDestinationAsync(Data.destinationMp4MjpegMp3lame);
            string resultChannelSetting = await Api.SetSourceForChannelAsync(0, Data.getchannel.Name);
            string resultDestSetting = await Api.SetDestToChannelAsync(0, Data.destinationMp4MjpegMp3lame.Name);
            string resultGettingChannel = await Api.GetChannelStatAsync(0);

            bool isEqual = false;

            try
            {
                ChannelRequest? channels = JsonSerializer.Deserialize<ChannelRequest>(resultGettingChannel);
                output.WriteLine($"\nResponse: " + resultGettingChannel);
                if (channels.SourceName == Data.getchannel.Name && channels.Destinations.Contains(Data.destinationMp4MjpegMp3lame.Name))
                {
                    isEqual = true;
                }
            }

            catch (Exception e)
            {
                output.WriteLine($"{e.Message} + getting channel: " + resultGettingChannel);
                Console.WriteLine("Get channel error: " + e);
                throw;
            }


            CloseMedia(myPlaylist);
            CloseMedia(myLive);

            //Assert
            Assert.True(isEqual);
        }
    }
}
