using Xunit.Abstractions;
using DTRest.Models;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace DTRest.Tests
{
    [Collection("Sequential")]

    public class PreferencesSettingsTests
    {
        private readonly ITestOutputHelper output;

        public PreferencesSettingsTests(ITestOutputHelper output)
        {
            this.output = output;
        }

        [Fact]
        public async void GetPreferences()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);

            // Act                      
            string resultPreferences = await RestApiMethods.GetPreferences();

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
            }

            Assert.True(isTypeEqual);

        }

        [Fact]
        public async void UpdatePreferences()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);

            // Act
            string result = await RestApiMethods.UpdatePreferences(Environment.updatedPreferences);

            // Assert
            Assert.Equal("OK", result);

            output.WriteLine("Result: " + result);
        }


    }
}

