# Yurt Otomasyonu

C# Windows Forms ve SQL Server ile geliştirilmiş yurt yönetim otomasyonu (NTP dersi projesi).

## Özellikler

- **Yönetici:** öğrenci ekleme, düzenleme ve silme; oda düzenleme ve doluluk durumu; aidat işlemleri; giderler; duyuru ve etkinlik yönetimi; talep ve şikâyetleri yanıtlama; kullanıcı yönetimi
- **Öğrenci:** profil bilgileri, aidat durumu, duyurular, etkinlik takvimi, talep ve şikâyet gönderme, şifre değiştirme
- **Yapay zeka (Ollama, yerel):** talep ve şikâyet analizi ile cevap taslağı, öğrenci asistanı, yönetici soru-cevap

## Gereksinimler

- Visual Studio (.NET Framework 4.6.1)
- SQL Server (Windows kimlik doğrulaması)
- DevExpress WinForms 18.1

## Kurulum

1. SQL Server'da `Yurt_Otomasyonu` adında bir veritabanı oluşturun ve tabloları ekleyin.
2. Uygulama yerel SQL Server örneğine (`Data Source=.`) bağlanır. Farklı bir sunucu kullanıyorsanız formlardaki ve `App.config` içindeki bağlantı cümlelerini değiştirin.
3. `YurtOtomasyonu.sln` dosyasını Visual Studio'da açıp çalıştırın.

## Yapay zeka ayarı

Yapay zeka, [Ollama](https://ollama.com) ile bu bilgisayarda çalışır. İnternet veya API anahtarı gerekmez, veriler dışarıya gönderilmez.

1. Ollama'yı kurun.
2. Modeli indirin (yaklaşık 5 GB): `ollama pull qwen3:8b`
3. Programı kullanırken Ollama'nın açık olması gerekir.

Farklı bir model için `App.config` içindeki `OllamaModel` değerini değiştirin. Yapay zeka verileri yalnızca okur; şifreler modele verilmez, 11 haneli sayılar (T.C. kimlik no) gizlenir.

`YurtOtomasyonu/Setup1` klasörü, uygulamanın kurulum (MSI) projesidir.
