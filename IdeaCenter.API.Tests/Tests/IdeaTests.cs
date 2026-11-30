
using IdeaCenter.API.Tests.Core;
using IdeaCenter.API.Tests.DTOs;
using RestSharp;

namespace IdeaCenter.API.Tests.Tests
{
    public class IdeaTests : BaseTest
    {
        public static string? LastCreatedIdeaId;
        private static string CreatedIdeaTitle = string.Empty;
        [Test, Order(1)]
        public async Task CreateIdea_WithRequiredFields_ShouldSucceed()
        {
            var idea = new IdeaDTO
            {
                Title = CreatedIdeaTitle = $"API Testing Idea {Guid.NewGuid()}",
                Description = "Created automatically using RestSharp",
                Url = ""
            };

            var request = new RestRequest("Idea/Create", Method.Post);
            request.AddJsonBody(idea);

            var response = await ApiClient.Client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.That(response.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(response.Data?.Msg, Is.EqualTo("Successfully created!"));
        }

        [Test, Order(2)]
        
        public async Task GetAllIdeas_ShouldReturnIdeas()
        {
            var request = new RestRequest("Idea/All", Method.Get);

            var response = await ApiClient.Client.ExecuteAsync<List<IdeaDTO>>(request);

            Assert.That(response.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(response.Data, Is.Not.Null.And.Not.Empty);

            var createdIdea = response.Data!
                .Where(i => i.Title == CreatedIdeaTitle)
                .OrderByDescending(i => i.CreatedOn)
                .FirstOrDefault();

            Assert.That(createdIdea, Is.Not.Null);
            Assert.That(createdIdea!.Id, Is.Not.Null.And.Not.Empty);

            LastCreatedIdeaId = createdIdea.Id;

            TestContext.Out.WriteLine($"Saved Idea ID: {LastCreatedIdeaId}");
        }
        [Test, Order(3)]
        public async Task EditIdea_ShouldSucceed()
        {
            var idea = new IdeaDTO
            {
                Title = "Edited API Testing Idea",
                Description = "Idea updated automatically using RestSharp",
                Url = ""
            };

            var request = new RestRequest($"Idea/Edit?ideaId={LastCreatedIdeaId}", Method.Put);
            request.AddJsonBody(idea);

            var response = await ApiClient.Client.ExecuteAsync(request);

            TestContext.Out.WriteLine(response.Content);

            Assert.That(response.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(response.Content, Does.Contain("Edited successfully"));
        }
        [Test, Order(4)]
        public async Task DeleteIdea_ShouldSucceed()
        {
            var request = new RestRequest($"Idea/Delete?ideaId={LastCreatedIdeaId}", Method.Delete);

            var response = await ApiClient.Client.ExecuteAsync(request);

            TestContext.Out.WriteLine(response.Content);

            Assert.That(response.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.OK));
            Assert.That(response.Content, Does.Contain("The idea is deleted!"));
        }
        [Test, Order(5)]
        public async Task CreateIdea_WithoutRequiredFields_ShouldFail()
        {
            var request = new RestRequest("Idea/Create", Method.Post);
            request.AddJsonBody(new
            {
                Title = "",
                Description = "",
                Url = ""
            });

            var response = await ApiClient.Client.ExecuteAsync(request);

            TestContext.Out.WriteLine(response.Content);

            Assert.That(response.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.BadRequest));
        }
        [Test, Order(6)]
        public async Task EditNonExistingIdea_ShouldFail()
        {
            string nonExistingIdeaId = Guid.NewGuid().ToString();

            var idea = new IdeaDTO
            {
                Title = "Non-existing idea",
                Description = "This idea does not exist",
                Url = ""
            };

            var request = new RestRequest($"Idea/Edit?ideaId={nonExistingIdeaId}", Method.Put);
            request.AddJsonBody(idea);

            var response = await ApiClient.Client.ExecuteAsync(request);

            TestContext.Out.WriteLine(response.Content);

            Assert.That(response.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.BadRequest));
            Assert.That(response.Content, Does.Contain("There is no such idea!"));
        }
        [Test, Order(7)]
        public async Task DeleteNonExistingIdea_ShouldFail()
        {
            string nonExistingIdeaId = Guid.NewGuid().ToString();

            var request = new RestRequest($"Idea/Delete?ideaId={nonExistingIdeaId}", Method.Delete);

            var response = await ApiClient.Client.ExecuteAsync(request);

            TestContext.Out.WriteLine(response.Content);

            Assert.That(response.StatusCode, Is.EqualTo(System.Net.HttpStatusCode.BadRequest));
            Assert.That(response.Content, Does.Contain("There is no such idea!"));
        }
    }
}
