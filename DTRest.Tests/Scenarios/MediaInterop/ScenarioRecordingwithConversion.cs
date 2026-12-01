using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using MediaInfoLib;
using MPLATFORMLib;
using System.Reflection.PortableExecutable;
using System.IO.MemoryMappedFiles;

namespace DTRest.Tests
{
    [Collection(DirectTakeCollection.Name)]

    public class ScenarioRecordingwithConversion : RestTestBase
    {
        private readonly ITestOutputHelper output;

        public ScenarioRecordingwithConversion(ITestOutputHelper output, DirectTakeStand stand) : base(stand, output)
        {
            this.output = output;
        }

        [DirectTakeFact(new[] { "INTERLACED_FILE", "BMD_RENDERER" }, Media = true)]
        public async Task bmdRecConvDefault()
        {
            // Arrange
                        bool isParametersCorrect = true;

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
            string resultPresetAdding = await Api.CreatePresetAsync(Data.mkvMpeg4Aac);
            string resultAddingDest = await Api.CreateDestinationAsync(Data.destMkvMpeg4Aac);
            string resultChannelSetting = await Api.SetSourceForChannelAsync(0, Data.bmdSource.Name);
            string resultDestSetting = await Api.SetDestToChannelAsync(0, Data.destMkvMpeg4Aac.Name);
            string resultSetConversion = await Api.SetConversionSettingsAsync(Data.conversionDefault);
            string resultStartRec = await Api.StartRecordAsync(0);

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            await Task.Delay(10000);
            string resultStopRec = await Api.StopRecordAsync(0);

            await Task.Delay(3000);

            string pathToFile = Data.destMkvMpeg4Aac.Location + $"\\{Data.bmdSource.Name}-{Data.destMkvMpeg4Aac.Name}.mkv";
            string editedPathToFile = Data.destMkvMpeg4Aac.Location + $"\\ScenarioRecordingwithConversion_bmdRecConvDefault_{date}_{Data.bmdSource.Name}-{Data.destMkvMpeg4Aac.Name}.mkv";

            string height = "";
            string width = "";
            string frameRate = "";

            FileInfo file = new FileInfo(pathToFile);
            if (file.Exists)
            {
                MediaInfo mediaInfo = new MediaInfo();
                mediaInfo.Open(pathToFile);

                height += mediaInfo.Get(StreamKind.Video, 0, "Height");
                width += mediaInfo.Get(StreamKind.Video, 0, "Width");
                frameRate += mediaInfo.Get(StreamKind.Video, 0, "FrameRate");

                if (height != "1080" | width != "1920" | frameRate != "60.000")
                {
                    isParametersCorrect = false;

                }

                mediaInfo.Close();

                await Task.Delay(5000);

                file.MoveTo(editedPathToFile);
            }

            CloseMedia(pRender);
            CloseMedia(mFile);

            output.WriteLine("\nExpected height: 1080. Actual height: " + height);
            output.WriteLine("\nExpected width: 1920. Actual width: " + width);
            output.WriteLine("\nExpected frame rate: 60.000. Actual frame rate: " + frameRate);


            //Assert
            Assert.True(isParametersCorrect);
        }

        [DirectTakeFact(new[] { "INTERLACED_FILE", "BMD_RENDERER" }, Media = true)]
        public async Task bmdRecConvField1First()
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
            myPlaylist.ObjectNameSet("bmdrecconvfield1first");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://bmdrecconvfield1first", "");
            myLive.ObjectStart(null);

            // Act

            string resultSourceAdding = await Api.CreateNewSourceAsync(Data.bmdrecconvfield1first);
            string resultPresetAdding = await Api.CreatePresetAsync(Data.mp4Mpeg4Aac);
            string resultAddingDest = await Api.CreateDestinationAsync(Data.destMp4Mpeg4Aac);
            string resultChannelSetting = await Api.SetSourceForChannelAsync(0, Data.bmdrecconvfield1first.Name);
            string resultDestSetting = await Api.SetDestToChannelAsync(0, Data.destMp4Mpeg4Aac.Name);
            string resultSetConversion = await Api.SetConversionSettingsAsync(Data.conversionField1First);
            string resultStartRec = await Api.StartRecordAsync(0);

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            await Task.Delay(10000);
            string resultStopRec = await Api.StopRecordAsync(0);

