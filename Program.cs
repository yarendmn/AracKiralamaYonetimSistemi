using System;
using System.Collections.Generic;
using AracKiralamaSistemi;

namespace AracKiralamaYonetimSistemi
{
    internal class Program
    {
        static List<Arac> araclar = new List<Arac>();
        static List<Musteri> musteriler = new List<Musteri>();
        static List<Kiralama> kiralamalar = new List<Kiralama>();

        static int sonrakiAracNo = 1;
        static int sonrakiMusteriNo = 1;
        static int sonrakiKiralamaNo = 1;

        static void Main(string[] args)
        {
            BaslangicVerileriniYukle();

            bool calisiyor = true;
            while (calisiyor)
            {
                MenuyuGoster();
                Console.Write("\nSeçiminiz: ");
                string secim = Console.ReadLine()?.Trim() ?? "";
                Console.WriteLine();

                switch (secim)
                {
                    case "1":
                        AracEkle();
                        break;
                    case "2":
                        MusteriEkle();
                        break;
                    case "3":
                        TumAraclariListele();
                        break;
                    case "4":
                        MusaitAraclariListele();
                        break;
                    case "5":
                        AracKirala();
                        break;
                    case "6":
                        AracTeslimAl();
                        break;
                    case "7":
                        PlakayaGoreAracAra();
                        break;
                    case "8":
                        KiralamaGecmisiniGoster();
                        break;
                    case "9":
                        ToplamGeliriGoster();
                        break;
                    case "0":
                        calisiyor = false;
                        Console.WriteLine("Sistemden çıkılıyor...");
                        break;
                    default:
                        Console.WriteLine("Geçersiz seçim! Lütfen 0-9 arasında bir değer girin.");
                        break;
                }
            }
        }

        static void BaslangicVerileriniYukle()
        {
            araclar.Add(new Otomobil(sonrakiAracNo++, "Toyota", "Corolla", "41ABC01", 1500m, 5));
            araclar.Add(new Otomobil(sonrakiAracNo++, "Renault", "Clio", "34DEF02", 1200m, 5));
            araclar.Add(new Motosiklet(sonrakiAracNo++, "Yamaha", "MT-07", "41GHI03", 900m, 689));
            araclar.Add(new Motosiklet(sonrakiAracNo++, "Honda", "PCX", "34JKL04", 600m, 125));
            araclar.Add(new Minibus(sonrakiAracNo++, "Ford", "Transit", "41MNO05", 2500m, 14));

            musteriler.Add(new Musteri(sonrakiMusteriNo++, "Ahmet", "Yılmaz", "05321112233"));
            musteriler.Add(new Musteri(sonrakiMusteriNo++, "Zeynep", "Kaya", "05334445566"));
            musteriler.Add(new Musteri(sonrakiMusteriNo++, "Mehmet", "Demir", "05347778899"));
        }

        static void MenuyuGoster()
        {
            Console.WriteLine("\n===== ARAÇ KİRALAMA SİSTEMİ =====");
            Console.WriteLine();
            Console.WriteLine("1. Araç ekle");
            Console.WriteLine("2. Müşteri ekle");
            Console.WriteLine("3. Tüm araçları listele");
            Console.WriteLine("4. Müsait araçları listele");
            Console.WriteLine("5. Araç kirala");
            Console.WriteLine("6. Araç teslim al");
            Console.WriteLine("7. Plakaya göre araç ara");
            Console.WriteLine("8. Kiralama geçmişini göster");
            Console.WriteLine("9. Toplam geliri göster");
            Console.WriteLine("0. Çıkış");
        }

