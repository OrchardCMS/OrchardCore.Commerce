using Microsoft.AspNetCore.Http;
using OrchardCore.Commerce.Abstractions.Abstractions;
using OrchardCore.Commerce.Abstractions.Models;
using System.Threading.Tasks;

namespace OrchardCore.Commerce.Events;

public class UserSettingsCheckoutEvents : ICheckoutEvents
{
    private readonly IHttpContextAccessor _hca;
    public UserSettingsCheckoutEvents(IHttpContextAccessor hca) =>
        _hca = hca;

    public async Task OrderCreatingAsync(OrderPart orderPart, string? shoppingCartId)
    {
        if (_hca.HttpContext is not { } context) return;

        if (await context.GetUserAddressAsync() is { } userAddresses)
        {
            orderPart.BillingAddress.Address = userAddresses.GetSafeBillingAddress();
            orderPart.ShippingAddress.Address = userAddresses.GetSafeShippingAddress();
            orderPart.BillingAndShippingAddressesMatch.Value = userAddresses.BillingAndShippingAddressesMatch.Value;
        }

        if (await context.GetUserDetailsAsync() is { } userDetails)
        {
            orderPart.Phone.Text = userDetails.PhoneNumber.Text;
            orderPart.VatNumber.Text = userDetails.VatNumber.Text;
            orderPart.IsCorporation.Value = userDetails.IsCorporation.Value;
        }
    }
}
