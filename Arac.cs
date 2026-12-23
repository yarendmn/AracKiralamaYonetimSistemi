using System;

namespace AracKiralamaSistemi
{
    public abstract class Arac : IKiralanabilir
    {
        private decimal _gunlukUcret;

        public int AracNo { get; }
        public string Marka { get; set; }
        public string Model { get; set; }
        public string Plaka { get; set; }
        public bool KiradaMi { get; private set; }

        public decimal GunlukUcret
        {
            get { return _gunlukUcret; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Günlük kiralama ücreti negatif olamaz.");
                }
                _gunlukUcret = value;
            }
        }

        protected Arac(int aracNo, string marka, string model, string plaka, decimal gunlukUcret)
        {
            AracNo = aracNo;
            Marka = marka;
            Model = model;
            Plaka = plaka;
            GunlukUcret = gunlukUcret;
            KiradaMi = false;
        }

        public bool Kirala()
        {
            if (KiradaMi)
            {
                return false;
            }

            KiradaMi = true;
            return true;
        }

        public bool TeslimEt()
        {
            if (!KiradaMi)
            {
                return false;
            }

            KiradaMi = false;
            return true;
        }

        public bool MusaitMi()
        {
            return !KiradaMi;
        }

        public abstract decimal UcretHesapla(int gun);

        public virtual void BilgileriGoster()
        {
            string durum = KiradaMi ? "Kirada" : "Müsait";
            Console.Write($"No: {AracNo} | {Marka} {Model} | Plaka: {Plaka} | Günlük: {GunlukUcret} TL | Durum: {durum}");
        }
    }
}
