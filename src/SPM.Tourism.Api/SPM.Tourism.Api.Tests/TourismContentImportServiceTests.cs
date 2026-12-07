
using System.Net;
using System.Text.Json;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SPM.Tourism.Api.Data;
using SPM.Tourism.Api.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace SPM.Tourism.Api.Tests;

public class TourismContentImportServiceTests
{
    [Test]
    public async Task ImportGradaraAsync_ApiFailure_ContinuesOtherCategories()
    {
        // Arrange
        using var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(connection)
            .Options;

        using var db = new ApplicationDbContext(options);
        db.Database.EnsureCreated();

        int requests = 0;

        using var client = new HttpClient(new TestHandler(request =>
        {
            requests++;

            if (request.RequestUri!.AbsolutePath
                .Contains("cultural-institutes-or-sites"))
            {
                return new HttpResponseMessage(
                    HttpStatusCode.ServiceUnavailable);
            }

            string json = JsonSerializer.Serialize(new
            {
                totalPages = 1,
                items = new[]
                {
                    new
                    {
                        id = Guid.NewGuid().ToString(),
                        name = "Test tourism content"
                    }
                }
            });

            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json)
            };
        }));

        client.BaseAddress = new Uri("https://example.com/");

        var apiService = new TourismApiService(
            new TestHttpClientFactory(client));

        var storageService = new TourismContentStorageService(db);

        var importService = new TourismContentImportService(
            apiService,
            storageService,
            NullLogger<TourismContentImportService>.Instance);

        // Act
        int inserted = await importService.ImportGradaraAsync();

        // Assert
        Assert.That(requests, Is.EqualTo(4));
        Assert.That(inserted, Is.EqualTo(3));
        Assert.That(await db.TourismContents.CountAsync(),
            Is.EqualTo(3));
    }

    private class TestHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, HttpResponseMessage>
            _response;

        public TestHandler(
            Func<HttpRequestMessage, HttpResponseMessage> response)
        {
            _response = response;
        }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            return Task.FromResult(_response(request));
        }
    }

    private class TestHttpClientFactory : IHttpClientFactory
    {
        private readonly HttpClient _client;

        public TestHttpClientFactory(HttpClient client)
        {
            _client = client;
        }

        public HttpClient CreateClient(string name)
        {
            return _client;
        }
    }
}
