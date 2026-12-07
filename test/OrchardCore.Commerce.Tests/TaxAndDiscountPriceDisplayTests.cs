using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Localization;
using Microsoft.Extensions.Options;
using Moq;
using Moq.AutoMock;
using OrchardCore.Commerce.Abstractions;
using OrchardCore.Commerce.Abstractions.Abstractions;
using OrchardCore.Commerce.Abstractions.Helpers;
using OrchardCore.Commerce.Abstractions.Models;
using OrchardCore.Commerce.Abstractions.ViewModels;
using OrchardCore.Commerce.Events;
using OrchardCore.Commerce.Extensions;
using OrchardCore.Commerce.Models;
using OrchardCore.Commerce.MoneyDataType;
using OrchardCore.Commerce.Promotion.Models;
using OrchardCore.Commerce.Services;
using OrchardCore.Commerce.Tax.Extensions;
using OrchardCore.Commerce.Tax.Models;
using OrchardCore.Commerce.Tests.Fakes;
using OrchardCore.ContentManagement;
using OrchardCore.DisplayManagement.Notify;
using OrchardCore.Localization;
using OrchardCore.Modules;
using OrchardCore.Settings;
using Shouldly;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace OrchardCore.Commerce.Tests;

public class TaxAndDiscountPriceDisplayTests
{
    private static readonly string[] ExpectedUntaxedSkus = ["TESTPRODUCT"];

    [Theory]
    [InlineData(false, false, false, true)]
    [InlineData(true, false, true, false)]
    [InlineData(false, true, false, true)]
    [InlineData(true, true, true, true)]
    public void PriceDisplaySettingsEffectiveFlagsMatchExpectedMatrix(
        bool useNet,
        bool useGross,
        bool expectedShowNet,
        bool expectedShowGross)
    {
        var settings = new PriceDisplaySettings
        {
            UseNetPriceDisplay = useNet,
            UseGrossPriceDisplay = useGross,
        };

        var (showNet, showGross) = settings.EffectiveDisplayFlags;

        showNet.ShouldBe(expectedShowNet);
        showGross.ShouldBe(expectedShowGross);
    }

    [Theory]
    [InlineData(false, false, new[] { "Product", "Quantity", "Gross Price", "Action" })]
    [InlineData(true, false, new[] { "Product", "Quantity", "Net Price", "Action" })]
    [InlineData(false, true, new[] { "Product", "Quantity", "Gross Price", "Action" })]
    [InlineData(true, true, new[] { "Product", "Quantity", "Net Price", "Gross Price", "Action" })]
    public async Task TaxShoppingCartEventsShouldDisplayExpectedHeaders(
        bool useNet,
        bool useGross,
        string[] expectedHeaders)
    {
        var options = new HeadersDisplayNamesOptions();
        var siteService = CreateSiteServiceMock(useNet, useGross);
        var taxEvents = new TaxShoppingCartEvents(
            new TestOptions<HeadersDisplayNamesOptions>(options),
            new HtmlLocalizer<TaxShoppingCartEvents>(new NullHtmlLocalizerFactory()),
            [new LocalTaxProvider(siteService)],
            siteService);

        var line = CreateTaxedAndDiscountedCartLine();
        var headers = LocalizationHelpers.GetLocalizedShoppingCartHeaders(
            new HtmlLocalizer<HeadersDisplayNamesOptions>(new NullHtmlLocalizerFactory()),
            options);

        var (resultHeaders, _) = await taxEvents.DisplayingAsync(new ShoppingCartDisplayingEventContext(
            [line.LinePrice],
            headers,
            [line],
            ShippingAddress: null,
            BillingAddress: null));

        resultHeaders.Select(header => header.Name).ShouldBe(expectedHeaders);
    }

