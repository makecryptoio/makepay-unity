# MakePay Unity

MakePay Unity is a UPM package for game and interactive app checkout flows.

The package provides:

- checkout URL safety checks and opening helpers;
- a coroutine client for calling your own backend checkout endpoint;
- deep-link return parsing for paid, pending, failed, and canceled outcomes;
- a sample checkout button MonoBehaviour.

Keep MakePay credentials, webhook verification, and entitlement writes on your backend. Unity clients should request a checkout session from your backend, open the returned checkout URL, and wait for the backend to confirm paid webhooks before granting durable goods.

See the repository README for setup, backend response contracts, and release planning.
