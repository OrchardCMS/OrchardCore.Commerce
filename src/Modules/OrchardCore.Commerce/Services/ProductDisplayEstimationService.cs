using Lombiq.HelpfulLibraries.OrchardCore.Validation;
using Microsoft.AspNetCore.Http;
using OrchardCore.Commerce.Abstractions;
using OrchardCore.Commerce.Abstractions.Abstractions;
using OrchardCore.Commerce.Abstractions.ViewModels;
using OrchardCore.DisplayManagement.Notify;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using FrontendException = Lombiq.HelpfulLibraries.AspNetCore.Exceptions.FrontendException;

namespace OrchardCore.Commerce.Services;

/// <summary>
/// Scoped implementation of <see cref="IProductDisplayEstimationService"/> that caches product estimation results
/// per SKU within a single request.
/// </summary>
public class ProductDisplayEstimationService : IProductDisplayEstimationService
{
    private readonly Dictionary<string, ShoppingCartLineViewModel> _cache = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> _notifiedErrors = new(StringComparer.OrdinalIgnoreCase);
    private readonly IHttpContextAccessor _hca;
    private readonly INotifier _notifier;
    private readonly IShoppingCartHelpers _shoppingCartHelpers;

    public ProductDisplayEstimationService(
        IHttpContextAccessor hca,
        INotifier notifier,
        IShoppingCartHelpers shoppingCartHelpers)
    {
        _hca = hca;
        _notifier = notifier;
        _shoppingCartHelpers = shoppingCartHelpers;
    }

    public async Task<ShoppingCartLineViewModel> EstimateProductAsync(string sku, bool notifyOnError = false)
    {
        if (string.IsNullOrWhiteSpace(sku)) return null;
        if (_cache.TryGetValue(sku, out var cached)) return cached;

        try
        {
            var addresses = _hca.HttpContext is { } httpContext
                ? await httpContext.GetUserAddressAsync()
                : null;

            var model = await _shoppingCartHelpers.EstimateProductAsync(
                shoppingCartId: null,
                sku,
                addresses?.GetSafeShippingAddress(),
                addresses?.GetSafeBillingAddress());

            _cache[sku] = model;
            return model;
        }
        catch (FrontendException exception)
        {
            _cache[sku] = null;

            if (notifyOnError && _notifiedErrors.Add(sku))
            {
                await _notifier.FrontEndErrorAsync(exception);
            }

            return null;
        }
    }
}
