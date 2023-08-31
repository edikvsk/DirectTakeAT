using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XUnit.Project.Attributes;
using XUnit.Project.Attributes;
using Xunit;
using Xunit.Abstractions;
using MPLATFORMLib;
using System.Runtime.InteropServices;
using MediaInfoLib;

namespace DTRest.Tests
{
    [Collection("Sequential")]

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
            m_objFile.FilePlayStart();

            // Set NDI Renderer
            m_objRenderer.DeviceSet("renderer", "NDI Renderer", "");
            m_objRenderer.DeviceSet("renderer::line-out", Environment.NDIName, "");
            m_objRenderer.ObjectStart(m_objFile);

            Thread.Sleep(3000);

            // Act
            string result_source_adding = await RestApiMethods.CreateNDISource(Environment.ndiSource2);
            string result_preset_adding = await RestApiMethods.CreatePreset(Environment.mp4H265Aac); 
            string result_adding_dest = await RestApiMethods.CreateDestination(Environment.destinationMp4H265Aac); 
            string result_channel_setting = await RestApiMethods.SetSourceForChannel(0, Environment.ndiSource2.Name);
            string result_dest_setting = await RestApiMethods.SetDestToChannel(0, Environment.destinationMp4H265Aac.Name);
            string result_start_rec = await RestApiMethods.StartRecord(0);
            Thread.Sleep(10000);
            string result_stop_rec = await RestApiMethods.StopRecord(0);

            Thread.Sleep(2000);

            string format = "";
            
            MediaInfo mediaInfo = new MediaInfo();
            
            mediaInfo.Open(Environment.destinationMp4H265Aac.Location + 
                $"\\{Environment.ndiSource2.Name}-{Environment.destinationMp4H265Aac.Name}.mp4");
            format += mediaInfo.Get(StreamKind.General, 0, "Format");

            if (format == "MPEG-4")
            {
                isFormatCorrect = true;
            }

            output.WriteLine("Expected and actual formats are equal: " + format);

            await Utils.ClearAllEntities();

            //Assert
            Assert.True(isFormatCorrect);
        }
    }
}
