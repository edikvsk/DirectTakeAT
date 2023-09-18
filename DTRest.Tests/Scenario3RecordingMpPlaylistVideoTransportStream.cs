using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;
using MediaInfoLib;
using MPLATFORMLib;
using System.Reflection;
using System.Xml.Linq;


namespace DTRest.Tests
{
    [Collection("Sequential")]

    public class Scenario3RecordingMpPlaylistVideoTransportStream
    {
        private readonly ITestOutputHelper output;

        public Scenario3RecordingMpPlaylistVideoTransportStream(ITestOutputHelper output)
        {
            this.output = output;
        }

        [Fact]
        public async void mpSourceRecording()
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
            myPlaylist.ObjectNameSet("mpsourcerecording");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://mpsourcerecording", "");
            myLive.ObjectStart(null);

            bool isParametersCorrect = false;
            // Act
            try
            {
                string addSource = await RestApiMethods.CreateNewSource(Environment.mpsourcerecording);
                string addPreset = await RestApiMethods.CreatePreset(Environment.asfWmv2Atsc);
                string addDest = await RestApiMethods.CreateDestination(Environment.destinationAsfWmv2Atsc);
                string setSourceToChannel = await RestApiMethods.SetSourceForChannel(0, Environment.mpsourcerecording.Name);
                string setDestToChannel = await RestApiMethods.SetDestToChannel(0, Environment.destinationAsfWmv2Atsc.Name);
                string startRec = await RestApiMethods.StartRecord(0);

                DateTime dateTime = DateTime.Now;
                string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

                Thread.Sleep(10000);
                string stopRec = await RestApiMethods.StopRecord(0);

                Thread.Sleep(3000);

                string pathToFile = Environment.destinationAsfWmv2Atsc.Location + $"\\{Environment.mpsourcerecording.Name}-{Environment.destinationAsfWmv2Atsc.Name}.asf";
                string editedPathToFile = Environment.destinationAsfWmv2Atsc.Location + $"\\Scenario3RecordingMpPlaylistVideoTransportStream_{date}_{Environment.destinationAsfWmv2Atsc.Name}.asf";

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

                    Thread.Sleep(5000);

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
            }

            await Utils.ClearAllEntities();

            myPlaylist.ObjectClose();
            myLive.ObjectClose();

            //Assert
            Assert.True(isParametersCorrect);
            
        }
    }
}
