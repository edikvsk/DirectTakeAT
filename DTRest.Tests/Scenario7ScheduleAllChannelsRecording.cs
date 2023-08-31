using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XUnit.Project.Attributes;
using Xunit;
using Xunit.Abstractions;
using MPLATFORMLib;
using MediaInfoLib;

namespace DTRest.Tests
{
    [Collection("Sequential")]

    public class Scenario7ScheduleAllChannelsRecording
    {
        private readonly ITestOutputHelper output;

        public Scenario7ScheduleAllChannelsRecording(ITestOutputHelper output)
        {
            this.output = output;
        }

        [Fact, TestPriority(7)]
        public async void scheduleRecording()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            bool isFormatCorrect = false;
            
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
            string result_source_adding = await RestApiMethods.CreateNewSource(Environment.bmdSource);
            string result_preset_adding = await RestApiMethods.CreatePreset(Environment.mxfMpeg2PCM16);
            string result_adding_dest = await RestApiMethods.CreateDestination(Environment.destinationMxfMpeg2PCM16);
            string result_channel_setting = await RestApiMethods.SetSourceForChannel(0, Environment.bmdSource.Name);
            string result_dest_setting = await RestApiMethods.SetDestToChannel(0, Environment.destinationMxfMpeg2PCM16.Name);
            string result_set_schedule = await RestApiMethods.SetScheduleParameters(Environment.scheduleAllChannels);

            Thread.Sleep(190000);

            string path = Environment.destinationMxfMpeg2PCM16.Location + $"\\{Environment.bmdSource.Name}-{Environment.destinationMxfMpeg2PCM16.Name}.mxf";
            
            FileInfo fileInfo = new FileInfo(path);

            string format = "";

            if (fileInfo.Exists)
            {
                MediaInfo mediainfo = new MediaInfo();
                mediainfo.Open(Environment.destinationMxfMpeg2PCM16.Location + $"\\{Environment.bmdSource.Name}-{Environment.destinationMxfMpeg2PCM16.Name}.mxf");

                format += mediainfo.Get(StreamKind.Video, 0, "CodecID");

                if (format == "MXF")
                {
                    isFormatCorrect = true;
                }
                mediainfo.Close();
            }
            else
            {
                output.WriteLine("File doesn`t exist!");
            }
            output.WriteLine("\nSource adding result: " + result_source_adding);
            output.WriteLine("\nPreset adding result: " + result_preset_adding);
            output.WriteLine("\nDestination adding result: " + result_adding_dest);
            output.WriteLine("\nExpected format: hev1. Actual format" + format);

            await Utils.ClearAllEntities();

            //Assert
            Assert.True(isFormatCorrect);
        }
    }
}

