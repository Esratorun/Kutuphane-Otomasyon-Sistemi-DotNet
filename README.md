# 📚 Kütüphane Otomasyon Sistemi (Library Management System)

![C#](https://img.shields.io/badge/Language-C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![.NET MAUI](https://img.shields.io/badge/Framework-.NET%20MAUI-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/Database-SQL%20Server-CC2927?style=for-the-badge&logo=microsoft-sql-server&logoColor=white)
![Architecture](https://img.shields.io/badge/Architecture-N--Tier-blue?style=for-the-badge)

Merhaba! 👋 Bu proje, modern kütüphanecilik ihtiyaçlarını karşılamak üzere **.NET MAUI** (Multi-platform App UI) teknolojisi ile geliştirdiğim kapsamlı bir otomasyon çözümüdür. Projenin temelinde, sürdürülebilir ve geliştirilebilir kod yapısını sağlamak amacıyla **Katmanlı Mimari (N-Tier Architecture)** prensiplerini uyguladım.

## 🚀 Proje Özellikleri

Sistem, kütüphane ekosistemindeki üç farklı kullanıcı rolü için özelleştirilmiş deneyimler sunar:

### 👤 1. Yönetici (Admin) Modülü
* **Personel Yönetimi:** Kütüphane çalışanlarının sisteme eklenmesi, yetkilendirilmesi ve yönetimi.
* **Genel İstatistikler:** Kütüphanedeki anlık kitap sayısı, aktif üye durumu ve hareket dökümleri.
* **Sistem Kontrolü:** Uygulama genel ayarlarının yapılandırılması.

### 🧑‍💼 2. Personel (Staff) Modülü
* **Envanter Yönetimi:** Yeni kitap girişi, kategori düzenlemeleri ve stok takibi.
* **Ödünç/İade İşlemleri:** Üyelerin kitap alma ve teslim etme süreçlerinin hızlıca yönetilmesi.
* **Üye Takibi:** Üye bilgilerinin görüntülenmesi ve güncellenmesi.

### 📖 3. Üye (Member) Modülü
* **Katalog Tarama:** Gelişmiş filtreleme ile kitap adına, yazara veya türe göre arama.
* **Kişisel Profil:** Ödünç alınan kitapların ve teslim tarihlerinin takibi.

---

## 🏗️ Mimari ve Teknik Detaylar

Bir Bilgisayar Mühendisliği öğrencisi olarak, bu projede **Clean Code** standartlarına ve endüstriyel tasarım desenlerine sadık kaldım:

* **Backend:** ASP.NET Core Web API
* **Frontend:** .NET MAUI (Windows & Android uyumlu)
* **Veritabanı:** Microsoft SQL Server
* **ORM:** Entity Framework Core (Code-First Yaklaşımı)
* **Mimari:** N-Tier (Core, Data Access, Business, UI katmanları)

---

## ⚙️ Kurulum ve İlk Giriş

Veri güvenliği standartları gereği, proje dosyaları içerisinde `.mdf` (veritabanı) dosyası veya önceden tanımlanmış kullanıcı şifreleri **bulunmamaktadır**.

Projeyi kendi bilgisayarınızda kurup test etmek için lütfen aşağıdaki adımları izleyin:

1.  Projeyi klonlayın ve Visual Studio'da açın.
2.  `appsettings.json` dosyasındaki bağlantı adresini (Connection String) kendi yerel sunucunuza göre düzenleyin.
3.  **Package Manager Console** ekranını açın ve aşağıdaki komutla boş veritabanını oluşturun:
    ```powershell
    Update-Database
    ```
4.  Projeyi (önce API, sonra UI olacak şekilde) çalıştırın.
5.  Giriş ekranındaki **"Kayıt Ol"** butonunu kullanarak sisteme ilk üyeliğinizi (varsayılan olarak "Üye" yetkisinde) oluşturun.
6.  *(Opsiyonel)* Yönetici (Admin) yetkilerini test etmek isterseniz, veritabanına giderek oluşturduğunuz kullanıcının `Role` sütununu manuel olarak güncelleyebilirsiniz.

---

### 📞 İletişim & Destek

Bu proje, yazılım geliştirme tutkumun ve teknik becerilerimin bir yansımasıdır. Kodları incelediğiniz için teşekkür ederim! Herhangi bir geri bildiriminiz veya sorunuz olursa bana ulaşabilirsiniz:

**Esra Torun**
www.linkedin.com/in/esra-torun-7b1123297 | esratorun2004@icloud.com
