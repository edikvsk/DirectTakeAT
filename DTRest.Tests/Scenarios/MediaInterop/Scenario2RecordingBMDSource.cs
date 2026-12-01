using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using MPLATFORMLib;
using MediaInfoLib;

namespace DTRest.Tests
{
    [Collection(DirectTakeCollection.Name)]

    public class Scenario2RecordingBMDSource : RestTestBase
    {
        private readonly ITestOutputHelper output;

        public Scenario2RecordingBMDSource(ITestOutputHelper output, DirectTakeStand stand) : base(stand, output)
        {
            this.output = output;
        }

        [DirectTakeFact(new[] { "BMD_RENDERER" }, Media = true)]
        public async Task bmdSourceRecording()
        {
            // Arrange
                        bool isParametersCorrect = false;

            // Play file
            MFileClass mFile = TrackMedia(new MFileClass(), item => item.ObjectClose());
            mFile.FileNameSet(Data.dirFileToPlay, "");
            await Task.Delay(2000);
            mFile.FilePlayStart();
            mFile.PropsSet("loop", "true");
            // Create an instance of MRenderer object
            MRendererClass pRender = TrackMedia(new MRendererClass(), item => item.ObjectClose());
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

            pRender.DeviceSet("renderer", Data.bmd_renderer, "");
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

            await Task.Delay(2000);

            // Act
            string addSource = await Api.CreateNewSourceAsync(Data.bmdSource);
            string addPreset = await Api.CreatePresetAsync(Data.mxfMpeg2PCM16);
            string addDest = await Api.CreateDestinationAsync(Data.destinationMxfMpeg2PCM16);
            string setSourceToChannel = await Api.SetSourceForChannelAsync(0, Data.bmdSource.Name);
            string setDestToChannel = await Api.SetDestToChannelAsync(0, Data.destinationMxfMpeg2PCM16.Name);
            string startRec = await Api.StartRecordAsync(0);

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            await Task.Delay(10000);
            string stopRec = await Api.StopRecordAsync(0);

            await Task.Delay(3000);

            string pathToFile = Data.destinationMxfMpeg2PCM16.Location + $"\\{Data.bmdSource.Name}-{Data.destinationMxfMpeg2PCM16.Name}.mxf";
            string editedPathToFile = Data.destinationMxfMpeg2PCM16.Location + $"\\Scenario2RecordingBMDSource_{date}_{Data.bmdSource.Name}-{Data.destinationMxfMpeg2PCM16.Name}.mxf";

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

                if (format == "MXF" & videoCodec == "MPEG Video" & audioCodec == "PCM")
                {
                    isParametersCorrect = true;
                }
                mediainfo.Close();

                await Task.Delay(5000);

                file.MoveTo(editedPathToFile);

            }


            CloseMedia(pRender);
            CloseMedia(mFile);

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

            //Assert
            Assert.True(isParametersCorrect);

            await Task.Delay(2000);

        }
    }
}
