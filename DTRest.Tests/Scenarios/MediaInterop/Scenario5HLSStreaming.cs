using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using MPLATFORMLib;

namespace DTRest.Tests
{
    [Collection(DirectTakeCollection.Name)]

    public class Scenario5HLSStreaming : RestTestBase
    {
        private readonly ITestOutputHelper output;

        public Scenario5HLSStreaming(ITestOutputHelper output, DirectTakeStand stand) : base(stand, output)
        {
            this.output = output;
        }

        [DirectTakeFact(new[] { "MEDIA_FILE", "HLS_URL", "HLS_STREAM_KEY", "BMD_RENDERER" }, Media = true)]
        public async Task hlsStreaming()
        {
            // Arrange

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
            string resultSourceAdding = await Api.CreateNewSourceAsync(Data.bmdSource);
            string resultPresetAdding = await Api.CreatePresetAsync(Data.hlsHevcAtsc);
            string resultAddingDest = await Api.CreateDestinationAsync(Data.destHlsHevcAtsc);
            string resultChannelSetting = await Api.SetSourceForChannelAsync(0, Data.bmdSource.Name);
            string resultDestSetting = await Api.SetDestToChannelAsync(0, Data.destHlsHevcAtsc.Name);
            string resultStartRec = await Api.StartRecordAsync(0);
            await Task.Delay(60000);
            string resultStopRec = await Api.StopRecordAsync(0);


            CloseMedia(pRender);
            CloseMedia(mFile);

            output.WriteLine("\nSource adding result: " + resultSourceAdding);
            output.WriteLine("\nPreset adding result: " + resultPresetAdding);
            output.WriteLine("\nDestination adding result: " + resultAddingDest);

            //Assert
            Assert.Equal("OK", resultStopRec);

            await Task.Delay(3000);
        }
    }
}
