# Security Policy

## Supported Versions

Security fixes are prepared for the latest tagged release and the `main` branch.

## Reporting A Vulnerability

Report suspected vulnerabilities to `info@makepay.io` with enough detail to reproduce the issue. Please avoid public disclosure until the MakePay team has confirmed impact and prepared a fix.

## Unity Integration Rules

- Never place MakePay credentials in Unity scripts, prefabs, addressables, or build settings.
- Create checkout sessions through your own backend.
- Verify MakePay webhooks on the backend before granting durable entitlements.
- Treat deep-link return values as untrusted client-side UI hints.
- Bind `externalId` to an authenticated user, player, order, or entitlement record on the backend.
