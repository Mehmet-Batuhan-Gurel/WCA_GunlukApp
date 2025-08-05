using System.Text;

namespace WCA_GunlukApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
             Kullanıcı günlük için Tarih,Başlık ve İçerik bilgilerini girip, bilgisayarda belirlenen bir klasör içerisine txt dosyası olarak kaydetmesini sağlayan uygulamayı yazınız...
            //Yıl-> Ay-> Gün

            //Kullanıcıdan bilgileri alma işlemi yapalım,bu bilgiler metot ile alınsın geriye doysaya yazılmaya hazır halde veri dönsün
            bu metotdan gelen veri yazma işlemi yapan metoda gitsin,girilen yıl,ay bilgisine göre uygun klasör içerisine txt dosya yazılsın.

            Okuma işlemi için yıl,ay ve gün(dosya adı olarak kurgulanacak) bu bilgilere uygun dosya var ise ekranda göstersin içeriği yoksa uyarı versin.
             */

            //  MenuGoster();
            //  GunlukGirdisiniAl(out string icerik);
            //Console.WriteLine(icerik);

            UygulamayiCalistir();

        }
        static void UygulamayiCalistir()
        {
            int secim;
            MenuGoster();
            Console.Write("Seçiminiz : ");
            try
            {
                secim = int.Parse(Console.ReadLine());
            }
            catch
            {
                Console.WriteLine("Hatalı Seçim Yaptınız Çıkmak İçin Enter Tuşuna Basınız!");
                Console.ReadLine();
                return;
            }

            switch (secim)
            {
                case 1:
                    GunlukGirdisiniAl(out string icerik, out DateTime girilenTarih);
                    VeriYaz(icerik, girilenTarih);
                    break;
                case 2:
                    VeriGoruntule();
                    break;
                case 3:
                    Environment.Exit(0);
                    break;
                default:
                    Console.Clear();
                    Console.WriteLine("Hatalı İşlem Yaptınız Tekrar Deneyiniz!");
                    UygulamayiCalistir();
                    break;
            }
        }
        static void GunlukGirdisiniAl(out string gunlukIcerigi, out DateTime girilenTarih)
        {
            DateTime tarih;
            string? baslik;
            string icerik;
            TarihDonusturucu(out tarih);
            Console.WriteLine("Günlük İçin Bir Başlık Belirleyin :");
            baslik = Console.ReadLine();
            Console.WriteLine("Günlük için içeriğinizi giriniz :");
            icerik = Console.ReadLine();

            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Tarih : {tarih.ToShortDateString()}");
            sb.AppendLine();
            sb.Append("Başlık : ");
            sb.Append(baslik);
            sb.AppendLine("\n");
            sb.AppendLine(icerik);

            gunlukIcerigi = sb.ToString();
            girilenTarih = tarih;

        }

        /// <summary>
        /// Tarih girdisini tarih formatına dönüştürebilirse değeri döndürür.
        /// </summary>
        /// <param name="tarih"></param>
        static void TarihDonusturucu(out DateTime tarih)
        {
            Console.WriteLine("Tarih Bilgisini Rakamsal Giriniz : dd/mm/yyyy(gün,ay,yıl)");
            bool donustumu = DateTime.TryParse(Console.ReadLine(), out tarih);
            if (!donustumu)
            {
                TarihDonusturucu(out tarih);
            }

        }

        #region Out kullanmadan
        //static DateTime TarihDonusturucu2()
        //{
        //    try
        //    {
        //        Console.WriteLine("Tarih Bilgisini Rakamsal Giriniz : dd/mm/yyyy(gün,ay,yıl)");
        //        DateTime tarih = DateTime.Parse(Console.ReadLine());
        //        return tarih;
        //    }
        //    catch (Exception)
        //    {
        //       return TarihDonusturucu2();
        //    }

        //} 
        #endregion
       
        static void MenuGoster()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("***********************************************************************************");
            sb.AppendLine("******************************Bilge Günlük Uygulaması******************************");
            sb.AppendLine("1-Günlük girdisi oluştur");
            sb.AppendLine("2-Günlükleri Görüntüle");
            sb.AppendLine("3-Çıkış");
            sb.AppendLine("***********************************************************************************");
            Console.WriteLine(sb.ToString());
        }


       

        static bool VeriYaz(string gunlukIcerigi, DateTime girilenTarih)
        {
            string gunDosyaAdi = girilenTarih.Day.ToString();
            string ayKlasoruAdi = girilenTarih.Month.ToString();
            string yilKlasoru = girilenTarih.Year.ToString();
            string dosyaYolu = $"C:\\Gunlukler\\{yilKlasoru}";
            if (!Directory.Exists(dosyaYolu))
            {
                Directory.CreateDirectory(dosyaYolu);
            }
            dosyaYolu += $"\\{ayKlasoruAdi}";
            if (!Directory.Exists(dosyaYolu))
            {
                Directory.CreateDirectory(dosyaYolu);
            }
            dosyaYolu += $"\\{gunDosyaAdi}.txt";
            if (File.Exists(dosyaYolu))
            {
                File.Delete(dosyaYolu);
            }
            try
            {
                using (StreamWriter sw = new StreamWriter(dosyaYolu))
                {
                    sw.WriteLine(gunlukIcerigi);

                }
            }
            catch (Exception)
            {
                return false;
            }
            Console.WriteLine("Günlük Girdisi Oluşturma İşlemi Başarılı...");
            return true;
        }

        static void VeriGoruntule()
        {
            Console.Clear();
            Console.WriteLine("1-Liste üzerinden seçim");
            Console.WriteLine("2-Tarihe göre günlük seçimi");
            
            switch (Console.ReadKey().Key)
            {
                case ConsoleKey.NumPad1:
                case ConsoleKey.D1:
                    SecimBir();
                    break;
                case ConsoleKey.NumPad2:
                case ConsoleKey.D2:
                    SecimIki();
                    break;
                default:
                    break;
            }

        }

        static void SecimBir()
        {
            Console.WriteLine("\n");
            Console.WriteLine(KlasorleriGetir(@"C:\Gunlukler"));
            Console.WriteLine("Bir Yıl Seçiniz : ");
            string yil=Console.ReadLine();

            Console.WriteLine("\n");
            Console.WriteLine(KlasorleriGetir($@"C:\Gunlukler\{yil}"));
            
            Console.WriteLine("Bir Ay Seçiniz : ");
            string ay = Console.ReadLine();
            
            Console.WriteLine("\n");
            Console.WriteLine(DosyalariGetir($@"C:\Gunlukler\{yil}\{ay}"));
            
            Console.WriteLine("Bir Gun Seçiniz : ");
            string gun = Console.ReadLine();
            Console.Clear();
            TariheGoreDosyaDondur(new DateTime(int.Parse(yil), int.Parse(ay), int.Parse(gun)));
        }
       
        static void SecimIki()
        {
            Console.WriteLine();
            Console.WriteLine("Tarih Giriniz : (Örnek : 15/03/2025 yada 15.03.2025)");
            bool result = DateTime.TryParse(Console.ReadLine(), out DateTime tarih);
            Console.Clear();
            TariheGoreDosyaDondur(tarih);
        }
        static string DosyalariGetir(string path)
        {

            string[] klasorler = Directory.GetFiles(path);
            StringBuilder sb = new StringBuilder();
            foreach (string klasor in klasorler)
            {
                string[] result = klasor.Split(@"\");

                string[] gunayraci = result[result.Length - 1].Split(".");
                sb.AppendLine(gunayraci[0]);
            }


            return sb.ToString();
        }

        static string KlasorleriGetir(string path)
        {

            string[] klasorler = Directory.GetDirectories(path);
            StringBuilder sb = new StringBuilder();
            foreach (string klasor in klasorler)
            {
                string[] result = klasor.Split(@"\");
                sb.AppendLine(result[result.Length - 1]);
            }


            return sb.ToString();
        }


        static string TariheGoreDosyaDondur(DateTime tarih)
        {
            string[] result = tarih.ToShortDateString().Split('/', '.');
            string dosyaYolu = $@"C:\Gunlukler\{result[2]}\{result[1]}\{result[0]}.txt";
            if (File.Exists(dosyaYolu))
            {
                using (StreamReader sr = new StreamReader(dosyaYolu))
                {
                    string icerik = sr.ReadToEnd();
                    Console.WriteLine(icerik);
                    return icerik;
                }
            }

            return string.Empty;
        }
    }
}
