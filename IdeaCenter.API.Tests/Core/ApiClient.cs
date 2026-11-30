using RestSharp;
using RestSharp.Authenticators;
using IdeaCenter.API.Tests.DTOs;


namespace IdeaCenter.API.Tests.Core
{
    public class ApiClient
    {
        private const string BaseUrl = "http://144.91.123.158:82/api";

        public static RestClient Client { get; private set; } = null!;

        public static async Task InitializeAsync(string email, string password)
        {
            // Първоначален клиент за вход
            var options = new RestClientOptions(BaseUrl);
            Client = new RestClient(options);

            // Заявка за удостоверяване
            var request = new RestRequest("User/Authentication", Method.Post);

            request.AddJsonBody(new LoginRequestDTO
            {
                Email = email,
                Password = password
            });

            var response = await Client.ExecuteAsync<AuthResponseDTO>(request);

            if (!response.IsSuccessful || string.IsNullOrWhiteSpace(response.Data?.AccessToken))
            {
                throw new Exception(
                    $"Login failed. Status: {response.StatusCode}. Response: {response.Content}");
            }

            // Създаваме нов клиент с получения JWT токен
            var authenticatedOptions = new RestClientOptions(BaseUrl)
            {
                Authenticator = new JwtAuthenticator(response.Data.AccessToken)
            };

            Client = new RestClient(authenticatedOptions);
        }
    }
}
