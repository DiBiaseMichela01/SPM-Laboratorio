using Microsoft.Extensions.DependencyInjection;
using SPM.Tourism.Api.Data;
using SPM.Tourism.Api.Models;
using SPM.Tourism.Api.Services;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace SPM.Tourism.Api.Tests;

public class TourismContentControllerTests
{

    [Test]
    public async Task GetById_WithValidToken_NonExistingId_ReturnsNotFound()
    {
        // Arrange
        using var factory = new TourismApiWebApplicationFactory();
        using var client = factory.CreateClient();

        using var scope = factory.Services.CreateScope();

        var tokenService = scope.ServiceProvider
            .GetRequiredService<JwtTokenService>();

        var user = new User
        {
            Id = 1,
            Email = "test@example.com",
            PasswordHash = "test-hash"
        };

        string token = tokenService.GenerateToken(user);

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await client.GetAsync("/api/TourismContent/99999");

        // Assert
        Assert.That(response.StatusCode,
            Is.EqualTo(HttpStatusCode.NotFound));
    }


    [Test]
    public async Task GetAll_WithoutToken_ReturnsUnauthorized()
    {
        // Arrange
        using var factory = new TourismApiWebApplicationFactory();
        using var client = factory.CreateClient();

        // Act
        var response = await client.GetAsync("/api/TourismContent");

        // Assert
        Assert.That(response.StatusCode,
            Is.EqualTo(HttpStatusCode.Unauthorized));
    }


    [Test]
    public async Task GetById_WithoutToken_ReturnsUnauthorized()
    {
        // Arrange
        using var factory = new TourismApiWebApplicationFactory();
        using var client = factory.CreateClient();

        // Act
        var response = await client.GetAsync("/api/TourismContent/1");

        // Assert
        Assert.That(response.StatusCode,
            Is.EqualTo(HttpStatusCode.Unauthorized));
    }

    [Test]
    public async Task GetAll_WithValidToken_ReturnsOk()
    {
        // Arrange
        using var factory = new TourismApiWebApplicationFactory();
        using var client = factory.CreateClient();

        using var scope = factory.Services.CreateScope();

        var tokenService = scope.ServiceProvider
            .GetRequiredService<JwtTokenService>();

        var user = new User
        {
            Id = 1,
            Email = "test@example.com",
            PasswordHash = "test-hash"
        };

        string token = tokenService.GenerateToken(user);

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await client.GetAsync("/api/TourismContent");
        // Assert
        Assert.That(response.StatusCode,
            Is.EqualTo(HttpStatusCode.OK));

    }


    [Test]
    public async Task GetById_WithValidToken_ExistingId_ReturnsOk()
    {
        // Arrange
        using var factory = new TourismApiWebApplicationFactory();
        using var client = factory.CreateClient();

        using var scope = factory.Services.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var content = new TourismContent
        {
            ExternalId = Guid.NewGuid(),
            Name = "Rocca di Gradara",
            Municipality = "Gradara",
            Category = "cultural-institutes-or-sites"
        };

        db.TourismContents.Add(content);
        await db.SaveChangesAsync();

        var tokenService = scope.ServiceProvider
            .GetRequiredService<JwtTokenService>();

        var user = new User
        {
            Id = 1,
            Email = "test@example.com",
            PasswordHash = "test-hash"
        };

        string token = tokenService.GenerateToken(user);

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await client.GetAsync(
            $"/api/TourismContent/{content.Id}");

        // Assert
        Assert.That(response.StatusCode,
            Is.EqualTo(HttpStatusCode.OK));

        var result = await response.Content
            .ReadFromJsonAsync<TourismContent>();

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Id, Is.EqualTo(content.Id));
        Assert.That(result.Name, Is.EqualTo("Rocca di Gradara"));
    }


}

