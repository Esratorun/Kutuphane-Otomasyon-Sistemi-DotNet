using System.Security.Claims;
using System.Text.Json.Serialization.Metadata;
using KutuphaneOtomasyon.Core.Models;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Identity;

namespace KutuphaneOtomasyon.API
{
    public static class Guvenlik
    {
        public const string Uye = "UYE";
        public const string Personel = "PERSONEL";
        public const string Yonetici = "YÖNETİCİ";

        public const string PersonelPolitikasi = "PersonelVeyaYonetici";
        public const string YoneticiPolitikasi = "SadeceYonetici";

        private static readonly PasswordHasher<object> Ozetleyici = new();
        private static readonly object Sahip = new();

        public static string Hashle(string sifre) => Ozetleyici.HashPassword(Sahip, sifre);

        // ASP.NET Identity özetleri "AQAAAA" ile başlar; diğerleri eski düz metin kayıttır.
        public static bool OzetMi(string kayitli) => kayitli.StartsWith("AQAAAA") && kayitli.Length >= 80;

        public static bool Dogrula(string? kayitli, string girilen)
        {
            if (string.IsNullOrEmpty(kayitli)) return false;
            if (!OzetMi(kayitli)) return kayitli == girilen;
            return Ozetleyici.VerifyHashedPassword(Sahip, kayitli, girilen) != PasswordVerificationResult.Failed;
        }

        public static IResult Oturum(int id, string rol)
        {
            var kimlik = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, id.ToString()),
                new Claim(ClaimTypes.Role, rol)
            }, BearerTokenDefaults.AuthenticationScheme);

            return Results.SignIn(new ClaimsPrincipal(kimlik),
                authenticationScheme: BearerTokenDefaults.AuthenticationScheme);
        }

        public static bool PersonelMi(this ClaimsPrincipal user) => user.IsInRole(Personel) || user.IsInRole(Yonetici);

        public static int KimlikNo(this ClaimsPrincipal user) =>
            int.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

        // Şifre alanı hiçbir API cevabında dönmez (istekte okunmaya devam eder).
        public static IJsonTypeInfoResolver SifreyiGizle() => new DefaultJsonTypeInfoResolver
        {
            Modifiers =
            {
                tip =>
                {
                    if (tip.Type != typeof(Core.Models.Uye) && tip.Type != typeof(Yonetim)) return;
                    foreach (var alan in tip.Properties)
                        if (alan.Name.Equals("sifre", StringComparison.OrdinalIgnoreCase))
                            alan.ShouldSerialize = (_, _) => false;
                }
            }
        };
    }
}
