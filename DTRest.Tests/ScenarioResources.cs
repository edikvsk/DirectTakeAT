using DTRest.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit.Abstractions;
using XUnit.Project.Attributes;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace DTRest.Tests
{
    public class ScenarioResources
    {
        private readonly ITestOutputHelper output;

        public ScenarioResources(ITestOutputHelper output)
        {
            this.output = output;
        }

        [Fact, TestPriority(54)]
        public async void GetResources()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);

            // Act                      
            string resultResourcesRequest = await RestApiMethods.GetCurrentRecources();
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
            }
            // Assert
            Assert.True(isEqual);
        }
    }
}


