using DTRest.Models;
using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using JsonSerializer = System.Text.Json.JsonSerializer;
using Xunit.Abstractions;
using XUnit.Project.Attributes;

namespace DTRest.Tests
{
    public class SourcesTests
    {
        private readonly ITestOutputHelper output;

        public SourcesTests(ITestOutputHelper output)
        {
            this.output = output;
        }

        [Fact, TestPriority(24)]
        public async void CreateNewSource()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string result = await RestApiMethods.CreateNewSource(Environment.bmd8kProSource);
            output.WriteLine(result);
            // Assert
            Assert.Equal("OK", result);
            await Utils.ClearAllEntities();
        }

        [Fact, TestPriority(25)]
        public async void GetSource()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string resultAddingSource = await RestApiMethods.CreateNewSource(Environment.bmd8kProSource);
            string resultGettingSource = await RestApiMethods.GetSource(0);
            // Assert
            //Source source = new Source();
            bool isTypeEqual = false;
            try
            {
                Source? source = JsonSerializer.Deserialize<Source>(resultGettingSource);
                isTypeEqual = true;
                output.WriteLine($"{resultGettingSource}");
            }

            catch (Exception ex)
            {
                output.WriteLine("Something goes wrong: " + ex);
            }
            
            Assert.True(isTypeEqual);
            await Utils.ClearAllEntities();
        }

        [Fact, TestPriority(26)]
        public async void GetSources()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string resultAddingSource = await RestApiMethods.CreateNewSource(Environment.bmd8kProSource);
            string resultAddingSource2 = await RestApiMethods.CreateNewSource(Environment.bmd8kProSource2);
            string sources = await RestApiMethods.GetSources();
            // Assert
            bool isTypeEqual = false;
            try
            {
                List<Source>? sourcesList = JsonSerializer.Deserialize<List<Source>>(sources);
                isTypeEqual = true;
                output.WriteLine($"Getting all presets: " + sources);
            }

            catch (Exception e)
            {
                output.WriteLine($"{e.Message} + getting all presets: " + sources);
                Console.WriteLine("Get preset error: " + e);
            }
            Assert.True(isTypeEqual);
            await Utils.ClearAllEntities();
        }

        [Fact, TestPriority(27)]
        public async void UpdateSource()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string resultAddingSource = await RestApiMethods.CreateNewSource(Environment.bmd8kProSource);
            string result = await RestApiMethods.UpdateSource(0);
            // Assert
            Assert.Equal("OK", result);
            await Utils.ClearAllEntities();
        }

        [Fact, TestPriority(28)]
        public async void RemoveSource()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string resultAddingSource = await RestApiMethods.CreateNewSource(Environment.bmd8kProSource);
            string result = await RestApiMethods.RemoveSource(0);
            // Assert
            Assert.Equal("OK", result);
            await Utils.ClearAllEntities();
        }
    }
}
