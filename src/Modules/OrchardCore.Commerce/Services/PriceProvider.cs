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
        var pricePartsList = productPart.ContentItem.OfType<PricePart>().ToList();
        var priceParts = pricePartsList.AsEnumerable();

        // Handle when there is no hard set currency in the settings.
        if (currency.CurrencyIsoCode == Currency.UnspecifiedCurrency.CurrencyIsoCode)
        {
            if (pricePartsList.Count == 1)
            {
                return item.WithPrices([new PrioritizedPrice(0, pricePartsList[0].Price)]);
            }

            var displayCurrency = Currency.FromCulture(CultureInfo.CurrentUICulture).CurrencyIsoCode;
            var defaultCurrency = _moneyService.DefaultCurrency.CurrencyIsoCode;
            priceParts = priceParts.OrderBy(pricePart => pricePart.Price.Currency.CurrencyIsoCode switch
            {
                { } displayValue when displayValue == displayCurrency => 0,
                { } defaultValue when defaultValue == defaultCurrency => 1,
                CurrencySettings.DefaultValue => 2,
                _ => 3,
            });
        }
        else
        {
            priceParts = priceParts
                .Where(pricePart => pricePart.Price.Currency.Equals(currency));
        }

        var newPrices = priceParts
            .Reverse()
            .Select((pricePart, index) => new PrioritizedPrice(index, pricePart.Price))
            .Reverse();
        return item.WithPrices(newPrices);
    }
}
