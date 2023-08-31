using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XUnit.Project.Attributes;
using Xunit;
using Xunit.Abstractions;
using MPLATFORMLib;
using System.Runtime.InteropServices;
using MediaInfoLib;

namespace DTRest.Tests
{
    public class ScenarioRecordingNDISource
    {
        private readonly ITestOutputHelper output;

        public ScenarioRecordingNDISource(ITestOutputHelper output)
        {
            this.output = output;
        }

        [Fact, TestPriority(9)]
        public async void ndiSourceRecording()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            bool isFormatCorrect = false;

            // Create NDI Renderer
            MRendererClass m_objRenderer = new MRendererClass();
            MFileClass m_objFile = new MFileClass();

            // Play file
            m_objFile.FileNameSet(Environment.dirFileToPlay, "");

            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            m_objFile.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            m_objFile.FilePlayStart();

            // Set NDI Renderer
            m_objRenderer.DeviceSet("renderer", "NDI Renderer", "");
            m_objRenderer.DeviceSet("renderer::line-out", Environment.NDIName, "");
            m_objRenderer.ObjectStart(m_objFile);

            Thread.Sleep(10000);

            // Act
            string resultSourceAdding = await RestApiMethods.CreateNDISource(Environment.ndiSource2);
            string resultPresetAdding = await RestApiMethods.CreatePreset(Environment.mp4MjpegMp3lame);
            string resultAddingDest = await RestApiMethods.CreateDestination(Environment.destinationMp4MjpegMp3lame); 
            string resultChannelSetting = await RestApiMethods.SetSourceForChannel(0, Environment.ndiSource2.Name);
            string resultDestSetting = await RestApiMethods.SetDestToChannel(0, Environment.destinationMp4MjpegMp3lame.Name);
            string resultStartRec = await RestApiMethods.StartRecord(0);

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            Thread.Sleep(10000);
            string resultStopRec = await RestApiMethods.StopRecord(0);

            Thread.Sleep(2000);

            string pathToFile = Environment.destinationMp4MjpegMp3lame.Location + $"\\{Environment.ndiSource2.Name}-{Environment.destinationMp4MjpegMp3lame.Name}.mp4";
            string editedPathToFile = Environment.destinationMp4MjpegMp3lame.Location + $"\\ScenarioRecordingNDISource_{date}_{Environment.ndiSource2.Name}_{Environment.destinationMp4MjpegMp3lame.Name}.mp4";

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

                Thread.Sleep(2000);

                file.MoveTo(editedPathToFile);
            }
            
            else { output.WriteLine("File doesn`t exist"); }

            await Utils.ClearAllEntities();

            //Assert
            Assert.True(isFormatCorrect);
        }
    }
}
