using SPM.Tourism.Api.Models;
namespace SPM.Tourism.Api.Services
{
    public class RecommendationScoringService
    {

        private static readonly Dictionary<string, string[]> InterestMapping = new()
        {
            ["History and architecture"] = new[] { "Castello", "Chiesa", "Palazzo", "Roccaforte", "Torre" },
            ["Art and museums"] = new[] { "Museo", "Galleria", "Mostra" },
            ["Nature and walking"] = new[] { "Parco", "A piedi" },
            ["Events and festivals"] = new[] { "Festival", "Cerimonia", "Laboratorio", "Manifestazione musicale" },
            ["Theatre and cultural activities"] = new[] { "Teatro", "Visita guidata" }
        };


        // Calculate the relevance score for a tourism item
        public int CalculateScore(
            TourismContent content,
            List<string> interests)
        {
            int score = 0;

            // Handle missing typologies
            if (string.IsNullOrWhiteSpace(content.Typology))
            {
                return score;
            }

            foreach (string interest in interests.Distinct())
            {
                if (InterestMapping.TryGetValue(interest, out string[]? typologies) &&
                    typologies.Any(t => string.Equals(
                        t,
                        content.Typology,
                        StringComparison.OrdinalIgnoreCase)))
                {
                    score += 10;
                }
            }

            return score;
        }

        // Rank tourism content by relevance score
        public List<TourismContent> RankContents(
            List<TourismContent> contents,
            List<string> interests)
        {
            return contents
                .OrderByDescending(content => CalculateScore(content, interests))
                .ThenBy(content => content.Name, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

	
        // Add fallback content when relevant matches are insufficient
        public List<TourismContent> ApplyFallback(
            List<TourismContent> contents,
            List<string> interests,
            int maxResults = 10)
        {
            if (maxResults <= 0)
            {
                return new List<TourismContent>();
            }

            List<TourismContent> rankedContents = RankContents(contents, interests);

            return rankedContents
                .Where(content => CalculateScore(content, interests) > 0)
                .Concat(rankedContents.Where(content => CalculateScore(content, interests) == 0))
                .Take(maxResults)
                .ToList();
        }



    }
}

