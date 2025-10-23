using UstaPlatform.Domain.Interfaces;
using UstaPlatform.Domain.Models;
using System.Reflection;

namespace UstaPlatform.Pricing.Services;

public class PricingEngine : IPriceRuleEngine
{
    private readonly IPriceRuleRepository _priceRuleRepository;
    private readonly string _pluginsPath;

    public PricingEngine(IPriceRuleRepository priceRuleRepository, string pluginsPath = "Plugins")
    {
        _priceRuleRepository = priceRuleRepository;
        _pluginsPath = pluginsPath;
    }

    public async Task<PriceCalculationResult> CalculatePriceAsync(PriceCalculationRequest request)
    {
        try
        {
            var applicableRules = await GetApplicableRulesAsync(request);
            
            if (!applicableRules.Any())
            {
                return new PriceCalculationResult
                {
                    OriginalPrice = request.Service.BasePrice,
                    FinalPrice = request.Service.BasePrice,
                    Success = true,
                    AppliedRuleName = "No Rule Applied"
                };
            }

            // En yüksek öncelikli kuralı seç
            var rule = applicableRules.OrderByDescending(r => r.Priority).First();
            
            // Plugin'i yükle ve fiyatı hesapla
            var plugin = await LoadPluginAsync(rule.AssemblyName, rule.ClassName);
            if (plugin == null)
            {
                return new PriceCalculationResult
                {
                    OriginalPrice = request.Service.BasePrice,
                    FinalPrice = request.Service.BasePrice,
                    Success = false,
                    ErrorMessage = $"Plugin could not be loaded: {rule.AssemblyName}.{rule.ClassName}"
                };
            }

            var result = await plugin.CalculatePriceAsync(request);
            result.AppliedRuleName = rule.Name;
            return result;
        }
        catch (Exception ex)
        {
            return new PriceCalculationResult
            {
                OriginalPrice = request.Service.BasePrice,
                FinalPrice = request.Service.BasePrice,
                Success = false,
                ErrorMessage = ex.Message
            };
        }
    }

    public async Task<List<PriceRule>> GetApplicableRulesAsync(PriceCalculationRequest request)
    {
        var activeRules = await _priceRuleRepository.GetActiveRulesAsync();
        var applicableRules = new List<PriceRule>();

        foreach (var rule in activeRules)
        {
            if (await IsRuleApplicableAsync(rule, request))
            {
                applicableRules.Add(rule);
            }
        }

        return applicableRules;
    }

    private async Task<bool> IsRuleApplicableAsync(PriceRule rule, PriceCalculationRequest request)
    {
        foreach (var condition in rule.Conditions)
        {
            if (!await EvaluateConditionAsync(condition, request))
            {
                return false;
            }
        }
        return true;
    }

    private async Task<bool> EvaluateConditionAsync(PriceRuleCondition condition, PriceCalculationRequest request)
    {
        var attribute = request.Attributes.FirstOrDefault(a => a.Name == condition.AttributeName);
        if (attribute == null) return false;

        return condition.Operator switch
        {
            "equals" => attribute.Value == condition.Value,
            "contains" => attribute.Value.Contains(condition.Value),
            "greater_than" => decimal.TryParse(attribute.Value, out var attrValue) && 
                             decimal.TryParse(condition.Value, out var condValue) && 
                             attrValue > condValue,
            "less_than" => decimal.TryParse(attribute.Value, out var attrValue2) && 
                           decimal.TryParse(condition.Value, out var condValue2) && 
                           attrValue2 < condValue2,
            _ => false
        };
    }

    private async Task<IPriceRulePlugin?> LoadPluginAsync(string assemblyName, string className)
    {
        try
        {
            var assemblyPath = Path.Combine(_pluginsPath, $"{assemblyName}.dll");
            Console.WriteLine($"Plugin yükleniyor: {assemblyPath}");
            
            if (!File.Exists(assemblyPath))
            {
                Console.WriteLine($"Dosya bulunamadı: {assemblyPath}");
                return null;
            }

            var assembly = Assembly.LoadFrom(assemblyPath);
            
            // Assembly'deki tüm tipleri listele
            var types = assembly.GetTypes();
            Console.WriteLine($"Assembly'deki tipler: {string.Join(", ", types.Select(t => t.FullName))}");
            
            var type = assembly.GetType(className);
            
            if (type == null)
            {
                Console.WriteLine($"Sınıf bulunamadı: {className}");
                return null;
            }
            
            if (!typeof(IPriceRulePlugin).IsAssignableFrom(type))
            {
                Console.WriteLine($"Sınıf IPriceRulePlugin implement etmiyor: {className}");
                return null;
            }

            var plugin = Activator.CreateInstance(type) as IPriceRulePlugin;
            Console.WriteLine($"Plugin başarıyla yüklendi: {plugin?.Name}");
            return plugin;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Plugin yükleme hatası: {ex.Message}");
            return null;
        }
    }
}
