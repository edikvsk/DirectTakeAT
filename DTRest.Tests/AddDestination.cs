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
    public class AddDestination
    {
        private readonly ITestOutputHelper output;

        public AddDestination(ITestOutputHelper output)
        {
            this.output = output;
        }

        [Fact, TestPriority(5)]
        public async void CreateDestination()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string result = await RestApiMethods.CreateDestination();
            // Assert
            try { }
            catch { }

            Assert.Equal("OK", result);
        }
        
    }
}
