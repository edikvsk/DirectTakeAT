using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XUnit.Project.Attributes;
using Xunit;
using Xunit.Abstractions;
using XUnit.Project.Attributes;
using MPLATFORMLib;
using MediaInfoLib;

namespace DTRest.Tests
{
    public class Scenario2RecordingBMDSource
    {
        private readonly ITestOutputHelper output;

        public Scenario2RecordingBMDSource(ITestOutputHelper output)
        {
            this.output = output;
        }

        [Fact, TestPriority(2)]
        public async void bmdSourceRecording()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            bool isParametersCorrect = false;

            // Play file
            MFileClass mFile = new MFileClass();
            mFile.FileNameSet(Environment.dirFileToPlay, "");
            Thread.Sleep(2000);
            mFile.FilePlayStart();
            mFile.PropsSet("loop", "true");
            // Create an instance of MRenderer object
            MRendererClass pRender = new MRendererClass();
            //Enumerate devices
            int devices = 0;

            pRender.DeviceGetCount(0, "renderer", out devices);

            List<string> renderersList = new List<string>();
            for (int i = 0; i < devices; i++)
            {
                string strName;
                string strXML;
                pRender.DeviceGetByIndex(0, "renderer", i, out strName, out strXML);
                renderersList.Add(strName);
            }

            pRender.DeviceSet("renderer", "DeckLink 8K Pro", "");
            // Set output line
            int nCount = 0;
            try
            {
                pRender.DeviceGetCount(0, "renderer::line-out", out nCount);

            }
            catch { }

            List<string> myLinesList = new List<string>();
            if (nCount > 0)
            {
                for (int i = 0; i < nCount; i++)
                {
                    string strName;
                    string strDesc;
                    pRender.DeviceGetByIndex(0, "renderer::line-out", i, out strName, out strDesc);
                    myLinesList.Add(strName);
                    Console.WriteLine(myLinesList);

                }
            }

            // Set the desired line
            pRender.DeviceSet("renderer::line-out", myLinesList[0], "");
            // Start output
            (pRender as IMObject).ObjectStart(mFile);
            //pRender.ObjectStart(mFile);
            Thread.Sleep(2000);

            // Act
            string result_source_adding = await RestApiMethods.CreateNewSource(Environment.bmd8kProSource);
            string result_preset_adding = await RestApiMethods.CreatePreset(Environment.mxfMpeg2PCM16);
            string result_adding_dest = await RestApiMethods.CreateDestination(Environment.destinationMxfMpeg2PCM16);
            string result_channel_setting = await RestApiMethods.SetSourceForChannel(0, "bmd8kProSource");
            string result_dest_setting = await RestApiMethods.SetDestToChannel(0, "destinationMxfMpeg2PCM16");
            string result_start_rec = await RestApiMethods.StartRecord(0);
            Thread.Sleep(10000);
            string result_stop_rec = await RestApiMethods.StopRecord(0);

            Thread.Sleep(3000);

            MediaInfo mediainfo = new MediaInfo();
            mediainfo.Open(Environment.destinationMxfMpeg2PCM16.Location + $"\\{Environment.bmd8kProSource.Name}-{Environment.destinationMxfMpeg2PCM16.Name}.mxf");

            string format = "";
            string videoCodec = "";
            string audioCodec = "";

            format += mediainfo.Get(StreamKind.General, 0, "Format");
            videoCodec += mediainfo.Get(StreamKind.Video, 0, "Format");
            audioCodec += mediainfo.Get(StreamKind.Audio, 0, "Format");

            if (format == "MXF" & videoCodec == "MPEG Video" & audioCodec == "PCM")
            {
                isParametersCorrect = true;
            }

            output.WriteLine("Expected format: MXF. Actual format: " + format);
            output.WriteLine("Expected video codec: MPEG Video. Actual video codec: " + videoCodec);
            output.WriteLine("Expected audio codec: PCM. Actual video codec: " + audioCodec);

            mediainfo.Close();

            await Utils.ClearAllEntities();

            //Assert
            Assert.True(isParametersCorrect);

        }
    }
}
