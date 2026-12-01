using DTRest.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using Microsoft.VisualStudio.TestPlatform.Utilities;
//using JsonSerializer = System.Text.Json.JsonSerializer;

namespace DTRest.Tests
{
    [Collection(DirectTakeCollection.Name)]

    public class ConversionSettingsTests : RestTestBase
    {
        private readonly ITestOutputHelper output;

        public ConversionSettingsTests(ITestOutputHelper output, DirectTakeStand stand) : base(stand, output)
        {
            this.output = output;
        }

        [DirectTakeFact]
        public async Task GetConversionSettings()
        {
            // Act
            string result = await Api.GetConversionSettingsAsync();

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
                throw;
            }


            //Assert
            Assert.True(isTypeEqual);
        }

        [DirectTakeFact]
        public async Task SetConversionSettings()
        {
            // Act
            string result = await Api.SetConversionSettingsAsync(Data.conversionDefault);
            string getConfig = await Api.GetConversionConfigAsync();

            bool isConfigsEqual = false;

            try
            {
                ConversionSettings? config = JsonSerializer.Deserialize<ConversionSettings>(getConfig);
                if (config.IsEnabled == Data.conversionDefault.IsEnabled & config.VideoFormat == Data.conversionDefault.VideoFormat &
                    config.Interlace == Data.conversionDefault.Interlace & config.FrameRate == Data.conversionDefault.FrameRate &
                    config.AudioSampleRate == Data.conversionDefault.AudioSampleRate & config.AudioChannel == Data.conversionDefault.AudioChannel
                    & config.AudioBit == Data.conversionDefault.AudioBit)
                {
                    isConfigsEqual = true;
                    output.WriteLine("You setted config: " + getConfig);
                }

            }
            catch (Exception e) { output.WriteLine(e.ToString()); }


            // Assert
            Assert.True(isConfigsEqual);
        }

        [DirectTakeFact]
        public async Task GetConversionConfig()
        {
            // Act
            string result = await Api.GetConversionConfigAsync();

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


            //Assert
            Assert.True(isTypeEqual);
        }
    }
}
