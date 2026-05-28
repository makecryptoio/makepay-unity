# Backend Contract

Unity clients should call a merchant-controlled backend endpoint, not MakePay directly.

## Request

```json
{
  "externalId": "order_123",
  "amountMinor": 999,
  "currency": "USD",
  "description": "Starter credit pack",
  "customerEmail": "player@example.com",
  "successUrl": "mygame://makepay/return?external_id=order_123",
  "cancelUrl": "mygame://makepay/cancel?external_id=order_123",
  "metadataJson": "{\"playerId\":\"player_123\"}"
}
```

## Response

```json
{
  "checkoutUrl": "https://checkout.makepay.io/pay/example",
  "sessionId": "session_123",
  "paymentId": "payment_123",
  "externalId": "order_123",
  "expiresAt": "2026-05-29T12:00:00Z"
}
```

## Entitlements

The backend should:

- authenticate the player before creating checkout;
- store `externalId`, player ID, amount, currency, and product SKU;
- verify the MakePay webhook;
- grant the entitlement idempotently;
- expose a player-safe entitlement/status endpoint that Unity can poll after return.
