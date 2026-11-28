using Domain.ServicesInerface;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using System.Globalization;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;


namespace Infrastructure.Services
{
    public class PayPalGateway : IPaymentGateway
    {
        private readonly HttpClient _http;
        private readonly IMemoryCache _cache;
        private readonly IConfigurationSection _paypal;
        public PayPalGateway(HttpClient http, IMemoryCache cache, IConfiguration configuration)
        {
            _http = http;
            _cache = cache;
            _paypal = configuration.GetSection("PayPal");
            _http.BaseAddress = new Uri(_paypal["BaseUrl"]
                ?? throw new InvalidOperationException("PayPal:BaseUrl is missing"));
        }

        public async Task<PayPalOrderResult> CreateOrderAsync(
        decimal amount, string currency, string reference, CancellationToken ct)
        {
            var body = new
            {
                intent = "CAPTURE",
                purchase_units = new[] { new {
                reference_id = reference,
                amount = new { currency_code = currency,
                               value = amount.ToString("F2", CultureInfo.InvariantCulture) } } },
                application_context = new { return_url = _paypal["ReturnUrl"], cancel_url = _paypal["CancelUrl"] }
            };

            var req = new HttpRequestMessage(HttpMethod.Post, "/v2/checkout/orders")
            { Content = JsonContent.Create(body) };
            req.Headers.Authorization = new("Bearer", await GetTokenAsync(ct));

            var res = await _http.SendAsync(req, ct);
            res.EnsureSuccessStatusCode();
            using var doc = JsonDocument.Parse(await res.Content.ReadAsStringAsync(ct));
            var id = doc.RootElement.GetProperty("id").GetString()!;
            var approve = doc.RootElement.GetProperty("links").EnumerateArray()
                .First(l => l.GetProperty("rel").GetString() is "approve" or "payer-action")
                .GetProperty("href").GetString()!;
            return new(id, approve);
        }

        public async Task<PayPalCaptureResult> CaptureOrderAsync(string orderId, CancellationToken ct)
        {
            var req = new HttpRequestMessage(HttpMethod.Post, $"/v2/checkout/orders/{orderId}/capture")
            { Content = new StringContent("{}", Encoding.UTF8, "application/json") };
            req.Headers.Authorization = new("Bearer", await GetTokenAsync(ct));

            var res = await _http.SendAsync(req, ct);
            var json = await res.Content.ReadAsStringAsync(ct);
            if (!res.IsSuccessStatusCode) return new(false, null, null, "FAILED", json);

            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;
            var status = root.GetProperty("status").GetString()!;
            var capture = root.GetProperty("purchase_units")[0]
                .GetProperty("payments").GetProperty("captures")[0];
            var email = root.TryGetProperty("payer", out var p) && p.TryGetProperty("email_address", out var e)
                ? e.GetString() : null;

            return new(status == "COMPLETED", capture.GetProperty("id").GetString(), email, status, json);
        }

        private async Task<string> GetTokenAsync(CancellationToken ct)
        {
            if (_cache.TryGetValue("paypal:token", out string? cached) && cached is not null) return cached;

            var req = new HttpRequestMessage(HttpMethod.Post, "/v1/oauth2/token")
            {
                Content = new FormUrlEncodedContent([new("grant_type", "client_credentials")])
            };
            var basic = Convert.ToBase64String(
                Encoding.UTF8.GetBytes($"{_paypal["ClientId"]}:{_paypal["Secret"]}"));
            req.Headers.Authorization = new("Basic", basic);

            var res = await _http.SendAsync(req, ct);
            res.EnsureSuccessStatusCode();
            using var doc = JsonDocument.Parse(await res.Content.ReadAsStringAsync(ct));
            var token = doc.RootElement.GetProperty("access_token").GetString()!;
            var expires = doc.RootElement.GetProperty("expires_in").GetInt32();

            _cache.Set("paypal:token", token, TimeSpan.FromSeconds(expires - 60));
            return token;
        }


    }
}
