namespace YMH219.NotepadApp.Models;

/// <summary>
/// Not depolama ve dosya işlemleri sırasında oluşan hatalar için temel istisna sınıfı.
/// </summary>
public class NotDepoException : Exception
{
    public string DosyaYolu { get; }

    public NotDepoException(string mesaj, string dosyaYolu, Exception? innerException = null)
        : base(mesaj, innerException)
    {
        DosyaYolu = dosyaYolu;
    }
}

/// <summary>
/// JSON veri dosyası bozuk veya okunamaz durumda olduğunda fırlatılır.
/// </summary>
public class NotDosyasiBozukException : NotDepoException
{
    public string? YedekDosyaYolu { get; }

    public NotDosyasiBozukException(string mesaj, string dosyaYolu, string? yedekDosyaYolu = null, Exception? innerException = null)
        : base(mesaj, dosyaYolu, innerException)
    {
        YedekDosyaYolu = yedekDosyaYolu;
    }
}

/// <summary>
/// Dosya okuma/yazma izinleri veya disk erişimi hatalarında fırlatılır.
/// </summary>
public class NotDosyasiErisimException : NotDepoException
{
    public NotDosyasiErisimException(string mesaj, string dosyaYolu, Exception? innerException = null)
        : base(mesaj, dosyaYolu, innerException)
    {
    }
}
