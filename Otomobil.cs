using System;

namespace AracKiralamaSistemi
{
    public class Otomobil : Arac
    {
        public int YolcuKapasitesi { get; set; }

        public Otomobil(int aracNo, string marka, string model, string plaka, decimal gunlukUcret, int yolcuKapasitesi)
            : base(aracNo, marka, model, plaka, gunlukUcret)
        {
            YolcuKapasitesi = yolcuKapasitesi;
        }

        public override decimal UcretHesapla(int gun)
        {
            return GunlukUcret * gun;
        }

        public override void BilgileriGoster()
        {
            Console.Write("[Otomobil] ");
            base.BilgileriGoster();
            Console.WriteLine($" | Yolcu Kapasitesi: {YolcuKapasitesi}");
        }
    }

}
