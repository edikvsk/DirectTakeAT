using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;
using Xunit.Abstractions;
using MediaInfoLib;
using MPLATFORMLib;
using System.Reflection.PortableExecutable;
using System.IO.MemoryMappedFiles;

namespace DTRest.Tests
{
    [Collection("Sequential")]

    public class ScenarioRecordingwithConversion
    {
        private readonly ITestOutputHelper output;

        public ScenarioRecordingwithConversion(ITestOutputHelper output)
        {
            this.output = output;
        }

        [Fact]
        public async void bmdRecConvDefault()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            bool isParametersCorrect = true;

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
            string resultSourceAdding = await RestApiMethods.CreateNewSource(Environment.bmdSource);
            string resultPresetAdding = await RestApiMethods.CreatePreset(Environment.mkvMpeg4Aac);
            string resultAddingDest = await RestApiMethods.CreateDestination(Environment.destMkvMpeg4Aac);
            string resultChannelSetting = await RestApiMethods.SetSourceForChannel(0, Environment.bmdSource.Name);
            string resultDestSetting = await RestApiMethods.SetDestToChannel(0, Environment.destMkvMpeg4Aac.Name);
            string resultSetConversion = await RestApiMethods.SetConversionSettings(Environment.conversionDefault);
            string resultStartRec = await RestApiMethods.StartRecord(0);

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            Thread.Sleep(10000);
            string resultStopRec = await RestApiMethods.StopRecord(0);

            Thread.Sleep(3000);

            string pathToFile = Environment.destMkvMpeg4Aac.Location + $"\\{Environment.bmdSource.Name}-{Environment.destMkvMpeg4Aac.Name}.mkv";
            string editedPathToFile = Environment.destMkvMpeg4Aac.Location + $"\\ScenarioRecordingwithConversion_bmdRecConvDefault_{date}_{Environment.bmdSource.Name}-{Environment.destMkvMpeg4Aac.Name}.mkv";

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

                Thread.Sleep(5000);

                file.MoveTo(editedPathToFile);
            }

            pRender.ObjectClose();
            mFile.ObjectClose();

            output.WriteLine("\nExpected height: 1080. Actual height: " + height);
            output.WriteLine("\nExpected width: 1920. Actual width: " + width);
            output.WriteLine("\nExpected frame rate: 60.000. Actual frame rate: " + frameRate);

            await Utils.ClearAllEntities();

