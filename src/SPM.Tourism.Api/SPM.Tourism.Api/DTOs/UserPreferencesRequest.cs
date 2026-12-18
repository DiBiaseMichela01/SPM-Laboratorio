using System.ComponentModel.DataAnnotations;
public class UserPreferencesRequest
{
    [Required]
    [MinLength(1)]
    public List<string> Interests { get; set; } = new();

    [Required]
    public string TravelStyle { get; set; } = string.Empty;

    [Required]
    public string TimeAvailability { get; set; } = string.Empty;
}