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
    public class DestinationTests
    {
        private readonly ITestOutputHelper output;

        public DestinationTests(ITestOutputHelper output)
        {
            this.output = output;
        }

        [Fact, TestPriority(35)]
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
            string resultAddingPreset = await RestApiMethods.CreatePreset(Environment.my_preset);
            string result = await RestApiMethods.CreateDestination(Environment.destination);
            // Assert
            Assert.Equal("OK", result);
            
            output.WriteLine("Result: " + result);
            
            await Utils.ClearAllEntities();
        }

        [Fact, TestPriority(36)]
        public async void GetDestination()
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
            string resultAddingDestination = await RestApiMethods.CreateDestination(Environment.destination);
            string resultGettingDestination = await RestApiMethods.GetDestination(0);
            bool isTypeEqual = false;
            try
            {
                DestinationRequest? dest = JsonSerializer.Deserialize<DestinationRequest>(resultGettingDestination);
                isTypeEqual = true;
                output.WriteLine("Destination: " + resultGettingDestination);
            }

            catch (Exception ex)
            {
                output.WriteLine(ex.Message);
                output.WriteLine("Destination: " + resultGettingDestination);
            }
            // Assert
            Assert.True(isTypeEqual);
            await Utils.ClearAllEntities();

        }

        [Fact, TestPriority(37)]
        public async void GetDestinations()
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
            string resultAddingDestination1 = await RestApiMethods.CreateDestination(Environment.destination);
            string resultAddingDestination2 = await RestApiMethods.CreateDestination(Environment.destination2);
            string resultGettingDestination = await RestApiMethods.GetDestinations();
            bool isTypeEqual = false;
            try
            {
                List<Destination>? dest = JsonSerializer.Deserialize<List<Destination>>(resultGettingDestination);
                isTypeEqual = true;
                output.WriteLine("Destinations: " + resultGettingDestination);
            }

            catch (Exception ex)
            {
                output.WriteLine(ex.Message);
                output.WriteLine("Destinations: " + resultGettingDestination);
            }
            // Assert
            Assert.True(isTypeEqual);
            
            await Utils.ClearAllEntities();

        }

        [Fact, TestPriority(38)]
        public async void UpdateDestination()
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
            string resultAddingSecondPreset = await RestApiMethods.CreatePreset(Environment.my_updated_preset);
            string resultAddingDestination = await RestApiMethods.CreateDestination(Environment.destination);
            string updatingResult = await RestApiMethods.UpdateDest(0, Environment.updatedDest);
            // Assert
            Assert.Equal("OK", updatingResult);

            output.WriteLine("Result: " + updatingResult);

            await Utils.ClearAllEntities();
        }

        [Fact, TestPriority(39)]
        public async void RemoveDestination()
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
            string resultAddingDestination = await RestApiMethods.CreateDestination(Environment.destination);
            string resultGettingDestination = await RestApiMethods.GetDestination(0);
            string resultRemovingDestination = await RestApiMethods.RemoveDest(0);

            // Assert
            Assert.Equal("OK", resultRemovingDestination);
            output.WriteLine("Result: " + resultRemovingDestination);
            await Utils.ClearAllEntities();

        }
    }
}
