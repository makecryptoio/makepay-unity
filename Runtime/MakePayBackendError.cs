using System;

namespace MakePay.Unity
{
    [Serializable]
    public sealed class MakePayBackendError
    {
        public long statusCode;
        public string message;
        public string responseBody;

        public bool IsValidationError
        {
            get { return statusCode < 0; }
        }

        public bool IsNetworkError
        {
            get { return statusCode == 0; }
        }

        public static MakePayBackendError Validation(string message)
        {
            return new MakePayBackendError
            {
                statusCode = -1,
                message = message,
                responseBody = string.Empty
            };
        }

        public static MakePayBackendError RequestFailed(long statusCode, string message, string responseBody)
        {
            return new MakePayBackendError
            {
                statusCode = statusCode,
                message = string.IsNullOrEmpty(message) ? "Checkout request failed." : message,
                responseBody = responseBody ?? string.Empty
            };
        }
    }
}
