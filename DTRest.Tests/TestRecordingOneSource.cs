using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using XUnit.Project.Attributes;

namespace DTRest.Tests
{
    public class TestRecordingOneSource
    {
        [Fact, TestPriority(1)]
        public async void oneSourceRecording()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string result_source_adding = await RestApiMethods.CreateNewSource();
            string result_preset_adding = await RestApiMethods.CreatePreset3();
            string result_adding_dest = await RestApiMethods.CreateDestination3();
            string result_channel_setting = await RestApiMethods.SetSourceForChannel();
            string result_dest_setting = await RestApiMethods.AddDestToChannel();
            string result_start_rec = await RestApiMethods.StartRecord();
            Thread.Sleep(10000);
            string result_stop_rec = await RestApiMethods.StopRecord();
            //Assert
            Assert.Equal("OK", result_stop_rec);
        }
    }
}
