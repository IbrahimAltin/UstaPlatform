using UstaPlatform.Domain.Models;

namespace UstaPlatform.Domain.Helpers;

public static class MoneyFormatter
{
    public static string Format(decimal amount)
    {
        return amount.ToString("C", new System.Globalization.CultureInfo("tr-TR"));
    }
    
    public static string Format(decimal amount, string currency = "₺")
    {
        return $"{amount:N2} {currency}";
    }
    
    public static string FormatKisa(decimal amount)
    {
        if (amount >= 1000000)
            return $"{amount / 1000000:F1}M ₺";
        if (amount >= 1000)
            return $"{amount / 1000:F1}K ₺";
        return $"{amount:F0} ₺";
    }
    
    public static string FormatYuzde(decimal amount, decimal percentage)
    {
        var yuzdeMiktar = amount * (percentage / 100);
        return $"{Format(amount)} (%{percentage:F1} = {Format(yuzdeMiktar)})";
    }
    
    public static string FormatIndirim(decimal orijinal, decimal indirim)
    {
        var final = orijinal - indirim;
        var yuzde = (indirim / orijinal) * 100;
        return $"{Format(orijinal)} → {Format(final)} ({Format(indirim)} indirim, %{yuzde:F1})";
    }
    
    public static string FormatEkUcret(decimal orijinal, decimal ekUcret)
    {
        var final = orijinal + ekUcret;
        var yuzde = (ekUcret / orijinal) * 100;
        return $"{Format(orijinal)} → {Format(final)} (+{Format(ekUcret)} ek ücret, %{yuzde:F1})";
    }
}
