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
            
            Thread.Sleep(2000);

            // Act
            string addSource = await RestApiMethods.CreateNewSource(Environment.bmdSource);
            string addPreset = await RestApiMethods.CreatePreset(Environment.mxfMpeg2PCM16);
            string addDest = await RestApiMethods.CreateDestination(Environment.destinationMxfMpeg2PCM16);
            string setSourceToChannel = await RestApiMethods.SetSourceForChannel(0, Environment.bmdSource.Name);
            string setDestToChannel = await RestApiMethods.SetDestToChannel(0, Environment.destinationMxfMpeg2PCM16.Name);
            string startRec = await RestApiMethods.StartRecord(0);

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            Thread.Sleep(10000);
            string stopRec = await RestApiMethods.StopRecord(0);

            Thread.Sleep(3000);

            string pathToFile = Environment.destinationMxfMpeg2PCM16.Location + $"\\{Environment.bmdSource.Name}-{Environment.destinationMxfMpeg2PCM16.Name}.mxf";
                string editedPathToFile = Environment.destinationMxfMpeg2PCM16.Location + $"\\Scenario2RecordingBMDSource_{date}_{Environment.bmdSource.Name}_{Environment.destinationMxfMpeg2PCM16.Name}.mp4";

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

                    Thread.Sleep(2000);

                    file.MoveTo(editedPathToFile);
                }

            output.WriteLine("\nAdding source result: " + addSource);
            output.WriteLine("\nAdding preset result: " + addPreset);
            output.WriteLine("\nAdding destination result: " + addDest);
            output.WriteLine("\nSetting source to channel result: " + setSourceToChannel);
            output.WriteLine("\nSetting destination to channel result: " + setDestToChannel);
            output.WriteLine("\nStart of recording result: " + startRec);
            output.WriteLine("\nStop of recording result: " + stopRec);
            output.WriteLine("\nExpected format: MXF. Actual format: " + format);
            output.WriteLine("\nExpected video codec: MPEG Video. Actual video codec: " + videoCodec);
            output.WriteLine("\nExpected audio codec: PCM. Actual video codec: " + audioCodec);

            await Utils.ClearAllEntities();

            //Assert
            Assert.True(isParametersCorrect);

        }
    }
}
