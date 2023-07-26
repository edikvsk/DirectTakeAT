using XUnit.Project;
using XUnit.Project.Attributes;
using XUnit.Project.Orderers;

namespace DTRest.Tests
{
    public class AppStateTest
    {

        [Fact]
        public async void AppState()
        {
            // Arrange
            if (Environment.httpClient == null)
            {
                Environment.httpClient = new HttpClient();
                Environment.httpClient.DefaultRequestHeaders.Add("Authorization", Environment.token);
            }
            RestApiMethods restApiMethods = new RestApiMethods(Environment.httpClient);
            // Act
            string result = await RestApiMethods.AppState();
            // Assert
            Assert.Equal("OK", result);
            await Utils.ClearAllEntities();
        }
    }
}