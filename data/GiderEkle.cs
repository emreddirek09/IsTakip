using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static IsTakip.Data.GelirGiderTablosu;

namespace IsTakip.Data
{
    internal class GiderEkle
    {
        List<GiderTablosu> giderTablosuListesi = new List<GiderTablosu>();

        public GiderEkle()
        {
            giderTablosuListesi.Add(new GiderTablosu { Id = 1, GiderAdi = "Bağkur" });
            giderTablosuListesi.Add(new GiderTablosu { Id = 2, GiderAdi = "Benzin" });
            giderTablosuListesi.Add(new GiderTablosu { Id = 3, GiderAdi = "Mutfak" });
            giderTablosuListesi.Add(new GiderTablosu { Id = 4, GiderAdi = "Elektrik" });
            giderTablosuListesi.Add(new GiderTablosu { Id = 5, GiderAdi = "Su" });
            giderTablosuListesi.Add(new GiderTablosu { Id = 6, GiderAdi = "Doğalgaz" });
            giderTablosuListesi.Add(new GiderTablosu { Id = 7, GiderAdi  = "İş yeri kirası" });
            giderTablosuListesi.Add(new GiderTablosu { Id = 9, GiderAdi = "Maaş" });
        }
    }
}
