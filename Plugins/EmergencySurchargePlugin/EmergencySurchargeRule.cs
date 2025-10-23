using UstaPlatform.Domain.Interfaces;
using UstaPlatform.Domain.Models;

namespace EmergencySurchargePlugin;

public class EmergencySurchargeRule : IPriceRulePlugin
{
    public string Name => "Acil Durum Ek Ücreti";
    public string Description => "Acil durum hizmetleri için %50 ek ücret uygular";

    public async Task<PriceCalculationResult> CalculatePriceAsync(PriceCalculationRequest request)
    {
        var originalPrice = request.Service.BasePrice;
        var surchargeAmount = originalPrice * 0.5m; // %50 ek ücret
        var finalPrice = originalPrice + surchargeAmount;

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
                    Description = "Acil durum ek ücreti (%50)",
                    Amount = surchargeAmount,
                    Type = "surcharge"
                }
            }
        };
    }

    public async Task<bool> IsApplicableAsync(PriceCalculationRequest request)
    {
        // Acil durum özelliği var mı kontrol et
        var emergencyAttribute = request.Attributes.FirstOrDefault(a => 
            a.Name == "Acil Durum" && a.Value == "Evet");
        
        return emergencyAttribute != null;
    }
}
