using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using MediaInfoLib;
using MPLATFORMLib;
using System.Reflection.PortableExecutable;

namespace DTRest.Tests
{
    [Collection(DirectTakeCollection.Name)]

    public class Scenario8ScheduleInSyncOnlyRecording : RestTestBase
    {
        private readonly ITestOutputHelper output;

        public Scenario8ScheduleInSyncOnlyRecording(ITestOutputHelper output, DirectTakeStand stand) : base(stand, output)
        {
            this.output = output;
        }

        [DirectTakeFact(new[] { "MEDIA_FILE", "BMD_RENDERER" }, Media = true)]
        public async Task scheduleInSyncOnlyRecording()
        {
            // Arrange
                        bool isParametersCorrect = false;

            // Create mp://mplaylist source
            MLiveClass myLive = TrackMedia(new MLiveClass(), item => item.ObjectClose());
            MPlaylistClass myPlaylist = TrackMedia(new MPlaylistClass(), item => item.ObjectClose());

            myPlaylist.FileNameSet(Data.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("scheduleinsynconlyrecording");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://scheduleinsynconlyrecording", "");
            myLive.ObjectStart(null);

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
            string resultSource1Adding = await Api.CreateNewSourceAsync(Data.bmdSource);
            string resultSource2Adding = await Api.CreateNewSourceAsync(Data.scheduleinsynconlyrecording);
            string resultPresetAdding = await Api.CreatePresetAsync(Data.mp4H265Aac);
            string resultAddingDest = await Api.CreateDestinationAsync(Data.destinationMp4H265Aac);
            string resultChannel1Setting = await Api.SetSourceForChannelAsync(0, Data.bmdSource.Name);
            string resultChannel2Setting = await Api.SetSourceForChannelAsync(1, Data.scheduleinsynconlyrecording.Name);
            string resultDest1Setting = await Api.SetDestToChannelAsync(0, Data.destinationMp4H265Aac.Name);
            string resultDest2Setting = await Api.SetDestToChannelAsync(1, Data.destinationMp4H265Aac.Name);
            string resultInsync1Setting = await Api.EnableInSyncAsync(0);
            string resultInsync2Setting = await Api.EnableInSyncAsync(1);
            string resultSetSchedule = await Api.SetScheduleParametersAsync(Data.scheduleInSyncOnly);

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            await Task.Delay(130000);

            string pathToFirstFile = Data.destinationMp4H265Aac.Location + $"\\{Data.bmdSource.Name}-{Data.destinationMp4H265Aac.Name}.mp4";
            string editedPathToFirstFile = Data.destinationMp4H265Aac.Location + $"\\Scenario8ScheduleSyncOnlyRecording_{date}_{Data.bmdSource.Name}_{Data.destinationMp4H265Aac.Name}.mp4";
            string pathToSecondFile = Data.destinationMp4H265Aac.Location + $"\\{Data.scheduleinsynconlyrecording.Name}-{Data.destinationMp4H265Aac.Name}.mp4";
            string editedPathToSecondFile = Data.destinationMp4H265Aac.Location + $"\\Scenario8ScheduleSyncOnlyRecording_{date}_{Data.destinationMp4H265Aac.Name}.mp4";

            string formatFirstFile = "";
            string videoCodecFirstFile = "";
            string audioCodecFirstFile = "";
            string formatSecondFile = "";
            string videoCodecSecondFile = "";
            string audioCodecSecondFile = "";

            FileInfo firstFile = new FileInfo(pathToFirstFile);
            FileInfo secondFile = new FileInfo(pathToSecondFile);

            if (firstFile.Exists && secondFile.Exists)
            {
                MediaInfo mediainfo1 = new MediaInfo();
                MediaInfo mediainfo2 = new MediaInfo();

                mediainfo1.Open(pathToFirstFile);

                formatFirstFile += mediainfo1.Get(StreamKind.General, 0, "Format");
                videoCodecFirstFile += mediainfo1.Get(StreamKind.Video, 0, "Format");
                audioCodecFirstFile += mediainfo1.Get(StreamKind.Audio, 0, "Format");

                mediainfo2.Open(pathToSecondFile);

                formatSecondFile += mediainfo2.Get(StreamKind.General, 0, "Format");
                videoCodecSecondFile += mediainfo2.Get(StreamKind.Video, 0, "Format");
                audioCodecSecondFile += mediainfo2.Get(StreamKind.Audio, 0, "Format");

                if (formatFirstFile == "MPEG-4" & videoCodecFirstFile == "HEVC" & audioCodecFirstFile.Contains("AAC") &
                    formatSecondFile == "MPEG-4" & videoCodecSecondFile == "HEVC" & audioCodecSecondFile.Contains("AAC"))
                {
                    isParametersCorrect = true;
                }

                mediainfo1.Close();
                mediainfo2.Close();

                await Task.Delay(5000);

                firstFile.MoveTo(editedPathToFirstFile);
                secondFile.MoveTo(editedPathToSecondFile);
            }


            CloseMedia(myPlaylist);
            CloseMedia(myLive);
            CloseMedia(pRender);
            CloseMedia(mFile);

            output.WriteLine("\nFirst source adding result: " + resultSource1Adding);
            output.WriteLine("\nSecond source adding result: " + resultChannel2Setting);
            output.WriteLine("\nPreset adding result: " + resultPresetAdding);
            output.WriteLine("\nDestination adding result: " + resultAddingDest);
            output.WriteLine("\nFirst channel setting result: " + resultChannel1Setting);
            output.WriteLine("\nSecond channel setting result: " + resultChannel2Setting);
            output.WriteLine("\nDestination to first channel setting result: " + resultDest1Setting);
            output.WriteLine("\nDestination to second channel setting result: " + resultDest2Setting);
            output.WriteLine("\nEnabling <in sync> flag to first channel result: " + resultInsync1Setting);
            output.WriteLine("\nEnabling <in sync> flag to second channel result: " + resultInsync2Setting);
            output.WriteLine("\nSchedule setting result: " + resultSetSchedule);
            output.WriteLine("\nExpected format of first file: MPEG-4. Actual format: " + formatFirstFile);
            output.WriteLine("\nExpected video codec of first file: HEVC. Actual video codec: " + videoCodecFirstFile);
            output.WriteLine("\nExpected audio codec of first file: AAC. Actual audio codec: " + audioCodecFirstFile);
            output.WriteLine("\nExpected format of second file: MPEG-4. Actual format: " + formatSecondFile);
            output.WriteLine("\nExpected video codec of second file: HEVC. Actual video codec: " + videoCodecSecondFile);
            output.WriteLine("\nExpected audio codec of second file: AAC. Actual audio codec: " + audioCodecSecondFile);

            //Assert
            Assert.True(isParametersCorrect);
        }
    }
}
