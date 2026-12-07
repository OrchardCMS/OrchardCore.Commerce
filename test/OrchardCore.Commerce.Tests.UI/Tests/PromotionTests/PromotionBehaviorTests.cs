using Lombiq.Tests.UI.Extensions;
using Lombiq.Tests.UI.Services;
using OpenQA.Selenium;
using OrchardCore.Commerce.Tests.UI.Tests.TaxTests;
using Shouldly;
using Xunit;
using static OrchardCore.Commerce.Tests.UI.Constants.ContentItemIds;

namespace OrchardCore.Commerce.Tests.UI.Tests.PromotionTests;

public class PromotionBehaviorTests : UITestBase
{
    public const string PriceFieldCssSelector = ".price-part-price-field-value";

    public PromotionBehaviorTests(ITestOutputHelper testOutputHelper)
        : base(testOutputHelper)
    {
    }

    [Fact]
    public Task GlobalDiscountShouldOnlyAppearAfterAuthenticated() =>
        RunAsync(
            async context =>
            {
                async Task CheckDiscountPresenceAsync(bool hasNewPrice)
                {
                    await context.GoToContentItemByIdAsync(TestProduct);
                    context.Exists(By.ClassName("price-part-price-field-value"));
                    context.CheckExistence(By.CssSelector($"{PriceFieldCssSelector} del"), hasNewPrice);
                }

                await context.ExecuteRecipeDirectlyAsync("OrchardCore.Commerce.Samples.GlobalDiscount");

                await CheckDiscountPresenceAsync(hasNewPrice: false);
                await context.SignInDirectlyAsync();
                await CheckDiscountPresenceAsync(hasNewPrice: true);
            });

    [Fact]
    public Task DiscountShouldProperlyAppearOnDiscountedProduct() =>
        RunAsync(
            async context =>
            {
                const string FullPrice = "$5.00";
                const string DiscountedPrice = "$3.00";

                // Discount should appear on discounted product's page.
                await context.GoToRelativeUrlAsync("/testdiscountedproduct");
                context.Get(By.CssSelector($"{PriceFieldCssSelector} > del")).Text.ShouldBe(FullPrice);
                context.Get(By.CssSelector($"{PriceFieldCssSelector} > span")).Text.ShouldBe(DiscountedPrice);
                await context.ClickReliablyOnSubmitAsync();

                // Discount should appear in cart when discounted product is the only item in the cart.
                context.Get(By.CssSelector(".shopping-cart-table-unit-price")).Text.ShouldBe(DiscountedPrice);

                // Old price should be shown in cart.
                context.Get(By.CssSelector(".shopping-cart-table-old-price > del")).Text.ShouldBe(FullPrice);

                // Discount should appear in cart when discounted product is not the only item in the cart.
                await context.GoToRelativeUrlAsync("/testproduct");
                await context.ClickReliablyOnSubmitAsync();
                context.Get(By.CssSelector(".shopping-cart-table-unit-price")).Text.ShouldBe(DiscountedPrice);

                // Old price should be shown for discounted product in cart when the cart contains a full-price item too.
                context.Get(By.CssSelector(".shopping-cart-table-old-price > del")).Text.ShouldBe(FullPrice);

                // Total should reflect discount as well.
                context.Get(By.CssSelector(".shopping-cart-table-totals > div")).Text.ShouldBe("$8.00");

                // Discount should still appear on discounted product's page when the cart contains a full-price item.
                await context.GoToRelativeUrlAsync("/testdiscountedproduct");
                context.Get(By.CssSelector($"{PriceFieldCssSelector} > del")).Text.ShouldBe(FullPrice);
                context.Get(By.CssSelector($"{PriceFieldCssSelector} > span")).Text.ShouldBe(DiscountedPrice);
            });

