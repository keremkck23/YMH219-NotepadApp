using YMH219.NotepadApp.Models;

namespace YMH219.NotepadApp.Services;

/// <summary>
/// Not koleksiyonunun kalıcı olarak saklanması ve yüklenmesi için depo arayüzü.
/// </summary>
public interface INotDeposu
{
    string DosyaYolu { get; set; }

    List<Not> Yukle();

    void Kaydet(List<Not> notlar);

    bool DosyaMevcutMu();
}
