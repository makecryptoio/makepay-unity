using System;
using System.Collections.Generic;

namespace MakePay.Unity
{
    public enum MakePayCheckoutResultStatus
    {
        Unknown = 0,
        Paid = 1,
        Pending = 2,
        Failed = 3,
        Canceled = 4
    }

    [Serializable]
    public sealed class MakePayCheckoutResult
    {
        public MakePayCheckoutResultStatus status;
        public string paymentId;
        public string invoiceId;
        public string externalId;
        public string rawUrl;

        public bool IsPaid
        {
            get { return status == MakePayCheckoutResultStatus.Paid; }
        }

        public static bool TryParse(string url, out MakePayCheckoutResult result)
        {
            result = null;
            if (string.IsNullOrWhiteSpace(url))
            {
                return false;
            }

            Uri uri;
            if (!Uri.TryCreate(url, UriKind.Absolute, out uri))
            {
                return false;
            }

            var values = MakePayQueryParser.Parse(uri);
            result = new MakePayCheckoutResult
            {
                rawUrl = url,
                status = ParseStatus(Get(values, "status", "payment_status", "state")),
                paymentId = Get(values, "payment_id", "paymentId", "id"),
                invoiceId = Get(values, "invoice_id", "invoiceId"),
                externalId = Get(values, "external_id", "externalId", "order_id", "orderId")
            };

            return result.status != MakePayCheckoutResultStatus.Unknown ||
                   !string.IsNullOrEmpty(result.paymentId) ||
                   !string.IsNullOrEmpty(result.invoiceId) ||
                   !string.IsNullOrEmpty(result.externalId);
        }

        private static MakePayCheckoutResultStatus ParseStatus(string status)
        {
            if (string.IsNullOrWhiteSpace(status))
            {
                return MakePayCheckoutResultStatus.Unknown;
            }

            var normalized = status.Trim().ToLowerInvariant();
            if (normalized == "paid" || normalized == "succeeded" || normalized == "success" || normalized == "complete" || normalized == "completed")
            {
                return MakePayCheckoutResultStatus.Paid;
            }

            if (normalized == "pending" || normalized == "processing" || normalized == "open")
            {
                return MakePayCheckoutResultStatus.Pending;
            }

            if (normalized == "failed" || normalized == "expired" || normalized == "error")
            {
                return MakePayCheckoutResultStatus.Failed;
            }

            if (normalized == "canceled" || normalized == "cancelled" || normalized == "cancel")
            {
                return MakePayCheckoutResultStatus.Canceled;
            }

            return MakePayCheckoutResultStatus.Unknown;
        }

        private static string Get(Dictionary<string, string> values, params string[] keys)
        {
            for (var i = 0; i < keys.Length; i++)
            {
                string value;
                if (values.TryGetValue(keys[i], out value) && !string.IsNullOrEmpty(value))
                {
                    return value;
                }
            }

            return string.Empty;
        }
    }
}
