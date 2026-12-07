using Lombiq.HelpfulLibraries.OrchardCore.Contents;
using Microsoft.AspNetCore.Http;
using OrchardCore.Commerce.Abstractions;
using OrchardCore.Commerce.Models;
using OrchardCore.Commerce.Promotion.Extensions;
using OrchardCore.Commerce.Tax.Extensions;
using OrchardCore.Commerce.Tax.Models;
using OrchardCore.Commerce.ViewModels;
using OrchardCore.ContentManagement;
using OrchardCore.ContentManagement.Display.ContentDisplay;
using OrchardCore.ContentManagement.Display.Models;
using OrchardCore.DisplayManagement.Views;
using OrchardCore.Settings;
using System.Linq;
using System.Threading.Tasks;

namespace OrchardCore.Commerce.Drivers;

public class TaxRateTaxPartDisplayDriver : ContentPartDisplayDriver<TaxPart>
{
    private readonly IHttpContextAccessor _hca;
    private readonly IProductDisplayEstimationService _productDisplayEstimationService;
    private readonly ISiteService _siteService;

    public TaxRateTaxPartDisplayDriver(
        IHttpContextAccessor hca,
        IProductDisplayEstimationService productDisplayEstimationService,
        ISiteService siteService)
    {
        _hca = hca;
        _productDisplayEstimationService = productDisplayEstimationService;
        _siteService = siteService;
    }

    public override async Task<IDisplayResult> DisplayAsync(TaxPart part, BuildPartDisplayContext context)
    {
        if (context.DisplayType == CommonContentDisplayTypes.SummaryAdmin ||
            !part.ContentItem.TryGet<ProductPart>(out var product) ||
            _hca.HttpContext is not { } httpContext)
        {
            return null;
        }

        var model = await _productDisplayEstimationService.EstimateProductAsync(
            product.Sku,
            notifyOnError: context.DisplayType == CommonContentDisplayTypes.Detail);

        if (model?.AdditionalData.HasGrossPrice() != true) return null;

        httpContext.Items[$"{nameof(TaxRateTaxPartDisplayDriver)}:{part.ContentItem.ContentItemId}"] = true;

        var (_, showGross) = (await _siteService.GetSettingsAsync<PriceDisplaySettings>() ?? new()).EffectiveDisplayFlags;
        if (!showGross) return null;

        var addresses = await httpContext.GetUserAddressAsync();
        var oldGrossPrice = model.AdditionalData.GetDiscounts().Any()
            ? model.AdditionalData.GetOldPrices().Gross
            : null;

        return Initialize<TaxRateViewModel>("TaxPart_TaxRate_GrossPrice", viewModel =>
            {
                viewModel.Context = new PromotionAndTaxProviderContext(
                    [new(model.Product, model.UnitPrice, model.Quantity, model.AdditionalData.GetDiscounts())],
                    [model.LinePrice],
                    addresses?.GetSafeShippingAddress(),
                    addresses?.GetSafeBillingAddress());
                viewModel.OldGrossPrice = oldGrossPrice;
            })
            .Location(CommonContentDisplayTypes.Detail, CommonLocationNames.Content)
            .Location(CommonContentDisplayTypes.Summary, CommonLocationNames.Content);
    }
}
