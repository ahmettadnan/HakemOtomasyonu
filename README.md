# Hakem Kurulu Otomasyonu

BTS304 - Veritabanı Yönetim Sistemleri dersi 2. Ödevi kapsamında geliştirilmiş, **C# .NET Framework 4.7.2 + MySQL** tabanlı, **N-katmanlı mimari** ve **stored procedure** odaklı masaüstü Windows Forms uygulaması.

## Özellikler

- N-Katmanlı Mimari: `UI` (sunum), `BL` (iş kuralı), `DAL` (veri erişim).
- Tüm CRUD operasyonları **yalnızca stored procedure'ler üzerinden** yapılır (uygulama içinde direkt SQL yoktur).
- 6 ana tablo: `Takimlar`, `Hakemler`, `Futbolcular`, `Maclar`, `HakemAtamalari`, `KartOlaylari`.
- 28 stored procedure, 2 trigger (`trg_KirmiziKartCeza`, `trg_LisansKontrol`), 2 fonksiyon (`fn_MaasHesapla`, `fn_TakimOyuncuSayisi`).
- Modern temalı arayüz: ana menü (`FrmAna`) ve her tablo için ayrı yönetim formu.
- Canlı arama (DataGridView üzerinde anlık filtreleme).

## Klasör Yapısı

```
HakemOtomasyonu/
├── HakemOtomasyonu/
│   ├── DAL/   → VeritabaniBaglantisi.cs (MySQL bağlantı/SP yardımcısı)
│   ├── BL/    → İş kuralı sınıfları (HakemBL, TakimBL, MacBL, ...)
│   ├── UI/    → WinForms ekranları (FrmAna, FrmHakemler, ...)
│   ├── App.config (bağlantı dizesi burada)
│   └── HakemOtomasyonu.csproj
├── Veritabani.sql               → Tüm şema + SP + trigger + fonksiyon + örnek veriler (tek dosya)
└── _screens/                    → Form ekran görüntüleri
```

## Kurulum

### 1) Veritabanı

1. MySQL Workbench'i açın, yeni bir bağlantı (root/yerel) ile MySQL Server'a bağlanın.
2. `Veritabani.sql` dosyasının tamamını seçip tek seferde çalıştırın. Bu betik `hakem_otomasyonu` veritabanını sıfırdan oluşturur, tüm tabloları/SP/trigger/fonksiyonları kurar ve Süper Lig 2025-26 sezonundan örnek verileri (8 takım, MHK hakemleri, yıldız oyuncular, maçlar, hakem atamaları, kart olayları) ekler.
3. Yeniden çalıştırılabilir: dosya `DROP DATABASE IF EXISTS` ile başlar, her seferinde temiz bir kurulum yapar.

### 2) Uygulama

1. `HakemOtomasyonu.slnx` dosyasını Visual Studio 2022 ile açın.
2. **`HakemOtomasyonu/App.config` dosyasındaki connection string'i kendi MySQL şifrenize göre güncelleyin:**
   ```xml
   <add name="HakemOtomasyonuDB"
        connectionString="Server=localhost;Database=hakem_otomasyonu;Uid=root;Pwd=KENDI_SIFREN;"
        providerName="MySql.Data.MySqlClient" />
   ```
3. NuGet paketleri otomatik restore olur. F5 ile çalıştırın.

## Kullanılan Teknolojiler

- C# .NET Framework 4.7.2 (Windows Forms)
- MySQL 8.x
- MySql.Data NuGet paketi (9.7.0)
- System.Configuration.ConfigurationManager

## Ödev Şartları (BTS304)

| Şart | Karşılayan Bileşen |
|------|--------------------|
| N-katmanlı mimari | `UI / BL / DAL` klasörleri |
| Tüm DB işlemleri SP üzerinden | `VeritabaniBaglantisi.cs` yalnızca `CommandType.StoredProcedure` kullanır |
| En az 2 trigger | `trg_KirmiziKartCeza`, `trg_LisansKontrol` |
| En az 2 fonksiyon | `fn_MaasHesapla`, `fn_TakimOyuncuSayisi` |
| Her tablo için CRUD | 6 tablo × 4 işlem = tüm form/SP setleri mevcut |
| Anlamlı senaryo | Hakem Kurulu / Süper Lig hakem atama otomasyonu |

## Geliştirici

Ahmet Adnan Damar — BTS304 dönemlik projesi.
