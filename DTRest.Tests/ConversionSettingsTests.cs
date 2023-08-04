using DTRest.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using XUnit.Project.Attributes;
//using JsonSerializer = System.Text.Json.JsonSerializer;

namespace DTRest.Tests
{
    public class ConversionSettingsTests
    {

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
            // Assert
            bool isTypeEqual = false;
            try
            {
                List<object> settings = JsonSerializer.Deserialize<List<object>>(result);
                if (settings[0].ToString() == "VideoFormats" && settings[2].ToString() == "FrameRates" && settings[4].ToString() == "Interlaces" && settings[6].ToString() == "AudioSampleRates" && settings[8].ToString() == "AudioChannels" && settings[10].ToString() == "AudioBits")
                {
                    isTypeEqual = true;
                }


            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
            Assert.True(isTypeEqual);
            await Utils.ClearAllEntities();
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
            // Assert
            Assert.Equal("OK", result);
            await Utils.ClearAllEntities();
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
            // Assert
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
            Assert.True(isTypeEqual);

            await Utils.ClearAllEntities();
        }
    }
}
