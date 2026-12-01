using DTRest.Models;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace DTRest.Tests
{
    [Collection(DirectTakeCollection.Name)]

    public class PreferencesSettingsTests : RestTestBase
    {
        private readonly ITestOutputHelper output;

        public PreferencesSettingsTests(ITestOutputHelper output, DirectTakeStand stand) : base(stand, output)
        {
            this.output = output;
        }

        [DirectTakeFact]
        public async Task GetPreferences()
        {
            // Act
            string resultPreferences = await Api.GetPreferencesAsync();

            bool isTypeEqual = false;
            try
            {
                Preferences? preferences = JsonSerializer.Deserialize<Preferences>(resultPreferences);
                isTypeEqual = true;
                output.WriteLine($"{resultPreferences}");
            }

            catch (Exception ex)
            {
                output.WriteLine("Something goes wrong: " + ex);
                throw;
            }

            Assert.True(isTypeEqual);

        }

        [DirectTakeFact]
        public async Task UpdatePreferences()
        {
            // Act
            string result = await Api.UpdatePreferencesAsync(Data.updatedPreferences);

            // Assert
            Assert.Equal("OK", result);

            output.WriteLine("Result: " + result);
        }


    }
}
