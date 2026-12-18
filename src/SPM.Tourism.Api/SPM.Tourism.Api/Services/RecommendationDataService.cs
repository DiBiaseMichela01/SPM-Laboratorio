using Microsoft.EntityFrameworkCore;
using SPM.Tourism.Api.Data;
using SPM.Tourism.Api.Models;

namespace SPM.Tourism.Api.Services
{
    public class RecommendationDataService
    {
        private readonly ApplicationDbContext _context;

         // Get the database context
        public RecommendationDataService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Retrieve preferences for a specific user
        public async Task<UserPreferences?> GetUserPreferencesAsync(int userId)
        {
            return await _context.UserPreferences
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.UserId == userId);
        }


        // Retrieve all stored tourism content
        public async Task<List<TourismContent>> GetTourismContentsAsync()
        {
            return await _context.TourismContents
                .AsNoTracking()
                .ToListAsync();
        }

    }
}
