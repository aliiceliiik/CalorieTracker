# Fiziksel Aktivite & Kalori Takip Uygulaması (WinForms)

Bu proje, kullanıcıların fiziksel aktivitelerini kaydedip yakılan kalori miktarını hesaplayabildiği **C# Windows Forms** tabanlı bir masaüstü uygulamasıdır.  
Veriler **SQL Server** üzerinde tutulur ve arayüzde günlük/haftalık analizler grafiklerle sunulur.

> Ders: **Programlama Dilleri**  
> Öğretim Elemanı: **Zafer Güney**  
> Öğrenci: **Ali Çelik** (23040301059)

---

## ✨ Özellikler

- **Kullanıcı yönetimi:** ekleme / güncelleme / silme (ad, yaş, boy, kilo, cinsiyet)
- **Aktivite türü yönetimi:** MET değerleriyle aktivite tanımlama (kardiyo vb.)
- **Aktivite kayıtları:** süre, tarih, aktivite türü seçerek log tutma
- **Kalori hesabı:** MET, kilo ve süreye göre otomatik hesaplama
- **Dashboard & Raporlama:** günlük/haftalık performans grafikleri + hedef takibi

---

## 🧮 Kalori Hesaplama

Kullanılan formül:

**Kalori = MET × Kilo × Süre (saat)**

Örnek: MET=8, Kilo=70, Süre=30dk (=0.5 saat)  
Kalori = 8 × 70 × 0.5 = 280 kcal

---

## 🧱 Mimari

Proje, okunabilirliği ve geliştirme kolaylığını artırmak için **katmanlı (3-layer) mimari** ile düzenlenmiştir:

- **CalorieTracker.WinForms (UI Layer)**
  - Formlar, kullanıcı etkileşimi, ekranlar
  - Grafikler (Chart / LiveCharts)

- **CalorieTracker.Business (Business Layer)**
  - İş kuralları ve servisler (UserService, ActivityService)
  - Kalori hesaplama, raporlamaya hazırlık (son 7 gün, günlük toplamlar vb.)

- **CalorieTracker.Data (Data Access Layer)**
  - Entity Framework Core (Code First)
  - DbContext, Entities, Migrations
  - SQL Server bağlantısı

---

## 🧰 Kullanılan Teknolojiler

- **C# / .NET (WinForms)**
- **SQL Server**
- **Entity Framework Core (Code First + Migrations)**
- **Grafik bileşenleri:** Chart / LiveCharts WinForms

---

## 📁 Klasör Yapısı

ProgramlamaDilleriProje
├─ CalorieTracker.WinForms
├─ CalorieTracker.Business
├─ CalorieTracker.Data
├─ images
└─ ProgramlamaDilleriProje.sl


---

## ⚙️ Kurulum & Çalıştırma

1) SQL Server’da bir veritabanı oluştur (örn: `CalorieTrackerDb`)  
2) `CalorieTracker.WinForms` içindeki `appsettings.json` / connection string alanını kendi SQL Server’ına göre güncelle  
3) Migration’ları uygula:
   - Package Manager Console:
     - `Update-Database`
4) `CalorieTracker.WinForms` projesini **Startup Project** yap ve çalıştır.

> Not: Proje EF Core Code First kullanır; migrations klasörü Data katmanındadır.

---

## 🖼️ Ekran Görüntüleri

### Kullanıcı Seç / Kullanıcı Yönetimi
![Kullanıcı Yönetimi](images/Screenshot_1.png)

### Dashboard (Grafik ve Özet Paneli)
![Dashboard](images/Screenshot_2.png)

### Aktivite Ekle / Kardiyo Girişi
![Aktivite Ekle](images/Screenshot_3.png)

### Kullanıcı Güncelle / Detay
![Kullanıcı Güncelle](images/Screenshot_4.png)

### Geçmiş Aktivite Listesi
![Geçmiş](images/Screenshot_5.png)

### Aktivite Türü Yönetimi (MET)
![Aktivite Türleri](images/Screenshot_6.png)

### Ek Yönetim / Ayar Ekranı
![Ek Ekran](images/Screenshot_7.png)


---

## ✅ Notlar / Geliştirme Fikirleri

- Aktivite kayıtlarına “nabız” / “mesafe” gibi ek alanlar
- PDF/Excel rapor çıktısı
- Kullanıcı bazlı hedef kalori belirleme ve bildirimler
- Daha detaylı istatistik ekranı (en çok yapılan aktivite vb.)

---

## 📌 Kaynakça

- Ainsworth, B. E., et al. (2011). *Compendium of Physical Activities: MET Values.*
- Microsoft Docs – WinForms / EF Core / SQL Server
