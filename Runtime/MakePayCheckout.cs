using System;
using System.Text;
using UnityEngine;

namespace MakePay.Unity
{
    public static class MakePayCheckout
    {
        public const string DefaultReturnPath = "makepay/return";

        public static void OpenCheckoutUrl(string checkoutUrl, bool requireTrustedMakePayHost = true)
        {
            if (string.IsNullOrWhiteSpace(checkoutUrl))
            {
                throw new ArgumentException("Checkout URL is required.", "checkoutUrl");
            }

            if (requireTrustedMakePayHost && !IsTrustedMakePayCheckoutUrl(checkoutUrl))
            {
                throw new ArgumentException("Checkout URL must use HTTPS and a trusted MakePay host.", "checkoutUrl");
            }

            Application.OpenURL(checkoutUrl);
        }

        public static bool IsTrustedMakePayCheckoutUrl(string checkoutUrl)
        {
            Uri uri;
            if (!Uri.TryCreate(checkoutUrl, UriKind.Absolute, out uri))
            {
                return false;
            }

            if (!string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            var host = uri.Host ?? string.Empty;
            return string.Equals(host, "makepay.io", StringComparison.OrdinalIgnoreCase) ||
                   host.EndsWith(".makepay.io", StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsHttpUrl(string url)
        {
            Uri uri;
            return Uri.TryCreate(url, UriKind.Absolute, out uri) &&
                   (string.Equals(uri.Scheme, Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase));
        }

        public static string BuildReturnUrl(string scheme, string path)
        {
            return BuildReturnUrl(scheme, path, null);
        }

        public static string BuildReturnUrl(string scheme, string path, string externalId)
        {
            var normalizedScheme = NormalizeScheme(scheme);
            var normalizedPath = NormalizePath(path);
            var builder = new StringBuilder();
            builder.Append(normalizedScheme);
            builder.Append("://");
            builder.Append(normalizedPath);

            if (!string.IsNullOrEmpty(externalId))
            {
                builder.Append("?external_id=");
                builder.Append(Uri.EscapeDataString(externalId));
            }

            return builder.ToString();
        }

        public static string BuildReturnUrl(string scheme)
        {
            return BuildReturnUrl(scheme, DefaultReturnPath, null);
        }

        private static string NormalizeScheme(string scheme)
        {
            if (string.IsNullOrWhiteSpace(scheme))
            {
                throw new ArgumentException("URL scheme is required.", "scheme");
            }

            var normalized = scheme.Trim();
            var separator = normalized.IndexOf("://", StringComparison.Ordinal);
            if (separator >= 0)
            {
                normalized = normalized.Substring(0, separator);
            }

            for (var i = 0; i < normalized.Length; i++)
            {
                var c = normalized[i];
                var valid = char.IsLetterOrDigit(c) || c == '+' || c == '-' || c == '.';
                if (!valid)
                {
                    throw new ArgumentException("URL scheme contains invalid characters.", "scheme");
                }
            }

            return normalized;
        }

        private static string NormalizePath(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return DefaultReturnPath;
            }

            return path.Trim().TrimStart('/');
        }
    }
}
