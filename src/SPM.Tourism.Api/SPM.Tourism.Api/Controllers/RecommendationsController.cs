using System.Text.Json;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SPM.Tourism.Api.Services;

namespace SPM.Tourism.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class RecommendationsController : ControllerBase
    {
        private readonly RecommendationDataService _dataService;
        private readonly RecommendationScoringService _scoringService;

        public RecommendationsController(
            RecommendationDataService dataService,
            RecommendationScoringService scoringService)
        {
            _dataService = dataService;
            _scoringService = scoringService;
        }

        [HttpGet]
        public async Task<IActionResult> GetRecommendations()
        {
            // Read the authenticated user's ID
            string? userIdClaim =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized();
            }

            // Retrieve the user's preferences
            var preferences = await _dataService.GetUserPreferencesAsync(userId);

            if (preferences == null)
            {
                return NotFound("User preferences not found.");
            }

		
            // Retrieve stored tourism content
            var contents = await _dataService.GetTourismContentsAsync();
		
            // Deserialize the user's selected interests
            List<string> interests =
                JsonSerializer.Deserialize<List<string>>(preferences.Interests)
                ?? new List<string>();

	// Rank content and include fallback recommendations
            var recommendations = _scoringService.ApplyFallback(
                contents,
                interests);

            return Ok(recommendations);        
	}
    }
}