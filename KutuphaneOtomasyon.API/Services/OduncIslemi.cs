using KutuphaneOtomasyon.API.Data;
using KutuphaneOtomasyon.Core.Interfaces;
using KutuphaneOtomasyon.Core.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KutuphaneOtomasyon.API.Services
{
    // IOduncIslemiService arayüzünü uygulayan OduncIslemiService sınıfı
    // Bu sınıf, ödünç alma işlemleriyle ilgili iş mantığını ve veritabanı operasyonlarını içerir.
    public class OduncIslemiService : IOduncIslemiService
    {
        private readonly KutuphaneOtomasyonDbContext _context;

        // Constructor: Bağımlılık Enjeksiyonu (DI) ile DbContext'i alır.
        public OduncIslemiService(KutuphaneOtomasyonDbContext context)
        {
            _context = context;
        }

        // Tüm ödünç alma işlemlerini çekerken gecikmişleri otomatik günceller.
        public async Task<IEnumerable<OduncIslemi>> GetAllOduncIslemleriAsync()
        {
            // Teslim tarihi geçmiş ve durumu hala "TeslimEdilmedi" olanları bul
            var gecikmisIslemler = await _context.OduncIslemleri
                .Where(o => o.TeslimTarihi < DateTime.Now && o.Durum == TeslimDurumu.TeslimEdilmedi)
                .ToListAsync();

            // Eğer böyle bir kayıt varsa, durumlarını "Gecikmis" olarak güncelle
            if (gecikmisIslemler.Any())
            {
                foreach (var islem in gecikmisIslemler)
                {
                    islem.Durum = TeslimDurumu.Gecikmis;
                }
                await _context.SaveChangesAsync(); // Değişiklikleri kaydet
            }

            // Güncel listeyi ilişkili Kitap ve Uye bilgileriyle birlikte döndür
            return await _context.OduncIslemleri
                                 .Include(oi => oi.Kitap)
                                 .Include(oi => oi.Uye)
                                 .ToListAsync();
        }

        public async Task<OduncIslemi> GetOduncIslemiByIdAsync(int id)
        {
            return await _context.OduncIslemleri
                                 .Include(oi => oi.Kitap)
                                 .Include(oi => oi.Uye)
                                 .FirstOrDefaultAsync(oi => oi.Id == id);
        }

        public async Task AddOduncIslemiAsync(OduncIslemi oduncIslemi)
        {
            _context.OduncIslemleri.Add(oduncIslemi);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateOduncIslemiAsync(OduncIslemi oduncIslemi)
        {
            _context.Entry(oduncIslemi).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteOduncIslemiAsync(int id)
        {
            var oduncIslemi = await _context.OduncIslemleri.FindAsync(id);
            if (oduncIslemi != null)
            {
                _context.OduncIslemleri.Remove(oduncIslemi);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> OduncIslemiExistsAsync(int id)
        {
            return await _context.OduncIslemleri.AnyAsync(e => e.Id == id);
        }

        // Kitabı Geri Alma ve Stoğu Güncelleme Metodu
        public async Task<bool> GeriAlAsync(int oduncIslemiId)
        {
            // Ödünç işlemini ve ilişkili kitabını tek seferde veritabanından çek
            var oduncIslemi = await _context.OduncIslemleri
                .Include(oi => oi.Kitap)
                .FirstOrDefaultAsync(oi => oi.Id == oduncIslemiId);

            if (oduncIslemi == null)
            {
                return false; // İşlem bulunamadıysa false dön
            }

            // Eğer kitap bilgisi varsa, stoğunu bir artır
            if (oduncIslemi.Kitap != null)
            {
                oduncIslemi.Kitap.MevcutAdet++;
            }

            // Ödünç kaydını sil
            _context.OduncIslemleri.Remove(oduncIslemi);

            // Hem stok artışını hem de kayıt silme işlemini veritabanına tek seferde kaydet
            await _context.SaveChangesAsync();

            return true; // İşlem başarılı
        }
    }
}