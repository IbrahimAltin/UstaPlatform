# 🏙️ UstaPlatform – Dinamik Fiyat Hesaplama Sistemi  

Bu proje, **.NET 8** tabanlı, **plugin mimarisi** kullanarak dinamik fiyat hesaplama yapabilen bir sistemdir.  
**Reflection** ile çalışma anında (runtime) eklentileri yükler ve tanımlı fiyat kurallarını uygular.

---

## 📘 Proje Hakkında  
**UstaPlatform**, vatandaşların hizmet taleplerini (temizlik, tamir, nakliye vb.)  
en uygun ustalarla akıllı şekilde eşleştiren, fiyat hesaplamasını dinamik yapan  
ve **plug-in (eklentili)** mimarisiyle genişletilebilen bir platformdur.  

Proje, **Nesne Yönelimli Programlama (NYP)** ve **İleri C#** konularındaki ilkeleri  
(özellikle **SOLID prensipleri**) pratik olarak uygulamaktadır.

---

## 🗂️ Proje Yapısı
```
UstaPlatformApp/
├── UstaPlatform.sln                          # Ana çözüm dosyası
│
├── UstaPlatform.Domain/                      # Domain (iş mantığı) katmanı
│   ├── Models/                               # Temel varlık modelleri
│   │   ├── Usta.cs                           # Usta (yoğunluk, rota, uzmanlık)
│   │   ├── Service.cs                        # Hizmet modeli
│   │   ├── WorkOrder.cs                      # İş emri modeli (planlama için)
│   │   ├── Schedule.cs                       # Usta takvimi (indexer yapısı)
│   │   └── Route.cs                          # Günlük rota (IEnumerable)
│   └── Interfaces/                           # Arayüz tanımları
│       ├── IServiceRepository.cs             # Hizmet erişimi
│       ├── ICategoryRepository.cs            # Kategori erişimi
│       ├── IPriceRuleRepository.cs           # Fiyat kuralı erişimi
│       ├── IPriceRuleEngine.cs               # Fiyatlama motoru arayüzü
│       └── IUstaRepository.cs                # Usta erişim arayüzü
│
├── UstaPlatform.Pricing/                     # Dinamik fiyat hesaplama katmanı
│   ├── Models/                               # Hesaplama modelleri (Request/Result)
│   └── Services/                             # PricingEngine servisi
│
├── UstaPlatform.Infrastructure/              # Altyapı katmanı (In-Memory)
│   └── Repositories/                         # Repository implementasyonları
│       ├── InMemoryServiceRepository.cs
│       ├── InMemoryCategoryRepository.cs
│       ├── InMemoryPriceRuleRepository.cs
│       └── InMemoryUstaRepository.cs
│
├── UstaPlatform.App/                         # Konsol uygulaması
│   ├── Program.cs                            # Ana uygulama (menü & iş akışı)
│   └── UserRequest.cs                        # Talep modeli (vatandaş → hizmet → usta)
│
├── Plugins/                                  # Derlenmiş DLL eklentileri
│   ├── EmergencySurchargePlugin.dll          # Acil durum eklentisi
│   └── DistanceBasedPricingPlugin.dll        # Mesafe bazlı fiyat eklentisi
│
└── PluginSources/                            # Eklenti kaynak kodları
    ├── EmergencySurchargePlugin/
    └── DistanceBasedPricingPlugin/
```

---

## 🔄 Temel İş Akışı

- 1️⃣ Vatandaş talep açar  
- 2️⃣ Sistem uygun (boşta) ustayı seçer  
- 3️⃣ Fiyat kuralları uygulanır ve ücret hesaplanır  
- 4️⃣ İş emri atanır, ustanın yoğunluğu güncellenir  
- 5️⃣ Talepler listelenir, ustaların durumu görüntülenir  

---

## ⚙️ Uygulama Özellikleri

### 🏗️ Mimari
- **Clean Architecture** prensiplerine uygun katmanlı yapı  
- **Repository Pattern** ile veri erişimi  
- **Plugin Architecture** ile genişletilebilir fiyat kuralları  
- **Dependency Injection** destekli modüler yapı  

### 🔧 Teknik Özellikler
- **.NET 8** tabanlı modern mimari  
- **Async/Await** ile asenkron işlemler  
- **Reflection** ile runtime plugin yükleme  
- **In-Memory veri saklama** (demo için)  
- **UTF-8 renkli konsol arayüzü**  
- **OCP & SRP** prensiplerine uygun genişletilebilir yapı  

