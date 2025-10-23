using UstaPlatform.Domain.Models;

namespace UstaPlatform.Domain.Helpers;

public static class Guard
{
    public static void AgainstNull<T>(T value, string parameterName) where T : class
    {
        if (value == null)
            throw new ArgumentNullException(parameterName, $"{parameterName} null olamaz.");
    }
    
    public static void AgainstNullOrEmpty(string value, string parameterName)
    {
        if (string.IsNullOrEmpty(value))
            throw new ArgumentException($"{parameterName} null veya boş olamaz.", parameterName);
    }
    
    public static void AgainstNegative(decimal value, string parameterName)
    {
        if (value < 0)
            throw new ArgumentException($"{parameterName} negatif olamaz.", parameterName);
    }
    
    public static void AgainstNegative(int value, string parameterName)
    {
        if (value < 0)
            throw new ArgumentException($"{parameterName} negatif olamaz.", parameterName);
    }
    
    public static void AgainstInvalidDate(DateTime value, string parameterName)
    {
        if (value == DateTime.MinValue || value == DateTime.MaxValue)
            throw new ArgumentException($"{parameterName} geçersiz tarih.", parameterName);
    }
    
    public static void AgainstInvalidUsta(Usta usta)
    {
        AgainstNull(usta, nameof(usta));
        AgainstNullOrEmpty(usta.Ad, nameof(usta.Ad));
        AgainstNullOrEmpty(usta.Soyad, nameof(usta.Soyad));
        AgainstNullOrEmpty(usta.UzmanlikAlani, nameof(usta.UzmanlikAlani));
    }
    
    public static void AgainstInvalidVatandas(Vatandas vatandas)
    {
        AgainstNull(vatandas, nameof(vatandas));
        AgainstNullOrEmpty(vatandas.Ad, nameof(vatandas.Ad));
        AgainstNullOrEmpty(vatandas.Soyad, nameof(vatandas.Soyad));
        AgainstNullOrEmpty(vatandas.Telefon, nameof(vatandas.Telefon));
    }
}
