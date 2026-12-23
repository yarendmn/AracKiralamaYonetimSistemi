using System;

namespace AracKiralamaYonetimSistemi
{
    public class Musteri
    {
        public int MusteriNo { get; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string Telefon { get; set; }

        public Musteri(int musteriNo, string ad, string soyad, string telefon)
        {
            MusteriNo = musteriNo;
            Ad = ad;
            Soyad = soyad;
            Telefon = telefon;
        }

        public void BilgileriGoster()
        {
            Console.WriteLine($"Müşteri No: {MusteriNo} | {Ad} {Soyad} | Tel: {Telefon}");
        }
    }
}
