using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using currencyconv.Models;
using currencyconv.Services;
using Microsoft.Maui.Storage;

namespace currencyconv.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly ICbrService _cbrService;

    public MainViewModel(ICbrService cbrService)
    {
        _cbrService = cbrService;
        SelectedDate = DateTime.Today; // Default
        
        // Restore Last Input
        if (decimal.TryParse(Preferences.Get("LastInputValue", "1"), out decimal lastVal))
        {
            Amount = lastVal;
        }
        else
        {
            Amount = 1;
        }
    }

    [ObservableProperty]
    private DateTime _selectedDate;

    [ObservableProperty]
    private string _actualDateMessage = "Select a date";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TargetAmount))]
    private decimal _amount;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TargetAmount))]
    private Currency? _sourceCurrency;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TargetAmount))]
    private Currency? _targetCurrency;

    public decimal TargetAmount
    {
        get
        {
            if (SourceCurrency == null || TargetCurrency == null) return 0;
            return CalculateConversion(Amount, SourceCurrency, TargetCurrency);
        }
    }

    public ObservableCollection<Currency> Currencies { get; } = new();

    [RelayCommand]
    private async Task LoadDataAsync()
    {
        // Check preferences for date only on first load if needed, but spec says "LastSelectedDate"
        // Let's assume we load the date from prefs if it's the initialization, but here we just use SelectedDate.
        
        // Actually, let's load preferences in init if not loaded.
        
        var data = await _cbrService.GetRatesAsync(SelectedDate);
        if (data == null)
        {
            ActualDateMessage = "Failed to load data";
            return;
        }

        ActualDateMessage = $"Курс на {data.Date:dd.MM.yyyy}";

        // Map to Currency list
        var list = new List<Currency>();
        
        // Add RUB manually as base
        list.Add(new Currency 
        { 
            CharCode = "RUB", 
            Name = "Российский рубль", 
            Nominal = 1, 
            Value = 1 
        });

        foreach (var v in data.Valute.Values)
        {
            list.Add(new Currency
            {
                CharCode = v.CharCode,
                Name = v.Name,
                Nominal = v.Nominal,
                Value = v.Value
            });
        }

        Currencies.Clear();
        foreach (var c in list) Currencies.Add(c);

        RestoreSelections();
    }

    private void RestoreSelections()
    {
        string sourceId = Preferences.Get("SourceCurrencyId", "USD");
        string targetId = Preferences.Get("TargetCurrencyId", "RUB");

        SourceCurrency = Currencies.FirstOrDefault(c => c.CharCode == sourceId) ?? Currencies.FirstOrDefault();
        TargetCurrency = Currencies.FirstOrDefault(c => c.CharCode == targetId) ?? Currencies.FirstOrDefault();
    }

    private decimal CalculateConversion(decimal amount, Currency source, Currency target)
    {
        // ValueInRUB = Amount * (Value / Nominal)
        // Result = ValueInRUB / (TargetValue / TargetNominal)

        if (source == null || target == null) return 0;

        decimal sourceRate = source.Value / source.Nominal;
        decimal targetRate = target.Value / target.Nominal;

        decimal valueInRub = amount * sourceRate;
        return valueInRub / targetRate;
    }

    partial void OnSelectedDateChanged(DateTime value)
    {
        Preferences.Set("LastSelectedDate", value);
        LoadDataCommand.ExecuteAsync(null);
    }

    partial void OnAmountChanged(decimal value)
    {
        Preferences.Set("LastInputValue", value.ToString());
    }

    partial void OnSourceCurrencyChanged(Currency? value)
    {
        if (value != null) Preferences.Set("SourceCurrencyId", value.CharCode);
    }

    partial void OnTargetCurrencyChanged(Currency? value)
    {
        if (value != null) Preferences.Set("TargetCurrencyId", value.CharCode);
    }
    
    public async Task InitializeAsync()
    {
        DateTime savedDate = Preferences.Get("LastSelectedDate", DateTime.Today);
        // Avoid double triggering if it's same
        if (SelectedDate != savedDate)
            SelectedDate = savedDate;
        else 
            await LoadDataAsync();
    }
}
