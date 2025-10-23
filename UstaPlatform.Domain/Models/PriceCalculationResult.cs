namespace UstaPlatform.Domain.Models;

public class PriceCalculationResult
{
    public decimal OriginalPrice { get; set; }
    public decimal FinalPrice { get; set; }
    public List<PriceAdjustment> Adjustments { get; set; } = new();
    public string AppliedRuleName { get; set; } = string.Empty;
    public bool Success { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;
}

public class PriceAdjustment
{
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Type { get; set; } = string.Empty; // "discount", "surcharge", "multiplier"
}
