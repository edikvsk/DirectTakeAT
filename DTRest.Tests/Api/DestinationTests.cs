using DTRest.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using JsonSerializer = System.Text.Json.JsonSerializer;
using Xunit;

namespace DTRest.Tests
{
    [Collection(DirectTakeCollection.Name)]

    public class DestinationTests : RestTestBase
    {
        private readonly ITestOutputHelper output;

        public DestinationTests(ITestOutputHelper output, DirectTakeStand stand) : base(stand, output)
        {
            this.output = output;
        }

        [DirectTakeFact]
        public async Task CreateDestination()
        {
            // Act
            string resultAddingPreset = await Api.CreatePresetAsync(Data.my_preset);
            string result = await Api.CreateDestinationAsync(Data.destination);

            output.WriteLine("\nAdding preset result: " + resultAddingPreset);
            output.WriteLine("\nAdding destination result: " + result);


            // Assert
            Assert.Equal("OK", result);
        }

        [DirectTakeFact]
        public async Task GetDestination()
        {
            // Act
            string resultAddingPreset = await Api.CreatePresetAsync(Data.my_preset);
            string resultAddingDestination = await Api.CreateDestinationAsync(Data.destination);
            string resultGettingDestination = await Api.GetDestinationAsync(0);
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
                throw;
            }


            // Assert
            Assert.True(isTypeEqual);
        }

        [DirectTakeFact]
        public async Task GetDestinations()
        {
            // Act
            string resultAddingPreset = await Api.CreatePresetAsync(Data.my_preset);
            string resultAddingDestination1 = await Api.CreateDestinationAsync(Data.destination);
            string resultAddingDestination2 = await Api.CreateDestinationAsync(Data.destination2);
            string resultGettingDestination = await Api.GetDestinationsAsync();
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
                throw;
            }


            // Assert
            Assert.True(isTypeEqual);
        }

        [DirectTakeFact]
        public async Task UpdateDestination()
        {
            // Act
            string resultAddingPreset = await Api.CreatePresetAsync(Data.my_preset);
            string resultAddingSecondPreset = await Api.CreatePresetAsync(Data.my_updated_preset);
            string resultAddingDestination = await Api.CreateDestinationAsync(Data.destination);
            string updatingResult = await Api.UpdateDestAsync(0, Data.updatedDest);

            output.WriteLine("\nUpdating destination result: " + updatingResult);


            // Assert
            Assert.Equal("OK", updatingResult);
        }

        [DirectTakeFact]
        public async Task RemoveDestination()
        {
            // Act
            string resultAddingPreset = await Api.CreatePresetAsync(Data.my_preset);
            string resultAddingDestination = await Api.CreateDestinationAsync(Data.destination);
            string resultGettingDestination = await Api.GetDestinationAsync(0);
            string resultRemovingDestination = await Api.RemoveDestAsync(0);

            output.WriteLine("\nDeleting destination result: " + resultRemovingDestination);


            // Assert
            Assert.Equal("OK", resultRemovingDestination);
        }
    }
}
