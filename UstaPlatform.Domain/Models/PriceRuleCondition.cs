namespace UstaPlatform.Domain.Models;

public class PriceRuleCondition
{
    public int Id { get; set; }
    public string AttributeName { get; set; } = string.Empty;
    public string Operator { get; set; } = string.Empty; // "equals", "contains", "greater_than", etc.
    public string Value { get; set; } = string.Empty;
    public int PriceRuleId { get; set; }
    public PriceRule PriceRule { get; set; } = null!;
}
