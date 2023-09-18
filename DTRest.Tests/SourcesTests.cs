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

namespace DTRest.Tests
{
    [Collection("Sequential")]

    public class SourcesTests
    {
        private readonly ITestOutputHelper output;

        public SourcesTests(ITestOutputHelper output)
        {
            this.output = output;
        }

        [Fact]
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
            string result = await RestApiMethods.CreateNewSource(Environment.bmdSource); 
            
            output.WriteLine("\nSource adding result: " + result);

            await Utils.ClearAllEntities();

            // Assert
            Assert.Equal("OK", result);

            Thread.Sleep(2000);
            
        }

        [Fact]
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
            string resultAddingSource = await RestApiMethods.CreateNewSource(Environment.bmdSource); 
            string resultGettingSource = await RestApiMethods.GetSource(0);
            
            bool isTypeEqual = false;
            
            try
            {
                Source? source = JsonSerializer.Deserialize<Source>(resultGettingSource);
                isTypeEqual = true;
            }

            catch (Exception ex)
            {
                output.WriteLine("Something goes wrong: " + ex);
            }

            output.WriteLine($"{resultGettingSource}");

            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isTypeEqual);

            Thread.Sleep(2000);
        }

        [Fact]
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
            string resultAddingSource = await RestApiMethods.CreateNewSource(Environment.bmdSource);
            string resultAddingSource2 = await RestApiMethods.CreateNewSource(Environment.webcamSource);
            string sources = await RestApiMethods.GetSources();
            
            bool isTypeEqual = false;
            try
            {
                List<Source>? sourcesList = JsonSerializer.Deserialize<List<Source>>(sources);
                isTypeEqual = true;
            }

            catch (Exception e)
            {
                output.WriteLine($"{e.Message} + getting sources: " + sources);
                Console.WriteLine("Get source error: " + e);
            }

            output.WriteLine("\nAdding first source: " + resultAddingSource);
            output.WriteLine("\nAdding second source: " + resultAddingSource2);
            output.WriteLine("\nGetting all sources: " + sources);

            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isTypeEqual);

            Thread.Sleep(2000);
        }

        [Fact]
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
            string resultAddingSource = await RestApiMethods.CreateNewSource(Environment.bmdSource);
            string result = await RestApiMethods.UpdateSource(0, Environment.updBmdSource);

            output.WriteLine("\nSource adding result: " + resultAddingSource);
            output.WriteLine("\nSource updating result: " + result);

            await Utils.ClearAllEntities();

            // Assert
            Assert.Equal("OK", result);

            Thread.Sleep(2000);
        }

        [Fact]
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
            string resultAddingSource = await RestApiMethods.CreateNewSource(Environment.bmdSource);
            string result = await RestApiMethods.RemoveSource(0);

            output.WriteLine("\nSource adding result: " + resultAddingSource);
            output.WriteLine("\nSource deleting result: " + result);

            await Utils.ClearAllEntities();

            // Assert
            Assert.Equal("OK", result);

            Thread.Sleep(2000);
        }
    }
}