            //Assert
            Assert.True(isParametersCorrect);
        }

        [Fact]
        public async void bmdRecConvField1First()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            bool isParametersCorrect = false;

            // Create mp://mplaylist source
            MLiveClass myLive = new MLiveClass();
            MPlaylistClass myPlaylist = new MPlaylistClass();

            myPlaylist.FileNameSet(Environment.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("bmdrecconvfield1first");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://bmdrecconvfield1first", "");
            myLive.ObjectStart(null);
           
            // Act

            string resultSourceAdding = await RestApiMethods.CreateNewSource(Environment.bmdrecconvfield1first);
            string resultPresetAdding = await RestApiMethods.CreatePreset(Environment.mp4Mpeg4Aac);
            string resultAddingDest = await RestApiMethods.CreateDestination(Environment.destMp4Mpeg4Aac);
            string resultChannelSetting = await RestApiMethods.SetSourceForChannel(0, Environment.bmdrecconvfield1first.Name);
            string resultDestSetting = await RestApiMethods.SetDestToChannel(0, Environment.destMp4Mpeg4Aac.Name);
            string resultSetConversion = await RestApiMethods.SetConversionSettings(Environment.conversionField1First);
            string resultStartRec = await RestApiMethods.StartRecord(0);

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            Thread.Sleep(10000);
            string resultStopRec = await RestApiMethods.StopRecord(0);

            Thread.Sleep(3000);

            string pathToFile = Environment.destMp4Mpeg4Aac.Location + $"\\{Environment.bmdrecconvfield1first.Name}-{Environment.destMp4Mpeg4Aac.Name}.mp4";
            string editedPathToFile = Environment.destMp4Mpeg4Aac.Location + $"\\ScenarioRecordingwithConversion_bmdRecConvFieldFirst_{date}_{Environment.destMp4Mpeg4Aac.Name}.mp4";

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

                Thread.Sleep(5000);

                file.MoveTo(editedPathToFile);
            }
            
            output.WriteLine("\nExpected Scan Type is Interlaced. Actual Scan Type: " + scanType);
            output.WriteLine("\nExpected Scan Order is Top Field First (TFF). Actual Scan Order: " + scanOrder);
            output.WriteLine("\nExpected height is 1080. Actual height: " + height);
            output.WriteLine("\nExpected width is 1920. Actual width: " + width);

            await Utils.ClearAllEntities();

            myLive.ObjectClose();
            myPlaylist.ObjectClose();
            
            //Assert
            Assert.True(isParametersCorrect); 
        }

        [Fact]
        public async void bmdRecConvField2First()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }

            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);

            // Create mp://mplaylist source
            MLiveClass myLive = new MLiveClass();
            MPlaylistClass myPlaylist = new MPlaylistClass();

            myPlaylist.FileNameSet(Environment.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("bmdrecconvfield2first");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://bmdrecconvfield2first", "");
            myLive.ObjectStart(null);

            // Act
            string resultSourceAdding = await RestApiMethods.CreateNewSource(Environment.bmdrecconvfield2first);
            string resultPresetAdding = await RestApiMethods.CreatePreset(Environment.mpegtsMpeg2Mp2); // aviMjpegOggVorbis
            string resultAddingDest = await RestApiMethods.CreateDestination(Environment.destMpegtsMpeg2Mp2); // destAviMjpegOggVorbis
            string resultChannelSetting = await RestApiMethods.SetSourceForChannel(0, Environment.bmdrecconvfield2first.Name); //bmdSource
            string resultDestSetting = await RestApiMethods.SetDestToChannel(0, Environment.destMpegtsMpeg2Mp2.Name); //destAviMjpegOggVorbis
            string resultSetConversion = await RestApiMethods.SetConversionSettings(Environment.conversionField2First);
            string resultStartRec = await RestApiMethods.StartRecord(0);


            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            Thread.Sleep(10000);
            string resultStopRec = await RestApiMethods.StopRecord(0);

            Thread.Sleep(3000);

            string pathToFile = Environment.destMpegtsMpeg2Mp2.Location + $"\\{Environment.bmdrecconvfield2first.Name}-{Environment.destMpegtsMpeg2Mp2.Name}.ts";
            string editedPathToFile = Environment.destMpegtsMpeg2Mp2.Location + $"\\ScenarioRecordingwithConversion_bmdRecConvField2First_{date}_{Environment.destMpegtsMpeg2Mp2.Name}.ts";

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

                Thread.Sleep(5000);

                file.MoveTo(editedPathToFile);
            }
                
            output.WriteLine("\nExpected Scan Type is Interlaced. Actual Scan Type: " + scanType);
            output.WriteLine("\nExpected Scan Order is Bottom Field First (BFF). Actual Scan Order: " + scanOrder);
            output.WriteLine("\nExpected height is 1080. Actual height: " + height);
            output.WriteLine("\nExpected width is 1920. Actual width: " + width);

            await Utils.ClearAllEntities();

            myLive.ObjectClose();
            myPlaylist.ObjectClose();

            //Assert
            Assert.True(isParametersCorrect);
        }

        [Fact]
        public async void bmdRecConvProgressive()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }

            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);

            // Create mp://mplaylist source
            MLiveClass myLive = new MLiveClass();
            MPlaylistClass myPlaylist = new MPlaylistClass();

            myPlaylist.FileNameSet(Environment.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("bmdrecconvprogressive");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://bmdrecconvprogressive", "");
            myLive.ObjectStart(null);

            // Act
            string resultSourceAdding = await RestApiMethods.CreateNewSource(Environment.bmdrecconvprogressive); // bmdSource
            string resultPresetAdding = await RestApiMethods.CreatePreset(Environment.mxfMpeg2PCM16);
            string resultAddingDest = await RestApiMethods.CreateDestination(Environment.destinationMxfMpeg2PCM16);
            string resultChannelSetting = await RestApiMethods.SetSourceForChannel(0, Environment.bmdrecconvprogressive.Name);
            string resultDestSetting = await RestApiMethods.SetDestToChannel(0, Environment.destinationMxfMpeg2PCM16.Name);
            string resultSetConversion = await RestApiMethods.SetConversionSettings(Environment.conversionProgressive);
            string resultStartRec = await RestApiMethods.StartRecord(0);

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            Thread.Sleep(10000);
            string resultStopRec = await RestApiMethods.StopRecord(0);

            Thread.Sleep(3000);

            string pathToFile = Environment.destinationMxfMpeg2PCM16.Location + $"\\{Environment.bmdrecconvprogressive.Name}-{Environment.destinationMxfMpeg2PCM16.Name}.mxf";
            string editedPathToFile = Environment.destinationMxfMpeg2PCM16.Location + $"\\ScenarioRecordingwithConversion_bmdRecConvProgressive_{date}_{Environment.destinationMxfMpeg2PCM16.Name}.mxf";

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

                Thread.Sleep(5000);

                file.MoveTo(editedPathToFile);
            }
               
            output.WriteLine("\nExpected Scan Type is Progressive. Actual Scan Type: " + scanType);
            output.WriteLine("\nExpected height is 720. Actual height: " + height);
            output.WriteLine("\nExpected width is 1280. Actual width: " + width);

            await Utils.ClearAllEntities();

            myLive.ObjectClose();
            myPlaylist.ObjectClose();

            //Assert
            Assert.True(isParametersCorrect);
        }

        [Fact]
        public async void bmdRecConvInverse()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);

            // Create mp://mplaylist source
            MLiveClass myLive = new MLiveClass();
            MPlaylistClass myPlaylist = new MPlaylistClass();

            myPlaylist.FileNameSet(Environment.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("bmdrecconvinverse");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://bmdrecconvinverse", "");
            myLive.ObjectStart(null);

            // Act
            string resultSourceAdding = await RestApiMethods.CreateNewSource(Environment.bmdrecconvinverse);
            string resultPresetAdding = await RestApiMethods.CreatePreset(Environment.aviWmvMp2);
            string resultAddingDest = await RestApiMethods.CreateDestination(Environment.destAviWmvMp2);
            string resultChannelSetting = await RestApiMethods.SetSourceForChannel(0, Environment.bmdrecconvinverse.Name);
            string resultDestSetting = await RestApiMethods.SetDestToChannel(0, Environment.destAviWmvMp2.Name);
            string resultSetConversion = await RestApiMethods.SetConversionSettings(Environment.conversionInverse);
            string resultStartRec = await RestApiMethods.StartRecord(0);

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            Thread.Sleep(10000);
            string resultStopRec = await RestApiMethods.StopRecord(0);

            Thread.Sleep(3000);

            string pathToFile = Environment.destAviWmvMp2.Location + $"\\{Environment.bmdrecconvinverse.Name}-{Environment.destAviWmvMp2.Name}.avi";
            string editedPathToFile = Environment.destAviWmvMp2.Location + $"\\ScenarioRecordingwithConversion_bmdRecConvInverse_{date}_{Environment.destAviWmvMp2.Name}.avi";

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

                Thread.Sleep(5000);

                file.MoveTo(editedPathToFile);
            }

            output.WriteLine("\nExpected Scan Type is Progressive. Actual Scan Type: " + scanType);
            output.WriteLine("\nExpected height is 1080. Actual height: " + height);
            output.WriteLine("\nExpected width is 1920. Actual width: " + width);

            await Utils.ClearAllEntities();

            myLive.ObjectClose();
            myPlaylist.ObjectClose();

            //Assert
            Assert.True(isParametersCorrect);
        }

        [Fact]
        public async void bmdRecConvOneField()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }

            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);

            // Create mp://mplaylist source
            MLiveClass myLive = new MLiveClass();
            MPlaylistClass myPlaylist = new MPlaylistClass();

            myPlaylist.FileNameSet(Environment.dirFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            vidProps.eVideoFormat = eMVideoFormat.eMVF_HD1080_30p;
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("bmdrecconvonefield");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://bmdrecconvonefield", "");
            myLive.ObjectStart(null);

            // Act
            string resultSourceAdding = await RestApiMethods.CreateNewSource(Environment.bmdrecconvonefield); 
            string resultPresetAdding = await RestApiMethods.CreatePreset(Environment.mpegpsMpeg2Ac3fixed); 
            string resultAddingDest = await RestApiMethods.CreateDestination(Environment.destMpegpsMpeg2Ac3fixed);
            string resultChannelSetting = await RestApiMethods.SetSourceForChannel(0, Environment.bmdrecconvonefield.Name);
            string resultDestSetting = await RestApiMethods.SetDestToChannel(0, Environment.destMpegpsMpeg2Ac3fixed.Name);
            string resultSetConversion = await RestApiMethods.SetConversionSettings(Environment.conversionOneField);
            string resultStartRec = await RestApiMethods.StartRecord(0);

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            Thread.Sleep(10000);
            string resultStopRec = await RestApiMethods.StopRecord(0);

            Thread.Sleep(3000);

            string pathToFile = Environment.destMpegpsMpeg2Ac3fixed.Location + $"\\{Environment.bmdrecconvonefield.Name}-{Environment.destMpegpsMpeg2Ac3fixed.Name}.mpg";
            string editedPathToFile = Environment.destMpegpsMpeg2Ac3fixed.Location + $"\\ScenarioRecordingwithConversion_bmdRecConvOneField_{date}_{Environment.destMpegpsMpeg2Ac3fixed.Name}.mpg";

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

                Thread.Sleep(5000);

                file.MoveTo(editedPathToFile);
            }

            output.WriteLine("\nExpected Scan Type is Progressive. Actual Scan Type: " + scanType);
            output.WriteLine("\nExpected height is 480. Actual height: " + height);
            output.WriteLine("\nExpected width is 720. Actual width: " + width);

            await Utils.ClearAllEntities();

            myLive.ObjectClose();
            myPlaylist.ObjectClose();

            //Assert
            Assert.True(isParametersCorrect);
        }

        [Fact]
        public async void bmdRecConvDeinterlaceF1()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);

            // Create mp://mplaylist source
            MLiveClass myLive = new MLiveClass();
            MPlaylistClass myPlaylist = new MPlaylistClass();

            myPlaylist.FileNameSet(Environment.dirInterlacedFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("bmdrecconvdeinterlacef1");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://bmdrecconvdeinterlacef1", "");
            myLive.ObjectStart(null);

            // Act
            string resultSourceAdding = await RestApiMethods.CreateNewSource(Environment.bmdrecconvdeinterlacef1);
            string resultPresetAdding = await RestApiMethods.CreatePreset(Environment.mkvNvencH264Aac);
            string resultAddingDest = await RestApiMethods.CreateDestination(Environment.destMkvNvencH264Aac);
            string resultChannelSetting = await RestApiMethods.SetSourceForChannel(0, Environment.bmdrecconvdeinterlacef1.Name);
            string resultDestSetting = await RestApiMethods.SetDestToChannel(0, Environment.destMkvNvencH264Aac.Name);
            string resultSetConversion = await RestApiMethods.SetConversionSettings(Environment.conversionDeinterlaceF1);
            string resultStartRec = await RestApiMethods.StartRecord(0);

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            Thread.Sleep(10000);
            string resultStopRec = await RestApiMethods.StopRecord(0);

            Thread.Sleep(3000);

            string pathToFile = Environment.destMkvNvencH264Aac.Location + $"\\{Environment.bmdrecconvdeinterlacef1.Name}-{Environment.destMkvNvencH264Aac.Name}.mkv";
            string editedPathToFile = Environment.destMkvNvencH264Aac.Location + $"\\ScenarioRecordingwithConversion_bmdRecConvDeinterlaceF1_{date}_{Environment.destMkvNvencH264Aac.Name}.mkv";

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

                Thread.Sleep(5000);

                file.MoveTo(editedPathToFile);
            }

            output.WriteLine("\nExpected Scan Type is Progressive. Actual Scan Type: " + scanType);
            output.WriteLine("\nExpected height is 720. Actual height: " + height);
            output.WriteLine("\nExpected width is 1280. Actual width: " + width);

            await Utils.ClearAllEntities();

            myLive.ObjectClose();
            myPlaylist.ObjectClose();

            //Assert
            Assert.True(isParametersCorrect); 
        
    }

        [Fact]
        public async void bmdRecConvDeinterlaceF2()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);

            // Create mp://mplaylist source
            MLiveClass myLive = new MLiveClass();
            MPlaylistClass myPlaylist = new MPlaylistClass();

            myPlaylist.FileNameSet(Environment.dirInterlacedFileToPlay, "");
            M_VID_PROPS vidProps = new M_VID_PROPS();
            myPlaylist.FormatVideoSet(eMFormatType.eMFT_Convert, ref vidProps);
            myPlaylist.ObjectNameSet("bmdrecconvdeinterlacef2");
            myPlaylist.FilePlayStart();

            myLive.DeviceSet("mplink", "mp://bmdrecconvdeinterlacef2", "");
            myLive.ObjectStart(null);

            // Act
            string resultSourceAdding = await RestApiMethods.CreateNewSource(Environment.bmdrecconvdeinterlacef2); 
            string resultPresetAdding = await RestApiMethods.CreatePreset(Environment.mkvQ264swAtsc);
            string resultAddingDest = await RestApiMethods.CreateDestination(Environment.destMkvQ264swAtsc);
            string resultChannelSetting = await RestApiMethods.SetSourceForChannel(0, Environment.bmdrecconvdeinterlacef2.Name); 
            string resultDestSetting = await RestApiMethods.SetDestToChannel(0, Environment.destMkvQ264swAtsc.Name);
            string resultSetConversion = await RestApiMethods.SetConversionSettings(Environment.conversionDeinterlaceF2);
            string resultStartRec = await RestApiMethods.StartRecord(0);

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            Thread.Sleep(10000);
            string resultStopRec = await RestApiMethods.StopRecord(0);

            Thread.Sleep(3000);

            string pathToFile = Environment.destMkvQ264swAtsc.Location + $"\\{Environment.bmdrecconvdeinterlacef2.Name}-{Environment.destMkvQ264swAtsc.Name}.mkv";
            string editedPathToFile = Environment.destMkvQ264swAtsc.Location + $"\\ScenarioRecordingwithConversion_bmdRecConvDeinterlaceF2_{date}_{Environment.destMkvQ264swAtsc.Name}.mkv";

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

                Thread.Sleep(5000);

                file.MoveTo(editedPathToFile);
            }

            output.WriteLine("\nExpected Scan Type is Progressive. Actual Scan Type: " + scanType);
            output.WriteLine("\nExpected height is 720. Actual height: " + height);
            output.WriteLine("\nExpected width is 1280. Actual width: " + width);

            await Utils.ClearAllEntities();

            myLive.ObjectClose();
            myPlaylist.ObjectClose();

            //Assert
            Assert.True(isParametersCorrect);
        }
    }
}
