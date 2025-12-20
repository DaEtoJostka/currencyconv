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
        // Попытка получения данных, уменьшение даты при неудаче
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
                        // Кэширование успешного получения данных
                        Preferences.Set("CachedJsonData", json);
                        return data;
                    }
                }
            }
            catch (Exception)
            {
                // Сетевая ошибка, продолжаем попытки, если это строго сетевая ошибка, 
                // но обычно сетевая ошибка означает, что мы оффлайн.
                // Если мы оффлайн, следует прерваться и использовать кэш.
                // Однако спецификация гласит "Исторический откат: если запрошенная дата не возвращает данных (404 или отсутствуют)..."
                // Отдельно сказано "Симуляция оффлайн: использование CachedJsonData, если HttpClient выдает сетевое исключение."
                
                // Поэтому, если это 404, продолжаем цикл. Если исключение, вероятно, прерываемся для использования кэша.
                break;
            }
        }

        // Если попытки не удались или возникло исключение, пробуем кэш
        string cachedJson = Preferences.Get("CachedJsonData", string.Empty);
        if (!string.IsNullOrEmpty(cachedJson))
        {
            try 
            {
                return JsonSerializer.Deserialize<CbrResponse>(cachedJson);
            }
            catch
            {
                // Кэш поврежден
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
