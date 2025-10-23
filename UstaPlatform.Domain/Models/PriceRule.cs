namespace UstaPlatform.Domain.Models;

public class PriceRule
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string AssemblyName { get; set; } = string.Empty;
    public string ClassName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int Priority { get; set; }
    public List<PriceRuleCondition> Conditions { get; set; } = new();
}
