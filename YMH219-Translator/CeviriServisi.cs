using System.Net;
using System.Text;
using System.Text.Json;

namespace YMH219_Translator;

/// <summary>MyMemory çeviri servisine (API) bağlanır. Arayüzden bağımsızdır.</summary>
public class CeviriServisi : IDisposable
{
    private const string TemelAdres = "https://api.mymemory.translated.net/get";
    public const int MaksimumBayt = 500;

    private readonly HttpClient _http = new() { Timeout = TimeSpan.FromSeconds(15) };

    public async Task<CeviriSonucu> CevirAsync(string metin, string kaynakDil, string hedefDil,
                                               CancellationToken iptal = default)
    {
        if (string.IsNullOrWhiteSpace(metin))
            throw new CeviriHatasi("Lütfen çevrilecek bir metin girin.");

        metin = metin.Trim();

        if (Encoding.UTF8.GetByteCount(metin) > MaksimumBayt)
            throw new CeviriHatasi($"Metin çok uzun. Servis en fazla {MaksimumBayt} bayt kabul ediyor " +
                                   "(yaklaşık 250 harf). Metni kısaltın.");

        if (kaynakDil == hedefDil)
            throw new CeviriHatasi("Kaynak ve hedef dil aynı olamaz.");

        string adres = $"{TemelAdres}?q={Uri.EscapeDataString(metin)}" +
                       $"&langpair={Uri.EscapeDataString(kaynakDil + "|" + hedefDil)}";

        string json;
        try
        {
            using HttpResponseMessage cevap = await _http.GetAsync(adres, iptal);

            if (cevap.StatusCode == HttpStatusCode.TooManyRequests)
                throw new CeviriHatasi("Çok fazla istek gönderildi ya da günlük limit doldu. Biraz sonra tekrar deneyin.");

            if (!cevap.IsSuccessStatusCode)
                throw new CeviriHatasi($"Servis hata verdi (HTTP {(int)cevap.StatusCode}). Daha sonra tekrar deneyin.");

            json = await cevap.Content.ReadAsStringAsync(iptal);
        }
        catch (HttpRequestException ex)
        {
            throw new CeviriHatasi("Sunucuya bağlanılamadı. İnternet bağlantınızı kontrol edin.", ex);
        }
        catch (TaskCanceledException ex) when (!iptal.IsCancellationRequested)
        {
            throw new CeviriHatasi("Sunucu zamanında cevap vermedi. Biraz sonra tekrar deneyin.", ex);
        }

        return CevabiCozumle(json);
    }

    /// <summary>Servisten dönen JSON cevabını çözümler.</summary>
    private static CeviriSonucu CevabiCozumle(string json)
    {
        try
        {
            using JsonDocument belge = JsonDocument.Parse(json);
            JsonElement kok = belge.RootElement;

            if (kok.ValueKind != JsonValueKind.Object)
                throw new CeviriHatasi("Servisten beklenmeyen bir cevap geldi.");

            int durum = DurumKodunuOku(kok);
            if (durum != 200)
            {
                string ayrinti = YaziOku(kok, "responseDetails");
                throw new CeviriHatasi(string.IsNullOrWhiteSpace(ayrinti)
                    ? $"Servis hata verdi (kod {durum})."
                    : $"Servis hata verdi (kod {durum}): {ayrinti}");
            }

            if (!kok.TryGetProperty("responseData", out JsonElement veri) || veri.ValueKind != JsonValueKind.Object)
                throw new CeviriHatasi("Servisten beklenmeyen bir cevap geldi.");

            string cevrilen = WebUtility.HtmlDecode(YaziOku(veri, "translatedText"));

            if (cevrilen.StartsWith("MYMEMORY WARNING", StringComparison.OrdinalIgnoreCase))
                throw new CeviriHatasi("Günlük ücretsiz çeviri limiti doldu. Yarın tekrar deneyin.");

            if (string.IsNullOrWhiteSpace(cevrilen))
                throw new CeviriHatasi("Servis bu metin için bir çeviri döndürmedi.");

            double eslesme = 0;
            if (veri.TryGetProperty("match", out JsonElement m) && m.ValueKind == JsonValueKind.Number)
                eslesme = m.GetDouble();

            return new CeviriSonucu(cevrilen, eslesme);
        }
        catch (JsonException ex)
        {
            throw new CeviriHatasi("Servisten gelen cevap okunamadı.", ex);
        }
    }

    // responseStatus bazen sayı, bazen yazı olarak gelir; ikisini de okuyoruz.
    private static int DurumKodunuOku(JsonElement kok)
    {
        if (kok.TryGetProperty("responseStatus", out JsonElement durum))
        {
            if (durum.ValueKind == JsonValueKind.Number && durum.TryGetInt32(out int sayi))
                return sayi;
            if (durum.ValueKind == JsonValueKind.String && int.TryParse(durum.GetString(), out int yazi))
                return yazi;
        }
        return 200;
    }

    private static string YaziOku(JsonElement oge, string ad)
    {
        if (oge.TryGetProperty(ad, out JsonElement deger) && deger.ValueKind == JsonValueKind.String)
            return deger.GetString() ?? string.Empty;
        return string.Empty;
    }

    public void Dispose()
    {
        _http.Dispose();
    }
}