### 💰 Fiyat Hesaplama
- Dinamik fiyat kuralları (örn. Mesafe, Acil Durum, Sadık Müşteri)  
- Koşullu ve öncelik bazlı fiyat hesaplama  
- Fiyat ayarlama geçmişi (adjustments) raporu  
- Plugin tabanlı modüler fiyat motoru  
- Hata yönetimi ve kural bazlı optimizasyon  

### 🧱 Talep ve Usta Yönetimi
- Vatandaş bazlı talep oluşturma  
- Hizmet ID’ye göre uygun usta seçimi  
- Talep sonrası ustanın yoğunluğunun artması  
- Yoğunluğa göre renkli durum göstergesi:  
  🟢 Boşta | 🟡 Meşgul | 🔴 Dolu  
- Talepler, ustalar ve hizmetler ayrı ayrı listelenebilir  

---

## 🧭 Ana Menü Seçenekleri

- **Hizmetleri Listele** — Mevcut hizmetleri ve özelliklerini görüntüler  
- **Fiyat Hesapla** — Seçilen hizmet için dinamik fiyat hesaplaması yapar  
- **Fiyat Kurallarını Listele** — Aktif fiyat kurallarını görüntüler  
- **Talep Aç** — Vatandaş için yeni hizmet talebi oluşturur  
- **Talepleri Listele** — Oluşturulmuş talepleri listeler  
- **Usta Durumlarını Gör** — Ustaların yoğunluk ve durum bilgilerini gösterir  
- **Çıkış** — Uygulamadan güvenli çıkış yapar  

---

## 🚀 Kurulum ve Çalıştırma

### Gereksinimler
- .NET 8 SDK  
- Visual Studio 2022 veya VS Code  

### Adımlar
```bash
git clone https://github.com/IbrahimAltin/UstaPlatform.git
cd UstaPlatformApp
dotnet build
dotnet run --project UstaPlatform.App
```

---

## 🧩 Plugin Geliştirme

### Yeni Plugin Oluşturma
```bash
dotnet new classlib -n MyCustomPlugin -f net8.0
dotnet add reference ../../UstaPlatform.Domain/UstaPlatform.Domain.csproj
```

```csharp
public class MyCustomRule : IPriceRulePlugin
{
    public string Name => "Özel Kuralım";
    public string Description => "Özel fiyat hesaplama kuralı";

    public async Task<PriceCalculationResult> CalculatePriceAsync(PriceCalculationRequest request)
    {
        // Fiyat hesaplama mantığınız
    }

    public async Task<bool> IsApplicableAsync(PriceCalculationRequest request)
    {
        // Kuralın uygulanabilirliğini kontrol edin
    }
}
```

### Mevcut Plugin’ler
#### 🧯 EmergencySurchargePlugin  
- Acil durumlarda %50 ek ücret uygular.  
#### 📏 DistanceBasedPricingPlugin  
- 5 km üzerindeki her km için +10₺ ek ücret ekler.  

---

## 🧩 Domain Modelleri
- **Service** – Hizmet bilgisi, kategori ve fiyat  
- **PriceRule** – Kurallar, koşullar, öncelikler  
- **PriceCalculationRequest/Result** – Fiyat hesaplama isteği ve sonucu  

---

## 🔮 Gelecek Güncellemeler
1️⃣ **WorkOrder Otomatik Oluşturma** — Her talep sonrası iş emri oluşturulacak ve ustanın takvimine eklenecek.  
2️⃣ **Kalıcı Veri Saklama (JSON)** — Talepler ve ustalar JSON olarak kaydedilecek.  

---

## 🧑‍💻 Geliştirici Notu
Bu proje klasik bir “veritabanı + iş mantığı” yapısı yerine,  
**tam nesne yönelimli** ve **modüler** bir mimari örneğidir.  

Renkli konsol arayüzü, kullanıcı deneyimini geliştirirken  
temiz kod prensiplerini uygulamalı şekilde göstermektedir.

---

## 🧑‍💻🤝 Katkıda Bulunma
1. Fork yapın  
2. Branch oluşturun → `feature/AmazingFeature`  
3. Commit → `git commit -m "Add AmazingFeature"`  
4. Push → `git push origin feature/AmazingFeature`  
5. Pull Request açın  
