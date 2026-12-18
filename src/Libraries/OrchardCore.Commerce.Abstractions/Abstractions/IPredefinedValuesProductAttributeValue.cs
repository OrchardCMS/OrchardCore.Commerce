using OrchardCore.Commerce.Abstractions.ProductAttributeValues;
using System.Diagnostics.CodeAnalysis;

namespace OrchardCore.Commerce.Abstractions.Abstractions;

/// <summary>
/// Represents a predefined <see cref="IProductAttributeValue"/> with no type specified.
/// </summary>
public interface IPredefinedValuesProductAttributeValue : IProductAttributeValue
{
    /// <summary>
    /// Gets a predefined value a product attribute field can take.
    /// </summary>
    public object? UntypedPredefinedValue { get; }
}

/// <summary>
/// Represents a predefined <see cref="IProductAttributeValue"/> with of type <typeparamref name="T"/>.
/// </summary>
/// <typeparam name="T">The type of <see cref="PredefinedValue"/>.</typeparam>
[SuppressMessage(
    "Major Code Smell",
    "S2326:Unused type parameters should be removed",
    Justification = $"Used as a marker to tie it together with the matching {nameof(BaseProductAttributeValue<>)}.")]
public interface IPredefinedValuesProductAttributeValue<out T> : IPredefinedValuesProductAttributeValue
{
    /// <summary>
    /// Gets a predefined value a product attribute field can take.
    /// </summary>
    public string? PredefinedValue { get; }
}
