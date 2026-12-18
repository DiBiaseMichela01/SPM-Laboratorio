
using System.Text.Json;
using SPM.Tourism.Api.DTOs;
using SPM.Tourism.Api.Models;

namespace SPM.Tourism.Api.Services
{
    public class UserProfileService
    {
        public UserPreferences BuildProfile(
            int userId,
            UserPreferencesRequest request)
        {
            // Build the user profile from questionnaire answers
            return new UserPreferences
            {
                UserId = userId,
                Interests = JsonSerializer.Serialize(request.Interests),
                TravelStyle = request.TravelStyle,
                TimeAvailability = request.TimeAvailability
            };
        }
    }
}
