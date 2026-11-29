namespace YMH219.NotepadApp.Models;

/// <summary>
/// Uygulama genelinde kullanılan ön tanımlı not kategorileri.
/// </summary>
public static class NotKategorileri
{
    public const string Tumu = "Tümü";
    public const string Genel = "Genel";
    public const string Ders = "Ders";
    public const string Is = "İş";
    public const string Kisisel = "Kişisel";
    public const string Onemli = "Önemli";

    public static readonly string[] Varsayilanlar =
    [
        Genel,
        Ders,
        Is,
        Kisisel,
        Onemli
    ];

    public static readonly string[] FiltreSecenekleri =
    [
        Tumu,
        Genel,
        Ders,
        Is,
        Kisisel,
        Onemli
    ];
}
