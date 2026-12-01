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

    public class Scenario7ScheduleAllChannelsRecording : RestTestBase
    {
        private readonly ITestOutputHelper output;

        public Scenario7ScheduleAllChannelsRecording(ITestOutputHelper output, DirectTakeStand stand) : base(stand, output)
        {
            this.output = output;
        }

        [DirectTakeFact(new[] { "BMD_RENDERER" }, Media = true)]
        public async Task scheduleRecording()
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
            //pRender.ObjectStart(mFile);
            await Task.Delay(2000);

            // Act
            string resultSourceAdding = await Api.CreateNewSourceAsync(Data.bmdSource);
            string resultPresetAdding = await Api.CreatePresetAsync(Data.mxfMpeg2PCM16);
            string resultAddingDest = await Api.CreateDestinationAsync(Data.destinationMxfMpeg2PCM16);
            string resultChannelSetting = await Api.SetSourceForChannelAsync(0, Data.bmdSource.Name);
            string resultDestSetting = await Api.SetDestToChannelAsync(0, Data.destinationMxfMpeg2PCM16.Name);
            string resultSetSchedule = await Api.SetScheduleParametersAsync(Data.scheduleAllChannels);

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            await Task.Delay(190000);

            string pathToFile = Data.destinationMxfMpeg2PCM16.Location + $"\\{Data.bmdSource.Name}-{Data.destinationMxfMpeg2PCM16.Name}.mxf";
            string editedPathToFile = Data.destinationMxfMpeg2PCM16.Location + $"\\Scenario7ScheduleAllChannelsRecording_{date}_{Data.bmdSource.Name}_{Data.destinationMxfMpeg2PCM16.Name}.mxf";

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

                await Task.Delay(5000);

                file.MoveTo(editedPathToFile);
            }


            CloseMedia(pRender);
            CloseMedia(mFile);

            output.WriteLine("\nSource adding result: " + resultSourceAdding);
            output.WriteLine("\nPreset adding result: " + resultPresetAdding);
            output.WriteLine("\nDestination adding result: " + resultAddingDest);
            output.WriteLine("\nExpected format: MXF. Actual format: " + format);
            output.WriteLine("\nExpected video codec: MPEG Video. Actual video codec: " + videoCodec);
            output.WriteLine("\nExpected audio codec: PCM. Actual audio codec: " + audioCodec);

            //Assert
            Assert.True(isParametersCorrect);

            await Task.Delay(3000);
        }
    }
}
