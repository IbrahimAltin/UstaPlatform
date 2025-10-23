using UstaPlatform.Domain.Models;

namespace UstaPlatform.Domain.Helpers;

public static class GeoHelper
{
    public static double MesafeHesapla((int X, int Y) nokta1, (int X, int Y) nokta2)
    {
        var dx = nokta2.X - nokta1.X;
        var dy = nokta2.Y - nokta1.Y;
        return Math.Sqrt(dx * dx + dy * dy);
    }
    
    public static double MesafeHesapla(int x1, int y1, int x2, int y2)
    {
        return MesafeHesapla((x1, y1), (x2, y2));
    }
    
    public static List<(int X, int Y)> RotaOptimizeEt(List<(int X, int Y)> adresler)
    {
        if (adresler.Count <= 1) return adresler;
        
        var optimizeEdilmis = new List<(int X, int Y)>();
        var kalan = new List<(int X, int Y)>(adresler);
        
        // İlk noktayı başlangıç olarak al
        var mevcut = kalan[0];
        optimizeEdilmis.Add(mevcut);
        kalan.RemoveAt(0);
        
        // En yakın komşu algoritması
        while (kalan.Count > 0)
        {
            var enYakin = kalan
                .OrderBy(nokta => MesafeHesapla(mevcut, nokta))
                .First();
                
            optimizeEdilmis.Add(enYakin);
            kalan.Remove(enYakin);
            mevcut = enYakin;
        }
        
        return optimizeEdilmis;
    }
    
    public static double ToplamRotaMesafesi(List<(int X, int Y)> adresler)
    {
        if (adresler.Count <= 1) return 0;
        
        double toplam = 0;
        for (int i = 0; i < adresler.Count - 1; i++)
        {
            toplam += MesafeHesapla(adresler[i], adresler[i + 1]);
        }
        
        return toplam;
    }
    
    public static (int X, int Y) MerkezNokta(List<(int X, int Y)> adresler)
    {
        if (adresler.Count == 0) return (0, 0);
        
        var ortalamaX = adresler.Average(a => a.X);
        var ortalamaY = adresler.Average(a => a.Y);
        
        return ((int)Math.Round(ortalamaX), (int)Math.Round(ortalamaY));
    }
    
    public static string RotaBilgisi(List<(int X, int Y)> adresler)
    {
        if (adresler.Count == 0) return "Rota boş";
        
        var toplamMesafe = ToplamRotaMesafesi(adresler);
        var merkez = MerkezNokta(adresler);
        
        return $"{adresler.Count} adres, {toplamMesafe:F1} km toplam, Merkez: ({merkez.X}, {merkez.Y})";
    }
}
