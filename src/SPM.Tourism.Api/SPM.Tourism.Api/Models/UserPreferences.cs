
namespace SPM.Tourism.Api.Models
{
    public class UserPreferences
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public User User { get; set; } = null!;

        public string Interests { get; set; } = "[]";

        public string TravelStyle { get; set; } = string.Empty;

        public string TimeAvailability { get; set; } = string.Empty;
    }
}
