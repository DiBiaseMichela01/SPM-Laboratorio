
using SPM.Tourism.Api.Models;

namespace SPM.Tourism.Api.Services;

public class TourismContentImportService
{
    private readonly TourismApiService _apiService;
    private readonly TourismContentStorageService _storageService;

    public TourismContentImportService(
        TourismApiService apiService,
        TourismContentStorageService storageService)
    {
        _apiService = apiService;
        _storageService = storageService;
    }

    public async Task<int> ImportGradaraAsync()
    {
        string[] categories =
        {
            "cultural-institutes-or-sites",
            "public-events",
            "paths",
            "articles"
        };

        int totalInserted = 0;

        foreach (string category in categories)
        {
            // Retrieve all records for the category
            var items = await _apiService.GetAllPagesAsync(category);

            var contents = new List<TourismContent>();

            foreach (var item in items)
            {
                // Validate and transform the record
                TourismContent? content =
                    TourismContentMapper.Map(item, category);

                if (content != null)
                {
                    contents.Add(content);
                }
            }

            // Store only new records
            int inserted = await _storageService.SaveNewContentsAsync(contents);

            totalInserted += inserted;
        }

        return totalInserted;
    }
}