            await Task.Delay(3000);

            string pathToFile = Data.destMp4Mpeg4Aac.Location + $"\\{Data.bmdrecconvfield1first.Name}-{Data.destMp4Mpeg4Aac.Name}.mp4";
            string editedPathToFile = Data.destMp4Mpeg4Aac.Location + $"\\ScenarioRecordingwithConversion_bmdRecConvFieldFirst_{date}_{Data.destMp4Mpeg4Aac.Name}.mp4";

            string scanType = "";
            string scanOrder = "";
            string height = "";
            string width = "";

            FileInfo file = new FileInfo(pathToFile);
            if (file.Exists)
            {
                MediaInfo mediaInfo = new MediaInfo();
                mediaInfo.Open(pathToFile);

                scanType += mediaInfo.Get(StreamKind.Video, 0, "ScanType");
                scanOrder += mediaInfo.Get(StreamKind.Video, 0, "ScanOrder");
                height += mediaInfo.Get(StreamKind.Video, 0, "Height");
                width += mediaInfo.Get(StreamKind.Video, 0, "Width");

                if (scanType == "Interlaced" & scanOrder == "TFF" & height == "1080" & width == "1920")
                {
                    isParametersCorrect = true;
                }
                mediaInfo.Close();

                await Task.Delay(5000);

                file.MoveTo(editedPathToFile);
            }

            output.WriteLine("\nExpected Scan Type is Interlaced. Actual Scan Type: " + scanType);
            output.WriteLine("\nExpected Scan Order is Top Field First (TFF). Actual Scan Order: " + scanOrder);
            output.WriteLine("\nExpected height is 1080. Actual height: " + height);
            output.WriteLine("\nExpected width is 1920. Actual width: " + width);


            CloseMedia(myLive);
            CloseMedia(myPlaylist);

            //Assert
            Assert.True(isParametersCorrect);
        }

