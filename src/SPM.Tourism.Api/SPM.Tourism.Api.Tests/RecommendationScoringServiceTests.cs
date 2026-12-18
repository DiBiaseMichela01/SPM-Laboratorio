using NUnit.Framework;
using SPM.Tourism.Api.Models;
using SPM.Tourism.Api.Services;

namespace SPM.Tourism.Api.Tests;

[TestFixture]
public class RecommendationScoringServiceTests
{
    [Test]
    public void CalculateScore_MatchingInterest_ReturnsTenPoints()
    {
        // Arrange: prepare a castle and a matching interest
        var content = new TourismContent
        {
            Typology = "Castello"
        };

        var interests = new List<string>
        {
            "History and architecture"
        };

        var service = new RecommendationScoringService();

        // Act: calculate the relevance score
        int score = service.CalculateScore(content, interests);

        // Assert: verify the expected score
        Assert.That(score, Is.EqualTo(10));
    }

    [Test]
    public void CalculateScore_NonMatchingInterest_ReturnsZero()
    {
        // Arrange: prepare a castle and a different interest
        var content = new TourismContent
        {
            Typology = "Castello"
        };

        var interests = new List<string>
    {
        "Nature and walking"
    };

        var service = new RecommendationScoringService();

        // Act: calculate the relevance score
        int score = service.CalculateScore(content, interests);

        // Assert: verify no matching score
        Assert.That(score, Is.EqualTo(0));
    }


    [Test]
    public void RankContents_MatchingContent_ComesFirst()
    {
        // Arrange: prepare contents in reverse relevance order
        var contents = new List<TourismContent>
    {
        new TourismContent
        {
            Name = "Nature Park",
            Typology = "Parco"
        },
        new TourismContent
        {
            Name = "Gradara Castle",
            Typology = "Castello"
        }
    };

        var interests = new List<string>
    {
        "History and architecture"
    };

        var service = new RecommendationScoringService();

        // Act: rank contents by relevance
        var rankedContents = service.RankContents(contents, interests);

        // Assert: verify the most relevant content comes first
        Assert.That(rankedContents[0].Name, Is.EqualTo("Gradara Castle"));
        Assert.That(rankedContents[1].Name, Is.EqualTo("Nature Park"));
    }


    [Test]
    public void RankContents_DifferentProfiles_ProduceDifferentRankings()
    {
        // Arrange: prepare contents and two different profiles
        var contents = new List<TourismContent>
    {
        new TourismContent
        {
            Name = "Gradara Castle",
            Typology = "Castello"
        },
        new TourismContent
        {
            Name = "Nature Park",
            Typology = "Parco"
        }
    };

        var historyInterests = new List<string>
    {
        "History and architecture"
    };

        var natureInterests = new List<string>
    {
        "Nature and walking"
    };

        var service = new RecommendationScoringService();

        // Act: rank the same contents for both profiles
        var historyRanking = service.RankContents(contents, historyInterests);
        var natureRanking = service.RankContents(contents, natureInterests);

        // Assert: verify different ranking orders
        Assert.That(historyRanking[0].Name, Is.EqualTo("Gradara Castle"));
        Assert.That(natureRanking[0].Name, Is.EqualTo("Nature Park"));
        Assert.That(
            historyRanking.Select(c => c.Name),
            Is.Not.EqualTo(natureRanking.Select(c => c.Name))
        );
    }
    [Test]
    public void ApplyFallback_InsufficientMatches_AddsGenericContent()
    {
        // Arrange: prepare one matching and two generic contents
        var contents = new List<TourismContent>
    {
        new TourismContent
        {
            Name = "Nature Park",
            Typology = "Parco"
        },
        new TourismContent
        {
            Name = "Gradara Castle",
            Typology = "Castello"
        },
        new TourismContent
        {
            Name = "Local Article",
            Typology = "Articolo"
        }
    };

        var interests = new List<string>
    {
        "History and architecture"
    };

        var service = new RecommendationScoringService();

        // Act: request three recommendations
        var recommendations = service.ApplyFallback(
            contents,
            interests,
            maxResults: 3
        );

        // Assert: verify matching and fallback contents
        Assert.That(recommendations, Has.Count.EqualTo(3));
        Assert.That(recommendations[0].Name, Is.EqualTo("Gradara Castle"));
        Assert.That(
            recommendations.Select(c => c.Name),
            Does.Contain("Nature Park")
        );
        Assert.That(
            recommendations.Select(c => c.Name),
            Does.Contain("Local Article")
        );
    }

}