using System.Diagnostics.CodeAnalysis;

namespace OrchardCore.Commerce.Settings;

/// <summary>
/// Basic settings for the commerce module.
/// </summary>
public class CurrencySettings
{
    public const string DefaultValue = "USD";

    /// <summary>
    /// Gets or sets the default currency ISO code.
    /// </summary>
    [NotNull]
    public string? DefaultCurrency
    {
        get => string.IsNullOrWhiteSpace(field) ? DefaultValue : field;
        set;
    }

    [NotNull]
    public string? CurrentDisplayCurrency
    {
        get => string.IsNullOrWhiteSpace(field) ? DefaultValue : field;
        set;
    }
}
