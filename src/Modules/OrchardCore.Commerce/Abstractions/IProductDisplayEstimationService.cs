using OrchardCore.Commerce.Abstractions.ViewModels;
using System.Threading.Tasks;

namespace OrchardCore.Commerce.Abstractions;

/// <summary>
/// Provides per-request cached product price, tax, and discount estimation for display purposes.
/// </summary>
public interface IProductDisplayEstimationService
{
    /// <summary>
    /// Estimates the <see cref="ShoppingCartLineViewModel"/> for the product identified by <paramref name="sku"/>,
    /// caching the result for the current scope.
    /// </summary>
    Task<ShoppingCartLineViewModel> EstimateProductAsync(string sku, bool notifyOnError = false);
}
