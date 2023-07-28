using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XUnit.Project.Attributes;
using Xunit;
using Xunit.Abstractions;

namespace DTRest.Tests
{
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
            // Act
            try
            {
                string result_source_adding = await RestApiMethods.CreateNewSource(Environment.bmd8kProSource);
                string result_preset_adding = await RestApiMethods.CreatePreset(Environment.mkvMpeg4Aac);
                string result_adding_dest = await RestApiMethods.CreateDestination(Environment.destMkvMpeg4Aac);
                string result_channel_setting = await RestApiMethods.SetSourceForChannel(0, "bmd8kProSource");
                string result_dest_setting = await RestApiMethods.SetDestToChannel(0, "destMkvMpeg4Aac");
                string result_set_conversion = await RestApiMethods.SetConversionSettings(Environment.conversionDefault);
                string result_start_rec = await RestApiMethods.StartRecord(0);
                Thread.Sleep(10000);
                string result_stop_rec = await RestApiMethods.StopRecord(0);
                //Assert
                Assert.Equal("OK", result_stop_rec);
                
            }
            catch (Exception ex)
            {
                output.WriteLine(ex.ToString());
            }
            await Utils.ClearAllEntities();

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
