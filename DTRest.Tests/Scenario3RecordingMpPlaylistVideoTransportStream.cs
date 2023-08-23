using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XUnit.Project.Attributes;
using Xunit;
using Xunit.Abstractions;
using MediaInfoLib;
using MPLATFORMLib;
using System.Reflection;
using System.Xml.Linq;


namespace DTRest.Tests
{
    public class Scenario3RecordingMpPlaylistVideoTransportStream
    {
        private readonly ITestOutputHelper output;

        public Scenario3RecordingMpPlaylistVideoTransportStream(ITestOutputHelper output)
        {
            this.output = output;
        }

        [Fact, TestPriority(3)]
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
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://mplaylist", "");
            myLive.ObjectStart(null);

            bool isParametersCorrect = false;
            // Act
            try
            {
                var time = DateTime.Now;
                string addSource = await RestApiMethods.CreateNewSource(Environment.mplink_source);
                string addPreset = await RestApiMethods.CreatePreset(Environment.my_preset);
                var editingDestNameTemplate = Environment.destination;
                editingDestNameTemplate.NamingTemplate = $"\\{Environment.mplink_source.Name}-{Environment.destination.Name} " + time.ToFileTime().ToString();
                string addDest = await RestApiMethods.CreateDestination(Environment.destination);
                string setSourceToChannel = await RestApiMethods.SetSourceForChannel(0, Environment.mplink_source.Name);
                string setDestToChannel = await RestApiMethods.SetDestToChannel(0, Environment.destination.Name);
                string startRec = await RestApiMethods.StartRecord(0);
                Thread.Sleep(10000);
                string stopRec = await RestApiMethods.StopRecord(0);

                Thread.Sleep(3000);

                MediaInfo mediainfo = new MediaInfo();
                mediainfo.Open(Environment.destination.Location + $"\\{Environment.mplink_source.Name}-{Environment.destination.Name} " + time.ToFileTime().ToString() + ".asf");

                string format = "";
                string videoCodec = "";
                string audioCodec = "";

                format += mediainfo.Get(StreamKind.General, 0, "Format");
                videoCodec += mediainfo.Get(StreamKind.Video, 0, "Format");
                audioCodec += mediainfo.Get(StreamKind.Audio, 0, "Format");


                if (format == "Windows Media" & videoCodec == "AVC" & audioCodec == "MPEG Audio")
                {
                    isParametersCorrect = true;
                }

                output.WriteLine("\nSource adding result: " + addSource);
                output.WriteLine("\nPreset adding result: " + addPreset);
                output.WriteLine("\nDestination adding result: " + addDest);
                output.WriteLine("\nSetting source to channel result: " + setSourceToChannel);
                output.WriteLine("\nSetting destination to channel result: " + setDestToChannel);
                output.WriteLine("\nStart of recording result: " + startRec);
                output.WriteLine("\nStop of recording result: " + stopRec);
                output.WriteLine("\nExpected Format: Windows Media. Actual Format: " + format);
                output.WriteLine("\nExpected video codec: AVC. Actual video codec: " + videoCodec);
                output.WriteLine("\nExpected audio codec: MPEG Audio. Actual video codec: " + audioCodec);

                mediainfo.Close();
            }

            catch (Exception ex)
            {
                output.WriteLine(ex.ToString());
            }

            await Utils.ClearAllEntities();

            //Assert
            Assert.True(isParametersCorrect);
            
        }
    }
}
