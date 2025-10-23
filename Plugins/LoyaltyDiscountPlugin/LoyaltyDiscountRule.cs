using UstaPlatform.Domain.Interfaces;
using UstaPlatform.Domain.Models;

namespace LoyaltyDiscountPlugin;

public class LoyaltyDiscountRule : IPriceRulePlugin
{
    public string Name => "Sadakat İndirimi";
    public string Description => "Sadık müşteriler için %10 indirim uygular";

    public async Task<PriceCalculationResult> CalculatePriceAsync(PriceCalculationRequest request)
    {
        var originalPrice = request.Service.BasePrice;
        var discountAmount = originalPrice * 0.10m; // %10 indirim
        var finalPrice = originalPrice - discountAmount;

        return new PriceCalculationResult
        {
            OriginalPrice = originalPrice,
            FinalPrice = finalPrice,
            Success = true,
            AppliedRuleName = Name,
            Adjustments = new List<PriceAdjustment>
            {
                new()
                {
                    Description = "Sadakat indirimi (%10)",
                    Amount = -discountAmount, // Negatif değer (indirim)
                    Type = "discount"
                }
            }
        };
    }

    public async Task<bool> IsApplicableAsync(PriceCalculationRequest request)
    {
        // Sadık müşteri özelliği var mı kontrol et
        var loyaltyAttribute = request.Attributes.FirstOrDefault(a => 
            a.Name == "Sadık Müşteri" && a.Value == "Evet");
        
        return loyaltyAttribute != null;
    }
}
