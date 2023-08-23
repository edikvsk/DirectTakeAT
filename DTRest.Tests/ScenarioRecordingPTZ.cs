using MPLATFORMLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit.Abstractions;
using XUnit.Project.Attributes;

namespace DTRest.Tests
{
    public class ScenarioRecordingPTZ
    {
        private readonly ITestOutputHelper output;

        public ScenarioRecordingPTZ(ITestOutputHelper output)
        {
            this.output = output;
        }

        [Fact, TestPriority(50)]
        public async void ptzSourceRecording()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);

            // Create NDI Renderer
            MRendererClass m_objRenderer = new MRendererClass();
            MFileClass m_objFile = new MFileClass();

            // Play file
            m_objFile.FileNameSet(Environment.dirFileToPlay, "");
            m_objFile.FilePlayStart();

            // Set NDI Renderer
            m_objRenderer.DeviceSet("renderer", "NDI Renderer", "");
            m_objRenderer.DeviceSet("renderer::line-out", "MFormats NDI", "");
            m_objRenderer.ObjectStart(m_objFile);

            Thread.Sleep(3000);

            // Act
            try
            {
                var time = DateTime.Now;
                string resultSourceAdding = await RestApiMethods.CreateNDISource(Environment.ndiSourcePTZ);
                string resultPresetAdding = await RestApiMethods.CreatePreset(Environment.mp4H265Aac);
                var editingDestNameTemplate = Environment.destinationMp4H265Aac;
                editingDestNameTemplate.NamingTemplate = $"\\{Environment.ndiSourcePTZ.Name}-{Environment.destinationMp4H265Aac.Name} " + time.ToFileTime().ToString();
                string resultAddingDest = await RestApiMethods.CreateDestination(Environment.destinationMp4H265Aac);
                string resultChannelSetting = await RestApiMethods.SetSourceForChannel(0, "ndi_source_ptz");
                string resultDestSetting = await RestApiMethods.SetDestToChannel(0, "destination_mp4_nvidiah265_aac");
                string resultStartRec = await RestApiMethods.StartRecord(0);
                Thread.Sleep(10000);
                string resultStopRec = await RestApiMethods.StopRecord(0);
                //Assert
                Assert.Equal("OK", resultStopRec);
            }
            catch (Exception ex)
            {
                output.WriteLine(ex.ToString());
            }
            await Utils.ClearAllEntities();
        }
    }
}

