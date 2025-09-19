using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Methodlar
{
    class Program
    {
        static void Main(string[] args)
        {
            string urunAdi = "Elma";
            double fiyati = 15;
            string aciklama = "amaya elması";

            //ring[] ürünler = new string[] { "elmalar" }; sadece metinsel

            Urun urun1 = new Urun(); //bir class tanımlamakj için bu hareket clasın örneği
            urun1.Adi = "elma";
            urun1.Fiyati = 15;
            urun1.Aciklama = "amasya elması";

            Urun urun2 = new Urun();
            urun2.Adi = "karpuz";
            urun2.Fiyati = 80;
            urun2.Aciklama = "diyarbakir karpuzu";

            Urun[] urunler = new Urun[] { urun1, urun2 };

            foreach (var urun in urunler) // in ürünler: ürünler dizimdeki her elemsnı tek tek geszzsin , baitaki Urun yerine var da yazılabilir var otomatik yakalar 
            {
                Console.WriteLine(urun.Adi);
                Console.WriteLine(urun.Fiyati);
                Console.WriteLine(urun.Aciklama);
                Console.WriteLine("--------------------");
            }
            Console.WriteLine("---------------metodlar--------");
           
            // instance clas örneği oluşturmak [] yokk
            SepetManager sepetManager = new SepetManager();
            sepetManager.Ekle(urun1); // metodu böyle çağırıyoruz
            sepetManager.Ekle(urun2);

            sepetManager.Ekle2("armut", "yeşil armut", 12,3);
            sepetManager.Ekle2("elma", "yeşil elma", 16, 4);
            sepetManager.Ekle2("karpuz", "diyarbakır krpuzu", 13, 7);
            Console.ReadLine();

        }


    }
}
