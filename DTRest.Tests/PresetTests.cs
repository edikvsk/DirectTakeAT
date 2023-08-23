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

        [Fact, TestPriority(29)]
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
            string result = await RestApiMethods.CreatePreset(Environment.second_preset);
            
            output.WriteLine("\nAdding preset result: " + result);

            await Utils.ClearAllEntities();
            
            // Assert
            Assert.Equal("OK", result);
        }

        [Fact, TestPriority(30)]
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
            string resultAddingPreset = await RestApiMethods.CreatePreset(Environment.second_preset);
            string resultGettingPreset = await RestApiMethods.GetPreset(0);
            bool isTypeEqual = false;
            
            try
            {
                PresetRequest? preset = JsonSerializer.Deserialize<PresetRequest>(resultGettingPreset);
                isTypeEqual = true;
                output.WriteLine("Preset: " + resultGettingPreset);
            }

            catch (Exception ex)
            {
                output.WriteLine(ex.Message);
            }

            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isTypeEqual);
        }

        [Fact, TestPriority(31)]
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
            string resultAddingPreset = await RestApiMethods.CreatePreset(Environment.my_preset);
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
            string result = await RestApiMethods.GetEncodingContainers(0);
            bool isEqual = false;
            
            try
            {
                string[] encodingContainers = JsonSerializer.Deserialize<string[]>(result);
                isEqual = Enumerable.SequenceEqual(containers, encodingContainers);
                output.WriteLine("Your available containers: " + result);
            }
            catch (Exception e) 
            {
                output.WriteLine(e.Message);
            }

            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isEqual);
        }

        [Fact, TestPriority(32)]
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
            string resultAddingPreset = await RestApiMethods.CreatePreset(Environment.aviMjpegOggVorbis);
            string resultAddingPreset2 = await RestApiMethods.CreatePreset(Environment.aviMpeg1Atsc52a);
            string result = await RestApiMethods.GetPresets();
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
                Console.WriteLine("Get preset error: " + e);
            }

            await RestApiMethods.ClearAllEntities();

            // Assert
            Assert.True(isTypeEqual);
        }

        [Fact, TestPriority(33)]
        public async void UpdatePreset()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            
            // Act
            string resultAddingPreset = await RestApiMethods.CreatePreset(Environment.my_preset);
            string result = await RestApiMethods.UpdatePreset(0, Environment.mp4NvidiaHevcTimecodeSystemTime);

            output.WriteLine("\nUpdating preset result: " + result);
            
            await Utils.ClearAllEntities();

            // Assert
            Assert.Equal("OK", result);
        }

        [Fact, TestPriority(34)]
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
            string resultAddingPreset = await RestApiMethods.CreatePreset(Environment.my_preset);
            string result = await RestApiMethods.RemovePreset(0);

            output.WriteLine("\nDeleting preset result: " + result);
            
            await Utils.ClearAllEntities();

            // Assert
            Assert.Equal("OK", result);
        }

        [Fact]
        public async void GetTimecodes()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);

            // Act
            string resultAddingPreset = await RestApiMethods.CreatePreset(Environment.aviMjpegOggVorbis);
            string resultGettingTimecodes = await RestApiMethods.GetTimecodes(0);
            bool isTypeEqual = false;
            try
            {
                List<TimecodesRequest>? timecodesList = JsonSerializer.Deserialize<List<TimecodesRequest>>(resultGettingTimecodes);
                isTypeEqual = true;
                output.WriteLine($"Getting all timecodes: " + resultGettingTimecodes);
            }

            catch (Exception e)
            {
                output.WriteLine($"{e.Message} + getting all timecodes: " + resultGettingTimecodes);
                Console.WriteLine("Get timecodes error: " + e);
            }
            // Assert
            Assert.True(isTypeEqual);
            await RestApiMethods.ClearAllEntities();
        }

    }
}