    [Theory]
    [InlineData(false, false, new[] { "Product", "Quantity", "Old Price", "Gross Price", "Action" })]
    [InlineData(true, false, new[] { "Product", "Quantity", "Old Price", "Net Price", "Action" })]
    [InlineData(true, true, new[] { "Product", "Quantity", "Old Price", "Net Price", "Gross Price", "Action" })]
    public async Task TaxAndPromotionShoppingCartEventsShouldSetOldAndDiscountedPrices(
        bool useNet,
        bool useGross,
        string[] expectedHeaders)
    {
        var options = new HeadersDisplayNamesOptions();
        var siteService = CreateSiteServiceMock(useNet, useGross);
        var taxEvents = new TaxShoppingCartEvents(
            new TestOptions<HeadersDisplayNamesOptions>(options),
            new HtmlLocalizer<TaxShoppingCartEvents>(new NullHtmlLocalizerFactory()),
            [new LocalTaxProvider(siteService)],
            siteService);

        var clockMock = new Mock<IClock>();
        clockMock.SetupGet(clock => clock.UtcNow).Returns(DateTime.UtcNow);

        var promotionEvents = new PromotionShoppingCartEvents(
            clockMock.Object,
            new HtmlLocalizer<PromotionShoppingCartEvents>(new NullHtmlLocalizerFactory()),
            new TestOptions<HeadersDisplayNamesOptions>(options),
            new PromotionService([new DiscountProvider()]));

        var line = CreateTaxedAndDiscountedCartLine();
        var headers = LocalizationHelpers.GetLocalizedShoppingCartHeaders(
            new HtmlLocalizer<HeadersDisplayNamesOptions>(new NullHtmlLocalizerFactory()),
            options);

        var (taxedHeaders, taxedLines) = await taxEvents.DisplayingAsync(new ShoppingCartDisplayingEventContext(
            [line.LinePrice],
            headers,
            [line],
            ShippingAddress: null,
            BillingAddress: null));

        var (finalHeaders, finalLines) = await promotionEvents.DisplayingAsync(new ShoppingCartDisplayingEventContext(
            taxedLines.CalculateTotals().ToList(),
            taxedHeaders,
            taxedLines,
            ShippingAddress: null,
            BillingAddress: null));

        finalHeaders.Select(header => header.Name).ShouldBe(expectedHeaders);

        var finalLine = finalLines.Single();
        var (oldNetPrice, oldGrossPrice) = finalLine.AdditionalData.GetOldPrices();

        Math.Round(oldNetPrice.Value, 2).ShouldBe(16.67m);
        oldGrossPrice.ShouldNotBeNull();
        oldGrossPrice.Value.Value.ShouldBe(20.00m);
        Math.Round(finalLine.AdditionalData.GetNetPrice().Value, 2).ShouldBe(15.00m);
        finalLine.AdditionalData.GetGrossPrice().Value.ShouldBe(18.00m);
    }

