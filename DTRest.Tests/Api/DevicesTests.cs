using DTRest.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;
using System.Net.Http.Json;
using Newtonsoft.Json;
using System.Text.Json;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace DTRest.Tests
{
    [Collection(DirectTakeCollection.Name)]

    public class DevicesTests : RestTestBase
    {
        private readonly ITestOutputHelper output;

        public DevicesTests(ITestOutputHelper output, DirectTakeStand stand) : base(stand, output)
        {
            this.output = output;
        }

        [DirectTakeFact]
        public async Task GetAudioDevices()
        {
            // Act
            string audioDev = await Api.GetAudioDevicesAsync();

            bool isTypeEqual = false;
            try
            {
                List<Device>? audioDevices = JsonSerializer.Deserialize<List<Device>>(audioDev);
                isTypeEqual = true;
                output.WriteLine("Audio Devices list: " + audioDev);
            }

            catch (Exception e)
            {
                output.WriteLine(e.ToString());
                throw;
            }

            // Assert
            Assert.True(isTypeEqual);
        }

        [DirectTakeFact]
        public async Task GetVideoDevices()
        {
            // Act
            string videoDev = await Api.GetVideoDevicesAsync();

            bool isTypeEqual = false;
            try
            {
                List<Device>? videoDevices = JsonSerializer.Deserialize<List<Device>>(videoDev);
                isTypeEqual = true;
                output.WriteLine("Video Devices list: " + videoDev);
            }

            catch (Exception e)
            {
                output.WriteLine(e.ToString());
                throw;
            }

            // Assert
            Assert.True(isTypeEqual);
        }
    }
}
