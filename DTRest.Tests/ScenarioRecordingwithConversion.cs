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
            try
            {
                string result_source_adding = await RestApiMethods.CreateNewSource(Environment.mplink_source); // bmd8kProSource
                string result_preset_adding = await RestApiMethods.CreatePreset(Environment.mkvMpeg4Aac);
                string result_adding_dest = await RestApiMethods.CreateDestination(Environment.destMkvMpeg4Aac);
                string result_channel_setting = await RestApiMethods.SetSourceForChannel(0, Environment.mplink_source.Name); //bmd8kProSource
                string result_dest_setting = await RestApiMethods.SetDestToChannel(0, Environment.destMkvMpeg4Aac.Name);
                string result_set_conversion = await RestApiMethods.SetConversionSettings(Environment.conversionDefault);
                string result_start_rec = await RestApiMethods.StartRecord(0);
                Thread.Sleep(10000);
                string result_stop_rec = await RestApiMethods.StopRecord(0);

                Thread.Sleep(3000);

                MediaInfo mediaInfo = new MediaInfo();
                mediaInfo.Open(Environment.destMkvMpeg4Aac.Location + $"\\{Environment.mplink_source.Name}-{Environment.destMkvMpeg4Aac.Name}.mkv");
                string height = "";
                string width = "";
                string frameRate = "";

                height += mediaInfo.Get(StreamKind.Video, 0, "Height");
                width += mediaInfo.Get(StreamKind.Video, 0, "Width");
                frameRate += mediaInfo.Get(StreamKind.Video, 0, "FrameRate");

                if (height != "1080" | width != "1920" | frameRate != "60.000")
                {
                    isParametersCorrect = false;

                }
                output.WriteLine("Height: " + height);
                output.WriteLine("Width: " + width);
                output.WriteLine("Frame rate: " + frameRate);
            }
            catch (Exception ex)
            {
                output.WriteLine(ex.ToString());
            }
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
            // Act
            try
            {
                string result_source_adding = await RestApiMethods.CreateNewSource(Environment.bmd8kProSource);
                string result_preset_adding = await RestApiMethods.CreatePreset(Environment.aviMpeg1Atsc52a);
                string result_adding_dest = await RestApiMethods.CreateDestination(Environment.destAviMpeg1Atsc52a);
                string result_channel_setting = await RestApiMethods.SetSourceForChannel(0, "bmd8kProSource");
                string result_dest_setting = await RestApiMethods.SetDestToChannel(0, "destAviMpeg1Atsc52a");
                string result_set_conversion = await RestApiMethods.SetConversionSettings(Environment.conversionField1First);
                string result_start_rec = await RestApiMethods.StartRecord(0);
                Thread.Sleep(10000);
                string result_stop_rec = await RestApiMethods.StopRecord(0);
                //Assert
                Assert.Equal("OK", result_stop_rec);
                
            }
            catch (Exception ex) { output.WriteLine(ex.ToString()); }
            await Utils.ClearAllEntities();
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
            // Act
            try
            {
                string result_source_adding = await RestApiMethods.CreateNewSource(Environment.bmd8kProSource);
                string result_preset_adding = await RestApiMethods.CreatePreset(Environment.aviMjpegOggVorbis);
                string result_adding_dest = await RestApiMethods.CreateDestination(Environment.destAviMjpegOggVorbis);
                string result_channel_setting = await RestApiMethods.SetSourceForChannel(0, "bmd8kProSource");
                string result_dest_setting = await RestApiMethods.SetDestToChannel(0, "destAviMjpegOggVorbis");
                string result_set_conversion = await RestApiMethods.SetConversionSettings(Environment.conversionField2First);
                string result_start_rec = await RestApiMethods.StartRecord(0);
                Thread.Sleep(10000);
                string result_stop_rec = await RestApiMethods.StopRecord(0);
                //Assert
                Assert.Equal("OK", result_stop_rec);
            }
            catch (Exception ex) { output.WriteLine(ex.ToString()); }
            await Utils.ClearAllEntities();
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
            // Act
            try
            {
                string result_source_adding = await RestApiMethods.CreateNewSource(Environment.bmd8kProSource);
                string result_preset_adding = await RestApiMethods.CreatePreset(Environment.mxfMpeg2PCM16);
                string result_adding_dest = await RestApiMethods.CreateDestination(Environment.destinationMxfMpeg2PCM16);
                string result_channel_setting = await RestApiMethods.SetSourceForChannel(0, "bmd8kProSource");
                string result_dest_setting = await RestApiMethods.SetDestToChannel(0, "destinationMxfMpeg2PCM16");
                string result_set_conversion = await RestApiMethods.SetConversionSettings(Environment.conversionProgressive);
                string result_start_rec = await RestApiMethods.StartRecord(0);
                Thread.Sleep(10000);
                string result_stop_rec = await RestApiMethods.StopRecord(0);
                //Assert
                Assert.Equal("OK", result_stop_rec);
            }
       
            catch (Exception ex) { output.WriteLine(ex.ToString()); }
            await Utils.ClearAllEntities();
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
            // Act
            try
            {
                string result_source_adding = await RestApiMethods.CreateNewSource(Environment.bmd8kProSource);
                string result_preset_adding = await RestApiMethods.CreatePreset(Environment.aviWmvMp2);
                string result_adding_dest = await RestApiMethods.CreateDestination(Environment.destAviWmvMp2);
                string result_channel_setting = await RestApiMethods.SetSourceForChannel(0, "bmd8kProSource");
                string result_dest_setting = await RestApiMethods.SetDestToChannel(0, "destAviWmvMp2");
                string result_set_conversion = await RestApiMethods.SetConversionSettings(Environment.conversionInverse);
                string result_start_rec = await RestApiMethods.StartRecord(0);
                Thread.Sleep(10000);
                string result_stop_rec = await RestApiMethods.StopRecord(0);
                //Assert
                Assert.Equal("OK", result_stop_rec);
            }

            catch (Exception ex) { output.WriteLine(ex.ToString()); }
            await Utils.ClearAllEntities();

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
            // Act
            try
            {
                string result_source_adding = await RestApiMethods.CreateNewSource(Environment.bmd8kProSource);
                string result_preset_adding = await RestApiMethods.CreatePreset(Environment.mkvCiscoh264Pcms32);
                string result_adding_dest = await RestApiMethods.CreateDestination(Environment.destMkvCiscoh264Pcms32);
                string result_channel_setting = await RestApiMethods.SetSourceForChannel(0, "bmd8kProSource");
                string result_dest_setting = await RestApiMethods.SetDestToChannel(0, "destMkvCiscoh264Pcms32");
                string result_set_conversion = await RestApiMethods.SetConversionSettings(Environment.conversionOneField);
                string result_start_rec = await RestApiMethods.StartRecord(0);
                Thread.Sleep(10000);
                string result_stop_rec = await RestApiMethods.StopRecord(0);
                //Assert
                Assert.Equal("OK", result_stop_rec);
            }

            catch (Exception ex) { output.WriteLine(ex.ToString()); }

            await Utils.ClearAllEntities();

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
            try
            {
                string result_source_adding = await RestApiMethods.CreateNewSource(Environment.bmd8kProSource);
                string result_preset_adding = await RestApiMethods.CreatePreset(Environment.mkvDvcproAac);
                string result_adding_dest = await RestApiMethods.CreateDestination(Environment.destMkvDvcproAac);
                string result_channel_setting = await RestApiMethods.SetSourceForChannel(0, "bmd8kProSource");
                string result_dest_setting = await RestApiMethods.SetDestToChannel(0, "destMkvDvcproAac");
                string result_set_conversion = await RestApiMethods.SetConversionSettings(Environment.conversionDeinterlaceF1);
                string result_start_rec = await RestApiMethods.StartRecord(0);
                Thread.Sleep(10000);
                string result_stop_rec = await RestApiMethods.StopRecord(0);
                //Assert
                Assert.Equal("OK", result_stop_rec);
            }
            
            catch (Exception ex) { output.WriteLine(ex.ToString()); }
            await Utils.ClearAllEntities();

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
            try
            {
                string result_source_adding = await RestApiMethods.CreateNewSource(Environment.bmd8kProSource);
                string result_preset_adding = await RestApiMethods.CreatePreset(Environment.mkvQuicksynch264Atsc);
                string result_adding_dest = await RestApiMethods.CreateDestination(Environment.destMkvQuicksynch264Atsc);
                string result_channel_setting = await RestApiMethods.SetSourceForChannel(0, "bmd8kProSource");
                string result_dest_setting = await RestApiMethods.SetDestToChannel(0, "destMkvQuicksynch264Atsc");
                string result_set_conversion = await RestApiMethods.SetConversionSettings(Environment.conversionDeinterlaceF2);
                string result_start_rec = await RestApiMethods.StartRecord(0);
                Thread.Sleep(10000);
                string result_stop_rec = await RestApiMethods.StopRecord(0);
                //Assert
                Assert.Equal("OK", result_stop_rec);
            }
            catch (Exception ex) { output.WriteLine(ex.ToString()); }

            await Utils.ClearAllEntities();

        }

    }
}
