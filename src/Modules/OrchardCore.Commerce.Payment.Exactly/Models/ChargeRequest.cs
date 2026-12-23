using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using OrchardCore.Commerce.Abstractions.Abstractions;
using OrchardCore.Commerce.Abstractions.Models;
using OrchardCore.Commerce.MoneyDataType;
using OrchardCore.Commerce.Payment.Abstractions;
using OrchardCore.Commerce.Payment.Controllers;
using OrchardCore.Commerce.Payment.Exactly.Services;
using OrchardCore.Users.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace OrchardCore.Commerce.Payment.Exactly.Models;

public class ChargeRequest : IExactlyRequestAttributes, IExactlyAmount
{
    [JsonIgnore]
    public string Type => "charge";

    public string ProjectId { get; set; }
    public string PaymentMethod { get; set; } = "card";
    public string? Amount { get; set; }
    public string? Currency { get; set; }
    public string ReferenceId { get; set; }
    public string CustomerDescription { get; set; }
    public string ReturnUrl { get; set; }
    public string? CustomerId { get; set; }
    public string? Email { get; set; }
    public int Lifetime { get; set; } = 3600;
    public object Meta { get; set; } = string.Empty;

    // This constructor is only for JSON serialization.
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor.
    [JsonConstructor]
    private ChargeRequest()
    {
    }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor.

    public ChargeRequest(
        string orderId,
        IEnumerable<OrderLineItem> lineItems,
        Amount total,
        User? user,
        string projectId,
        Uri returnUrl)
    {
        if (!returnUrl.IsAbsoluteUri) throw new ArgumentException("The return URL must be absolute.", nameof(returnUrl));
        var descriptionParts = lineItems.Select(item => string.Create(CultureInfo.InvariantCulture, $"{item.Quantity} × {item.FullSku}"));

        ProjectId = projectId;
        ReferenceId = orderId;
        CustomerDescription = string.Join(", ", descriptionParts);
        ReturnUrl = returnUrl.AbsoluteUri;
        CustomerId = user?.UserId;
        Email = user?.Email;
        (Amount, Currency) = this.GetAmountAndCurrency(total);
    }

    public static implicit operator ExactlyRequest<ChargeRequest>(ChargeRequest attributes) =>
        new() { Attributes = attributes };

    public static async Task<ChargeRequest> CreateForCurrentUserAsync(
        OrderPart orderPart,
        HttpContext context,
        Amount? total = null)
    {
        var provider = context.RequestServices;

        var returnUrl = context.ActionTask<PaymentController>(controller => controller.Callback(
            ExactlyPaymentProvider.ProviderName,
            orderPart.ContentItem.ContentItemId,
            shoppingCartId: null));
        var absoluteReturnUrl = new Uri(new Uri(context.Request.GetDisplayUrl()), returnUrl);

        return new ChargeRequest(
            orderPart.ContentItem.ContentItemId,
            orderPart.LineItems,
            total ?? await provider.GetRequiredService<IPaymentService>().GetTotalAsync(shoppingCartId: null),
            await provider.GetRequiredService<IUserService>().GetFullUserAsync(context.User),
            provider.GetRequiredService<IOptionsSnapshot<ExactlySettings>>().Value.ProjectId ?? string.Empty,
            absoluteReturnUrl);
    }
}
