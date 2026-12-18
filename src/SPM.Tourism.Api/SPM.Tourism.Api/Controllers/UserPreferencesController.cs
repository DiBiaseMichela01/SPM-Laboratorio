
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SPM.Tourism.Api.Data;
using SPM.Tourism.Api.DTOs;
using SPM.Tourism.Api.Services;

namespace SPM.Tourism.Api.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class UserPreferencesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly UserProfileService _profileService;

        public UserPreferencesController(
            ApplicationDbContext context,
            UserProfileService profileService)
        {
            _context = context;
            _profileService = profileService;
        }

        [HttpPost]
        public async Task<IActionResult> SavePreferences(
            [FromBody] UserPreferencesRequest request)
        {
            // Read the authenticated user's ID
            string? userIdClaim =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized();
            }

            // Build the profile from questionnaire answers
            var profile = _profileService.BuildProfile(userId, request);

            // Update existing preferences or create a new profile
            var existing = await _context.UserPreferences
                .FirstOrDefaultAsync(p => p.UserId == userId);

            if (existing == null)
            {
                _context.UserPreferences.Add(profile);
            }
            else
            {
                existing.Interests = profile.Interests;
                existing.TravelStyle = profile.TravelStyle;
                existing.TimeAvailability = profile.TimeAvailability;
            }

            await _context.SaveChangesAsync();

            return Ok(new { message = "Preferences saved successfully." });
        }

        [HttpGet]
        public async Task<IActionResult> GetPreferences()
        {
            // Read the authenticated user's ID
            string? userIdClaim =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized();
            }

            // Retrieve the authenticated user's preferences
            var preferences = await _context.UserPreferences
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.UserId == userId);

            if (preferences == null)
            {
                return NotFound("User preferences not found.");
            }

            return Ok(new
            {
                interests = System.Text.Json.JsonSerializer
                    .Deserialize<List<string>>(preferences.Interests),
                travelStyle = preferences.TravelStyle,
                timeAvailability = preferences.TimeAvailability
            });
        }

    }
}
