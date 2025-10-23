using UstaPlatform.Domain.Interfaces;
using UstaPlatform.Domain.Models;

namespace DistanceBasedPricingPlugin;

public class DistanceBasedPricingRule : IPriceRulePlugin
{
    public string Name => "Mesafe Bazlı Fiyatlandırma";
    public string Description => "Mesafeye göre fiyat hesaplama - 5km üzeri için km başına 10 TL ek ücret";

    public async Task<PriceCalculationResult> CalculatePriceAsync(PriceCalculationRequest request)
    {
        var originalPrice = request.Service.BasePrice;
        var distanceAttribute = request.Attributes.FirstOrDefault(a => a.Name == "Mesafe");
        
        if (distanceAttribute == null || !decimal.TryParse(distanceAttribute.Value, out var distance))
        {
            return new PriceCalculationResult
            {
                OriginalPrice = originalPrice,
                FinalPrice = originalPrice,
                Success = true,
                AppliedRuleName = Name
            };
        }

        var adjustments = new List<PriceAdjustment>();
        var finalPrice = originalPrice;

        if (distance > 5)
        {
            var extraDistance = distance - 5;
            var extraCharge = extraDistance * 10; // km başına 10 TL
            finalPrice += extraCharge;
            
            adjustments.Add(new PriceAdjustment
            {
                Description = $"Mesafe ek ücreti ({extraDistance:F1} km x 10 TL)",
                Amount = extraCharge,
                Type = "surcharge"
            });
        }

        return new PriceCalculationResult
        {
            OriginalPrice = originalPrice,
            FinalPrice = finalPrice,
            Success = true,
            AppliedRuleName = Name,
            Adjustments = adjustments
        };
    }

    public async Task<bool> IsApplicableAsync(PriceCalculationRequest request)
    {
        var distanceAttribute = request.Attributes.FirstOrDefault(a => a.Name == "Mesafe");
        if (distanceAttribute == null || !decimal.TryParse(distanceAttribute.Value, out var distance))
        {
            return false;
        }

        return distance > 5;
    }
}
