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
    public class DevicesTests
    {
        [Fact]
        public async void GetAudioDevices()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string audioDev = await RestApiMethods.GetAudioDevices();
            // Assert
            //List<Device> audioDevicesList = new List<Device>();
            bool isTypeEqual = false;
            try 
            {
                List<Device>? audioDevices = JsonSerializer.Deserialize<List<Device>>(audioDev);
                isTypeEqual = true;
            }

            catch (Exception e)
            {
                Console.WriteLine(e);
            }
            Assert.True(isTypeEqual);
        }

        [Fact]
        public async void GetVideoDevices()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string videoDev = await RestApiMethods.GetVideoDevices();
            // Assert
            //List<Device> videoDevices = new List<Device>();
            bool isTypeEqual = false;
            try
            {
                List<Device>? videoDevices = JsonSerializer.Deserialize<List<Device>>(videoDev);
                isTypeEqual = true;
            }

            catch (Exception e)
            {
                Console.WriteLine(e);
            }
            Assert.True(isTypeEqual);
        }
    }
}
