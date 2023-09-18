using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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

        [Fact]
        public async void scheduleRecording()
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
            string resultSourceAdding = await RestApiMethods.CreateNewSource(Environment.bmdSource);
            string resultPresetAdding = await RestApiMethods.CreatePreset(Environment.mxfMpeg2PCM16);
            string resultAddingDest = await RestApiMethods.CreateDestination(Environment.destinationMxfMpeg2PCM16);
            string resultChannelSetting = await RestApiMethods.SetSourceForChannel(0, Environment.bmdSource.Name);
            string resultDestSetting = await RestApiMethods.SetDestToChannel(0, Environment.destinationMxfMpeg2PCM16.Name);
            string resultSetSchedule = await RestApiMethods.SetScheduleParameters(Environment.scheduleAllChannels);

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            Thread.Sleep(190000);

            string pathToFile = Environment.destinationMxfMpeg2PCM16.Location + $"\\{Environment.bmdSource.Name}-{Environment.destinationMxfMpeg2PCM16.Name}.mxf";
            string editedPathToFile = Environment.destinationMxfMpeg2PCM16.Location + $"\\Scenario7ScheduleAllChannelsRecording_{date}_{Environment.bmdSource.Name}_{Environment.destinationMxfMpeg2PCM16.Name}.mxf";

            string format = "";
            string videoCodec = "";
            string audioCodec = "";

            FileInfo file = new FileInfo(pathToFile);
            if (file.Exists)
            {
                MediaInfo mediainfo = new MediaInfo();
                mediainfo.Open(pathToFile);

                format += mediainfo.Get(StreamKind.General, 0, "Format");
                videoCodec += mediainfo.Get(StreamKind.Video, 0, "Format");
                audioCodec += mediainfo.Get(StreamKind.Audio, 0, "Format");

                if (format == "MXF" & videoCodec == "MPEG Video" & audioCodec.Contains("PCM"))
                {
                    isParametersCorrect = true;
                }
                mediainfo.Close();

                Thread.Sleep(5000);

                file.MoveTo(editedPathToFile);
            }

            await Utils.ClearAllEntities();

            pRender.ObjectClose();
            mFile.ObjectClose();

            output.WriteLine("\nSource adding result: " + resultSourceAdding);
            output.WriteLine("\nPreset adding result: " + resultPresetAdding);
            output.WriteLine("\nDestination adding result: " + resultAddingDest);
            output.WriteLine("\nExpected format: MXF. Actual format: " + format);
            output.WriteLine("\nExpected video codec: MPEG Video. Actual video codec: " + videoCodec);
            output.WriteLine("\nExpected audio codec: PCM. Actual audio codec: " + audioCodec);

            //Assert
            Assert.True(isParametersCorrect);

            Thread.Sleep(3000);
        }
    }
}

