using System;

namespace MakePay.Unity
{
    [Serializable]
    public sealed class MakePayCheckoutSessionResponse
    {
        public string checkoutUrl;
        public string sessionId;
        public string paymentId;
        public string externalId;
        public string expiresAt;

        public bool IsValid
        {
            get { return !string.IsNullOrWhiteSpace(checkoutUrl); }
        }
    }
}
