using UstaPlatform.Domain.Models;

namespace UstaPlatform.Domain.Interfaces;

public interface IPriceRulePlugin
{
    string Name { get; }
    string Description { get; }
    Task<PriceCalculationResult> CalculatePriceAsync(PriceCalculationRequest request);
    Task<bool> IsApplicableAsync(PriceCalculationRequest request);
}
