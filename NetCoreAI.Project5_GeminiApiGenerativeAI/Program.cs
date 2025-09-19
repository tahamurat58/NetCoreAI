// Gerekli kütüphaneleri koda dahil ediyoruz.
using GenerativeAI;
using GenerativeAI.Types;
using Google.AI.GenerativeAI.Core;
using Google.AI.GenerativeAI.GenerativeAI;
using System;
using System.IO;
using System.Threading.Tasks;

// Ana program sınıfımız
public class Program
{
    // Programın başlangıç noktası olan ana metot
    public static async Task Main(string[] args)
    {
        Console.WriteLine("Gemini Ses Transkript Motoru Başlatılıyor...");
        Console.WriteLine("---------------------------------------------");

        // --- DEĞİŞTİRİLMESİ GEREKEN ALANLAR ---

        // 1. KENDİ API ANAHTARINIZI GİRİN
        // Google AI Studio'dan aldığınız API anahtarını bu tırnak işaretlerinin arasına yapıştırın.
        string apiKey = "SENIN_API_ANAHTARINI_BURAYA_YAPISTIR";

        // 2. MP3 DOSYANIZIN TAM YOLUNU GİRİN
        // Windows'ta yolun başına @ işareti koymak, ters eğik çizgileri doğru işlemesini sağlar.
        string audioFilePath = @"C:\Yol\Klasor\ses_dosyaniz.mp3";

        // ------------------------------------------


        // API anahtarının boş olup olmadığını kontrol edelim.
        if (string.IsNullOrWhiteSpace(apiKey) || apiKey == "SENIN_API_ANAHTARINI_BURAYA_YAPISTIR")
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\nHATA: Lütfen kodun içindeki 'apiKey' değişkenine geçerli bir Gemini API anahtarı girin.");
            Console.ResetColor();
            Console.ReadKey();
            return;
        }

        // Belirtilen ses dosyasının var olup olmadığını kontrol edelim.
        if (!File.Exists(audioFilePath))
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\nHATA: Belirtilen dosya bulunamadı: {audioFilePath}");
            Console.ResetColor();
            Console.ReadKey();
            return;
        }

        try
        {
            // Gemini modelini API anahtarıyla ve en güncel model adıyla yapılandıralım.
            // 'gemini-1.5-flash-latest' hızlı ve çoğu iş için yeterlidir.
            var model = new GenerativeModel(apiKey, modelName: "gemini-1.5-flash-latest");

            Console.WriteLine("\nSes dosyası analiz için Gemini API'ye gönderiliyor...");

            // API'ye göndermek üzere ses dosyasını ve komutu hazırlayalım.
            var audioFile = new FileData { MimeType = "audio/mp3", FileUri = audioFilePath };
            var prompt = "Bu ses dosyasının transkriptini oluştur. Konuşulan her şeyi metne dök.";

            // Modeli çalıştırıp API'den cevabı alalım.
            var response = await model.GenerateContentAsync(prompt, audioFile);

            // Gelen cevabı konsola yazdıralım.
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n--- TRANSKRİPT SONUCU ---");
            Console.ResetColor();
            Console.WriteLine(response.Text);
            Console.WriteLine("\n---------------------------");
        }
        catch (Exception ex)
        {
            // Beklenmedik bir hata olursa kullanıcıyı bilgilendirelim.
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\nBEKLENMEDİK BİR HATA OLUŞTU: {ex.Message}");
            Console.ResetColor();
        }
        finally
        {
            Console.WriteLine("\nİşlem tamamlandı. Çıkmak için bir tuşa basın.");
            Console.ReadKey();
        }
    }
}