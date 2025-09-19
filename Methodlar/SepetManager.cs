using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Methodlar
{
    class SepetManager
    {
        //namind conventiıon
        public void Ekle(Urun urun)
        {
            Console.WriteLine("sepete eklendi :" + ); // yukardaki pv bu metodun yapacağı şey alta süslü paranteze yazılır
        }

        public void Ekle2(string urunAdi, string aciklama, int fiyat, int stokAdedi)
        {
            Console.WriteLine("sepete ekklendi : " + urunAdi);
        }
    }
}

