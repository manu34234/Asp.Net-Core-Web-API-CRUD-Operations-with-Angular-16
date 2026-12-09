using Microsoft.EntityFrameworkCore;
using PaymentAPI.Controllers;
using PaymentAPI.Models;
using Xunit;

namespace PaymentAPI.Tests;

public class PaymentDetailControllerTests
{
    [Fact]
    public async Task GetPaymentDetails_returns_saved_payment_details()
    {
        var options = new DbContextOptionsBuilder<PaymentDetailContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var context = new PaymentDetailContext(options);
        context.PaymentDetails.Add(new PaymentDetail
        {
            CardOwnerName = "Test Owner",
            CardNumber = "1234567890123456",
            ExpirationDate = "12/30",
            SecurityCode = "123"
        });
        await context.SaveChangesAsync();

        var controller = new PaymentDetailController(context);
        var result = await controller.GetPaymentDetails();
        var paymentDetails = Assert.IsAssignableFrom<IEnumerable<PaymentDetail>>(result.Value);

        var paymentDetail = Assert.Single(paymentDetails);
        Assert.Equal("Test Owner", paymentDetail.CardOwnerName);
    }
}
