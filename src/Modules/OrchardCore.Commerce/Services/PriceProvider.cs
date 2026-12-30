using OrchardCore.Commerce.Abstractions;
using OrchardCore.Commerce.Abstractions.Models;
using OrchardCore.Commerce.Extensions;
using OrchardCore.Commerce.Models;
using OrchardCore.Commerce.MoneyDataType;
using OrchardCore.Commerce.MoneyDataType.Abstractions;
using OrchardCore.Commerce.Settings;
using OrchardCore.ContentManagement;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace OrchardCore.Commerce.Services;

/// <summary>
/// A simple price provider that obtains a price from a product by looking for a <c>PricePart</c>.
/// </summary>
public class PriceProvider : IPriceProvider
{
    private readonly IProductService _productService;
    private readonly IMoneyService _moneyService;

    public int Order => 0;

    public PriceProvider(
        IProductService productService,
        IMoneyService moneyService)
    {
        _productService = productService;
        _moneyService = moneyService;
    }

    public async Task<IList<ShoppingCartItem>> UpdateAsync(IList<ShoppingCartItem> model)
    {
        var skuProducts = await _productService.GetSkuProductsAsync(model);

        return model
            .Select(item => skuProducts.TryGetValue(item.ProductSku, out var productPart)
                ? AddPriceToShoppingCartItem(item, productPart)
                : item)
            .ToList();
    }

    public async Task<bool> IsApplicableAsync(IList<ShoppingCartItem> model)
    {
        var skuProducts = await _productService.GetSkuProductsAsync(model);

        return model.All(item =>
            skuProducts.TryGetValue(item.ProductSku, out var productPart) &&
            productPart.ContentItem.Has<PricePart>());
    }

    private ShoppingCartItem AddPriceToShoppingCartItem(ShoppingCartItem item, ProductPart productPart)
    {
        var currency = _moneyService.CurrentDisplayCurrency;
        var priceParts = productPart.ContentItem.OfType<PricePart>().ToList();
        IEnumerable<PrioritizedPrice> newPrices;

        // Handle when there is no hard set currency in the settings.
        if (currency.CurrencyIsoCode == Currency.UnspecifiedCurrency.CurrencyIsoCode)
        {
            if (priceParts.Count == 1)
            {
                return item.WithPrices([new PrioritizedPrice(0, priceParts[0].Price)]);
            }

            var displayCurrency = Currency.FromCulture(CultureInfo.CurrentUICulture).CurrencyIsoCode;
            var defaultCurrency = _moneyService.DefaultCurrency.CurrencyIsoCode;
            newPrices = priceParts.Select(pricePart => new PrioritizedPrice(
                pricePart.Price.Currency.CurrencyIsoCode switch
                {
                    { } displayValue when displayValue == displayCurrency => 0,
                    { } defaultValue when defaultValue == defaultCurrency => 10,
                    CurrencySettings.DefaultValue => 20,
                    _ => 30,
                },
                pricePart.Price));
        }
        else
        {
            newPrices = priceParts
                .Where(pricePart => pricePart.Price.Currency.Equals(currency))
                .Select(pricePart => new PrioritizedPrice(0, pricePart.Price));
        }

        return item.WithPrices(newPrices);
    }
}
