using System;

namespace AracKiralamaSistemi{
    public class Motosiklet : Arac
    {
        public int MotorHacmi { get; set; }

        public Motosiklet(int aracNo, string marka, string model, string plaka, decimal gunlukUcret, int motorHacmi)
            : base(aracNo, marka, model, plaka, gunlukUcret)
        {
            MotorHacmi = motorHacmi;
        }

        public override decimal UcretHesapla(int gun)
        {
            return GunlukUcret * gun;
        }

        public override void BilgileriGoster()
        {
            Console.Write("[Motosiklet] ");
            base.BilgileriGoster();
            Console.WriteLine($" | Motor Hacmi: {MotorHacmi} cc");
        }
    }
}