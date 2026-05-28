using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace MakePay.Unity
{
    public static class MakePayBackendClient
    {
        public const int DefaultTimeoutSeconds = 20;

        public static IEnumerator CreateCheckoutSession(
            string backendEndpointUrl,
            MakePayCheckoutSessionRequest checkoutRequest,
            Action<MakePayCheckoutSessionResponse> onSuccess,
            Action<MakePayBackendError> onError,
            int timeoutSeconds = DefaultTimeoutSeconds)
        {
            if (!MakePayCheckout.IsHttpUrl(backendEndpointUrl))
            {
                SafeError(onError, MakePayBackendError.Validation("Backend endpoint must be an absolute HTTP or HTTPS URL."));
                yield break;
            }

            if (checkoutRequest == null)
            {
                SafeError(onError, MakePayBackendError.Validation("Checkout request is required."));
                yield break;
            }

            var validationError = checkoutRequest.Validate();
            if (!string.IsNullOrEmpty(validationError))
            {
                SafeError(onError, MakePayBackendError.Validation(validationError));
                yield break;
            }

            var payload = Encoding.UTF8.GetBytes(JsonUtility.ToJson(checkoutRequest));

            using (var request = new UnityWebRequest(backendEndpointUrl, UnityWebRequest.kHttpVerbPOST))
            {
                request.uploadHandler = new UploadHandlerRaw(payload);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.timeout = timeoutSeconds;
                request.SetRequestHeader("Content-Type", "application/json");
                request.SetRequestHeader("Accept", "application/json");

                yield return request.SendWebRequest();

                var body = request.downloadHandler == null ? string.Empty : request.downloadHandler.text;
                if (request.result == UnityWebRequest.Result.ConnectionError ||
                    request.result == UnityWebRequest.Result.ProtocolError ||
                    request.result == UnityWebRequest.Result.DataProcessingError)
                {
                    SafeError(onError, MakePayBackendError.RequestFailed(request.responseCode, request.error, body));
                    yield break;
                }

                MakePayCheckoutSessionResponse response = null;
                try
                {
                    response = JsonUtility.FromJson<MakePayCheckoutSessionResponse>(body);
                }
                catch (Exception ex)
                {
                    SafeError(onError, MakePayBackendError.RequestFailed(request.responseCode, "Backend returned invalid JSON: " + ex.Message, body));
                    yield break;
                }

                if (response == null || !response.IsValid)
                {
                    SafeError(onError, MakePayBackendError.RequestFailed(request.responseCode, "Backend response must include checkoutUrl.", body));
                    yield break;
                }

                SafeSuccess(onSuccess, response);
            }
        }

        private static void SafeSuccess(Action<MakePayCheckoutSessionResponse> callback, MakePayCheckoutSessionResponse response)
        {
            if (callback != null)
            {
                callback(response);
            }
        }

        private static void SafeError(Action<MakePayBackendError> callback, MakePayBackendError error)
        {
            if (callback != null)
            {
                callback(error);
                return;
            }

            Debug.LogError(error.message);
        }
    }
}
