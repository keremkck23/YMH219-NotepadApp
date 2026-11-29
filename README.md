# YMH219 — Not Defteri Uygulaması (File I/O + JSON Serileştirme)

Bu proje, **YMH 219 Nesne Tabanlı Programlama** dersi kapsamında geliştirilmiş, notları bilgisayarda kalıcı olarak saklayan **C# / .NET Windows Forms** tabanlı bir masaüstü not defteri uygulamasıdır. Veriler `System.Text.Json` ile JSON biçiminde serileştirilerek diske kaydedilir ve uygulama her açıldığında otomatik olarak geri yüklenir.

---

## Projenin Amacı

- Windows Forms kontrolleri ve olay tabanlı programlama (`MenuStrip`, `ToolStrip`, `SplitContainer`, `ListBox`, `TextBox`, `RichTextBox`, `ComboBox`, `StatusStrip`)
- Dosya işlemleri (`System.IO`: `File`, `Directory`, `Path`, `StreamReader`, `StreamWriter`)
- Nesne serileştirme (`System.Text.Json.JsonSerializer`) ile `List<Not>` koleksiyonunun kalıcı hâle getirilmesi
- Nesne tabanlı tasarım ilkelerine uygun katmanlı yapı (`Models`, `Services`, `Forms`) ve arayüz soyutlaması (`INotDeposu`)
- Eksik veya bozuk JSON dosyası durumlarında kapsamlı hata yönetimi ve otomatik yedekleme (`NotDepoException`, `NotDosyasiBozukException`, `NotDosyasiErisimException`)

---

## Kullanılan Teknolojiler ve Paketler

| Teknoloji / Paket | Kullanım Amacı |
| :--- | :--- |
| **C# / .NET 10 (`net10.0-windows`)** | Ana programlama dili ve çalışma zamanı |
| **Windows Forms (WinForms)** | Masaüstü kullanıcı arayüzü |
| **System.Text.Json** | `List<Not>` koleksiyonunun UTF-8 uyumlu JSON serileştirme ve geri yükleme işlemleri |
| **System.IO (`File`, `StreamReader`, `StreamWriter`)** | JSON veri kalıcılığı ve düz metin (`.txt`) dışa/içe aktarma |
| **xUnit (`2.9.2`), `Microsoft.NET.Test.Sdk` (`17.12.0`)** | Model, JSON serileştirme, bozuk dosya kurtarma, arama/filtreleme ve `.txt` aktarım birim testleri |

---

## Uygulamanın Temel Özellikleri

### Asgari Gereksinimler
- **Not Yönetimi (CRUD):** Başlık ve içerikten oluşan not ekleme, listeleme, düzenleme ve onaylı silme.
- **JSON Serileştirme ve Otomatik Geri Yükleme:** Notlar `Data/notlar.json` dosyasına okunabilir (girintili, Türkçe karakter destekli) JSON biçiminde kaydedilir ve uygulama yeniden açıldığında otomatik yüklenir.
- **Düz Metin (`.txt`) Dışa Aktarma ve İçe Aktarma:** Seçili not `SaveFileDialog` + `StreamWriter` ile başlık, kategori ve tarih bilgileriyle `.txt` olarak dışa aktarılabilir; mevcut `.txt` dosyaları `StreamReader` ile içe aktarılabilir.
- **Tarih Takibi:** Her notun oluşturma (`OlusturmaTarihi`) ve son düzenleme (`DuzenlemeTarihi`) tarihleri tutulur ve arayüzde görüntülenir.
- **Hata Yönetimi:** Veri dosyası yoksa temiz başlangıç yapılır; JSON dosyası bozulmuşsa bozuk dosya zaman damgalı yedek olarak saklanır (`notlar.corrupt.<tarih>.json`) ve kullanıcı bilgilendirilir.