    [Fact]
    public Task TaxedAndDiscountedProductShouldRespectPriceDisplaySettings() =>
        RunAsync(
            async context =>
            {
                const string OldNetPrice = "$16.67";
                const string NewNetPrice = "$15.00";
                const string OldGrossPrice = "$20.00";
                const string NewGrossPrice = "$18.00";

                await context.SignInDirectlyAsync();

                // Configure Test Discounted Product with Gross Price = 20.00 and Tax Rate = 20%.
                await context.GoToContentItemEditorByIdAsync("testdiscountedproduct000");
                await context.ClickReliablyOnAsync(By.XPath("//label[contains(., 'Gross Price')]"));
                await context.FillInWithRetriesAsync(By.Id(TaxBehaviorTests.GrossPriceId), "20");
                await context.FillInWithRetriesAsync(By.Id(TaxBehaviorTests.TaxRateId), "20");
                await context.ClickPublishAsync();
                context.ShouldBeSuccess();

                // Add discounted product to cart once.
                await context.GoToRelativeUrlAsync("/testdiscountedproduct");
                await context.ClickReliablyOnSubmitAsync();

                async Task SetPriceDisplaySettingsAsync(bool useNetPriceDisplay, bool useGrossPriceDisplay)
                {
                    await context.GoToAdminRelativeUrlAsync("/Settings/PriceDisplay");
                    await context.SetCheckboxValueAsync(
                        By.CssSelector("input[id$='UseNetPriceDisplay'][type='checkbox']"),
                        useNetPriceDisplay);
                    await context.SetCheckboxValueAsync(
                        By.CssSelector("input[id$='UseGrossPriceDisplay'][type='checkbox']"),
                        useGrossPriceDisplay);
                    await context.ClickReliablyOnAsync(By.ClassName("save"));
                    context.ShouldBeSuccess("Site settings updated successfully.");
                }

                // 1. Only Net Price Display enabled.
                await SetPriceDisplaySettingsAsync(useNetPriceDisplay: true, useGrossPriceDisplay: false);

                // Verify Product Summary (homepage product list) shows Net Price with discount and hides Gross Price.
                await context.GoToHomePageAsync();
                var summarySelector = ".content-product:has(a[href*='testdiscountedproduct'])";
                context.Get(By.CssSelector($"{summarySelector} .field-name-price-part-price-field .field-type-pricefield-title"))
                    .Text.Trim().ShouldBe("Net Price:");
                context.Get(By.CssSelector($"{summarySelector} {PriceFieldCssSelector} > del")).Text.ShouldBe(OldNetPrice);
                context.Get(By.CssSelector($"{summarySelector} {PriceFieldCssSelector} > span")).Text.ShouldBe(NewNetPrice);
                context.Missing(By.CssSelector($"{summarySelector} .tax-rate-gross-price-value, {summarySelector} .tax-part-gross-price-value"));
                context.Missing(By.CssSelector($"{summarySelector} .field-name-discount-part-new-price"));

                await context.GoToRelativeUrlAsync("/testdiscountedproduct");
                context.Get(By.CssSelector(".field-name-price-part-price-field .field-type-pricefield-title"))
                    .Text.Trim().ShouldBe("Net Price:");
                context.Get(By.CssSelector($"{PriceFieldCssSelector} > del")).Text.ShouldBe(OldNetPrice);
                context.Get(By.CssSelector($"{PriceFieldCssSelector} > span")).Text.ShouldBe(NewNetPrice);
                context.Missing(By.CssSelector(".tax-rate-gross-price-value, .tax-part-gross-price-value"));

                await context.GoToCartAsync();
                context.GetAll(By.CssSelector(".shopping-cart-table thead th"))
                    .Select(header => header.Text.Trim())
                    .ShouldBe(["Product", "Quantity", "Old Price", "Net Price", "Action"]);
                context.Get(By.CssSelector(".shopping-cart-table-old-price > del")).Text.ShouldBe(OldNetPrice);
                context.Get(By.CssSelector(".shopping-cart-table-unit-price")).Text.ShouldBe(NewNetPrice);
                context.Get(By.CssSelector(".shopping-cart-table-totals > p")).Text.Trim()
                    .ShouldBe($"Net Price: {NewNetPrice}");

                // 2. Both Net Price and Gross Price Display enabled.
                await SetPriceDisplaySettingsAsync(useNetPriceDisplay: true, useGrossPriceDisplay: true);

                await context.GoToRelativeUrlAsync("/testdiscountedproduct");
                context.Get(By.CssSelector($"{PriceFieldCssSelector} > del")).Text.ShouldBe(OldNetPrice);
                context.Get(By.CssSelector($"{PriceFieldCssSelector} > span")).Text.ShouldBe(NewNetPrice);
                context.Get(By.CssSelector(".tax-rate-gross-price-value > del, .tax-part-gross-price-value > del"))
                    .Text.ShouldBe(OldGrossPrice);
                context.Get(By.CssSelector(".tax-rate-gross-price-value > span, .tax-part-gross-price-value > span"))
                    .Text.ShouldBe(NewGrossPrice);

                await context.GoToCartAsync();
                context.GetAll(By.CssSelector(".shopping-cart-table thead th"))
                    .Select(header => header.Text.Trim())
                    .ShouldBe(["Product", "Quantity", "Old Price", "Net Price", "Gross Price", "Action"]);
                var oldPriceText = context.Get(By.CssSelector(".shopping-cart-table-old-price")).Text.Trim();
                oldPriceText.ShouldContain($"Net Price: {OldNetPrice}");
                oldPriceText.ShouldContain($"Gross Price: {OldGrossPrice}");
                context.Get(By.CssSelector(".shopping-cart-table-totals > p")).Text.Trim()
                    .ShouldBe($"Net Price: {NewNetPrice}｜Gross Price: {NewGrossPrice}");

                // 3. Only Gross Price Display enabled.
                await SetPriceDisplaySettingsAsync(useNetPriceDisplay: false, useGrossPriceDisplay: true);

                await context.GoToRelativeUrlAsync("/testdiscountedproduct");
                context.Missing(By.CssSelector(PriceFieldCssSelector));
                context.Get(By.CssSelector(".tax-rate-gross-price-value > del, .tax-part-gross-price-value > del"))
                    .Text.ShouldBe(OldGrossPrice);
                context.Get(By.CssSelector(".tax-rate-gross-price-value > span, .tax-part-gross-price-value > span"))
                    .Text.ShouldBe(NewGrossPrice);

                await context.GoToCartAsync();
                context.GetAll(By.CssSelector(".shopping-cart-table thead th"))
                    .Select(header => header.Text.Trim())
                    .ShouldBe(["Product", "Quantity", "Old Price", "Gross Price", "Action"]);
                context.Get(By.CssSelector(".shopping-cart-table-old-price > del")).Text.ShouldBe(OldGrossPrice);
                context.Get(By.CssSelector(".shopping-cart-table-unit-price")).Text.ShouldBe(NewGrossPrice);
                context.Get(By.CssSelector(".shopping-cart-table-totals > p")).Text.Trim()
                    .ShouldBe($"Gross Price: {NewGrossPrice}");
            });
}
