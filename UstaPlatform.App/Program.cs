using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using UstaPlatform.Domain.Interfaces;
using UstaPlatform.Domain.Models;
using UstaPlatform.Infrastructure.Repositories;
using UstaPlatform.Pricing.Services;

namespace UstaPlatform.App;

class Program
{
    private static readonly List<UserRequest> Requests = new();

    static async Task Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.Title = "🌆 UstaPlatform - Akıllı Hizmet Eşleştirme Sistemi";


        // Dependency Injection setup
        IServiceRepository serviceRepository = new InMemoryServiceRepository();
        ICategoryRepository categoryRepository = new InMemoryCategoryRepository();
        IPriceRuleRepository priceRuleRepository = new InMemoryPriceRuleRepository();
        IUstaRepository ustaRepository = new InMemoryUstaRepository();
        IPriceRuleEngine pricingEngine = new PricingEngine(priceRuleRepository);

        while (true)
        {

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("═══════════════════════════════════════════════");
            Console.WriteLine($"  🌆  UstaPlatform - {DateTime.Now:dd MMM yyyy, HH:mm}");
            Console.WriteLine("═══════════════════════════════════════════════\n");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("[1]  🧾  Hizmetleri Listele");
            Console.WriteLine("[2]  💰  Fiyat Hesapla");
            Console.WriteLine("[3]  ⚙️  Fiyat Kurallarını Listele");
            Console.WriteLine("[4]  🧱  Talep Aç");
            Console.WriteLine("[5]  📋  Talepleri Listele");
            Console.WriteLine("[6]  🧰  Usta Durumlarını Gör");
            Console.WriteLine("[7]  ❌  Çıkış");
            Console.Write("\n💾  Komut Giriniz: ");
            Console.ResetColor();

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    await ListServicesAsync(serviceRepository);
                    break;
                case "2":
                    await CalculatePriceAsync(serviceRepository, pricingEngine);
                    break;
                case "3":
                    await ListPriceRulesAsync(priceRuleRepository);
                    break;
                case "4":
                    await OpenRequestAsync(serviceRepository, ustaRepository, pricingEngine);
                    break;
                case "5":
                    ListRequests();
                    break;
                case "6":
                    await ListMastersAsync(ustaRepository);
                    break;
                case "7":
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\n🛑  UstaPlatform kapatılıyor, görüşmek üzere!");
                    Console.ResetColor();
                    await Task.Delay(1000);
                    return;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\n⚠️  Geçersiz seçim, lütfen 1–7 arasında bir değer girin!");
                    Console.ResetColor();
                    await Task.Delay(1000);
                    break;
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\nDevam etmek için Enter'a basın...");
            Console.ResetColor();
            Console.ReadLine();
            Console.Clear();
        }
    }

    static async Task ListServicesAsync(IServiceRepository serviceRepository)
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("═══════════════════════════════════════════════");
        Console.WriteLine("              🧾  MEVCUT HİZMETLER");
        Console.WriteLine("═══════════════════════════════════════════════");
        Console.ResetColor();
        var services = await serviceRepository.GetAllAsync();

        foreach (var service in services)
        {
            Console.WriteLine($"🎯 ID: {service.Id}");
            Console.WriteLine($"👤 Ad: {service.Name}");
            Console.WriteLine($"⭐ Açıklama: {service.Description}");
            Console.WriteLine($"💵 Temel Fiyat: {service.BasePrice:C}");
            Console.WriteLine($"✨ Kategori: {service.Category?.Name}");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("-----------------------------------------------");
            Console.ResetColor();
        }
    }

    static async Task CalculatePriceAsync(IServiceRepository serviceRepository, IPriceRuleEngine pricingEngine)
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("═══════════════════════════════════════════════");
        Console.WriteLine("              💰  FİYAT HESAPLAMA");
        Console.WriteLine("═══════════════════════════════════════════════");
        Console.ResetColor();

        Console.Write("Hizmet ID'sini girin: ");
        if (!int.TryParse(Console.ReadLine(), out int serviceId))
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n⚠️  Geçersiz hizmet ID!");
            Console.ResetColor();
            return;
        }

        var service = await serviceRepository.GetByIdAsync(serviceId);
        if (service == null)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n⚠️  Hizmet bulunamadı!");
            Console.ResetColor();
            return;
        }

        Console.WriteLine($"\nSeçilen Hizmet: {service.Name}");
        Console.WriteLine($"Temel Fiyat: {service.BasePrice:C}");

        var request = new PriceCalculationRequest
        {
            Service = service,
            Attributes = service.Attributes.ToList()
        };

        var result = await pricingEngine.CalculatePriceAsync(request);

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\n═══════════════════════════════════════════════");
        Console.WriteLine("═════════   Fiyat Hesaplama Sonucu    ═════════\n");
        Console.ResetColor();
        Console.WriteLine($"Orijinal Fiyat: {result.OriginalPrice:C}");
        Console.WriteLine($"Final Fiyat: {result.FinalPrice:C}");
        Console.WriteLine($"Uygulanan Kural: {result.AppliedRuleName}");
        Console.WriteLine($"Başarılı: {(result.Success ? "Evet" : "Hayır")}");
    }

    static async Task ListPriceRulesAsync(IPriceRuleRepository priceRuleRepository)
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("═══════════════════════════════════════════════");
        Console.WriteLine("          📋  AKTİF FİYAT KURALLARI");
        Console.WriteLine("═══════════════════════════════════════════════");
        Console.ResetColor();

        var rules = await priceRuleRepository.GetActiveRulesAsync();

        foreach (var rule in rules.OrderByDescending(r => r.Priority))
        {
            Console.WriteLine($"🎯 ID: {rule.Id}");
            Console.WriteLine($"👤 Ad: {rule.Name}");
            Console.WriteLine($"⭐ Açıklama: {rule.Description}");
            Console.WriteLine($"🧭 Öncelik: {rule.Priority}");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("-----------------------------------------------");
            Console.ResetColor();
        }
    }

    // === 4. Özellik: Talep Aç ===
    static async Task OpenRequestAsync(IServiceRepository serviceRepository, IUstaRepository ustaRepository, IPriceRuleEngine pricingEngine)
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("═══════════════════════════════════════════════");
        Console.WriteLine("              🧱  YENİ TALEP OLUŞTUR");
        Console.WriteLine("═══════════════════════════════════════════════");
        Console.ResetColor();

        Console.Write("Ad Soyad: ");
        var citizenName = Console.ReadLine();

        Console.Write("Talep Açıklaması: ");
        var description = Console.ReadLine();

        Console.Write("\nTalep edilecek hizmet ID'sini girin: ");
        if (!int.TryParse(Console.ReadLine(), out int serviceId))
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n⚠️  Geçersiz hizmet ID!");
            Console.ResetColor();
            return;
        }

        var service = await serviceRepository.GetByIdAsync(serviceId);
        if (service == null)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n⚠️  Hizmet bulunamadı!");
            Console.ResetColor();
            return;
        }

        // Uygun ustayı bul
        var uygunUsta = await ustaRepository.GetByServiceAsync(service);

        // Eğer uygun usta yoksa (örneğin tüm ustalar doluysa)
        if (uygunUsta == null || !uygunUsta.Aktif)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n⚠️  Bu hizmet için şu anda boşta usta bulunmuyor!");
            Console.ResetColor();
            return;
        }

        Console.WriteLine($"\nUygun usta bulundu: {uygunUsta.TamAd} ({uygunUsta.UzmanlikAlani})");

        // Yeni iş ataması → ustanın yoğunluğunu artır
        await ustaRepository.IncreaseWorkloadAsync(uygunUsta.Id);


        // Fiyat hesapla
        var calcReq = new PriceCalculationRequest
        {
            Service = service,
            Attributes = service.Attributes.ToList()
        };

        var result = await pricingEngine.CalculatePriceAsync(calcReq);

        // Talebi kaydet
        var userRequest = new UserRequest
        {
            CitizenName = citizenName ?? "Bilinmiyor",
            Description = description ?? "Açıklama girilmedi",
            ServiceName = service.Name,
            AssignedMaster = uygunUsta.TamAd,
            EstimatedPrice = result.FinalPrice,
            DateCreated = DateTime.Now
        };
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("\n✅ Talep başarıyla oluşturuldu ve kaydedildi.");
        Console.ResetColor();
        Requests.Add(userRequest);
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\n═══════════════════════════════════════════════");
        Console.WriteLine("═══════════════   Talep Özeti   ═══════════════\n");
        Console.ResetColor();
        Console.WriteLine($"👤 Vatandaş: {userRequest.CitizenName}");
        Console.WriteLine($"🧾 Talep: {userRequest.Description}");
        Console.WriteLine($"🧱 Hizmet: {userRequest.ServiceName}");
        Console.WriteLine($"🧰 Atanan Usta: {userRequest.AssignedMaster}");
        Console.WriteLine($"💵 Tahmini Fiyat: {userRequest.EstimatedPrice:C}");
        Console.WriteLine($"📅 Tarih: {userRequest.DateCreated}");
        
    }

    static void ListRequests()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("═══════════════════════════════════════════════");
        Console.WriteLine("            📋  KAYDEDİLEN TALEPLER");
        Console.WriteLine("═══════════════════════════════════════════════");
        Console.ResetColor();

        if (!Requests.Any())
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n⚠️  Henüz hiç talep bulunmuyor.");
            Console.ResetColor();
            return;
        }

        int index = 1;
        foreach (var req in Requests)
        {
            Console.WriteLine($"🧾 Talep #{index++}");
            Console.WriteLine($"👤 Vatandaş: {req.CitizenName}");
            Console.WriteLine($"⭐ Açıklama: {req.Description}");
            Console.WriteLine($"🧱 Hizmet: {req.ServiceName}");
            Console.WriteLine($"🧰 Atanan Usta: {req.AssignedMaster}");
            Console.WriteLine($"💵 Tahmini Fiyat: {req.EstimatedPrice:C}");
            Console.WriteLine($"📅 Tarih: {req.DateCreated}");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("-----------------------------------------------");
            Console.ResetColor();
        }
    }

    static async Task ListMastersAsync(IUstaRepository ustaRepository)
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("═══════════════════════════════════════════════");
        Console.WriteLine("              🧰  USTA DURUMLARI");
        Console.WriteLine("═══════════════════════════════════════════════");
        Console.ResetColor();

        var ustalar = await ustaRepository.GetAllAsync();

        if (!ustalar.Any())
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n⚠️  Henüz sistemde kayıtlı usta yok.");
            Console.ResetColor();
            return;
        }

        foreach (var usta in ustalar)
        {
            string durum = usta.Yogunluk switch
            {
                0 => "🟢 Boşta",
                <= 2 => "🟡 Meşgul",
                _ => "🔴 Dolu"
            };

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"👤  {usta.TamAd,-25} | {usta.UzmanlikAlani}");
            Console.ResetColor();

            Console.WriteLine($"🎯  Id       : {usta.Id}");
            Console.WriteLine($"📞  Telefon  : {usta.Telefon}");
            Console.WriteLine($"📧  Email    : {usta.Email}");
            Console.WriteLine($"📍  Adres    : {usta.Adres}");
            Console.WriteLine($"⭐  Puan     : {usta.Puan}");
            Console.WriteLine($"📦  İş Sayısı: {usta.Yogunluk}");
            Console.WriteLine($"⚙️   Durum   : {durum}");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("-----------------------------------------------");
            Console.ResetColor();
        }
    }
}

// === Basit Model Sınıfı ===
class UserRequest
{
    public string CitizenName { get; set; } = "";
    public string Description { get; set; } = "";
    public string ServiceName { get; set; } = "";
    public string AssignedMaster { get; set; } = "";
    public decimal EstimatedPrice { get; set; }
    public DateTime DateCreated { get; set; }
}
