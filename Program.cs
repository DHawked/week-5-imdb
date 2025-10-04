using System;
using System.Collections.Generic;
using System.Linq;

namespace ImdbFilmListesi
{
    // Film sınıfı - Film bilgilerini tutmak için
    public class Film
    {
        public string Ismi { get; set; }
        public double ImdbPuani { get; set; }

        public Film(string ismi, double imdbPuani)
        {
            Ismi = ismi;
            ImdbPuani = imdbPuani;
        }

        public override string ToString()
        {
            return $"{Ismi} - {ImdbPuani:F1}";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== IMDb Film Listesi Uygulaması ===");
            Console.WriteLine();

            List<Film> filmListesi = new List<Film>();
            bool devamEt = true;

            // Kullanıcıdan film bilgilerini alma döngüsü
            while (devamEt)
            {
                try
                {
                    Console.Write("Film adını girin: ");
                    string filmAdi = Console.ReadLine();

                    Console.Write("IMDb puanını girin (0-10 arası): ");
                    double imdbPuani = Convert.ToDouble(Console.ReadLine());

                    // IMDb puanı kontrolü
                    if (imdbPuani < 0 || imdbPuani > 10)
                    {
                        Console.WriteLine("IMDb puanı 0-10 arasında olmalıdır. Lütfen tekrar deneyin.");
                        continue;
                    }

                    // Yeni film nesnesi oluşturup listeye ekle
                    Film yeniFilm = new Film(filmAdi, imdbPuani);
                    filmListesi.Add(yeniFilm);

                    Console.WriteLine($"Film başarıyla eklendi: {yeniFilm}");
                    Console.WriteLine();

                    // Kullanıcıya devam etmek isteyip istemediğini sor
                    Console.Write("Yeni bir film eklemek istiyor musunuz? (E/H): ");
                    string cevap = Console.ReadLine().ToUpper();

                    if (cevap == "E" || cevap == "EVET")
                    {
                        devamEt = true;
                    }
                    else if (cevap == "H" || cevap == "HAYIR")
                    {
                        devamEt = false;
                    }
                    else
                    {
                        Console.WriteLine("Geçersiz cevap. Program sonlandırılıyor.");
                        devamEt = false;
                    }

                    Console.WriteLine();
                }
                catch (FormatException)
                {
                    Console.WriteLine("Geçersiz format. Lütfen sayısal bir değer girin.");
                    Console.WriteLine();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Hata oluştu: {ex.Message}");
                    Console.WriteLine();
                }
            }

            // Uygulama sonunda çıktılar
            Console.WriteLine("=== UYGULAMA SONUÇLARI ===");
            Console.WriteLine();

            // 1. Bütün filmler listesi
            Console.WriteLine("1. BÜTÜN FİLMLER:");
            Console.WriteLine("==================");
            if (filmListesi.Count == 0)
            {
                Console.WriteLine("Listede hiç film bulunmuyor.");
            }
            else
            {
                foreach (var film in filmListesi)
                {
                    Console.WriteLine($"• {film}");
                }
            }
            Console.WriteLine();

            // 2. IMDb puanı 4 ile 9 arasında olan filmler
            Console.WriteLine("2. IMDb PUANI 4-9 ARASINDA OLAN FİLMLER:");
            Console.WriteLine("========================================");
            var puanAraligindakiFilmler = filmListesi.Where(f => f.ImdbPuani >= 4 && f.ImdbPuani <= 9).ToList();
            
            if (puanAraligindakiFilmler.Count == 0)
            {
                Console.WriteLine("Bu aralıkta film bulunmuyor.");
            }
            else
            {
                foreach (var film in puanAraligindakiFilmler)
                {
                    Console.WriteLine($"• {film}");
                }
            }
            Console.WriteLine();

            // 3. İsmi 'A' ile başlayan filmler
            Console.WriteLine("3. İSMİ 'A' İLE BAŞLAYAN FİLMLER:");
            Console.WriteLine("=================================");
            var aIleBaslayanFilmler = filmListesi.Where(f => f.Ismi.ToUpper().StartsWith("A")).ToList();
            
            if (aIleBaslayanFilmler.Count == 0)
            {
                Console.WriteLine("İsmi 'A' ile başlayan film bulunmuyor.");
            }
            else
            {
                foreach (var film in aIleBaslayanFilmler)
                {
                    Console.WriteLine($"• {film}");
                }
            }

            Console.WriteLine();
            Console.WriteLine("Program tamamlandı. Çıkmak için bir tuşa basın...");
            Console.ReadKey();
        }
    }
}