### Ek Geliştirmeler
- **Anlık Arama ve Kategori Filtreleme:** Başlık veya içerikte Türkçe büyük/küçük harf duyarsız anlık arama ve kategoriye (`Genel`, `Ders`, `İş`, `Kişisel`, `Önemli`) göre filtreleme.
- **Otomatik Kaydetme:** Varsayılan olarak açık olan ve menü/araç çubuğundan yönetilebilen otomatik kaydetme modu.
- **Not Sabitleme (Pin):** Önemli notları listenin en üstünde sabit tutma (`★`).
- **Zengin Metin Biçimlendirme (`RichTextBox`):** Kalın (`Ctrl+B`), İtalik (`Ctrl+I`), Altı Çizili (`Ctrl+U`), yazı tipi boyutu, metin rengi seçimi ve biçimi temizleme (RTF verisi JSON içinde saklanır).
- **Canlı İstatistikler:** Aktif not için anlık kelime ve karakter sayacı.

---

## Proje Yapısı

```text
YMH219-NotepadApp/
├── YMH219-NotepadApp.sln
├── YMH219.NotepadApp/
│   ├── Program.cs
│   ├── Models/
│   │   ├── Not.cs
│   │   ├── NotKategorileri.cs
│   │   └── NotDepoException.cs
│   ├── Services/
│   │   ├── INotDeposu.cs
│   │   ├── JsonNotDeposu.cs
│   │   ├── MetinAktarimServisi.cs
│   │   └── NotYoneticisi.cs
│   └── Forms/
│       ├── MainForm.cs
│       ├── MainForm.Designer.cs
│       ├── MainForm.Crud.cs
│       ├── MainForm.Search.cs
│       ├── MainForm.Formatting.cs
│       ├── MainForm.Persistence.cs
│       └── MainForm.Export.cs
├── YMH219.NotepadApp.Tests/
│   ├── JsonNotDeposuTests.cs
│   └── NotYoneticisiTests.cs
└── docs/screenshots/
```

---

## Kurulum ve Çalıştırma Adımları

### Gereksinimler
- Windows 10 veya Windows 11
- [.NET 10 SDK](https://dotnet.microsoft.com/download) veya Visual Studio 2022 / 2026

### Adım Adım Çalıştırma

1. Depoyu bilgisayarınıza klonlayın:
   ```bash
   git clone https://github.com/keremkck23/YMH219-NotepadApp.git
   cd YMH219-NotepadApp
   ```

2. Projeyi derleyin:
   ```bash
   dotnet build YMH219-NotepadApp.sln
   ```

3. Uygulamayı başlatın:
   ```bash
   dotnet run --project YMH219.NotepadApp
   ```

4. Birim testlerini çalıştırmak için:
   ```bash
   dotnet test YMH219-NotepadApp.sln
   ```

> Alternatif olarak `YMH219-NotepadApp.sln` dosyasını Visual Studio ile açıp **F5** tuşuna basarak doğrudan çalıştırabilirsiniz.

---

## Ekran Görüntüleri

### 1. Ana Ekran — Not Listesi, Zengin Metin Düzenleyici ve Tarih Bilgileri
![Ana Ekran](docs/screenshots/main-editor.png)

### 2. Arama ve Kategori Filtreleme Görünümü
![Arama ve Kategori Filtreleme](docs/screenshots/search-and-filter.png)

---

## Bilinen Sınırlamalar ve Geliştirme Notları

- Uygulama Windows Forms tabanlı olduğu için yalnızca **Windows** işletim sisteminde çalışır.
- İlk açılışta `Data/notlar.json` dosyası mevcut değilse, arayüzün hızlıca test edilebilmesi için 3 adet örnek not otomatik oluşturulur; sonrasında yapılan tüm değişiklikler aynı JSON dosyasında kalıcı olarak saklanır.
- Düz metin (`.txt`) dışa aktarma işlemi bilinçli olarak yalnızca düz metin içeriğini ve üst bilgileri aktarır; zengin metin biçimlendirmeleri (kalın, renk vb.) yalnızca JSON dosyası içinde RTF olarak korunur.
- Not kategorileri sabit ön tanımlı liste (`Genel`, `Ders`, `İş`, `Kişisel`, `Önemli`) olarak sunulmaktadır; ileriki sürümlerde kullanıcı tanımlı kategori/etiket yönetimi eklenebilir.

---

## Öğrenci Bilgileri

- **Adı Soyadı:** Kerem Küçük
- **Öğrenci Numarası:** *[Öğrenci numaranızı buraya ekleyebilirsiniz]*
- **Ders:** YMH 219 — Nesne Tabanlı Programlama
- **GitHub Deposu:** https://github.com/keremkck23/YMH219-NotepadApp
