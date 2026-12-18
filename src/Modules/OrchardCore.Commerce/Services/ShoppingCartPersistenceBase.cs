using OrchardCore.Commerce.Abstractions;
using OrchardCore.Commerce.Abstractions.Helpers;
using OrchardCore.Commerce.Abstractions.Models;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace OrchardCore.Commerce.Services;

public abstract class ShoppingCartPersistenceBase : IShoppingCartPersistence
{
    // Using _ as a separator to avoid separator character conflicts.
    private const string ShoppingCartPrefix = "OrchardCore_Commerce_ShoppingCart";

    private readonly Dictionary<string, JsonObject> _scopeCache = [];

    protected readonly IEnumerable<IShoppingCartEvents> _shoppingCartEvents;

    protected ShoppingCartPersistenceBase(IEnumerable<IShoppingCartEvents> shoppingCartEvents) =>
        _shoppingCartEvents = shoppingCartEvents;

    public async Task<ShoppingCart> RetrieveAsync(string? shoppingCartId)
    {
        shoppingCartId ??= string.Empty;
        var key = GetCacheId(shoppingCartId);

        // JSON object is stored for the sake of deep cloning. This ensures any modification of the returned instance
        // won't propagate back the next time RetrieveAsync is called.
        if (_scopeCache.TryGetValue(key, out var jObject) && jObject.ToObject<ShoppingCart>() is { } parsed)
        {
            return parsed;
        }

        var cart = await RetrieveInnerAsync(key);
        cart.Id = shoppingCartId;

        foreach (var shoppingCartEvent in _shoppingCartEvents.OrderBy(provider => provider.Order))
        {
            cart = await shoppingCartEvent.LoadedAsync(cart) ?? cart;
        }

        _scopeCache[key] = StrictJsonHelpers.ToJsonObject(cart);
        return cart;
    }

    public async Task StoreAsync(ShoppingCart items)
    {
        var key = GetCacheId(items.Id);

        if (await StoreInnerAsync(key, items))
        {
            _scopeCache.Remove(key, out _);
        }
    }

    public async Task RemoveAsync(string? shoppingCartId)
    {
        var key = GetCacheId(shoppingCartId);

        if (await RemoveInnerAsync(key))
        {
            _scopeCache.Remove(key, out _);
        }
    }

    /// <summary>
    /// Retrieves the items using the <see cref="ShoppingCartPersistenceBase"/>-specific <paramref name="key"/>.
    /// </summary>
    /// <param name="key">A prefix and (if set) the shopping cart ID combined.</param>
    /// <returns>The retrieved <see cref="ShoppingCart"/> instance or <see langword="null"/> if none found.</returns>
    protected abstract Task<ShoppingCart> RetrieveInnerAsync(string key);

    /// <summary>
    /// Stores the provided <paramref name="items"/> using the <see cref="ShoppingCartPersistenceBase"/>-specific
    /// <paramref name="key"/>.
    /// </summary>
    /// <param name="key">A prefix and (if set) the shopping cart ID combined.</param>
    /// <param name="items">The shopping cart to be stored.</param>
    /// <returns>
    /// A value indicating whether the cache should be invalidated. This prevents issues if a new value is stored and
    /// then retrieved.
    /// </returns>
    protected abstract Task<bool> StoreInnerAsync(string key, ShoppingCart items);

    /// <summary>
    /// Remove the items using the <see cref="ShoppingCartPersistenceBase"/>-specific <paramref name="key"/>.
    /// </summary>
    /// <param name="key">A prefix and (if set) the shopping cart ID combined.</param>
    /// <returns>A value indicating whether the removal was successful.</returns>
    protected abstract Task<bool> RemoveInnerAsync(string key);
    protected string GetCacheId(string? shoppingCartId) =>
        string.IsNullOrEmpty(shoppingCartId) ? ShoppingCartPrefix : $"{ShoppingCartPrefix}_{shoppingCartId}";
}
