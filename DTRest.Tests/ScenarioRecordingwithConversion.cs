using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XUnit.Project.Attributes;
using Xunit;
using Xunit.Abstractions;
using MediaInfoLib;

namespace DTRest.Tests
{
    public class ScenarioRecordingwithConversion
    {
        private readonly ITestOutputHelper output;

        public ScenarioRecordingwithConversion(ITestOutputHelper output)
        {
            this.output = output;
        }

        [Fact, TestPriority(10)]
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

            // Act
            string resultSourceAdding = await RestApiMethods.CreateNewSource(Environment.mplink_source); // bmdSource
            string resultPresetAdding = await RestApiMethods.CreatePreset(Environment.mkvMpeg4Aac);
            string resultAddingDest = await RestApiMethods.CreateDestination(Environment.destMkvMpeg4Aac);
            string resultChannelSetting = await RestApiMethods.SetSourceForChannel(0, Environment.mplink_source.Name); //bmdSource
            string resultDestSetting = await RestApiMethods.SetDestToChannel(0, Environment.destMkvMpeg4Aac.Name);
            string resultSetConversion = await RestApiMethods.SetConversionSettings(Environment.conversionDefault);
            string resultStartRec = await RestApiMethods.StartRecord(0);

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            Thread.Sleep(10000);
            string resultStopRec = await RestApiMethods.StopRecord(0);

            Thread.Sleep(3000);

            string pathToFile = Environment.destMkvMpeg4Aac.Location + $"\\{Environment.mplink_source.Name}-{Environment.destMkvMpeg4Aac.Name}.mkv";
            string editedPathToFile = Environment.destMkvMpeg4Aac.Location + $"\\bmdRecConvDefault_{date}_{Environment.mplink_source.Name}_{Environment.destMkvMpeg4Aac.Name}.mkv";

            string height = "";
            string width = "";
            string frameRate = "";

            FileInfo file = new FileInfo(pathToFile);
            if (file.Exists)
            {
                MediaInfo mediainfo = new MediaInfo();
                mediainfo.Open(pathToFile);

                height += mediainfo.Get(StreamKind.Video, 0, "Height");
                width += mediainfo.Get(StreamKind.Video, 0, "Width");
                frameRate += mediainfo.Get(StreamKind.Video, 0, "FrameRate");

                if (height != "1080" | width != "1920" | frameRate != "60.000")
                {
                    isParametersCorrect = true;
                }
                mediainfo.Close();

                Thread.Sleep(2000);

                file.MoveTo(editedPathToFile);
            }

            output.WriteLine("\nExpected height: 1080. Actual height: " + height);
            output.WriteLine("\nExpected width: 1920. Actual width: " + width);
            output.WriteLine("\nExpected frame rate: 60.000. Actual frame rate: " + frameRate);
            
            await Utils.ClearAllEntities();

            //Assert
            Assert.True(isParametersCorrect);
        }

        [Fact, TestPriority(11)]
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

            // Act

            string resultSourceAdding = await RestApiMethods.CreateNewSource(Environment.mplink_source); // bmdSource
            string resultPresetAdding = await RestApiMethods.CreatePreset(Environment.mp4Mpeg4Aac);
            string resultAddingDest = await RestApiMethods.CreateDestination(Environment.destMp4Mpeg4Aac);
            string resultChannelSetting = await RestApiMethods.SetSourceForChannel(0, Environment.mplink_source.Name);
            string resultDestSetting = await RestApiMethods.SetDestToChannel(0, Environment.destMp4Mpeg4Aac.Name);
            string resultSetConversion = await RestApiMethods.SetConversionSettings(Environment.conversionField1First);
            string resultStartRec = await RestApiMethods.StartRecord(0);

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            Thread.Sleep(10000);
            string resultStopRec = await RestApiMethods.StopRecord(0);

            Thread.Sleep(3000);

            string pathToFile = Environment.destMp4Mpeg4Aac.Location + $"\\{Environment.mplink_source.Name}-{Environment.destMp4Mpeg4Aac.Name}.mp4";
            string editedPathToFile = Environment.destMp4Mpeg4Aac.Location + $"\\bmdRecConvField1First_{date}_{Environment.mplink_source.Name}_{Environment.destMp4Mpeg4Aac.Name}.mp4";

            string scanType = "";
            string scanOrder = "";
            string height = "";
            string width = "";

