using System.Text.Json.Serialization;

namespace OrchardCore.Commerce.Models;

public class PriceDisplaySettings
{
    public bool UseNetPriceDisplay { get; set; }
    public bool UseGrossPriceDisplay { get; set; }

    /// <summary>
    /// Gets the effective net and gross price visibility flags when taxes apply.
    /// When neither option is enabled, gross price is shown by default.
    /// </summary>
    [JsonIgnore]
    public (bool ShowNet, bool ShowGross) EffectiveDisplayFlags =>
        (UseNetPriceDisplay, UseGrossPriceDisplay || !UseNetPriceDisplay);
}
