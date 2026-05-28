using NUnit.Framework;

namespace MakePay.Unity.Tests
{
    public sealed class MakePayCheckoutTests
    {
        [Test]
        public void BuildReturnUrlIncludesExternalId()
        {
            var url = MakePayCheckout.BuildReturnUrl("makepay-demo", "checkout/return", "order 123");

            Assert.AreEqual("makepay-demo://checkout/return?external_id=order%20123", url);
        }

        [Test]
        public void TrustedCheckoutUrlAllowsMakePayHosts()
        {
            Assert.IsTrue(MakePayCheckout.IsTrustedMakePayCheckoutUrl("https://checkout.makepay.io/pay/abc"));
            Assert.IsFalse(MakePayCheckout.IsTrustedMakePayCheckoutUrl("http://checkout.makepay.io/pay/abc"));
            Assert.IsFalse(MakePayCheckout.IsTrustedMakePayCheckoutUrl("https://example.com/pay/abc"));
        }

        [Test]
        public void CheckoutResultParsesStatusAndIdentifiers()
        {
            MakePayCheckoutResult result;
            var parsed = MakePayCheckoutResult.TryParse("makepay-demo://makepay/return?status=paid&payment_id=pay_123&external_id=order_456", out result);

            Assert.IsTrue(parsed);
            Assert.AreEqual(MakePayCheckoutResultStatus.Paid, result.status);
            Assert.AreEqual("pay_123", result.paymentId);
            Assert.AreEqual("order_456", result.externalId);
            Assert.IsTrue(result.IsPaid);
        }

        [Test]
        public void CheckoutRequestRequiresPositiveAmount()
        {
            var request = new MakePayCheckoutSessionRequest
            {
                externalId = "order_123",
                amountMinor = 0,
                currency = "USD"
            };

            Assert.AreEqual("amountMinor must be greater than zero.", request.Validate());
        }
    }
}
