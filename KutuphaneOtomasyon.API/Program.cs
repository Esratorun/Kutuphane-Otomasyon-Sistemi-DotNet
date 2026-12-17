using KutuphaneOtomasyon.API;
using KutuphaneOtomasyon.API.Data;
using Microsoft.AspNetCore.Authentication.BearerToken;
using KutuphaneOtomasyon.API.Endpoints; 
using KutuphaneOtomasyon.API.Services;
using KutuphaneOtomasyon.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Giris uclarinda deneme siniri: IP basina 5 dakikada 10
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = 429;
    o.AddPolicy("giris", ctx => System.Threading.RateLimiting.RateLimitPartition.GetFixedWindowLimiter(
        ctx.Connection.RemoteIpAddress?.ToString() ?? "-",
        _ => new System.Threading.RateLimiting.FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(5) }));
});

// --- Servisleri Container'a Ekleme ---

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<KutuphaneOtomasyonDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Servislerin doðru sýnýflarla eþleþtirilmesi
builder.Services.AddScoped<IKitapService, KitapService>();
builder.Services.AddScoped<IUyeService, UyeService>();
builder.Services.AddScoped<IYonetimService, YonetimService>();
builder.Services.AddScoped<IOduncIslemiService, OduncIslemiService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddAuthentication(BearerTokenDefaults.AuthenticationScheme)
    .AddBearerToken(o => o.BearerTokenExpiration = TimeSpan.FromHours(8));
builder.Services.AddAuthorization(o =>
{
    o.AddPolicy(Guvenlik.PersonelPolitikasi, p => p.RequireRole(Guvenlik.Personel, Guvenlik.Yonetici));
    o.AddPolicy(Guvenlik.YoneticiPolitikasi, p => p.RequireRole(Guvenlik.Yonetici));
});
builder.Services.ConfigureHttpJsonOptions(o => o.SerializerOptions.TypeInfoResolver = Guvenlik.SifreyiGizle());

var app = builder.Build();

// Eski duz metin sifreleri acilista bir kez ozete cevir
using (var kapsam = app.Services.CreateScope())
{
    try
    {
        var db = kapsam.ServiceProvider.GetRequiredService<KutuphaneOtomasyonDbContext>();
        // Migration ile gelen ornek uyelerin herkesce bilinen sifreleri gecersiz kilinir
        foreach (var u in db.Uyeler.ToList())
            if ((u.Id == 1 && Guvenlik.Dogrula(u.Sifre, "123456")) || (u.Id == 2 && Guvenlik.Dogrula(u.Sifre, "abcdef")))
                u.Sifre = Guvenlik.Hashle(Guid.NewGuid().ToString("N"));
        foreach (var u in db.Uyeler.ToList())
            if (!string.IsNullOrEmpty(u.Sifre) && !Guvenlik.OzetMi(u.Sifre)) u.Sifre = Guvenlik.Hashle(u.Sifre);
        foreach (var y in db.Yonetimler.ToList())
            if (!string.IsNullOrEmpty(y.Sifre) && !Guvenlik.OzetMi(y.Sifre)) y.Sifre = Guvenlik.Hashle(y.Sifre);
        await db.SaveChangesAsync();
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Sifre donusumu yapilamadi");
    }
}

//  HTTP Ýstek Ýþlem Hattýný Yapýlandýrma 

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

if (!app.Environment.IsDevelopment()) app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

// --- API Endpoint'lerini Kaydetme ---

app.MapUyeEndpoints();
app.MapKitapEndpoints();
app.MapOduncIslemleriEndpoints();
app.MapYonetimEndpoints();

app.Run();