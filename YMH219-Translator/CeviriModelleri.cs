namespace YMH219_Translator;

/// <summary>Başarılı bir çevirinin sonucu. Eslesme 0 ile 1 arasındadır.</summary>
public record CeviriSonucu(string CevrilenMetin, double Eslesme);

/// <summary>Kullanıcıya göstermeye uygun, anlaşılır mesaj taşıyan çeviri hatası.</summary>
public class CeviriHatasi : Exception
{
    public CeviriHatasi(string mesaj) : base(mesaj) { }

    public CeviriHatasi(string mesaj, Exception ic) : base(mesaj, ic) { }
}