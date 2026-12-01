using DTRest.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace DTRest.Tests
{
    [Collection(DirectTakeCollection.Name)]

    public class ScenarioResources : RestTestBase
    {
        private readonly ITestOutputHelper output;

        public ScenarioResources(ITestOutputHelper output, DirectTakeStand stand) : base(stand, output)
        {
            this.output = output;
        }

        [DirectTakeFact]
        public async Task GetResources()
        {
            // Act
            string resultResourcesRequest = await Api.GetCurrentRecourcesAsync();
            string[] resources =
            {
                "CurrentCPU",
                "TotalCPU",
                "CurrentRAM",
                "TotalRAM",
                "DiskInfo"
            };

            bool isEqual = true;
            try
            {
                foreach (string state in resources)
                {
                    if (!resultResourcesRequest.Contains(state))
                    {
                        isEqual = false;
                        break;
                    }
                }

                output.WriteLine($"Required states in response:\n{string.Join(",\n", resources)}");
                output.WriteLine($"\nResponse:\n{string.Join(", ", resultResourcesRequest)}");
            }
            catch (Exception e)
            {
                output.WriteLine(e.Message);
                throw;
            }
            // Assert
            Assert.True(isEqual);
        }
    }
}
