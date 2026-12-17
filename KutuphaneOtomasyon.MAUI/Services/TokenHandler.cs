using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json;

namespace KutuphaneOtomasyon.MAUI.Services
{
    // Giriş cevabındaki anahtarı saklar ve sonraki isteklere ekler.
    public class TokenHandler : DelegatingHandler
    {
        private string? _token;

        public TokenHandler(HttpMessageHandler inner) : base(inner) { }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            bool girisIstegi = request.RequestUri?.AbsolutePath.EndsWith("/login") == true;
            if (girisIstegi) _token = null;
            else if (_token != null) request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _token);

            var response = await base.SendAsync(request, cancellationToken);

            if (girisIstegi && response.IsSuccessStatusCode)
            {
                await response.Content.LoadIntoBufferAsync();
                using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellationToken));
                _token = json.RootElement.GetProperty("accessToken").GetString();
            }
            return response;
        }
    }
}
