using System.Net.Http.Json;
using System.Text.Json;
using currencyconv.Models;
using Microsoft.Maui.Storage;

namespace currencyconv.Services;

public class CbrService : ICbrService
{
    private readonly HttpClient _httpClient;
    private const string LatestUrl = "https://www.cbr-xml-daily.ru/daily_json.js";
    private const string ArchiveUrlFormat = "https://www.cbr-xml-daily.ru/archive/{0:yyyy}/{0:MM}/{0:dd}/daily_json.js";
    private const int MaxRetries = 14;

    public CbrService()
    {
        _httpClient = new HttpClient();
    }

    public async Task<CbrResponse?> GetRatesAsync(DateTime date)
    {
        // Try to fetch data, decrementing date on failure
        for (int i = 0; i < MaxRetries; i++)
        {
            DateTime targetDate = date.AddDays(-i);
            string url = IsToday(targetDate) ? LatestUrl : string.Format(ArchiveUrlFormat, targetDate);

            try
            {
                var response = await _httpClient.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    var data = JsonSerializer.Deserialize<CbrResponse>(json);
                    
                    if (data != null)
                    {
                        // Cache successful fetch
                        Preferences.Set("CachedJsonData", json);
                        return data;
                    }
                }
            }
            catch (Exception)
            {
                // Network error, continue to try fallback if strictly network related, 
                // but usually network error means we are offline.
                // If offline, we should break and use cache.
                // However, the spec says "Historical Fall-back: If a requested date returns no data (404 or missing)..."
                // It separately says "Offline Simulation: Use CachedJsonData if HttpClient throws a networking exception."
                
                // So if it's a 404, we continue loop. If it's exception, we likely break to use cache.
                break;
            }
        }

        // If we fail after retries or exception, try cache
        string cachedJson = Preferences.Get("CachedJsonData", string.Empty);
        if (!string.IsNullOrEmpty(cachedJson))
        {
            try 
            {
                return JsonSerializer.Deserialize<CbrResponse>(cachedJson);
            }
            catch
            {
                // Cache corrupted
                return null;
            }
        }

        return null;
    }

    private bool IsToday(DateTime date)
    {
        return date.Date == DateTime.Today;
    }
}
