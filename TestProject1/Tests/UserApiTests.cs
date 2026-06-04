using NUnit.Framework;
using RestSharp;
using System.Net;
using TestProject1.Utilities;
using TestProject1.Models;

namespace TestProject1.Tests
{
    internal class UserApiTests
    {
        private ApiClient apiClient;

        [SetUp]
        public void Setup()
        {
            apiClient = new ApiClient();
        }

        [Test]
        public void GetUsers_ShouldReturnSuccess()
        {
            var request = new RestRequest("/users?page=2", Method.Get);

            var response = apiClient.ExecuteRequest(request);

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.IsNotNull(response.Content);
            Assert.That(response.Content, Does.Contain("data"));
        }

        [Test]
        public void CreateUser_ShouldReturnCreated()
        {
            var request = new RestRequest("/users", Method.Post);

            var body = new ClreateUserRequests
            {
                name = "Shreya",
                job = "Backend QA Automation Engineer"
            };

            request.AddJsonBody(body);

            var response = apiClient.ExecuteRequest(request);

            Assert.AreEqual(HttpStatusCode.Created, response.StatusCode);
            Assert.That(response.Content, Does.Contain("Shreya"));
            Assert.That(response.Content, Does.Contain("Backend QA Automation Engineer"));
            Assert.That(response.Content, Does.Contain("id"));
        }

        [Test]
        public void GetSingleUser_ShouldReturnUserDetails()
        {
            var request = new RestRequest("/users/2", Method.Get);

            var response = apiClient.ExecuteRequest(request);

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.That(response.Content, Does.Contain("email"));
            Assert.That(response.Content, Does.Contain("first_name"));
            Assert.That(response.Content, Does.Contain("last_name"));
        }

        [Test]
        public void GetInvalidUser_ShouldReturnNotFound()
        {
            var request = new RestRequest("/users/999", Method.Get);

            var response = apiClient.ExecuteRequest(request);

            Assert.AreEqual(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Test]
        public void UpdateUser_ShouldReturnSuccess()
        {
            var request = new RestRequest("/users/2", Method.Put);

            var body = new ClreateUserRequests
            {
                name = "Shreya Joshi",
                job = "SDET"
            };

            request.AddJsonBody(body);

            var response = apiClient.ExecuteRequest(request);

            Assert.AreEqual(HttpStatusCode.OK, response.StatusCode);
            Assert.That(response.Content, Does.Contain("Shreya Joshi"));
            Assert.That(response.Content, Does.Contain("SDET"));
        }

        [Test]
        public void DeleteUser_ShouldReturnNoContent()
        {
            var request = new RestRequest("/users/2", Method.Delete);

            var response = apiClient.ExecuteRequest(request);

            Assert.AreEqual(HttpStatusCode.NoContent, response.StatusCode);
        }
    }
}
