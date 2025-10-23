using UstaPlatform.Domain.Models;

namespace UstaPlatform.Domain.Interfaces;

public interface IPriceRuleEngine
{
    Task<PriceCalculationResult> CalculatePriceAsync(PriceCalculationRequest request);
    Task<List<PriceRule>> GetApplicableRulesAsync(PriceCalculationRequest request);
}
