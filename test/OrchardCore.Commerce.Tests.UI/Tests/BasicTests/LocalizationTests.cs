using Lombiq.Tests.UI.Extensions;
using OpenQA.Selenium;
using OrchardCore.Commerce.Tax.Constants;
using Shouldly;
using Xunit;

namespace OrchardCore.Commerce.Tests.UI.Tests.BasicTests;

public class LocalizationTests : UITestBase
{
    public LocalizationTests(ITestOutputHelper testOutputHelper)
        : base(testOutputHelper)
    {
    }

    [Fact]
    public Task NuGetPackageWithLocalizationShouldApplyTranslatedText() =>
        RunAsync(
            async context =>
            {
                await context.SignInDirectlyAsync();
                await context.EnableFeatureDirectlyAsync(FeatureIds.CustomTaxRates);

                // Switch to another language (Hungarian) in the admin.
                await context.GoToAdminRelativeUrlAsync("/Settings/localization");
                await context.ClickReliablyOnAsync(By.XPath("//tr[td[1]/span[contains(., 'en-US')]]//a[@title='Remove culture']"));
                await context.ClickReliablyOnAsync(By.ClassName("save"));

                // Verify that localized text is visible in the admin navigation menu.
                await context.GoToDashboardAsync();
                await context.ClickReliablyOnAsync(By.Id("settings"));
                await context.ClickReliablyOnAsync(By.Id("settings-commerce"));
                context
                    .Get(By.CssSelector("#settings-commerce a[href$='/Settings/TaxRateSettings']"))
                    .GetTextTrimmed()
                    .ShouldBe("Saját adórések");
            });
}