        [DirectTakeFact(new[] { "INTERLACED_FILE", "BMD_RENDERER" }, Media = true)]
        public async Task bmdRecConvField2First()
        {
            // Arrange

            // Create mp://mplaylist source
            MLiveClass myLive = TrackMedia(new MLiveClass(), item => item.ObjectClose());
            MPlaylistClass myPlaylist = TrackMedia(new MPlaylistClass(), item => item.ObjectClose());

            myPlaylist.FileNameSet(Data.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("bmdrecconvfield2first");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://bmdrecconvfield2first", "");
            myLive.ObjectStart(null);

            // Act
            string resultSourceAdding = await Api.CreateNewSourceAsync(Data.bmdrecconvfield2first);
            string resultPresetAdding = await Api.CreatePresetAsync(Data.mpegtsMpeg2Mp2); // aviMjpegOggVorbis
            string resultAddingDest = await Api.CreateDestinationAsync(Data.destMpegtsMpeg2Mp2); // destAviMjpegOggVorbis
            string resultChannelSetting = await Api.SetSourceForChannelAsync(0, Data.bmdrecconvfield2first.Name); //bmdSource
            string resultDestSetting = await Api.SetDestToChannelAsync(0, Data.destMpegtsMpeg2Mp2.Name); //destAviMjpegOggVorbis
            string resultSetConversion = await Api.SetConversionSettingsAsync(Data.conversionField2First);
            string resultStartRec = await Api.StartRecordAsync(0);


            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            await Task.Delay(10000);
            string resultStopRec = await Api.StopRecordAsync(0);

            await Task.Delay(3000);

            string pathToFile = Data.destMpegtsMpeg2Mp2.Location + $"\\{Data.bmdrecconvfield2first.Name}-{Data.destMpegtsMpeg2Mp2.Name}.ts";
            string editedPathToFile = Data.destMpegtsMpeg2Mp2.Location + $"\\ScenarioRecordingwithConversion_bmdRecConvField2First_{date}_{Data.destMpegtsMpeg2Mp2.Name}.ts";

            string scanType = "";
            string scanOrder = "";
            string height = "";
            string width = "";

            bool isParametersCorrect = false;

            FileInfo file = new FileInfo(pathToFile);
            if (file.Exists)
            {
                MediaInfo mediaInfo = new MediaInfo();
                mediaInfo.Open(pathToFile);

                scanType += mediaInfo.Get(StreamKind.Video, 0, "ScanType");
                scanOrder += mediaInfo.Get(StreamKind.Video, 0, "ScanOrder");
                height += mediaInfo.Get(StreamKind.Video, 0, "Height");
                width += mediaInfo.Get(StreamKind.Video, 0, "Width");

                if (scanType == "Interlaced" & scanOrder == "BFF" & height == "1080" & width == "1920")
                {
                    isParametersCorrect = true;
                }

                mediaInfo.Close();

                await Task.Delay(5000);

                file.MoveTo(editedPathToFile);
            }

            output.WriteLine("\nExpected Scan Type is Interlaced. Actual Scan Type: " + scanType);
            output.WriteLine("\nExpected Scan Order is Bottom Field First (BFF). Actual Scan Order: " + scanOrder);
            output.WriteLine("\nExpected height is 1080. Actual height: " + height);
            output.WriteLine("\nExpected width is 1920. Actual width: " + width);


            CloseMedia(myLive);
            CloseMedia(myPlaylist);

            //Assert
            Assert.True(isParametersCorrect);
        }

        [DirectTakeFact(new[] { "INTERLACED_FILE", "BMD_RENDERER" }, Media = true)]
        public async Task bmdRecConvProgressive()
        {
            // Arrange

            // Create mp://mplaylist source
            MLiveClass myLive = TrackMedia(new MLiveClass(), item => item.ObjectClose());
            MPlaylistClass myPlaylist = TrackMedia(new MPlaylistClass(), item => item.ObjectClose());

            myPlaylist.FileNameSet(Data.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("bmdrecconvprogressive");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://bmdrecconvprogressive", "");
            myLive.ObjectStart(null);

            // Act
            string resultSourceAdding = await Api.CreateNewSourceAsync(Data.bmdrecconvprogressive); // bmdSource
            string resultPresetAdding = await Api.CreatePresetAsync(Data.mxfMpeg2PCM16);
            string resultAddingDest = await Api.CreateDestinationAsync(Data.destinationMxfMpeg2PCM16);
            string resultChannelSetting = await Api.SetSourceForChannelAsync(0, Data.bmdrecconvprogressive.Name);
            string resultDestSetting = await Api.SetDestToChannelAsync(0, Data.destinationMxfMpeg2PCM16.Name);
            string resultSetConversion = await Api.SetConversionSettingsAsync(Data.conversionProgressive);
            string resultStartRec = await Api.StartRecordAsync(0);

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            await Task.Delay(10000);
            string resultStopRec = await Api.StopRecordAsync(0);

            await Task.Delay(3000);

            string pathToFile = Data.destinationMxfMpeg2PCM16.Location + $"\\{Data.bmdrecconvprogressive.Name}-{Data.destinationMxfMpeg2PCM16.Name}.mxf";
            string editedPathToFile = Data.destinationMxfMpeg2PCM16.Location + $"\\ScenarioRecordingwithConversion_bmdRecConvProgressive_{date}_{Data.destinationMxfMpeg2PCM16.Name}.mxf";

            string scanType = "";
            string height = "";
            string width = "";

            bool isParametersCorrect = false;

            FileInfo file = new FileInfo(pathToFile);
            if (file.Exists)
            {
                MediaInfo mediaInfo = new MediaInfo();
                mediaInfo.Open(pathToFile);

                scanType += mediaInfo.Get(StreamKind.Video, 0, "ScanType");
                height += mediaInfo.Get(StreamKind.Video, 0, "Height");
                width += mediaInfo.Get(StreamKind.Video, 0, "Width");

                if (scanType == "Progressive" & height == "720" & width == "1280")
                {
                    isParametersCorrect = true;
                }
                mediaInfo.Close();

                await Task.Delay(5000);

                file.MoveTo(editedPathToFile);
            }

            output.WriteLine("\nExpected Scan Type is Progressive. Actual Scan Type: " + scanType);
            output.WriteLine("\nExpected height is 720. Actual height: " + height);
            output.WriteLine("\nExpected width is 1280. Actual width: " + width);


            CloseMedia(myLive);
            CloseMedia(myPlaylist);

            //Assert
            Assert.True(isParametersCorrect);
        }

        [DirectTakeFact(new[] { "INTERLACED_FILE", "BMD_RENDERER" }, Media = true)]
        public async Task bmdRecConvInverse()
        {
            // Arrange

            // Create mp://mplaylist source
            MLiveClass myLive = TrackMedia(new MLiveClass(), item => item.ObjectClose());
            MPlaylistClass myPlaylist = TrackMedia(new MPlaylistClass(), item => item.ObjectClose());

            myPlaylist.FileNameSet(Data.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("bmdrecconvinverse");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://bmdrecconvinverse", "");
            myLive.ObjectStart(null);

            // Act
            string resultSourceAdding = await Api.CreateNewSourceAsync(Data.bmdrecconvinverse);
            string resultPresetAdding = await Api.CreatePresetAsync(Data.aviWmvMp2);
            string resultAddingDest = await Api.CreateDestinationAsync(Data.destAviWmvMp2);
            string resultChannelSetting = await Api.SetSourceForChannelAsync(0, Data.bmdrecconvinverse.Name);
            string resultDestSetting = await Api.SetDestToChannelAsync(0, Data.destAviWmvMp2.Name);
            string resultSetConversion = await Api.SetConversionSettingsAsync(Data.conversionInverse);
            string resultStartRec = await Api.StartRecordAsync(0);

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            await Task.Delay(10000);
            string resultStopRec = await Api.StopRecordAsync(0);

            await Task.Delay(3000);

            string pathToFile = Data.destAviWmvMp2.Location + $"\\{Data.bmdrecconvinverse.Name}-{Data.destAviWmvMp2.Name}.avi";
            string editedPathToFile = Data.destAviWmvMp2.Location + $"\\ScenarioRecordingwithConversion_bmdRecConvInverse_{date}_{Data.destAviWmvMp2.Name}.avi";

            string scanType = "";
            string height = "";
            string width = "";

            bool isParametersCorrect = false;

            FileInfo file = new FileInfo(pathToFile);
            if (file.Exists)
            {
                MediaInfo mediaInfo = new MediaInfo();
                mediaInfo.Open(pathToFile);

                scanType += mediaInfo.Get(StreamKind.Video, 0, "ScanType");
                height += mediaInfo.Get(StreamKind.Video, 0, "Height");
                width += mediaInfo.Get(StreamKind.Video, 0, "Width");

                if (scanType == "Progressive" & height == "1080" & width == "1920")
                {
                    isParametersCorrect = true;
                }
                mediaInfo.Close();

                await Task.Delay(5000);

                file.MoveTo(editedPathToFile);
            }

            output.WriteLine("\nExpected Scan Type is Progressive. Actual Scan Type: " + scanType);
            output.WriteLine("\nExpected height is 1080. Actual height: " + height);
            output.WriteLine("\nExpected width is 1920. Actual width: " + width);


            CloseMedia(myLive);
            CloseMedia(myPlaylist);

            //Assert
            Assert.True(isParametersCorrect);
        }

        [DirectTakeFact(new[] { "INTERLACED_FILE", "BMD_RENDERER" }, Media = true)]
        public async Task bmdRecConvOneField()
        {
            // Arrange

            // Create mp://mplaylist source
            MLiveClass myLive = TrackMedia(new MLiveClass(), item => item.ObjectClose());
            MPlaylistClass myPlaylist = TrackMedia(new MPlaylistClass(), item => item.ObjectClose());

            myPlaylist.FileNameSet(Data.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("bmdrecconvonefield");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://bmdrecconvonefield", "");
            myLive.ObjectStart(null);

            // Act
            string resultSourceAdding = await Api.CreateNewSourceAsync(Data.bmdrecconvonefield);
            string resultPresetAdding = await Api.CreatePresetAsync(Data.mpegpsMpeg2Ac3fixed);
            string resultAddingDest = await Api.CreateDestinationAsync(Data.destMpegpsMpeg2Ac3fixed);
            string resultChannelSetting = await Api.SetSourceForChannelAsync(0, Data.bmdrecconvonefield.Name);
            string resultDestSetting = await Api.SetDestToChannelAsync(0, Data.destMpegpsMpeg2Ac3fixed.Name);
            string resultSetConversion = await Api.SetConversionSettingsAsync(Data.conversionOneField);
            string resultStartRec = await Api.StartRecordAsync(0);

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            await Task.Delay(10000);
            string resultStopRec = await Api.StopRecordAsync(0);

            await Task.Delay(3000);

            string pathToFile = Data.destMpegpsMpeg2Ac3fixed.Location + $"\\{Data.bmdrecconvonefield.Name}-{Data.destMpegpsMpeg2Ac3fixed.Name}.mpg";
            string editedPathToFile = Data.destMpegpsMpeg2Ac3fixed.Location + $"\\ScenarioRecordingwithConversion_bmdRecConvOneField_{date}_{Data.destMpegpsMpeg2Ac3fixed.Name}.mpg";

            string scanType = "";
            string height = "";
            string width = "";

            bool isParametersCorrect = false;

            FileInfo file = new FileInfo(pathToFile);
            if (file.Exists)
            {
                MediaInfo mediaInfo = new MediaInfo();
                mediaInfo.Open(pathToFile);

                scanType += mediaInfo.Get(StreamKind.Video, 0, "ScanType");
                height += mediaInfo.Get(StreamKind.Video, 0, "Height");
                width += mediaInfo.Get(StreamKind.Video, 0, "Width");

                if (scanType == "Progressive" & height == "480" & width == "720")
                {
                    isParametersCorrect = true;
                }

                mediaInfo.Close();

                await Task.Delay(5000);

                file.MoveTo(editedPathToFile);
            }

            output.WriteLine("\nExpected Scan Type is Progressive. Actual Scan Type: " + scanType);
            output.WriteLine("\nExpected height is 480. Actual height: " + height);
            output.WriteLine("\nExpected width is 720. Actual width: " + width);


            CloseMedia(myLive);
            CloseMedia(myPlaylist);

            //Assert
            Assert.True(isParametersCorrect);
        }

        [DirectTakeFact(new[] { "INTERLACED_FILE", "BMD_RENDERER" }, Media = true)]
        public async Task bmdRecConvDeinterlaceF1()
        {
            // Arrange

            // Create mp://mplaylist source
            MLiveClass myLive = TrackMedia(new MLiveClass(), item => item.ObjectClose());
            MPlaylistClass myPlaylist = TrackMedia(new MPlaylistClass(), item => item.ObjectClose());

            myPlaylist.FileNameSet(Data.dirInterlacedFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("bmdrecconvdeinterlacef1");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://bmdrecconvdeinterlacef1", "");
            myLive.ObjectStart(null);

            // Act
            string resultSourceAdding = await Api.CreateNewSourceAsync(Data.bmdrecconvdeinterlacef1);
            string resultPresetAdding = await Api.CreatePresetAsync(Data.mkvNvencH264Aac);
            string resultAddingDest = await Api.CreateDestinationAsync(Data.destMkvNvencH264Aac);
            string resultChannelSetting = await Api.SetSourceForChannelAsync(0, Data.bmdrecconvdeinterlacef1.Name);
            string resultDestSetting = await Api.SetDestToChannelAsync(0, Data.destMkvNvencH264Aac.Name);
            string resultSetConversion = await Api.SetConversionSettingsAsync(Data.conversionDeinterlaceF1);
            string resultStartRec = await Api.StartRecordAsync(0);

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            await Task.Delay(10000);
            string resultStopRec = await Api.StopRecordAsync(0);

            await Task.Delay(3000);

            string pathToFile = Data.destMkvNvencH264Aac.Location + $"\\{Data.bmdrecconvdeinterlacef1.Name}-{Data.destMkvNvencH264Aac.Name}.mkv";
            string editedPathToFile = Data.destMkvNvencH264Aac.Location + $"\\ScenarioRecordingwithConversion_bmdRecConvDeinterlaceF1_{date}_{Data.destMkvNvencH264Aac.Name}.mkv";

            string scanType = "";
            string height = "";
            string width = "";

            bool isParametersCorrect = false;

            FileInfo file = new FileInfo(pathToFile);
            if (file.Exists)
            {
                MediaInfo mediaInfo = new MediaInfo();
                mediaInfo.Open(pathToFile);

                scanType += mediaInfo.Get(StreamKind.Video, 0, "ScanType");
                height += mediaInfo.Get(StreamKind.Video, 0, "Height");
                width += mediaInfo.Get(StreamKind.Video, 0, "Width");

                if (scanType == "Progressive" & height == "720" & width == "1280")
                {
                    isParametersCorrect = true;
                }

                mediaInfo.Close();

                await Task.Delay(5000);

                file.MoveTo(editedPathToFile);
            }

            output.WriteLine("\nExpected Scan Type is Progressive. Actual Scan Type: " + scanType);
            output.WriteLine("\nExpected height is 720. Actual height: " + height);
            output.WriteLine("\nExpected width is 1280. Actual width: " + width);


            CloseMedia(myLive);
            CloseMedia(myPlaylist);

            //Assert
            Assert.True(isParametersCorrect);

    }

        [DirectTakeFact(new[] { "INTERLACED_FILE", "BMD_RENDERER" }, Media = true)]
        public async Task bmdRecConvDeinterlaceF2()
        {
            // Arrange

            // Create mp://mplaylist source
            MLiveClass myLive = TrackMedia(new MLiveClass(), item => item.ObjectClose());
            MPlaylistClass myPlaylist = TrackMedia(new MPlaylistClass(), item => item.ObjectClose());

            myPlaylist.FileNameSet(Data.dirInterlacedFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("bmdrecconvdeinterlacef2");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://bmdrecconvdeinterlacef2", "");
            myLive.ObjectStart(null);

            // Act
            string resultSourceAdding = await Api.CreateNewSourceAsync(Data.bmdrecconvdeinterlacef2);
            string resultPresetAdding = await Api.CreatePresetAsync(Data.mkvQ264swAtsc);
            string resultAddingDest = await Api.CreateDestinationAsync(Data.destMkvQ264swAtsc);
            string resultChannelSetting = await Api.SetSourceForChannelAsync(0, Data.bmdrecconvdeinterlacef2.Name);
            string resultDestSetting = await Api.SetDestToChannelAsync(0, Data.destMkvQ264swAtsc.Name);
            string resultSetConversion = await Api.SetConversionSettingsAsync(Data.conversionDeinterlaceF2);
            string resultStartRec = await Api.StartRecordAsync(0);

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            await Task.Delay(10000);
            string resultStopRec = await Api.StopRecordAsync(0);

            await Task.Delay(3000);

            string pathToFile = Data.destMkvQ264swAtsc.Location + $"\\{Data.bmdrecconvdeinterlacef2.Name}-{Data.destMkvQ264swAtsc.Name}.mkv";
            string editedPathToFile = Data.destMkvQ264swAtsc.Location + $"\\ScenarioRecordingwithConversion_bmdRecConvDeinterlaceF2_{date}_{Data.destMkvQ264swAtsc.Name}.mkv";

            string scanType = "";
            string height = "";
            string width = "";

            bool isParametersCorrect = false;

            FileInfo file = new FileInfo(pathToFile);
            if (file.Exists)
            {
                MediaInfo mediaInfo = new MediaInfo();
                mediaInfo.Open(pathToFile);

                scanType += mediaInfo.Get(StreamKind.Video, 0, "ScanType");
                height += mediaInfo.Get(StreamKind.Video, 0, "Height");
                width += mediaInfo.Get(StreamKind.Video, 0, "Width");

                if (scanType == "Progressive" & height == "720" & width == "1280")
                {
                    isParametersCorrect = true;
                }

                mediaInfo.Close();

                await Task.Delay(5000);

                file.MoveTo(editedPathToFile);
            }

            output.WriteLine("\nExpected Scan Type is Progressive. Actual Scan Type: " + scanType);
            output.WriteLine("\nExpected height is 720. Actual height: " + height);
            output.WriteLine("\nExpected width is 1280. Actual width: " + width);


            CloseMedia(myLive);
            CloseMedia(myPlaylist);

            //Assert
            Assert.True(isParametersCorrect);
        }
    }
}
