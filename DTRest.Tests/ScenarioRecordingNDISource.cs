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
            m_objRenderer.DeviceSet("renderer::line-out", "My_NDI_Stream", "");
            m_objRenderer.ObjectStart(m_objFile);

            Thread.Sleep(3000);

            // Act
            string result_source_adding = await RestApiMethods.CreateNDISource(Environment.ndi_source2);
            string result_preset_adding = await RestApiMethods.CreatePreset(Environment.mp4_nvidiah265_aac); // mp4_h265_aac
            string result_adding_dest = await RestApiMethods.CreateDestination(Environment.destination_mp4_nvidiah265_aac); // destination_mp4_h265_aac
            string result_channel_setting = await RestApiMethods.SetSourceForChannel(0, "ndi_source2");
            string result_dest_setting = await RestApiMethods.SetDestToChannel(0, "destination_mp4_nvidiah265_aac");
            string result_start_rec = await RestApiMethods.StartRecord(0);
            Thread.Sleep(10000);
            string result_stop_rec = await RestApiMethods.StopRecord(0);

            Thread.Sleep(2000);

            string format = "";
            MediaInfo mediaInfo = new MediaInfo();
            mediaInfo.Open(Environment.destination_mp4_nvidiah265_aac.Location + 
                $"\\{Environment.ndi_source2.Name}-{Environment.destination_mp4_nvidiah265_aac.Name}.mp4");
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
