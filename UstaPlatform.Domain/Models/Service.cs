namespace UstaPlatform.Domain.Models;

public class Service
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal BasePrice { get; set; }
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    public List<ServiceAttribute> Attributes { get; set; } = new();
}