            FileInfo file = new FileInfo(pathToFile);
            if (file.Exists)
            {
                MediaInfo mediainfo = new MediaInfo();
                mediainfo.Open(pathToFile);

                scanType += mediainfo.Get(StreamKind.Video, 0, "ScanType");
                scanOrder += mediainfo.Get(StreamKind.Video, 0, "ScanOrder");
                height += mediainfo.Get(StreamKind.Video, 0, "Height");
                width += mediainfo.Get(StreamKind.Video, 0, "Width");

                if (scanType == "Interlaced" & scanOrder == "TFF" & height == "1080" & width == "1920")
                {
                    isParametersCorrect = true;
                }
                mediainfo.Close();

                Thread.Sleep(2000);

                file.MoveTo(editedPathToFile);
            }

            output.WriteLine("\nExpected Scan Type is Interlaced. Actual Scan Type: " + scanType);
            output.WriteLine("\nExpected Scan Order is Top Field First (TFF). Actual Scan Order: " + scanOrder);
            output.WriteLine("\nExpected height is 1080. Actual height: " + height);
            output.WriteLine("\nExpected width is 1920. Actual width: " + width);

            await Utils.ClearAllEntities();

            //Assert
            Assert.True(isParametersCorrect); 
        }

        [Fact, TestPriority(12)]
        public async void bmdRecConvField2First()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            bool isParametersCorrect = false;
            // Act
            string resultSourceAdding = await RestApiMethods.CreateNewSource(Environment.mplink_source); //bmdSource
            string resultPresetAdding = await RestApiMethods.CreatePreset(Environment.mpegtsMpeg2Mp2); // aviMjpegOggVorbis
            string resultAddingDest = await RestApiMethods.CreateDestination(Environment.destMpegtsMpeg2Mp2); // destAviMjpegOggVorbis
            string resultChannelSetting = await RestApiMethods.SetSourceForChannel(0, Environment.mplink_source.Name); //bmdSource
            string resultDestSetting = await RestApiMethods.SetDestToChannel(0, Environment.destMpegtsMpeg2Mp2.Name); //destAviMjpegOggVorbis
            string resultSetConversion = await RestApiMethods.SetConversionSettings(Environment.conversionField2First);
            string resultStartRec = await RestApiMethods.StartRecord(0);

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            Thread.Sleep(10000);
            string resultStopRec = await RestApiMethods.StopRecord(0);

            Thread.Sleep(3000);

            string pathToFile = Environment.destMpegtsMpeg2Mp2.Location + $"\\{Environment.mplink_source.Name}-{Environment.destMpegtsMpeg2Mp2.Name}.ts";
            string editedPathToFile = Environment.destMpegtsMpeg2Mp2.Location + $"\\bmdRecConvField2First_{date}_{Environment.mplink_source.Name}_{Environment.destMpegtsMpeg2Mp2.Name}.ts";

            string scanType = "";
            string scanOrder = "";
            string height = "";
            string width = "";

            FileInfo file = new FileInfo(pathToFile);
            if (file.Exists)
            {
                MediaInfo mediainfo = new MediaInfo();
                mediainfo.Open(pathToFile);

                scanType += mediainfo.Get(StreamKind.Video, 0, "ScanType");
                scanOrder += mediainfo.Get(StreamKind.Video, 0, "ScanOrder");
                height += mediainfo.Get(StreamKind.Video, 0, "Height");
                width += mediainfo.Get(StreamKind.Video, 0, "Width");

                if (scanType == "Interlaced" & scanOrder == "BFF" & height == "1080" & width == "1920")
                {
                    isParametersCorrect = true;
                }
                mediainfo.Close();

                Thread.Sleep(2000);

                file.MoveTo(editedPathToFile);
            }

            output.WriteLine("\nExpected Scan Type is Interlaced. Actual interlace: " + scanType);
            output.WriteLine("\nExpected Scan Order is Bottom Field First (BFF). Actual Scan Order: " + scanOrder);
            output.WriteLine("\nExpected height is 1080. Actual height: " + height);
            output.WriteLine("\nExpected width is 1920. Actual width: " + width);

            await Utils.ClearAllEntities();

            //Assert
            Assert.True(isParametersCorrect);
        }

        [Fact, TestPriority(13)]
        public async void bmdRecConvProgressive()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            bool isParametersCorrect = false;

            // Act
            string resultSourceAdding = await RestApiMethods.CreateNewSource(Environment.mplink_source); // bmdSource
            string resultPresetAdding = await RestApiMethods.CreatePreset(Environment.mxfMpeg2PCM16);
            string resultAddingDest = await RestApiMethods.CreateDestination(Environment.destinationMxfMpeg2PCM16);
            string resultChannelSetting = await RestApiMethods.SetSourceForChannel(0, Environment.mplink_source.Name);
            string resultDestSetting = await RestApiMethods.SetDestToChannel(0, Environment.destinationMxfMpeg2PCM16.Name);
            string resultSetConversion = await RestApiMethods.SetConversionSettings(Environment.conversionProgressive);
            string resultStartRec = await RestApiMethods.StartRecord(0);

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            Thread.Sleep(10000);
            string resultStopRec = await RestApiMethods.StopRecord(0);

            Thread.Sleep(3000);

            string pathToFile = Environment.destinationMxfMpeg2PCM16.Location + $"\\{Environment.mplink_source.Name}-{Environment.destinationMxfMpeg2PCM16.Name}.mxf";
            string editedPathToFile = Environment.destinationMxfMpeg2PCM16.Location + $"\\bmdRecConvProgressive_{date}_{Environment.mplink_source.Name}_{Environment.destinationMxfMpeg2PCM16.Name}.mxf";

            string scanType = "";
            string height = "";
            string width = "";

            FileInfo file = new FileInfo(pathToFile);
            if (file.Exists)
            {
                MediaInfo mediainfo = new MediaInfo();
                mediainfo.Open(pathToFile);

                scanType += mediainfo.Get(StreamKind.Video, 0, "ScanType");
                height += mediainfo.Get(StreamKind.Video, 0, "Height");
                width += mediainfo.Get(StreamKind.Video, 0, "Width");

                if (scanType == "Progressive" & height == "720" & width == "1280")
                {
                    isParametersCorrect = true;
                }
                mediainfo.Close();

                Thread.Sleep(2000);

                file.MoveTo(editedPathToFile);
            }

            output.WriteLine("\nExpected Scan Type is Progressive. Actual interlace: " + scanType);
            output.WriteLine("\nExpected height is 720. Actual height: " + height);
            output.WriteLine("\nExpected width is 1280. Actual width: " + width);

            await Utils.ClearAllEntities();

            //Assert
            Assert.True(isParametersCorrect);
        }

        [Fact, TestPriority(14)]
        public async void bmdRecConvInverse()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            bool isParametersCorrect = false;

            // Act
            string resultSourceAdding = await RestApiMethods.CreateNewSource(Environment.mplink_source); // bmdSource
            string resultPresetAdding = await RestApiMethods.CreatePreset(Environment.aviWmvMp2);
            string resultAddingDest = await RestApiMethods.CreateDestination(Environment.destAviWmvMp2);
            string resultChannelSetting = await RestApiMethods.SetSourceForChannel(0, Environment.mplink_source.Name);
            string resultDestSetting = await RestApiMethods.SetDestToChannel(0, Environment.destAviWmvMp2.Name);
            string resultSetConversion = await RestApiMethods.SetConversionSettings(Environment.conversionInverse);
            string resultStartRec = await RestApiMethods.StartRecord(0);

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            Thread.Sleep(10000);
            string resultStopRec = await RestApiMethods.StopRecord(0);

            Thread.Sleep(3000);

            string pathToFile = Environment.destAviWmvMp2.Location + $"\\{Environment.mplink_source.Name}-{Environment.destAviWmvMp2.Name}.avi";
            string editedPathToFile = Environment.destAviWmvMp2.Location + $"\\bmdRecConvInverse_{date}_{Environment.mplink_source.Name}_{Environment.destAviWmvMp2.Name}.avi";

            string scanType = "";
            string height = "";
            string width = "";

            FileInfo file = new FileInfo(pathToFile);
            if (file.Exists)
            {
                MediaInfo mediainfo = new MediaInfo();
                mediainfo.Open(pathToFile);

                scanType += mediainfo.Get(StreamKind.Video, 0, "ScanType");
                height += mediainfo.Get(StreamKind.Video, 0, "Height");
                width += mediainfo.Get(StreamKind.Video, 0, "Width");

                if (scanType == "Progressive" & height == "1080" & width == "1920")
                {
                    isParametersCorrect = true;
                }
                mediainfo.Close();

                Thread.Sleep(2000);

                file.MoveTo(editedPathToFile);
            }

            output.WriteLine("\nExpected Scan Type is Progressive. Actual Scan Type: " + scanType);
            output.WriteLine("\nExpected height is 1080. Actual height: " + height);
            output.WriteLine("\nExpected width is 1920. Actual width: " + width);

            await Utils.ClearAllEntities();

            //Assert
            Assert.True(isParametersCorrect);
        }

        [Fact, TestPriority(15)]
        public async void bmdRecConvOneField()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            bool isParametersCorrect = false;

            // Act
            string resultSourceAdding = await RestApiMethods.CreateNewSource(Environment.mplink_source); // bmdSource
            string resultPresetAdding = await RestApiMethods.CreatePreset(Environment.aviWmvMp2);
            string resultAddingDest = await RestApiMethods.CreateDestination(Environment.destAviWmvMp2);
            string resultChannelSetting = await RestApiMethods.SetSourceForChannel(0, Environment.mplink_source.Name); // bmdSource
            string resultDestSetting = await RestApiMethods.SetDestToChannel(0, Environment.destAviWmvMp2.Name);
            string resultSetConversion = await RestApiMethods.SetConversionSettings(Environment.conversionOneField);
            string resultStartRec = await RestApiMethods.StartRecord(0);

            DateTime dateTime = DateTime.Now;
            string date = dateTime.ToString("dd.MM.yyyy_HH.mm.ss");

            Thread.Sleep(10000);
            string resultStopRec = await RestApiMethods.StopRecord(0);

            Thread.Sleep(3000);

            string pathToFile = Environment.destAviWmvMp2.Location + $"\\{Environment.mplink_source.Name}-{Environment.destAviWmvMp2.Name}.avi";
            string editedPathToFile = Environment.destAviWmvMp2.Location + $"\\bmdRecConvOneField_{date}_{Environment.mplink_source.Name}_{Environment.destAviWmvMp2.Name}.avi";

            string scanType = "";
            string height = "";
            string width = "";

            FileInfo file = new FileInfo(pathToFile);
            if (file.Exists)
            {
                MediaInfo mediainfo = new MediaInfo();
                mediainfo.Open(pathToFile);

                scanType += mediainfo.Get(StreamKind.Video, 0, "ScanType");
                height += mediainfo.Get(StreamKind.Video, 0, "Height");
                width += mediainfo.Get(StreamKind.Video, 0, "Width");

                if (scanType == "Progressive" & height == "480" & width == "720")
                {
                    isParametersCorrect = true;
                }
                mediainfo.Close();

                Thread.Sleep(2000);

                file.MoveTo(editedPathToFile);
            }

            output.WriteLine("\nExpected Scan Type is Progressive. Actual Scan Type: " + scanType);
            output.WriteLine("\nExpected height is 480. Actual height: " + height);
            output.WriteLine("\nExpected width is 720. Actual width: " + width);

            await Utils.ClearAllEntities();

            //Assert
            Assert.True(isParametersCorrect);

        }

        [Fact, TestPriority(16)]
        public async void bmdRecConvDeinterlaceF1()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string resultSourceAdding = await RestApiMethods.CreateNewSource(Environment.bmdSource);
            string resultPresetAdding = await RestApiMethods.CreatePreset(Environment.mkvDvcproAac);
            string resultAddingDest = await RestApiMethods.CreateDestination(Environment.destMkvDvcproAac);
            string resultChannelSetting = await RestApiMethods.SetSourceForChannel(0, Environment.bmdSource.Name);
            string resultDestSetting = await RestApiMethods.SetDestToChannel(0, Environment.destMkvDvcproAac.Name);
            string resultSetConversion = await RestApiMethods.SetConversionSettings(Environment.conversionDeinterlaceF1);
            string resultStartRec = await RestApiMethods.StartRecord(0);
            Thread.Sleep(10000);
            string resultStopRec = await RestApiMethods.StopRecord(0);

            await Utils.ClearAllEntities();

            //Assert
            Assert.Equal("OK", resultStopRec);
        }

        [Fact, TestPriority(17)]
        public async void bmdRecConvDeinterlaceF2()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string resultSourceAdding = await RestApiMethods.CreateNewSource(Environment.bmdSource);
            string resultPresetAdding = await RestApiMethods.CreatePreset(Environment.mkvQuicksynch264Atsc);
            string resultAddingDest = await RestApiMethods.CreateDestination(Environment.destMkvQuicksynch264Atsc);
            string resultChannelSetting = await RestApiMethods.SetSourceForChannel(0, Environment.bmdSource.Name);
            string resultDestSetting = await RestApiMethods.SetDestToChannel(0, Environment.destMkvQuicksynch264Atsc.Name);
            string resultSetConversion = await RestApiMethods.SetConversionSettings(Environment.conversionDeinterlaceF2);
            string resultStartRec = await RestApiMethods.StartRecord(0);
            Thread.Sleep(10000);
            string resultStopRec = await RestApiMethods.StopRecord(0);

            await Utils.ClearAllEntities();

            //Assert
            Assert.Equal("OK", resultStopRec);
        }

    }
}