        static void AracEkle()
        {
            Console.WriteLine("Araç Türü Seçin: 1-Otomobil | 2-Motosiklet | 3-Minibüs");
            Console.Write("Tür: ");
            string tur = Console.ReadLine()?.Trim() ?? "";

            if (tur != "1" && tur != "2" && tur != "3")
            {
                Console.WriteLine("Geçersiz araç türü!");
                return;
            }

            Console.Write("Plaka: ");
            string plaka = (Console.ReadLine() ?? "").Trim().ToUpper();

            if (string.IsNullOrWhiteSpace(plaka))
            {
                Console.WriteLine("Plaka boş olamaz!");
                return;
            }

            if (PlakaVarMi(plaka))
            {
                Console.WriteLine("Hata: Aynı plakaya sahip bir araç zaten sistemde kayıtlı!");
                return;
            }

            Console.Write("Marka: ");
            string marka = (Console.ReadLine() ?? "").Trim();

            Console.Write("Model: ");
            string model = (Console.ReadLine() ?? "").Trim();

            Console.Write("Günlük Kiralama Ücreti (TL): ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal gunlukUcret) || gunlukUcret < 0)
            {
                Console.WriteLine("Hata: Günlük kiralama ücreti negatif veya geçersiz olamaz!");
                return;
            }

            try
            {
                Arac yeniArac;

                if (tur == "1")
                {
                    Console.Write("Yolcu Kapasitesi: ");
                    if (!int.TryParse(Console.ReadLine(), out int yolcuKapasitesi) || yolcuKapasitesi <= 0)
                    {
                        Console.WriteLine("Geçersiz yolcu kapasitesi!");
                        return;
                    }
                    yeniArac = new Otomobil(sonrakiAracNo++, marka, model, plaka, gunlukUcret, yolcuKapasitesi);
                }
                else if (tur == "2")
                {
                    Console.Write("Motor Hacmi (cc): ");
                    if (!int.TryParse(Console.ReadLine(), out int motorHacmi) || motorHacmi <= 0)
                    {
                        Console.WriteLine("Geçersiz motor hacmi!");
                        return;
                    }
                    yeniArac = new Motosiklet(sonrakiAracNo++, marka, model, plaka, gunlukUcret, motorHacmi);
                }
                else
                {
                    Console.Write("Koltuk Sayısı: ");
                    if (!int.TryParse(Console.ReadLine(), out int koltukSayisi) || koltukSayisi <= 0)
                    {
                        Console.WriteLine("Geçersiz koltuk sayısı!");
                        return;
                    }
                    yeniArac = new Minibus(sonrakiAracNo++, marka, model, plaka, gunlukUcret, koltukSayisi);
                }

                araclar.Add(yeniArac);
                Console.WriteLine("Araç başarıyla eklendi.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Hata: {ex.Message}");
            }
        }

        static void MusteriEkle()
        {
            Console.Write("Ad: ");
            string ad = (Console.ReadLine() ?? "").Trim();

            Console.Write("Soyad: ");
            string soyad = (Console.ReadLine() ?? "").Trim();

            Console.Write("Telefon: ");
            string telefon = (Console.ReadLine() ?? "").Trim();

            if (string.IsNullOrWhiteSpace(ad) || string.IsNullOrWhiteSpace(soyad))
            {
                Console.WriteLine("Ad ve soyad boş bırakılamaz!");
                return;
            }

            Musteri yeniMusteri = new Musteri(sonrakiMusteriNo++, ad, soyad, telefon);
            musteriler.Add(yeniMusteri);
            Console.WriteLine($"Müşteri başarıyla eklendi. Müşteri No: {yeniMusteri.MusteriNo}");
        }

        static void TumAraclariListele()
        {
            if (araclar.Count == 0)
            {
                Console.WriteLine("Sistemde kayıtlı araç bulunmamaktadır.");
                return;
            }

            Console.WriteLine("--- TÜM ARAÇLAR ---");
            foreach (Arac arac in araclar)
            {
                arac.BilgileriGoster();
            }
        }

        static void MusaitAraclariListele()
        {
            bool musaitVar = false;
            Console.WriteLine("--- MÜSAİT ARAÇLAR ---");

            foreach (Arac arac in araclar)
            {
                if (arac.MusaitMi())
                {
                    arac.BilgileriGoster();
                    musaitVar = true;
                }
            }

            if (!musaitVar)
            {
                Console.WriteLine("Şu anda müsait araç bulunmamaktadır.");
            }
        }

        static void AracKirala()
        {
            Console.WriteLine("--- KAYITLI MÜŞTERİLER ---");
            foreach (Musteri kayitliMusteri in musteriler)
            {
                kayitliMusteri.BilgileriGoster();
            }

            Console.Write("\nMüşteri Numarası: ");
            if (!int.TryParse(Console.ReadLine(), out int musteriNo))
            {
                Console.WriteLine("Geçersiz müşteri numarası!");
                return;
            }

            Musteri musteri = MusteriBul(musteriNo);
            if (musteri == null)
            {
                Console.WriteLine("Hata: Sistemde bulunmayan müşteri araç kiralayamaz!");
                return;
            }

            Console.WriteLine();
            TumAraclariListele();

            Console.Write("\nKiralanacak Araç Numarası: ");
            if (!int.TryParse(Console.ReadLine(), out int aracNo))
            {
                Console.WriteLine("Geçersiz araç numarası!");
                return;
            }

            Arac arac = AracBul(aracNo);
            if (arac == null)
            {
                Console.WriteLine("Hata: Araç bulunamadı!");
                return;
            }

            if (!arac.MusaitMi())
            {
                Console.WriteLine("Hata: Bu araç zaten kirada, başka bir müşteriye verilemez!");
                return;
            }

            Console.Write("Kiralama Süresi (Gün): ");
            if (!int.TryParse(Console.ReadLine(), out int gun) || gun <= 0)
            {
                Console.WriteLine("Hata: Kiralama süresi sıfır veya negatif olamaz!");
                return;
            }

            if (arac.Kirala())
            {
                Kiralama yeniKiralama = new Kiralama(sonrakiKiralamaNo++, musteri, arac, gun);
                kiralamalar.Add(yeniKiralama);
                Console.WriteLine($"Kiralama başarılı! Kiralama No: {yeniKiralama.KiralamaNo} | Hesaplanan Ücret: {yeniKiralama.ToplamUcret} TL");
            }
            else
            {
                Console.WriteLine("Hata: Araç kiralanamadı!");
            }
        }

        static void AracTeslimAl()
        {
            Console.Write("Teslim alınacak aracın plakası: ");
            string plaka = (Console.ReadLine() ?? "").Trim();

            Arac arac = PlakaIleAracBul(plaka);
            if (arac == null)
            {
                Console.WriteLine("Hata: Bu plakaya ait araç bulunamadı!");
                return;
            }

            if (!arac.TeslimEt())
            {
                Console.WriteLine("Hata: Bu araç zaten müsait durumda (kiralanmamış araç teslim alınamaz)!");
                return;
            }

            foreach (Kiralama kiralama in kiralamalar)
            {
                if (kiralama.Arac.AracNo == arac.AracNo && !kiralama.TamamlandiMi)
                {
                    kiralama.Tamamla();
                    Console.WriteLine($"Araç teslim alındı ve tekrar müsait duruma getirildi. Tahsil Edilen Ücret: {kiralama.ToplamUcret} TL");
                    return;
                }
            }
        }

        static void PlakayaGoreAracAra()
        {
            Console.Write("Aranacak Plaka: ");
            string plaka = (Console.ReadLine() ?? "").Trim();

            Arac arac = PlakaIleAracBul(plaka);
            if (arac == null)
            {
                Console.WriteLine("Bu plakaya sahip araç bulunamadı.");
            }
            else
            {
                arac.BilgileriGoster();
            }
        }

        static void KiralamaGecmisiniGoster()
        {
            if (kiralamalar.Count == 0)
            {
                Console.WriteLine("Henüz kiralama kaydı bulunmamaktadır.");
                return;
            }

            Console.WriteLine("--- KİRALAMA GEÇMİŞİ ---");
            foreach (Kiralama kiralama in kiralamalar)
            {
                kiralama.BilgileriGoster();
            }
        }

        static void ToplamGeliriGoster()
        {
            decimal toplamGelir = 0m;
            int tamamlananSayisi = 0;

            foreach (Kiralama kiralama in kiralamalar)
            {
                if (kiralama.TamamlandiMi)
                {
                    toplamGelir += kiralama.ToplamUcret;
                    tamamlananSayisi++;
                }
            }

            Console.WriteLine($"Tamamlanan Kiralama Sayısı: {tamamlananSayisi}");
            Console.WriteLine($"Toplam Gelir: {toplamGelir} TL");
        }

        static bool PlakaVarMi(string plaka)
        {
            return PlakaIleAracBul(plaka) != null;
        }

        static Arac PlakaIleAracBul(string plaka)
        {
            foreach (Arac arac in araclar)
            {
                if (string.Equals(arac.Plaka, plaka, StringComparison.OrdinalIgnoreCase))
                {
                    return arac;
                }
            }
            return null;
        }

        static Arac AracBul(int aracNo)
        {
            foreach (Arac arac in araclar)
            {
                if (arac.AracNo == aracNo)
                {
                    return arac;
                }
            }
            return null;
        }

        static Musteri MusteriBul(int musteriNo)
        {
            foreach (Musteri musteri in musteriler)
            {
                if (musteri.MusteriNo == musteriNo)
                {
                    return musteri;
                }
            }
            return null;
        }
    }
}
