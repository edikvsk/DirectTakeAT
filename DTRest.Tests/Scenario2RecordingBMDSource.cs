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

            // Play file
            MFileClass mFile = new MFileClass();
            string pathToFile = @"C:\Users\qaServer\Videos\Captures\PXL.mp4";
            mFile.FileNameSet(pathToFile, "");
            Thread.Sleep(2000);
            mFile.FilePlayStart();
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
            //Specify the required device name
            /*int indexDevice = 0;
            
            for (int i = 0; i < renderersList.Count; i++)
            {
                if (renderersList[i].Contains("Decklink"))
                {
                    indexDevice = i;
                }
            }*/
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
            try
            {
                string result_source_adding = await RestApiMethods.CreateNewSource(Environment.bmd8kProSource);
                string result_preset_adding = await RestApiMethods.CreatePreset(Environment.mxfMpeg2PCM16);
                string result_adding_dest = await RestApiMethods.CreateDestination(Environment.destinationMxfMpeg2PCM16);
                string result_channel_setting = await RestApiMethods.SetSourceForChannel(1, "bmd8kProSource");
                string result_dest_setting = await RestApiMethods.SetDestToChannel(1, "destinationMxfMpeg2PCM16");
                string result_start_rec = await RestApiMethods.StartRecord(1);
                Thread.Sleep(10000);
                string result_stop_rec = await RestApiMethods.StopRecord(1);
                //Assert
                Assert.Equal("OK", result_stop_rec);
            }
            
            catch (Exception ex)
            {
                output.WriteLine(ex.ToString());
            }
            await Utils.ClearAllEntities();

        }
    }
}
