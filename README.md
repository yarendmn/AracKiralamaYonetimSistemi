# Araç Kiralama Yönetim Sistemi

C# ile nesne yönelimli programlama (OOP) prensipleri uygulanarak geliştirilmiş konsol tabanlı araç kiralama yönetim sistemidir. Veritabanı, API, LINQ, dosya işlemleri veya grafik arayüz kullanılmadan yalnızca temel C# yapıları ve `List<T>` koleksiyonlarıyla geliştirilmiştir.

## Özellikler

- **Araç Yönetimi:** Otomobil, Motosiklet ve Minibüs türlerinde araç ekleme, tüm araçları veya yalnızca müsait araçları listeleme ve plakaya göre arama.
- **Müşteri Yönetimi:** Yeni müşteri kaydı oluşturma ve listeleme.
- **Kiralama & Teslim Alma:** Müsait araçları kayıtlı müşterilere kiralama, araç türüne göre dinamik ücret hesaplama ve teslim alınan araçları tekrar müsait duruma getirme.
- **Raporlama:** Kiralama geçmişini görüntüleme ve yalnızca tamamlanan kiralamalar üzerinden toplam geliri hesaplama.

## Kullanılan OOP Yapıları

- **Abstraction (`abstract`):** `Arac` soyut sınıfı ve alt sınıflarda zorunlu olarak uygulanan `UcretHesapla(int gun)` metodu.
- **Interface (`IKiralanabilir`):** `Kirala()`, `TeslimEt()` ve `MusaitMi()` sözleşmelerinin `Arac` sınıfı tarafından uygulanması.
- **Inheritance & Polymorphism:** `Otomobil`, `Motosiklet` ve `Minibus` sınıflarının `Arac` sınıfından türemesi, `UcretHesapla` ve `BilgileriGoster` metotlarını `override` etmesi.
- **Encapsulation:** `AracNo`, `MusteriNo` ve `KiralamaNo` alanlarının salt okunur olması; günlük kiralama ücretinin negatif değer almasını engelleyen property doğrulaması ve `KiradaMi` / `TamamlandiMi` durumlarının kontrollü güncellenmesi.

## Araç Türleri ve Ücret Hesaplama

| Araç Türü | Ek Özellik | Ücret Formülü |
| :--- | :--- | :--- |
| `Otomobil` | Yolcu Kapasitesi | `Günlük Ücret × Gün` |
| `Motosiklet` | Motor Hacmi (cc) | `Günlük Ücret × Gün` |
| `Minibus` | Koltuk Sayısı | `Günlük Ücret × Gün + 500 TL` |

## Sistem Kuralları

- Aynı plakaya sahip ikinci bir araç sisteme eklenemez.
- Günlük kiralama ücreti negatif olamaz.
- Kiralama süresi sıfır veya negatif olamaz.
- Sistemde kayıtlı olmayan müşteriler araç kiralayamaz.
- Halihazırda kirada olan bir araç başka bir müşteriye verilemez.
- Kiralanmamış bir araç teslim alınamaz; teslim alınan araç otomatik olarak tekrar müsait duruma geçer.
- Toplam gelir yalnızca tamamlanan kiralamalar üzerinden hesaplanır.

## UML Sınıf Diyagramı

```mermaid
classDiagram
    class IKiralanabilir {
        <<interface>>
        +Kirala() bool
        +TeslimEt() bool
        +MusaitMi() bool
    }

    class Arac {
        <<abstract>>
        -decimal _gunlukUcret
        +int AracNo
        +string Marka
        +string Model
        +string Plaka
        +bool KiradaMi
        +decimal GunlukUcret
        +Kirala() bool
        +TeslimEt() bool
        +MusaitMi() bool
        +UcretHesapla(int gun)* decimal
        +BilgileriGoster() void
    }

    class Otomobil {
        +int YolcuKapasitesi
        +UcretHesapla(int gun) decimal
        +BilgileriGoster() void
    }

    class Motosiklet {
        +int MotorHacmi
        +UcretHesapla(int gun) decimal
        +BilgileriGoster() void
    }

    class Minibus {
        +int KoltukSayisi
        +UcretHesapla(int gun) decimal
        +BilgileriGoster() void
    }

    class Musteri {
        +int MusteriNo
        +string Ad
        +string Soyad
        +string Telefon
        +BilgileriGoster() void
    }

    class Kiralama {
        +int KiralamaNo
        +Musteri Musteri
        +Arac Arac
        +int GunSayisi
        +decimal ToplamUcret
        +bool TamamlandiMi
        +Tamamla() void
        +BilgileriGoster() void
    }

    IKiralanabilir <|.. Arac
    Arac <|-- Otomobil
    Arac <|-- Motosiklet
    Arac <|-- Minibus
    Kiralama "0..*" --> "1" Musteri
    Kiralama "0..*" --> "1" Arac
```

> PlantUML kaynak dosyasına [`uml.puml`](./uml.puml) üzerinden ulaşabilirsiniz.

## Proje Yapısı

```text
AracKiralamaYonetimSistemi/
├── IKiralanabilir.cs
├── Arac.cs
├── Otomobil.cs
├── Motosiklet.cs
├── Minibus.cs
├── Musteri.cs
├── Kiralama.cs
├── Program.cs
├── uml.puml
└── README.md
```

## Kurulum ve Çalıştırma

```bash
git clone <repo-url>
cd AracKiralamaYonetimSistemi
dotnet run
```

Uygulama açıldığında test kolaylığı için sistemde önceden tanımlı **5 araç** ve **3 müşteri** otomatik olarak yüklenir.
