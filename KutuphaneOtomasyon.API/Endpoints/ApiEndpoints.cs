using KutuphaneOtomasyon.API.Data;
using KutuphaneOtomasyon.Core.Interfaces;
using KutuphaneOtomasyon.Core.Models;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace KutuphaneOtomasyon.API.Endpoints
{
   
    public static class ApiEndpoints
    {
        
        public class LoginRequest
        {
            public string Tc { get; set; } = string.Empty;
            public string Sifre { get; set; } = string.Empty;
        }

        // --- Üye Endpoints ---
        public static void MapUyeEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/uyeler").WithTags("Üyeler");

            group.MapGet("/", async (IUyeService service) =>
                Results.Ok(await service.GetAllUyelerAsync()));

            group.MapGet("/{id:int}", async (int id, IUyeService service) =>
            {
                var uye = await service.GetUyeByIdAsync(id);
                return uye is not null ? Results.Ok(uye) : Results.NotFound();
            });

            group.MapGet("/count", async (KutuphaneOtomasyonDbContext context) =>
                Results.Ok(await context.Uyeler.CountAsync()));

            group.MapPost("/", async (Uye uye, IUyeService service, KutuphaneOtomasyonDbContext context) =>
            {
                if (await context.Uyeler.AnyAsync(u => u.Tc == uye.Tc))
                {
                    return Results.Conflict("Bu TC Kimlik Numarası zaten kayıtlı.");
                }
                if (await context.Uyeler.AnyAsync(u => u.Email == uye.Email))
                {
                    return Results.Conflict("Bu e-posta adresi zaten kayıtlı.");
                }

                await service.AddUyeAsync(uye);
                return Results.Created($"/api/uyeler/{uye.Id}", uye);
            });

            group.MapPut("/{id:int}", async (int id, Uye uye, IUyeService service) =>
            {
                if (id != uye.Id)
                {
                    return Results.BadRequest("ID uyuşmazlığı.");
                }
                await service.UpdateUyeAsync(uye);
                return Results.NoContent();
            });

            group.MapDelete("/{id:int}", async (int id, IUyeService service) =>
            {
                if (!await service.UyeExistsAsync(id))
                {
                    return Results.NotFound();
                }
                await service.DeleteUyeAsync(id);
                return Results.NoContent();
            });

            group.MapPost("/login", async (LoginRequest request, KutuphaneOtomasyonDbContext context) =>
            {
                if (string.IsNullOrWhiteSpace(request.Tc) || string.IsNullOrWhiteSpace(request.Sifre))
                {
                    return Results.BadRequest("TC Kimlik Numarası ve Şifre boş bırakılamaz.");
                }
                var uye = await context.Uyeler.FirstOrDefaultAsync(u => u.Tc == request.Tc);
                if (uye == null || uye.Sifre != request.Sifre)
                {
                    return Results.Unauthorized();
                }
                return Results.Ok(new { Message = "Giriş başarılı!" });
            });

            group.MapGet("/search", async (string? query, KutuphaneOtomasyonDbContext context) =>
            {
                if (string.IsNullOrWhiteSpace(query))
                {
                    return Results.Ok(await context.Uyeler.ToListAsync());
                }
                var lowerCaseQuery = query.ToLower();
                var results = await context.Uyeler
                    .Where(u => (u.Ad != null && u.Ad.ToLower().Contains(lowerCaseQuery)) ||
                                  (u.Soyad != null && u.Soyad.ToLower().Contains(lowerCaseQuery)) ||
                                  (u.Email != null && u.Email.ToLower().Contains(lowerCaseQuery)) ||
                                  (u.Telefon != null && u.Telefon.ToLower().Contains(lowerCaseQuery)) ||
                                  (u.Tc != null && u.Tc.ToLower().Contains(lowerCaseQuery)))
                    .ToListAsync();
                return Results.Ok(results);
            });
        }

        // --- Kitap Endpoints ---
        public static void MapKitapEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/kitaplar").WithTags("Kitaplar");

            group.MapGet("/", async (IKitapService service) =>
                Results.Ok(await service.GetAllKitaplarAsync()));

            group.MapGet("/{id:int}", async (int id, IKitapService service) =>
            {
                var kitap = await service.GetKitapByIdAsync(id);
                return kitap is not null ? Results.Ok(kitap) : Results.NotFound();
            });

            group.MapGet("/count", async (KutuphaneOtomasyonDbContext context) =>
                Results.Ok(await context.Kitaplar.CountAsync()));

            group.MapGet("/categoriesWithCount", async (KutuphaneOtomasyonDbContext context) =>
            {
                var categories = await context.Kitaplar
                    .GroupBy(k => k.KitapTuru)
                    .Select(g => new { CategoryName = g.Key, Count = g.Count() })
                    .ToListAsync();
                return Results.Ok(categories);
            });

            group.MapPost("/", async (Kitap kitap, IKitapService service) =>
            {
                await service.AddKitapAsync(kitap);
                return Results.Created($"/api/kitaplar/{kitap.Id}", kitap);
            });

            group.MapPut("/{id:int}", async (int id, Kitap kitap, IKitapService service) =>
            {
                if (id != kitap.Id)
                {
                    return Results.BadRequest("ID uyuşmazlığı.");
                }
                await service.UpdateKitapAsync(kitap);
                return Results.NoContent();
            });

            group.MapDelete("/{id:int}", async (int id, IKitapService service) =>
            {
                if (!await service.KitapExistsAsync(id))
                {
                    return Results.NotFound();
                }
                await service.DeleteKitapAsync(id);
                return Results.NoContent();
            });

            group.MapGet("/search", async (string? query, KutuphaneOtomasyonDbContext context) =>
            {
                if (string.IsNullOrWhiteSpace(query))
                {
                    return Results.Ok(await context.Kitaplar.ToListAsync());
                }
                var lowerCaseQuery = query.ToLower();
                var results = await context.Kitaplar
                    .Where(k => (k.Ad != null && k.Ad.ToLower().Contains(lowerCaseQuery)) ||
                                  (k.Yazar != null && k.Yazar.ToLower().Contains(lowerCaseQuery)) ||
                                  (k.Yayinevi != null && k.Yayinevi.ToLower().Contains(lowerCaseQuery)) ||
                                  (k.KitapTuru != null && k.KitapTuru.ToLower().Contains(lowerCaseQuery)) ||
                                  (k.ISBN != null && k.ISBN.ToLower().Contains(lowerCaseQuery)))
                    .ToListAsync();
                return Results.Ok(results);
            });
        }

        // --- Ödunç Islemleri Endpoints ---
        public static void MapOduncIslemleriEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/oduncislemleri").WithTags("Ödünç İşlemleri");

            group.MapGet("/", async (IOduncIslemiService service) =>
                Results.Ok(await service.GetAllOduncIslemleriAsync()));

            group.MapGet("/{id:int}", async (int id, IOduncIslemiService service) =>
            {
                var islem = await service.GetOduncIslemiByIdAsync(id);
                return islem is not null ? Results.Ok(islem) : Results.NotFound();
            });

            group.MapGet("/count", async (KutuphaneOtomasyonDbContext context) =>
                Results.Ok(await context.OduncIslemleri.CountAsync()));

            group.MapGet("/overdueCount", async (KutuphaneOtomasyonDbContext context) =>
            {
                var count = await context.OduncIslemleri
                    .CountAsync(o => o.TeslimTarihi < DateTime.Now && o.Durum != TeslimDurumu.TeslimEdildi);
                return Results.Ok(count);
            });

            group.MapPost("/", async (OduncIslemi islem, IOduncIslemiService service) =>
            {
                await service.AddOduncIslemiAsync(islem);
                return Results.Created($"/api/oduncislemleri/{islem.Id}", islem);
            });

            group.MapPut("/{id:int}", async (int id, OduncIslemi islem, IOduncIslemiService service) =>
            {
                if (id != islem.Id)
                {
                    return Results.BadRequest("ID uyuşmazlığı.");
                }
                await service.UpdateOduncIslemiAsync(islem);
                return Results.NoContent();
            });

            group.MapDelete("/{id:int}", async (int id, IOduncIslemiService service) =>
            {
                if (!await service.OduncIslemiExistsAsync(id))
                {
                    return Results.NotFound();
                }
                await service.DeleteOduncIslemiAsync(id);
                return Results.NoContent();
            });

            group.MapPost("/{id:int}/gerial", async (int id, IOduncIslemiService service) =>
            {
                var result = await service.GeriAlAsync(id);
                return result ? Results.Ok("Kitap başarıyla geri alındı ve stok güncellendi.") : Results.NotFound("Ödünç işlemi bulunamadı.");
            });
        }

        // --- Yonetim Endpoints ---
        public static void MapYonetimEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/yonetimler").WithTags("Yönetim");

            group.MapGet("/", async (IYonetimService service) =>
                Results.Ok(await service.GetAllYonetimlerAsync()));

            group.MapGet("/{id:int}", async (int id, IYonetimService service) =>
            {
                var yonetim = await service.GetYonetimByIdAsync(id);
                return yonetim is not null ? Results.Ok(yonetim) : Results.NotFound();
            });

            group.MapGet("/byrole/{role}", async (string role, KutuphaneOtomasyonDbContext context) =>
            {
                if (string.IsNullOrWhiteSpace(role))
                {
                    return Results.BadRequest("Rol belirtilmelidir.");
                }
                var filteredYonetimler = await context.Yonetimler
                    .Where(y => y.Rol == role.ToUpper())
                    .ToListAsync();
                return Results.Ok(filteredYonetimler);
            });

            group.MapGet("/staffCount", async (KutuphaneOtomasyonDbContext context) =>
            {
                var count = await context.Yonetimler.CountAsync(y => y.Rol == "PERSONEL");
                return Results.Ok(count);
            });

            group.MapGet("/adminCount", async (KutuphaneOtomasyonDbContext context) =>
            {
                var count = await context.Yonetimler.CountAsync(y => y.Rol == "YÖNETİCİ");
                return Results.Ok(count);
            });

            group.MapGet("/bytc/{tc}", async (string tc, KutuphaneOtomasyonDbContext context) =>
            {
                var yonetici = await context.Yonetimler.FirstOrDefaultAsync(y => y.Tc == tc);
                return yonetici is not null ? Results.Ok(yonetici) : Results.NotFound();
            });

            group.MapPost("/", async (Yonetim yonetim, IYonetimService service) =>
            {
                if (string.IsNullOrWhiteSpace(yonetim.Rol) || (yonetim.Rol != "PERSONEL" && yonetim.Rol != "YÖNETİCİ"))
                {
                    return Results.BadRequest("Geçersiz rol belirtildi. Rol 'PERSONEL' veya 'YÖNETİCİ' olmalıdır.");
                }
                await service.AddYonetimAsync(yonetim);
                return Results.Created($"/api/yonetimler/{yonetim.Id}", yonetim);
            });

            group.MapPut("/{id:int}", async (int id, Yonetim yonetim, IYonetimService service) =>
            {
                if (id != yonetim.Id)
                {
                    return Results.BadRequest("ID uyuşmazlığı.");
                }
                await service.UpdateYonetimAsync(yonetim);
                return Results.NoContent();
            });

            group.MapDelete("/{id:int}", async (int id, IYonetimService service) =>
            {
                if (!await service.YonetimExistsAsync(id))
                {
                    return Results.NotFound();
                }
                await service.DeleteYonetimAsync(id);
                return Results.NoContent();
            });

            group.MapPost("/login", async (LoginRequest request, KutuphaneOtomasyonDbContext context) =>
            {
                var yonetici = await context.Yonetimler.FirstOrDefaultAsync(y => y.Tc == request.Tc);
                if (yonetici == null || yonetici.Sifre != request.Sifre)
                {
                    return Results.Unauthorized();
                }
                return Results.Ok(new { Message = "Giriş başarılı!" });
            });

            group.MapGet("/search", async (string? query, KutuphaneOtomasyonDbContext context) =>
            {
                if (string.IsNullOrWhiteSpace(query))
                {
                    return Results.Ok(await context.Yonetimler.ToListAsync());
                }
                var lowerCaseQuery = query.ToLower();
                var results = await context.Yonetimler
                    .Where(y => (y.Ad != null && y.Ad.ToLower().Contains(lowerCaseQuery)) ||
                                  (y.Soyad != null && y.Soyad.ToLower().Contains(lowerCaseQuery)) ||
                                  (y.Email != null && y.Email.ToLower().Contains(lowerCaseQuery)) ||
                                  (y.Telefon != null && y.Telefon.ToLower().Contains(lowerCaseQuery)) ||
                                  (y.Tc != null && y.Tc.ToLower().Contains(lowerCaseQuery)))
                    .ToListAsync();
                return Results.Ok(results);
            });
        }
    }
}