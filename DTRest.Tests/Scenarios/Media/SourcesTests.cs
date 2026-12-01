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
    [Collection(DirectTakeCollection.Name)]

    public class SourcesTests : RestTestBase
    {
        private readonly ITestOutputHelper output;

        public SourcesTests(ITestOutputHelper output, DirectTakeStand stand) : base(stand, output)
        {
            this.output = output;
        }

        [DirectTakeFact(Media = true)]
        public async Task CreateNewSource()
        {
            // Act
            string result = await Api.CreateNewSourceAsync(Data.bmdSource);

            output.WriteLine("\nSource adding result: " + result);


            // Assert
            Assert.Equal("OK", result);
        }

        [DirectTakeFact(Media = true)]
        public async Task GetSource()
        {
            // Act
            string resultAddingSource = await Api.CreateNewSourceAsync(Data.bmdSource);
            string resultGettingSource = await Api.GetSourceAsync(0);

            bool isTypeEqual = false;

            try
            {
                Source? source = JsonSerializer.Deserialize<Source>(resultGettingSource);
                isTypeEqual = true;
            }

            catch (Exception ex)
            {
                output.WriteLine("Something goes wrong: " + ex);
                throw;
            }

            output.WriteLine($"{resultGettingSource}");


            // Assert
            Assert.True(isTypeEqual);
        }

        [DirectTakeFact(Media = true)]
        public async Task GetSources()
        {
            // Act
            string resultAddingSource = await Api.CreateNewSourceAsync(Data.bmdSource);
            string resultAddingSource2 = await Api.CreateNewSourceAsync(Data.webcamSource);
            string sources = await Api.GetSourcesAsync();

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
                throw;
            }

            output.WriteLine("\nAdding first source: " + resultAddingSource);
            output.WriteLine("\nAdding second source: " + resultAddingSource2);
            output.WriteLine("\nGetting all sources: " + sources);


            // Assert
            Assert.True(isTypeEqual);
        }

        [DirectTakeFact(Media = true)]
        public async Task UpdateSource()
        {
            // Act
            string resultAddingSource = await Api.CreateNewSourceAsync(Data.bmdSource);
            string result = await Api.UpdateSourceAsync(0, Data.updBmdSource);

            output.WriteLine("\nSource adding result: " + resultAddingSource);
            output.WriteLine("\nSource updating result: " + result);


            // Assert
            Assert.Equal("OK", result);
        }

        [DirectTakeFact(Media = true)]
        public async Task RemoveSource()
        {
            // Act
            string resultAddingSource = await Api.CreateNewSourceAsync(Data.bmdSource);
            string result = await Api.RemoveSourceAsync(0);

            output.WriteLine("\nSource adding result: " + resultAddingSource);
            output.WriteLine("\nSource deleting result: " + result);


            // Assert
            Assert.Equal("OK", result);
        }
    }
}