    [Fact]
    public async Task DisplayEstimationShouldIgnoreMixedTaxItemsInUserCartAndCachePerSku()
    {
        var taxedProduct = CreateTaxedAndDiscountedCartLine().Product.ContentItem.GetOrCreate<ProductPart>();
        var untaxedContentItem = new ContentItem { ContentType = "Product" };
        untaxedContentItem.Weld(new ProductPart { Sku = "TESTPRODUCT" });
        var untaxedProduct = untaxedContentItem.GetOrCreate<ProductPart>();

        var productsBySku = new Dictionary<string, ProductPart>(StringComparer.OrdinalIgnoreCase)
        {
            [taxedProduct.Sku] = taxedProduct,
            [untaxedProduct.Sku] = untaxedProduct,
        };

        var productServiceMock = new Mock<IProductService>();
        productServiceMock
            .Setup(service => service.GetProductsAsync(It.IsAny<IEnumerable<string>>()))
            .ReturnsAsync((IEnumerable<string> skus) => skus.Select(sku => productsBySku[sku]).ToList());

        var siteService = CreateSiteServiceMock(useNetPriceDisplay: true, useGrossPriceDisplay: false);
        var options = new HeadersDisplayNamesOptions();
        var taxEvents = new TaxShoppingCartEvents(
            new TestOptions<HeadersDisplayNamesOptions>(options),
            new HtmlLocalizer<TaxShoppingCartEvents>(new NullHtmlLocalizerFactory()),
            [new LocalTaxProvider(siteService)],
            siteService);

        var cartItems = new List<ShoppingCartItem> { new(quantity: 1, productSku: taxedProduct.Sku) };
        var cartWithTaxedItem = new ShoppingCart(cartItems);

        var mocker = new AutoMocker();
        mocker.Use<IHttpContextAccessor>(new HttpContextAccessor());
        mocker.Use<IPriceService>(new FakePriceService());
        mocker.Use<IProductService>(productServiceMock.Object);
        mocker.Use<IShoppingCartPersistence>(new FakeCartStorage(cartWithTaxedItem));
        mocker.Use<IEnumerable<IShoppingCartEvents>>([taxEvents]);
        mocker.Use<IEnumerable<IProductAttributeProvider>>([]);
        mocker.Use<IEnumerable<IProductEstimationContextUpdater>>([]);
        mocker.Use<IOptions<HeadersDisplayNamesOptions>>(new TestOptions<HeadersDisplayNamesOptions>(options));
        mocker.Use<IHtmlLocalizer<HeadersDisplayNamesOptions>>(
            new HtmlLocalizer<HeadersDisplayNamesOptions>(new NullHtmlLocalizerFactory()));
        mocker.Use<IHtmlLocalizer<ShoppingCartHelpers>>(
            new HtmlLocalizer<ShoppingCartHelpers>(new NullHtmlLocalizerFactory()));

        var helpers = mocker.CreateInstance<ShoppingCartHelpers>();
        var estimationService = new ProductDisplayEstimationService(
            new HttpContextAccessor(),
            Mock.Of<INotifier>(),
            helpers);

        var untaxedFirst = await estimationService.EstimateProductAsync("TESTPRODUCT");
        var untaxedSecond = await estimationService.EstimateProductAsync("TESTPRODUCT");
        var taxedEstimate = await estimationService.EstimateProductAsync("TESTDISCOUNTEDPRODUCT");

        untaxedFirst.ShouldNotBeNull();
        untaxedFirst.ProductSku.ShouldBe("TESTPRODUCT");
        untaxedFirst.AdditionalData.HasGrossPrice().ShouldBeFalse();
        untaxedSecond.ShouldBeSameAs(untaxedFirst);
        taxedEstimate.ShouldNotBeNull();
        taxedEstimate.AdditionalData.HasGrossPrice().ShouldBeTrue();
        productServiceMock.Verify(
            service => service.GetProductsAsync(
                It.Is<IEnumerable<string>>(skus => skus.SequenceEqual(ExpectedUntaxedSkus))),
            Times.Once);
    }

    private static ISiteService CreateSiteServiceMock(bool useNetPriceDisplay, bool useGrossPriceDisplay)
    {
        var priceDisplaySettings = new PriceDisplaySettings
        {
            UseNetPriceDisplay = useNetPriceDisplay,
            UseGrossPriceDisplay = useGrossPriceDisplay,
        };

        var siteMock = new Mock<ISite>();
        siteMock.Setup(site => site.GetOrCreate<PriceDisplaySettings>()).Returns(priceDisplaySettings);
        siteMock.Setup(site => site.GetOrCreate<TaxSettings>()).Returns(new TaxSettings());

        var siteServiceMock = new Mock<ISiteService>();
        siteServiceMock.Setup(service => service.GetSiteSettingsAsync()).ReturnsAsync(siteMock.Object);
        return siteServiceMock.Object;
    }

    private static ShoppingCartLineViewModel CreateTaxedAndDiscountedCartLine()
    {
        var netPrice = new Amount(20m / 1.2m, Currency.UsDollar);
        var contentItem = new ContentItem { ContentType = "Product" };
        contentItem.Weld(new ProductPart { Sku = "TESTDISCOUNTEDPRODUCT" });
        contentItem.Weld(new PricePart { PriceField = { Amount = netPrice } });
        contentItem.Weld(new TaxPart
        {
            GrossPrice = { Amount = new Amount(20m, Currency.UsDollar) },
            TaxRate = { Value = 20m },
        });
        contentItem.Weld(new DiscountPart
        {
            DiscountAmount = { Amount = new Amount(2m, Currency.UsDollar) },
        });

        return new ShoppingCartLineViewModel(new Dictionary<string, IProductAttributeValue>())
        {
            Quantity = 1,
            Product = contentItem.GetOrCreate<ProductPart>(),
            ProductSku = "TESTDISCOUNTEDPRODUCT",
            ProductName = "Test Discounted Product",
            UnitPrice = netPrice,
            LinePrice = netPrice,
        };
    }
}
