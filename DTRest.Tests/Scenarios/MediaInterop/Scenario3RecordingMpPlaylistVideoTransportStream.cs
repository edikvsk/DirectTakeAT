using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using MediaInfoLib;
using MPLATFORMLib;
using System.Reflection;
using System.Xml.Linq;


namespace DTRest.Tests
{
    [Collection(DirectTakeCollection.Name)]

    public class Scenario3RecordingMpPlaylistVideoTransportStream : RestTestBase
    {
        private readonly ITestOutputHelper output;

        public Scenario3RecordingMpPlaylistVideoTransportStream(ITestOutputHelper output, DirectTakeStand stand) : base(stand, output)
        {
            this.output = output;
        }

        [DirectTakeFact(new[] { "MEDIA_FILE" }, Media = true)]
        public async Task mpSourceRecording()
        {
            // Arrange

            // Create mp://mplaylist source
            MLiveClass myLive = TrackMedia(new MLiveClass(), item => item.ObjectClose());
            MPlaylistClass myPlaylist = TrackMedia(new MPlaylistClass(), item => item.ObjectClose());

            myPlaylist.FileNameSet(Data.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("mpsourcerecording");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://mpsourcerecording", "");
            myLive.ObjectStart(null);

            bool isParametersCorrect = false;
            // Act
            try
            {
                string addSource = await Api.CreateNewSourceAsync(Data.mpsourcerecording);
                string addPreset = await Api.CreatePresetAsync(Data.asfWmv2Atsc);
                string addDest = await Api.CreateDestinationAsync(Data.destinationAsfWmv2Atsc);
                string setSourceToChannel = await Api.SetSourceForChannelAsync(0, Data.mpsourcerecording.Name);
                string setDestToChannel = await Api.SetDestToChannelAsync(0, Data.destinationAsfWmv2Atsc.Name);
                string startRec = await Api.StartRecordAsync(0);

                DateTime dateTime = DateTime.Now;
                string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

                await Task.Delay(10000);
                string stopRec = await Api.StopRecordAsync(0);

                await Task.Delay(3000);

                string pathToFile = Data.destinationAsfWmv2Atsc.Location + $"\\{Data.mpsourcerecording.Name}-{Data.destinationAsfWmv2Atsc.Name}.asf";
                string editedPathToFile = Data.destinationAsfWmv2Atsc.Location + $"\\Scenario3RecordingMpPlaylistVideoTransportStream_{date}_{Data.destinationAsfWmv2Atsc.Name}.asf";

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

                    if (format == "Windows Media" & videoCodec == "WMV2" & audioCodec == "AC-3")
                    {
                        isParametersCorrect = true;
                    }
                    mediainfo.Close();

                    await Task.Delay(5000);

                    file.MoveTo(editedPathToFile);
                }

                output.WriteLine("\nSource adding result: " + addSource);
                output.WriteLine("\nPreset adding result: " + addPreset);
                output.WriteLine("\nDestination adding result: " + addDest);
                output.WriteLine("\nSetting source to channel result: " + setSourceToChannel);
                output.WriteLine("\nSetting destination to channel result: " + setDestToChannel);
                output.WriteLine("\nStart of recording result: " + startRec);
                output.WriteLine("\nStop of recording result: " + stopRec);
                output.WriteLine("\nExpected Format: Windows Media. Actual Format: " + format);
                output.WriteLine("\nExpected video codec: WMV2. Actual video codec: " + videoCodec);
                output.WriteLine("\nExpected audio codec: AC-3. Actual video codec: " + audioCodec);
            }

            catch (Exception ex)
            {
                output.WriteLine(ex.ToString());
                throw;
            }


            CloseMedia(myPlaylist);
            CloseMedia(myLive);

            //Assert
            Assert.True(isParametersCorrect);

        }
    }
}
