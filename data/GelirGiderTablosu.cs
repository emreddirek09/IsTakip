using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IsTakip.Data
{
    public class GelirGiderTablosu
    {

        public class GelirTablosu
        {
            
            public int Id { get; set; }
            public string GelirAdi { get; set; } = string.Empty;


        }

        public class GiderTablosu
        {
            public int Id { get; set; }
            public string GiderAdi { get; set; }

        }

              

    }
}
