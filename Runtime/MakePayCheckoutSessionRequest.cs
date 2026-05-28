using System;

namespace MakePay.Unity
{
    [Serializable]
    public sealed class MakePayCheckoutSessionRequest
    {
        public string externalId;
        public long amountMinor;
        public string currency;
        public string description;
        public string customerEmail;
        public string successUrl;
        public string cancelUrl;
        public string metadataJson;

        public string Validate()
        {
            if (string.IsNullOrWhiteSpace(externalId))
            {
                return "externalId is required.";
            }

            if (amountMinor <= 0)
            {
                return "amountMinor must be greater than zero.";
            }

            if (string.IsNullOrWhiteSpace(currency))
            {
                return "currency is required.";
            }

            if (!string.IsNullOrEmpty(successUrl) && !MakePayCheckout.IsHttpUrl(successUrl) && !IsDeepLink(successUrl))
            {
                return "successUrl must be an HTTP(S) URL or a deep link.";
            }

            if (!string.IsNullOrEmpty(cancelUrl) && !MakePayCheckout.IsHttpUrl(cancelUrl) && !IsDeepLink(cancelUrl))
            {
                return "cancelUrl must be an HTTP(S) URL or a deep link.";
            }

            return string.Empty;
        }

        private static bool IsDeepLink(string value)
        {
            Uri uri;
            return Uri.TryCreate(value, UriKind.Absolute, out uri) &&
                   !string.Equals(uri.Scheme, Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase) &&
                   !string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase);
        }
    }
}
