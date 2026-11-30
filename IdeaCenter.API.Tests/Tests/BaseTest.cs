using IdeaCenter.API.Tests.Core;

namespace IdeaCenter.API.Tests.Tests
{
    public class BaseTest
    {
        [OneTimeSetUp]
        public async Task SetUp()
        {
            string email = Environment.GetEnvironmentVariable("IDEACENTER_EMAIL")
                ?? throw new Exception("IDEACENTER_EMAIL is not set!");

            string password = Environment.GetEnvironmentVariable("IDEACENTER_PASSWORD")
                ?? throw new Exception("IDEACENTER_PASSWORD is not set!");

            await ApiClient.InitializeAsync(email, password);
        }
    }
}