using System.Text.Json.Serialization;

namespace currencyconv.Models;

public class CbrResponse
{
    [JsonPropertyName("Date")]
    public DateTime Date { get; set; }

    [JsonPropertyName("PreviousDate")]
    public DateTime PreviousDate { get; set; }

    [JsonPropertyName("PreviousURL")]
    public string PreviousURL { get; set; } = string.Empty;

    [JsonPropertyName("Timestamp")]
    public DateTime Timestamp { get; set; }

    [JsonPropertyName("Valute")]
    public Dictionary<string, Valute> Valute { get; set; } = new();
}

public class Valute
{
    [JsonPropertyName("ID")]
    public string ID { get; set; } = string.Empty;

    [JsonPropertyName("NumCode")]
    public string NumCode { get; set; } = string.Empty;

    [JsonPropertyName("CharCode")]
    public string CharCode { get; set; } = string.Empty;

    [JsonPropertyName("Nominal")]
    public int Nominal { get; set; }

    [JsonPropertyName("Name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("Value")]
    public decimal Value { get; set; }

    [JsonPropertyName("Previous")]
    public decimal Previous { get; set; }
}

public class Currency
{
    public string CharCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int Nominal { get; set; }
    public decimal Value { get; set; }

    // Помощник для отображения в Picker
    public string DisplayName => $"{CharCode} - {Name}";
}
