using System.Text.Json;
using SPM.Tourism.Api.Models;

namespace SPM.Tourism.Api.Services;

public class TourismContentImportService
{
    private readonly TourismApiService _apiService;
    private readonly TourismContentStorageService _storageService;
    private readonly ILogger<TourismContentImportService> _logger;

    public TourismContentImportService(
        TourismApiService apiService,
        TourismContentStorageService storageService,
    ILogger<TourismContentImportService> logger)
    {
        _apiService = apiService;
        _storageService = storageService;
        _logger = logger;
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

            List<JsonElement> items;

            try
            {
                // Retrieve all records for the category
                items = await _apiService.GetAllPagesAsync(category);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogWarning(ex, "API request failed for {Category}", category);
                continue;
            }
            catch (TaskCanceledException ex)
            {
                _logger.LogWarning(ex, "API request timed out for {Category}", category);
                continue;
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(ex, "Invalid JSON for {Category}", category);
                continue;
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Missing JSON field for {Category}", category);
                continue;
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning(ex, "Unexpected JSON structure for {Category}", category);
                continue;
            }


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

