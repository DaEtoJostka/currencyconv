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

    private static readonly string[] _dateFormats = { 
        "dd.MM.yyyy", "dd.MM.yy", 
        "dd/MM/yyyy", "dd/MM/yy",
        "dd MM yyyy", "dd MM yy",
        "dd-MM-yyyy", "dd-MM-yy",
        "yyyy-MM-dd", "d.M.yyyy", "d.M.yy"
    };

    public MainViewModel(ICbrService cbrService)
    {
        _cbrService = cbrService;
        SelectedDate = DateTime.Today; // По умолчанию
        DateInputText = SelectedDate.ToString("dd.MM.yyyy");
        
        // Восстановление последнего ввода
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

    partial void OnSelectedDateChanged(DateTime value)
    {
        // При изменении SelectedDate мы обновляем текст только в том случае, если текущий текст
        // не соответствует той же дате (чтобы не перезаписывать краткий формат пользователя).
        bool shouldUpdateText = true;

        if (!string.IsNullOrWhiteSpace(DateInputText) &&
            DateTime.TryParseExact(DateInputText, _dateFormats, 
            System.Globalization.CultureInfo.InvariantCulture, 
            System.Globalization.DateTimeStyles.None, out DateTime currentParsedDate))
        {
             if (currentParsedDate.Date == value.Date)
             {
                 shouldUpdateText = false;
             }
        }

        if (shouldUpdateText)
        {
            var newText = value.ToString("dd.MM.yyyy");
            if (DateInputText != newText)
            {
                DateInputText = newText;
            }
        }

        Preferences.Set("LastSelectedDate", value);
        LoadDataCommand.ExecuteAsync(null);
    }

    [ObservableProperty]
    private string _dateInputText;

    partial void OnDateInputTextChanged(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return;

        if (DateTime.TryParseExact(value, _dateFormats, 
            System.Globalization.CultureInfo.InvariantCulture, 
            System.Globalization.DateTimeStyles.None, out DateTime validDate))
        {
            if (SelectedDate.Date != validDate.Date)
            {
                SelectedDate = validDate;
            }
        }
    }

    [ObservableProperty]
    private string _actualDateMessage = "Select date";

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
        // Проверка предпочтений по дате только при первой загрузке, но спецификация говорит "LastSelectedDate"
        // Предположим, что мы загружаем дату из настроек при инициализации, а здесь просто используем SelectedDate.
        
        // На самом деле, загрузим настройки в init, если они не загружены.
        
        var data = await _cbrService.GetRatesAsync(SelectedDate);
        if (data == null)
        {
            ActualDateMessage = "Ошибка загрузки данных";
            return;
        }

        ActualDateMessage = $"Currency on {data.Date:dd.MM.yyyy}";

        // Преобразование в список валют
        var list = new List<Currency>();
        
        // Добавление RUB вручную в качестве базовой валюты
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
        // Значение_в_RUB = Сумма * (Значение / Номинал)
        // Результат = Значение_в_RUB / (Целевое_Значение / Целевой_Номинал)

        if (source == null || target == null) return 0;

        decimal sourceRate = source.Value / source.Nominal;
        decimal targetRate = target.Value / target.Nominal;

        decimal valueInRub = amount * sourceRate;
        return valueInRub / targetRate;
    }

    /* Частичный метод перенесен в область определения свойств */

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
        // Избегаем двойного запуска, если дата совпадает
        if (SelectedDate != savedDate)
            SelectedDate = savedDate;
        else 
            await LoadDataAsync();
    }
}
