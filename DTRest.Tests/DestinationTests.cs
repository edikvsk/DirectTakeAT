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
    [Collection("Sequential")]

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

            output.WriteLine("\nAdding preset result: " + resultAddingPreset);
            output.WriteLine("\nAdding destination result: " + result);

            await Utils.ClearAllEntities();

            // Assert
            Assert.Equal("OK", result);   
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
                output.WriteLine("\nYou add destination: " + resultGettingDestination);
            }

            catch (Exception ex)
            {
                output.WriteLine(ex.Message);
            }

            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isTypeEqual);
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
                output.WriteLine("\nDestinations: " + resultGettingDestination);
            }

            catch (Exception ex)
            {
                output.WriteLine(ex.Message);
                output.WriteLine("\nDestinations: " + resultGettingDestination);
            }

            await Utils.ClearAllEntities();

            // Assert
            Assert.True(isTypeEqual);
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

            output.WriteLine("\nUpdating destination result: " + updatingResult);

            await Utils.ClearAllEntities();

            // Assert
            Assert.Equal("OK", updatingResult);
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

            output.WriteLine("\nDeleting destination result: " + resultRemovingDestination);

            await Utils.ClearAllEntities();
            
            // Assert
            Assert.Equal("OK", resultRemovingDestination);
        }
    }
}
