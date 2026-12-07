using Lombiq.HelpfulLibraries.OrchardCore.Contents;
using OrchardCore.Commerce.Abstractions;
using OrchardCore.Commerce.Models;
using OrchardCore.Commerce.MoneyDataType;
using OrchardCore.Commerce.Promotion.Extensions;
using OrchardCore.Commerce.Promotion.Models;
using OrchardCore.Commerce.Promotion.ViewModels;
using OrchardCore.ContentManagement;
using OrchardCore.ContentManagement.Display.ContentDisplay;
using OrchardCore.ContentManagement.Display.Models;
using OrchardCore.DisplayManagement.Views;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading.Tasks;

namespace OrchardCore.Commerce.Drivers;

public class DiscountPartDisplayDriver : ContentPartDisplayDriver<DiscountPart>
{
    public override IDisplayResult Edit(DiscountPart part, BuildPartEditorContext context) =>
        Initialize<DiscountPartViewModel>(GetEditorShapeType(context), viewModel =>
            BuildViewModel(viewModel, (DiscountInformation)part, part, newPrice: null));

    [SuppressMessage(
        "Performance",
        "CA1859:Use concrete types when possible for improved performance",
        Justification = "False positive, we pass multiple different types to this method at different times.")]
    private static void BuildViewModel(DiscountPartViewModel model, DiscountInformation discount, IContent content, Amount? newPrice)
    {
        model.ContentItem = content.ContentItem;
        model.Discount = discount;

        if (newPrice != null) model.NewPrice.Amount = newPrice.Value;
    }

    public class StoredDiscountPartDisplayDriver : ContentPartDisplayDriver<ProductPart>
    {
        private readonly IProductDisplayEstimationService _productDisplayEstimationService;

        public StoredDiscountPartDisplayDriver(IProductDisplayEstimationService productDisplayEstimationService) =>
            _productDisplayEstimationService = productDisplayEstimationService;

        public override async Task<IDisplayResult> DisplayAsync(ProductPart part, BuildPartDisplayContext context)
        {
            if (context.DisplayType == CommonContentDisplayTypes.SummaryAdmin) return null;

            var model = await _productDisplayEstimationService.EstimateProductAsync(
                part.Sku,
                notifyOnError: context.DisplayType == CommonContentDisplayTypes.Detail);

            var discounts = model?.AdditionalData.GetDiscounts().ToList();
            if (discounts is not { Count: > 0 }) return null;

            var shapes = discounts
                .Select(discount => Initialize<DiscountPartViewModel>(
                        nameof(DiscountPart),
                        viewModel => BuildViewModel(viewModel, discount, part, newPrice: null))
                    .Location(CommonContentDisplayTypes.Detail, "Content:20")
                    .Location(CommonContentDisplayTypes.Summary, "Content:20"))
                .ToList();

            return new CombinedResult(shapes);
        }
    }
}
