using OrchardCore.Commerce.Abstractions.Models;

namespace OrchardCore.Commerce.Payment.Stripe.Endpoints.Models;

public class CreatePaymentIntentWithOrderViewModel
{
    public string? shoppingCartId { get; set; }
    public OrderPart OrderPart { get; set; }
}
