using Microsoft.Extensions.Options;
using OrchardCore.Commerce.Abstractions;
using OrchardCore.Commerce.MoneyDataType.Abstractions;
using System;

namespace OrchardCore.Commerce.Settings;

public class CurrencySettingsSelector : ICurrencySelector
{
    private readonly Lazy<IMoneyService> _moneyService;
    private readonly CurrencySettings? _options;

    public ICurrency? CurrentDisplayCurrency =>
        _moneyService.Value.GetCurrency(_options?.CurrentDisplayCurrency);

    public CurrencySettingsSelector(IOptions<CurrencySettings> options, Lazy<IMoneyService> moneyService)
    {
        _moneyService = moneyService;
        _options = options.Value;
    }
}
