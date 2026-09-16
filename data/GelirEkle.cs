using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static IsTakip.Data.GelirGiderTablosu;

namespace IsTakip.Data
{
    public class GelirEkle
    {
        public List<GelirTablosu> GelirTablosuListesi { get; set; }

        public GelirEkle()
        {
            GelirTablosuListesi = new List<GelirTablosu>();

            GelirTablosuListesi.Add(new GelirTablosu { Id = 1, GelirAdi = "İç Dış Yıkama" });
            GelirTablosuListesi.Add(new GelirTablosu { Id = 2, GelirAdi = "Dış Yıkama" });
            GelirTablosuListesi.Add(new GelirTablosu { Id = 3, GelirAdi = "Motor Yıkama" });
            GelirTablosuListesi.Add(new GelirTablosu { Id = 4, GelirAdi = "Far Restorasyonu" });
            GelirTablosuListesi.Add(new GelirTablosu { Id = 5, GelirAdi = "Pasta & Cila" });
            GelirTablosuListesi.Add(new GelirTablosu { Id = 6, GelirAdi = "Boya Koruma" });
            GelirTablosuListesi.Add(new GelirTablosu { Id = 7, GelirAdi = "Seramik Kaplama" });
            GelirTablosuListesi.Add(new GelirTablosu { Id = 8, GelirAdi = "Cam Filmi Uygulama" });
            GelirTablosuListesi.Add(new GelirTablosu { Id = 9, GelirAdi = "PPF Kaplama" });
        }
    }
}
