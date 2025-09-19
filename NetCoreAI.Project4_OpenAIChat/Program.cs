using System;
using System.Collections.Generic; // List için eklendi
using System.Linq;               // .ToArray() için eklendi
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

// JSON serileştirme ve deserileştirme için yardımcı sınıflar (records)
// Gemini'nin istek (request) yapısı için
public record GeminiRequest(Content[] contents, GenerationConfig generationConfig, SafetySetting[] safetySettings, SystemInstruction systemInstruction);
public record SystemInstruction(Part[] parts);
public record Content(Part[] parts, string role); // role alanı güncellendi
public record Part(string text);
public record GenerationConfig(int maxOutputTokens);
public record SafetySetting(string category, string threshold);


// Gemini'nin yanıt (response) yapısı için
public record GeminiResponse(Candidate[] candidates);
public record Candidate(ResponseContent content);
public record ResponseContent(ResponsePart[] parts, string role);
public record ResponsePart(string text);


class Program
{
    static async Task Main(string[] args)
    {
        // 1. API Anahtarınızı Google AI Studio'dan alın
        var apiKey = "AIzaSyDGSTsx2AgDSE9O9JwirHQ1fvjoAgQyCUw"; // Kendi anahtarınla değiştir

        // 2. Model adını güncelleyin
        var modelName = "gemini-1.5-flash";

        // 3. Gemini API Endpoint'i
        var url = $"https://generativelanguage.googleapis.com/v1beta/models/{modelName}:generateContent?key={apiKey}";

        using var httpClient = new HttpClient();

        // JSON serileştirme ayarları
        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            // Null değerleri JSON'a dahil etmemek için
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        };

        // YENİ: Sohbet geçmişini tutmak için bir liste oluştur
        var conversationHistory = new List<Content>();

        Console.WriteLine("Gemini ile sohbete hoş geldiniz! Çıkmak için 'çıkış' yazın.");

        // YENİ: Sonsuz döngü başlat
        while (true)
        {
            Console.Write("\nSiz: ");
            var userPrompt = Console.ReadLine();

            // YENİ: Kullanıcı çıkmak isterse döngüyü kır
            if (string.IsNullOrWhiteSpace(userPrompt) || userPrompt.Equals("çıkış", StringComparison.OrdinalIgnoreCase))
            {
                break;
            }

            // YENİ: Kullanıcının yeni mesajını sohbet geçmişine "user" rolüyle ekle
            conversationHistory.Add(new Content(new Part[] { new Part(userPrompt) }, role: "user"));

            var requestBody = new GeminiRequest(
                contents: conversationHistory.ToArray(), // Tüm sohbet geçmişini gönder
                generationConfig: new GenerationConfig(500), // Token sayısını artırabilirsin
                systemInstruction: new SystemInstruction(new Part[] { new Part("You are Borsacı, a helpful stock market expert from Turkey.") }),
                safetySettings: new SafetySetting[] {
                    new SafetySetting("HARM_CATEGORY_DANGEROUS_CONTENT", "BLOCK_NONE"),
                    new SafetySetting("HARM_CATEGORY_HARASSMENT", "BLOCK_NONE"),
                    new SafetySetting("HARM_CATEGORY_HATE_SPEECH", "BLOCK_NONE"),
                    new SafetySetting("HARM_CATEGORY_SEXUALLY_EXPLICIT", "BLOCK_NONE")
                }
            );

            try
            {
                var response = await httpClient.PostAsJsonAsync(url, requestBody, jsonOptions);
                var responseString = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var result = JsonSerializer.Deserialize<GeminiResponse>(responseString, jsonOptions);
                    var answer = result?.candidates?[0]?.content?.parts?[0]?.text;

                    Console.WriteLine($"\nGemini: {answer}");

                    // YENİ: Modelin cevabını sohbet geçmişine "model" rolüyle ekle
                    if (!string.IsNullOrEmpty(answer))
                    {
                        conversationHistory.Add(new Content(new Part[] { new Part(answer) }, role: "model"));
                    }
                }
                else
                {
                    Console.WriteLine($"Bir hata oluştu: {response.StatusCode}");
                    Console.WriteLine(responseString);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Bir hata oluştu: {ex.Message}");
            }
        }
    }
}