# UstaPlatform - Dinamik Fiyat Hesaplama Sistemi

Bu proje, .NET 8 tabanlı, plugin mimarisi kullanarak dinamik fiyat hesaplama yapabilen bir sistemdir. Reflection kullanarak runtime'da plugin'leri yükler ve fiyat kurallarını uygular.

## Proje Yapısı

```
UstaPlatformApp/
├── UstaPlatform.sln                    # Ana çözüm dosyası
├── UstaPlatform.Domain/                # Domain katmanı
│   ├── Models/                         # Domain modelleri
│   └── Interfaces/                     # Domain arayüzleri
├── UstaPlatform.Pricing/               # Fiyat hesaplama katmanı
│   └── Services/                       # PricingEngine servisi
├── UstaPlatform.Infrastructure/        # Altyapı katmanı
│   └── Repositories/                   # Repository implementasyonları
├── UstaPlatform.App/                   # Konsol uygulaması
│   └── Program.cs                      # Ana uygulama
├── Plugins/                           # Plugin DLL'leri
│   ├── EmergencySurchargePlugin.dll   # Acil durum ek ücret plugin'i
│   └── DistanceBasedPricingPlugin.dll # Mesafe bazlı fiyatlandırma plugin'i
└── Plugins/                           # Plugin kaynak kodları
    ├── EmergencySurchargePlugin/       # Acil durum plugin kaynak kodu
    └── DistanceBasedPricingPlugin/    # Mesafe plugin kaynak kodu
```

## Özellikler

### 🏗️ Mimari

- **Clean Architecture** prensiplerine uygun katmanlı yapı
- **Repository Pattern** ile veri erişimi
- **Plugin Architecture** ile genişletilebilir fiyat kuralları
- **Dependency Injection** hazır yapı

### 🔧 Teknik Özellikler

- **.NET 8** tabanlı
- **Reflection** ile runtime plugin yükleme
- **Async/Await** pattern
- **In-Memory** veri saklama (production'da veritabanı entegrasyonu yapılabilir)

### 💰 Fiyat Hesaplama

- Dinamik fiyat kuralları
- Koşullu fiyat hesaplama
- Öncelik bazlı kural uygulama
- Detaylı fiyat ayarlama raporları

## Kurulum ve Çalıştırma

### Gereksinimler

- .NET 8 SDK
- Visual Studio 2022 veya VS Code

### Adımlar

1. **Projeyi klonlayın:**

```bash
git clone https://github.com/IbrahimAltin/UstaPlatform.git
cd UstaPlatformApp
```

2. **Çözümü build edin:**

```bash
dotnet build
```

3. **Uygulamayı çalıştırın:**

```bash
dotnet run --project UstaPlatform.App
```

## Kullanım

### Ana Menü Seçenekleri

1. **Hizmetleri Listele** - Mevcut hizmetleri ve özelliklerini görüntüler
2. **Fiyat Hesapla** - Seçilen hizmet için dinamik fiyat hesaplama
3. **Fiyat Kurallarını Listele** - Aktif fiyat kurallarını görüntüler
4. **Çıkış** - Uygulamadan çıkış

### Fiyat Hesaplama Örneği

1. "Fiyat Hesapla" seçeneğini seçin
2. Hizmet ID'sini girin (1, 2, veya 3)
3. İsteğe bağlı ek özellikler ekleyin
4. Sistem otomatik olarak uygun fiyat kurallarını uygular

## Plugin Geliştirme

### Yeni Plugin Oluşturma

1. **Yeni class library projesi oluşturun:**

```bash
dotnet new classlib -n MyCustomPlugin -f net8.0
```

2. **Domain referansı ekleyin:**

```bash
dotnet add reference ../../UstaPlatform.Domain/UstaPlatform.Domain.csproj
```

3. **IPriceRulePlugin interface'ini implement edin:**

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
        // Kuralın uygulanabilir olup olmadığını kontrol edin
    }
}
```

4. **Plugin'i build edin ve Plugins klasörüne kopyalayın**

### Mevcut Plugin'ler

#### EmergencySurchargePlugin

- **Amaç:** Acil durum hizmetleri için %50 ek ücret
- **Koşul:** "Acil Durum" özelliği "Evet" olmalı
- **Uygulama:** Orijinal fiyat + %50 ek ücret

#### DistanceBasedPricingPlugin

- **Amaç:** Mesafeye göre fiyat hesaplama
- **Koşul:** Mesafe 5km'den fazla olmalı
- **Uygulama:** 5km üzeri her km için 10 TL ek ücret

## Domain Modelleri

### Service (Hizmet)

- Hizmet bilgileri ve temel fiyat
- Kategori ilişkisi
- Özellikler (Attributes)

### PriceRule (Fiyat Kuralı)

- Kural tanımı ve koşulları
- Plugin assembly ve sınıf bilgileri
- Öncelik ve aktiflik durumu

### PriceCalculationRequest/Result

- Fiyat hesaplama isteği ve sonucu
- Detaylı ayarlama bilgileri

## Geliştirme Notları

- Herhangi bir güncelleme yapıldığında girilecektir

### Gelebilecek Geliştirmeler

- [ ] Entity Framework Core entegrasyonu
- [ ] Web API katmanı
- [ ] Authentication/Authorization
- [ ] Logging (Serilog)
- [ ] Unit testler
- [ ] Docker desteği
- [ ] Configuration management

### Performans Optimizasyonları

- Plugin'lerin lazy loading'i
- Caching mekanizması
- Async/await optimizasyonları

## Katkıda Bulunma

1. Fork yapın
2. Feature branch oluşturun (`git checkout -b feature/AmazingFeature`)
3. Commit yapın (`git commit -m 'Add some AmazingFeature'`)
4. Push yapın (`git push origin feature/AmazingFeature`)
5. Pull Request oluşturun

## İletişim

Proje hakkında sorularınız için issue oluşturabilirsiniz.
