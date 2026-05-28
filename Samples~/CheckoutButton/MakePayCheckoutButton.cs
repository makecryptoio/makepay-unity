using MakePay.Unity;
using UnityEngine;
using UnityEngine.UI;

public sealed class MakePayCheckoutButton : MonoBehaviour
{
    [SerializeField] private Button checkoutButton;
    [SerializeField] private string backendCheckoutEndpoint = "https://your-game.example.com/api/makepay/checkout";
    [SerializeField] private string externalId = "player-123-order-456";
    [SerializeField] private long amountMinor = 999;
    [SerializeField] private string currency = "USD";
    [SerializeField] private string description = "Starter gem pack";
    [SerializeField] private string returnScheme = "makepay-demo";

    private bool checkoutInProgress;

    private void Awake()
    {
        if (checkoutButton != null)
        {
            checkoutButton.onClick.AddListener(StartCheckout);
        }
    }

    private void OnDestroy()
    {
        if (checkoutButton != null)
        {
            checkoutButton.onClick.RemoveListener(StartCheckout);
        }
    }

    public void StartCheckout()
    {
        if (checkoutInProgress)
        {
            return;
        }

        var request = new MakePayCheckoutSessionRequest
        {
            externalId = externalId,
            amountMinor = amountMinor,
            currency = currency,
            description = description,
            successUrl = MakePayCheckout.BuildReturnUrl(returnScheme, MakePayCheckout.DefaultReturnPath, externalId),
            cancelUrl = MakePayCheckout.BuildReturnUrl(returnScheme, "makepay/cancel", externalId)
        };

        checkoutInProgress = true;
        SetButtonState(false);
        StartCoroutine(MakePayBackendClient.CreateCheckoutSession(
            backendCheckoutEndpoint,
            request,
            OnCheckoutCreated,
            OnCheckoutFailed));
    }

    public void HandleDeepLink(string url)
    {
        MakePayCheckoutResult result;
        if (!MakePayCheckoutResult.TryParse(url, out result))
        {
            return;
        }

        Debug.Log("MakePay checkout returned with status: " + result.status);
        if (result.IsPaid)
        {
            Debug.Log("Payment was reported paid. Unlock entitlements after your backend confirms the webhook.");
        }
    }

    private void OnCheckoutCreated(MakePayCheckoutSessionResponse response)
    {
        checkoutInProgress = false;
        SetButtonState(true);
        MakePayCheckout.OpenCheckoutUrl(response.checkoutUrl);
    }

    private void OnCheckoutFailed(MakePayBackendError error)
    {
        checkoutInProgress = false;
        SetButtonState(true);
        Debug.LogError("MakePay checkout failed: " + error.message);
    }

    private void SetButtonState(bool enabled)
    {
        if (checkoutButton != null)
        {
            checkoutButton.interactable = enabled;
        }
    }
}
