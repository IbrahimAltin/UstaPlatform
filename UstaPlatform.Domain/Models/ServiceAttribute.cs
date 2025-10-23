namespace UstaPlatform.Domain.Models;

public class ServiceAttribute
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public int ServiceId { get; set; }
    public Service Service { get; set; } = null!;
}
