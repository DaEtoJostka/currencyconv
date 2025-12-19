using currencyconv.Models;

namespace currencyconv.Services;

public interface ICbrService
{
    Task<CbrResponse?> GetRatesAsync(DateTime date);
}
