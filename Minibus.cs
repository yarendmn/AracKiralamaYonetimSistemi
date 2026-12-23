  using System;
  
 namespace AracKiralamaSistemi
{
    public class Minibus : Arac
    {
        public int KoltukSayisi { get; set; }

        public Minibus(int aracNo, string marka, string model, string plaka, decimal gunlukUcret, int koltukSayisi)
            : base(aracNo, marka, model, plaka, gunlukUcret)
        {
            KoltukSayisi = koltukSayisi;
        }

        public override decimal UcretHesapla(int gun)
        {
            return (GunlukUcret * gun) + 500m;
        }

        public override void BilgileriGoster()
        {
            Console.Write("[Minibüs] ");
            base.BilgileriGoster();
            Console.WriteLine($" | Koltuk Sayısı: {KoltukSayisi}");
        }
    }
}