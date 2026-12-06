using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace WebApplication3.Api.Extensions
{
    // ETag по содержимому ответа: одинаковый JSON даёт одинаковый ETag
    public static class ETagHelper
    {
        public static string Create(object payload)
        {
            var json = JsonSerializer.Serialize(payload);
            var hash = SHA256.HashData(Encoding.UTF8.GetBytes(json));
            return $"\"{Convert.ToHexString(hash)[..16].ToLowerInvariant()}\"";
        }

        // If-None-Match: клиент говорит, какую версию уже видел
        public static bool Matches(string? header, string etag)
        {
            if (string.IsNullOrWhiteSpace(header)) return false;

            foreach (var raw in header.Split(','))
            {
                var value = raw.Trim();
                if (value == "*") return true;
                if (Normalize(value) == Normalize(etag)) return true;
            }

            return false;
        }

        // клиенты присылают ETag и в кавычках, и без, и со слабым префиксом
        private static string Normalize(string value)
        {
            value = value.Trim();
            if (value.StartsWith("W/")) value = value[2..].Trim();
            return value.Trim('"');
        }
    }
}
