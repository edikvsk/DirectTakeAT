using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using MPLATFORMLib;
using System.Runtime.InteropServices;
using MediaInfoLib;

namespace DTRest.Tests
{
    [Collection(DirectTakeCollection.Name)]

    public class ScenarioRecordingNDISource : RestTestBase
    {
        private readonly ITestOutputHelper output;

        public ScenarioRecordingNDISource(ITestOutputHelper output, DirectTakeStand stand) : base(stand, output)
        {
            this.output = output;
        }

        [DirectTakeFact(new[] { "MEDIA_FILE", "NDI_NAME" }, Media = true)]
        public async Task ndiSourceRecording()
        {
            // Arrange
                        bool isFormatCorrect = false;

            // Create NDI Renderer
            MRendererClass m_objRenderer = TrackMedia(new MRendererClass(), item => item.ObjectClose());
            MFileClass m_objFile = TrackMedia(new MFileClass(), item => item.ObjectClose());

            // Play file
            m_objFile.FileNameSet(Data.dirFileToPlay, "");
            m_objFile.FilePlayStart();

            // Set NDI Renderer
            m_objRenderer.DeviceSet("renderer", "NDI Renderer", "");
            m_objRenderer.DeviceSet("renderer::line-out", Data.NDIName, "");
            m_objRenderer.ObjectStart(m_objFile);

            await Task.Delay(3000);

            // Act
            string resultSourceAdding = await Api.CreateNDISourceAsync(Data.ndiSource2);
            string resultPresetAdding = await Api.CreatePresetAsync(Data.mp4MjpegMp3lame);
            string resultAddingDest = await Api.CreateDestinationAsync(Data.destinationMp4MjpegMp3lame);
            string resultChannelSetting = await Api.SetSourceForChannelAsync(0, Data.ndiSource2.Name);
            string resultDestSetting = await Api.SetDestToChannelAsync(0, Data.destinationMp4MjpegMp3lame.Name);
            string resultStartRec = await Api.StartRecordAsync(0);

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            await Task.Delay(10000);
            string resultStopRec = await Api.StopRecordAsync(0);

            await Task.Delay(2000);

            string pathToFile = Data.destinationMp4MjpegMp3lame.Location + $"\\{Data.ndiSource2.Name}-{Data.destinationMp4MjpegMp3lame.Name}.mp4";
            string editedPathToFile = Data.destinationMp4MjpegMp3lame.Location + $"\\ScenarioRecordingNDISource_{date}_{Data.ndiSource2.Name}_{Data.destinationMp4MjpegMp3lame.Name}.mp4";

            string format = "";
            //string codecId = "";
            //string videoCodec = "";
            //string audioCodec = "";

            FileInfo file = new FileInfo(pathToFile);
            if (file.Exists)
            {
                MediaInfo mediainfo = new MediaInfo();
                mediainfo.Open(pathToFile);

                format += mediainfo.Get(StreamKind.General, 0, "Format");
                //codecId += mediainfo.Get(StreamKind.Video, 0, "CodecID");
                //videoCodec += mediainfo.Get(StreamKind.Video, 0, "Format");
                //audioCodec += mediainfo.Get(StreamKind.Audio, 0, "Format");

                if (format == "MPEG-4")
                {
                    isFormatCorrect = true;
                    output.WriteLine("Expected and actual formats are equal: " + format);
                    //output.WriteLine("codecId: " + codecId);
                    //output.WriteLine("videoCodec: " + videoCodec);
                    //output.WriteLine("audioCodec: " + audioCodec);
                }
                mediainfo.Close();

                await Task.Delay(5000);

                file.MoveTo(editedPathToFile);
            }

            else { output.WriteLine("File doesn`t exist"); }


            CloseMedia(m_objRenderer);
            CloseMedia(m_objFile);

            //Assert
            Assert.True(isFormatCorrect);
        }
    }
}
