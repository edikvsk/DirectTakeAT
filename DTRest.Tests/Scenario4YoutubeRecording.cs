using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XUnit.Project.Attributes;
using Xunit;
using Xunit.Abstractions;
using MPLATFORMLib;


namespace DTRest.Tests
{
    [Collection("Sequential")]

    public class Scenario4YoutubeRecording
    {
        private readonly ITestOutputHelper output;

        public Scenario4YoutubeRecording(ITestOutputHelper output)
        {
            this.output = output;
        }

        [Fact, TestPriority(4)]
        public async void youtubeSourceRecording()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            bool isStopOk = false;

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

            pRender.DeviceSet("renderer", Environment.bmd_renderer, "");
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
                string result_source_adding = await RestApiMethods.CreateNewSource(Environment.youtubeSource);
                Thread.Sleep(10000);
                string result_preset_adding = await RestApiMethods.CreatePreset(Environment.movRawvideoPcm32);
                string result_adding_dest = await RestApiMethods.CreateDestination(Environment.destMovRawvideoPcm32);
                string result_channel_setting = await RestApiMethods.SetSourceForChannel(0, Environment.youtubeSource.Name);
                string result_dest_setting = await RestApiMethods.SetDestToChannel(0, Environment.destMovRawvideoPcm32.Name);
                string result_start_rec = await RestApiMethods.StartRecord(0);
                Thread.Sleep(10000);
                string result_stop_rec = await RestApiMethods.StopRecord(0);

                if (result_source_adding == "OK" & result_preset_adding == "OK" & result_adding_dest == "OK" & result_channel_setting == "OK" & result_dest_setting == "OK" & result_start_rec == "OK" & result_stop_rec == "OK")
                {
                    isStopOk = true;
                }
                output.WriteLine("\nSource adding result: " + result_source_adding);
                output.WriteLine("\nPreset adding result: " + result_preset_adding);
                output.WriteLine("\nDestination adding result: " + result_adding_dest);
                
            }
            catch (Exception ex)
            {
                output.WriteLine(ex.ToString());
            }

            await Utils.ClearAllEntities();
            
            //Assert
            Assert.True(isStopOk); 
        }
    }
}
