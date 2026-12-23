using System;
using AracKiralamaSistemi;

namespace AracKiralamaYonetimSistemi
{
    public class Kiralama
    {
        public int KiralamaNo { get; }
        public Musteri Musteri { get; }
        public Arac Arac { get; }
        public int GunSayisi { get; }
        public decimal ToplamUcret { get; }
        public bool TamamlandiMi { get; private set; }

        public Kiralama(int kiralamaNo, Musteri musteri, Arac arac, int gunSayisi)
        {
            if (gunSayisi <= 0)
            {
                throw new ArgumentException("Kiralama süresi sıfır veya negatif olamaz.");
            }

            KiralamaNo = kiralamaNo;
            Musteri = musteri;
            Arac = arac;
            GunSayisi = gunSayisi;
            ToplamUcret = arac.UcretHesapla(gunSayisi);
            TamamlandiMi = false;
        }

        public void Tamamla()
        {
            TamamlandiMi = true;
        }

        public void BilgileriGoster()
        {
            string durum = TamamlandiMi ? "Tamamlandı" : "Devam Ediyor";
            Console.WriteLine(
                $"Kiralama No: {KiralamaNo} | Müşteri: {Musteri.Ad} {Musteri.Soyad} (No: {Musteri.MusteriNo}) | " +
                $"Araç: {Arac.Marka} {Arac.Model} ({Arac.Plaka}) | Süre: {GunSayisi} gün | " +
                $"Toplam: {ToplamUcret} TL | Durum: {durum}");
        }
    }
}
