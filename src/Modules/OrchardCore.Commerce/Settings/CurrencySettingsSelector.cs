using Microsoft.Extensions.Options;
using OrchardCore.Commerce.Abstractions;
using OrchardCore.Commerce.MoneyDataType;
using OrchardCore.Commerce.MoneyDataType.Abstractions;

namespace OrchardCore.Commerce.Settings;

public class CurrencySettingsSelector : ICurrencySelector
{
    private readonly IMoneyService _moneyService;
    private readonly CurrencySettings? _options;

    public ICurrency CurrentDisplayCurrency => _moneyService.GetCurrency(_options?.CurrentDisplayCurrency);

    public CurrencySettingsSelector(IOptions<CurrencySettings> options, IMoneyService moneyService)
    {
        _moneyService = moneyService;
        _options = options.Value;
    }
}
