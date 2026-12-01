using DTRest.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using JsonSerializer = System.Text.Json.JsonSerializer;
using Xunit;
using System.Collections;

namespace DTRest.Tests
{
    [Collection(DirectTakeCollection.Name)]

    public class PresetTests : RestTestBase
    {
        private readonly ITestOutputHelper output;

        public PresetTests(ITestOutputHelper output, DirectTakeStand stand) : base(stand, output)
        {
            this.output = output;
        }

        [DirectTakeFact]
        public async Task CreatePreset()
        {
            // Act
            string result = await Api.CreatePresetAsync(Data.second_preset);

            output.WriteLine("\nAdding preset result: " + result);


            // Assert
            Assert.Equal("OK", result);
        }

        [DirectTakeFact]
        public async Task GetPreset()
        {
            // Act
            string resultAddingPreset = await Api.CreatePresetAsync(Data.second_preset);
            string resultGettingPreset = await Api.GetPresetAsync(0);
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
                throw;
            }


            // Assert
            Assert.True(isTypeEqual);
        }

        [DirectTakeFact]
        public async Task GetPresets()
        {
            // Act
            string resultAddingPreset = await Api.CreatePresetAsync(Data.aviMjpegOggVorbis);
            string resultAddingPreset2 = await Api.CreatePresetAsync(Data.aviMpeg1Atsc52a);
            string result = await Api.GetPresetsAsync();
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
                throw;
            }


            // Assert
            Assert.True(isTypeEqual);
        }

        [DirectTakeFact]
        public async Task UpdatePreset()
        {
            // Act
            string resultAddingPreset = await Api.CreatePresetAsync(Data.my_preset);
            string result = await Api.UpdatePresetAsync(0, Data.mp4NvidiaHevcTimecodeSystemTime);

            output.WriteLine("\nUpdating preset result: " + result);


            // Assert
            Assert.Equal("OK", result);
        }

        [DirectTakeFact]
        public async Task RemovePreset()
        {
            // Act
            string resultAddingPreset = await Api.CreatePresetAsync(Data.my_preset);
            string result = await Api.RemovePresetAsync(0);

            output.WriteLine("\nDeleting preset result: " + result);


            // Assert
            Assert.Equal("OK", result);
        }

        [DirectTakeFact]
        public async Task GetTimecodes()
        {
            // Act
            string resultAddingPreset = await Api.CreatePresetAsync(Data.aviMjpegOggVorbis);
            string resultGettingTimecodes = await Api.GetTimecodesAsync(0);
            bool isTypeEqual = false;
            int counter = 0;

            try
            {
                TimecodeResponseItem[] timecodesList = JsonSerializer.Deserialize<TimecodeResponseItem[]>(resultGettingTimecodes);

                foreach (var timecode in timecodesList)
                {
                    output.WriteLine($"Key: {timecode.Key}, Value: {timecode.Value}");

                    if (timecode.Key == "auto" && timecode.Value == "Use embedded timecode")
                    {
                        counter++;
                    }
                    if (timecode.Key == "local_time" && timecode.Value == "Use the system time")
                    {
                        counter++;
                    }
                    if (timecode.Key == "00:00:00:00" && timecode.Value == "Manual timecode")
                    {
                        counter++;
                    }
                    if (timecode.Key == "disabled" && timecode.Value == "Disable timecode")
                    {
                        counter++;
                    }

                }

                isTypeEqual = counter == 4;

            }

            catch (Exception e)
            {
                Console.WriteLine("Get timecodes error: " + e);
            }


            // Assert
            Assert.True(isTypeEqual);

        }

    }
}
