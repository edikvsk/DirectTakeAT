using DTRest.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using JsonSerializer = System.Text.Json.JsonSerializer;
using Xunit;
using Xunit.Abstractions;
using XUnit.Project.Attributes;

namespace DTRest.Tests
{
    public class PresetTests
    {
        private readonly ITestOutputHelper output;

        public PresetTests(ITestOutputHelper output)
        {
            this.output = output;
        }

        [Fact, TestPriority(2)]
        public async void CreatePreset()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string result = await RestApiMethods.CreatePreset();
            // Assert
            Assert.Equal("OK", result);
        }

        [Fact, TestPriority(3)]
        public async void GetPreset()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string result = await RestApiMethods.GetPreset();
            // Assert
            bool isTypeEqual = false;
            try
            {
                PresetRequest? preset = JsonSerializer.Deserialize<PresetRequest>(result);
                isTypeEqual = true;
            }

            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            Assert.True(isTypeEqual);
        }

        [Fact, TestPriority(4)]
        public async void GetEncodingContainers()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            var containers = new string[] {"MPEG Program Stream",
            "MPEG Transport Stream",
            "MP4 (MPEG-4 Part 14)",
            "MOV (QuickTime File Format)",
            "MOV DNxHD",
            "XDCAM - MPEG IMX (MPEG-4 container)",
            "MXF (Material eXchange Format)",
            "MXF D-10 (Material eXchange Format D-10 Mapping)",
            "ASF (Advanced / Active Streaming Format)",
            "AVI (Audio Video Interleaved)",
            "MKV (Matroska)" };
            string result = await RestApiMethods.GetEncodingContainers();
            // Assert
            bool isEqual = false;
            try
            {
                string[] encodingContainers = JsonSerializer.Deserialize<string[]>(result);
                isEqual = Enumerable.SequenceEqual(containers, encodingContainers);
            }
            catch (Exception e) 
            {
                output.WriteLine($"{e.Message} + getting encoding containers: " + result);
            }
            Assert.True(isEqual);
        }

        [Fact]
        public async void GetPresets()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string result = await RestApiMethods.GetPresets();
   
            // Assert
            bool isTypeEqual = false;
            try
            {
                List<Preset>? presetsList = JsonSerializer.Deserialize<List<Preset>>(result);
                isTypeEqual = true;
                output.WriteLine($"Getting all presets: " + result);
            }

            catch (Exception e)
            {
                output.WriteLine($"{e.Message} + getting all presets: " + result);
                Console.WriteLine("Get preset error: "+e);
            }
            Assert.True(isTypeEqual);
        }

        [Fact]
        public async void UpdatePreset()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            //List<Preset> presets = await RestApiMethods.GetPresets();
            //int count = sources.Count();
            //if (count == 0)
            //{
            //    await RestApiMethods.CreatePreset();
            //}
            // Act
            string result = await RestApiMethods.UpdatePreset();
            // Assert
            Assert.Equal("OK", result);
        }

        [Fact]
        public async void RemovePreset()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string result = await RestApiMethods.RemovePreset();
            // Assert
            Assert.Equal("OK", result);
        }

    }
}
