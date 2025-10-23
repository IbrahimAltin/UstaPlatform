namespace UstaPlatform.Domain.Models;

public class PriceCalculationRequest
{
    public Service Service { get; set; } = null!;
    public List<ServiceAttribute> Attributes { get; set; } = new();
    public Dictionary<string, object> AdditionalData { get; set; } = new();
}
