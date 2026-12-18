namespace OrchardCore.Commerce.Settings;

/// <summary>
/// Basic settings for the commerce module.
/// </summary>
public class CurrencySettings
{
    public const string DefaultValue = "USD";

    private string? _defaultCurrency;
    private string? _currentDisplayCurrency;

    /// <summary>
    /// Gets or sets the default currency ISO code.
    /// </summary>
    public string DefaultCurrency
    {
        get => string.IsNullOrWhiteSpace(_defaultCurrency) ? DefaultValue : _defaultCurrency;
        set => _defaultCurrency = value;
    }

    public string CurrentDisplayCurrency
    {
        get => string.IsNullOrWhiteSpace(_currentDisplayCurrency) ? DefaultValue : _currentDisplayCurrency;
        set => _currentDisplayCurrency = value;
    }
}
