using DTRest.Models;
using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace DTRest.Tests
{
    public class SourcesTests
    {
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
            string result = await RestApiMethods.CreateNewSource();
            // Assert
            Assert.Equal("OK", result);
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
            string result = await RestApiMethods.GetSource();
            // Assert
            //Source source = new Source();
            bool isTypeEqual = false;
            try
            {
                Source? source = JsonSerializer.Deserialize<Source>(result);
                isTypeEqual = true;
            }

            catch (Exception e)
            {
                Console.WriteLine(e);
            }
            
            Assert.True(isTypeEqual);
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
            List<Source> sources = await RestApiMethods.GetSources();
            // Assert
            bool typeIsEqual = true;
            int count = sources.Count();
            if (count == 0) 
            {
                typeIsEqual = false;
            }
            Assert.True(typeIsEqual);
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
            List<Source> sources = await RestApiMethods.GetSources();
            int count = sources.Count();
            if (count == 0)
            {
                await RestApiMethods.CreateNewSource();
            }
            // Act
            string result = await RestApiMethods.UpdateSource();
            // Assert
            Assert.Equal("OK", result);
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
            List<Source> sources = await RestApiMethods.GetSources();
            int count = sources.Count();
            if (count == 0)
            {
                await RestApiMethods.CreateNewSource();
            }
            // Act
            string result = await RestApiMethods.RemoveSource();
            // Assert
            Assert.Equal("OK", result);
        }
    }
}
