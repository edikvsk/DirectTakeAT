using DTRest.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using XUnit.Project.Attributes;
using Microsoft.VisualStudio.TestPlatform.Utilities;
using Xunit.Abstractions;
//using JsonSerializer = System.Text.Json.JsonSerializer;

namespace DTRest.Tests
{
    [Collection("Sequential")]

    public class ConversionSettingsTests
    {
        private readonly ITestOutputHelper output;

        public ConversionSettingsTests(ITestOutputHelper output)
        {
            this.output = output;
        }

        [Fact, TestPriority(44)]
        public async void GetConversionSettings()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            
            // Act
            string result = await RestApiMethods.GetConversionSettings();
            
            bool isTypeEqual = false;
            try
            {
                List<object> settings = JsonSerializer.Deserialize<List<object>>(result);
                if (settings[0].ToString() == "VideoFormats" && settings[2].ToString() == "FrameRates" && settings[4].ToString() == "Interlaces" && settings[6].ToString() == "AudioSampleRates" && settings[8].ToString() == "AudioChannels" && settings[10].ToString() == "AudioBits")
                {
                    isTypeEqual = true;
                }
                output.WriteLine("Get conversion settings result: " + result);
            }
            catch (Exception e)
            {
                output.WriteLine(e.ToString());
            }

            await Utils.ClearAllEntities();

            //Assert
            Assert.True(isTypeEqual);
        }

        [Fact, TestPriority(45)]
        public async void SetConversionSettings()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            
            // Act
            string result = await RestApiMethods.SetConversionSettings(Environment.conversionDefault);
            string getConfig = await RestApiMethods.GetConversionConfig();

            bool isConfigsEqual = false;

            try
            {
                ConversionSettings? config = JsonSerializer.Deserialize<ConversionSettings>(getConfig);
                if (config.IsEnabled == Environment.conversionDefault.IsEnabled & config.VideoFormat == Environment.conversionDefault.VideoFormat &
                    config.Interlace == Environment.conversionDefault.Interlace & config.FrameRate == Environment.conversionDefault.FrameRate &
                    config.AudioSampleRate == Environment.conversionDefault.AudioSampleRate & config.AudioChannel == Environment.conversionDefault.AudioChannel
                    & config.AudioBit == Environment.conversionDefault.AudioBit)
                {
                    isConfigsEqual = true;
                    output.WriteLine("You setted config: " + getConfig);
                }

            }
            catch (Exception e) { output.WriteLine(e.ToString()); }

            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isConfigsEqual);
        }

        [Fact, TestPriority(46)]
        public async void GetConversionConfig()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            
            // Act
            string result = await RestApiMethods.GetConversionConfig();
            
            bool isTypeEqual = false;
            try
            {
                ConversionSettings? config = JsonSerializer.Deserialize<ConversionSettings>(result);
                isTypeEqual = true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            output.WriteLine("Get conversion config result: " + result);

            await Utils.ClearAllEntities();

            //Assert
            Assert.True(isTypeEqual);
        }
    }
}
