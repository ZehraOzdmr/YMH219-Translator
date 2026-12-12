namespace YMH219_Translator;

/// <summary>Bir dili temsil eder: servis kodu (en, tr...) ve ekranda görünen ad.</summary>
public class Dil
{
    public string Kod { get; }
    public string Ad { get; }

    public Dil(string kod, string ad)
    {
        Kod = kod;
        Ad = ad;
    }

    // ComboBox içinde dilin adı görünsün
    public override string ToString() => Ad;

    /// <summary>Menüde gösterilecek hazır dil listesi.</summary>
    public static IReadOnlyList<Dil> Hepsi { get; } = new List<Dil>
    {
        new Dil("tr", "Türkçe"),
        new Dil("en", "İngilizce"),
        new Dil("de", "Almanca"),
        new Dil("fr", "Fransızca"),
        new Dil("es", "İspanyolca"),
        new Dil("it", "İtalyanca"),
        new Dil("pt", "Portekizce"),
        new Dil("ru", "Rusça"),
        new Dil("ar", "Arapça"),
        new Dil("ja", "Japonca"),
        new Dil("ko", "Korece"),
        new Dil("zh-CN", "Çince")
    };
}