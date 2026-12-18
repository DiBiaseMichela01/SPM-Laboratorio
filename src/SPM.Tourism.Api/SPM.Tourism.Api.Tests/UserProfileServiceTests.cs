
using System.Text.Json;
using NUnit.Framework;
using SPM.Tourism.Api.DTOs;
using SPM.Tourism.Api.Services;

namespace SPM.Tourism.Api.Tests;

[TestFixture]
public class UserProfileServiceTests
{
    [Test]
    public void BuildProfile_ValidAnswers_CreatesUserProfile()
    {
        // Arrange: prepare questionnaire answers
        var request = new UserPreferencesRequest
        {
            Interests = new List<string>
            {
                "History and architecture",
                "Nature and walking"
            },
            TravelStyle = "Independent",
            TimeAvailability = "Half a day"
        };

        var service = new UserProfileService();

        // Act: build the user profile
        var profile = service.BuildProfile(1, request);
        var interests = JsonSerializer.Deserialize<List<string>>(
            profile.Interests);

        // Assert: verify the profile values
        Assert.That(profile.UserId, Is.EqualTo(1));
        Assert.That(interests, Is.EquivalentTo(request.Interests));
        Assert.That(profile.TravelStyle, Is.EqualTo("Independent"));
        Assert.That(profile.TimeAvailability, Is.EqualTo("Half a day"));
    }
}
