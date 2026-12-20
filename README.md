# Öğrenci-Danışman Görüşme ve Proje Takip Sistemi

SE 342 Software Validation and Testing dersi proje çalışması. Öğrenci grupları ile danışman öğretim üyeleri arasındaki
görüşme, görev ve teslim sürecini tek ortamda yönetir. Süreç Jira üzerinden izlenmiştir (proje anahtarı: ODTS).

## Teknolojiler
ASP.NET Core MVC (C#, .NET 10), Microsoft SQL Server (veritabanı: `OgrenciDanismanDB`), Bootstrap, Jira, draw.io.

## Özellikler
- Rol bazlı giriş (öğrenci, danışman)
- En fazla 2 kişilik proje grubu oluşturma ve danışman seçimi
- Danışmanın müsait saat tanımlaması, öğrencinin randevu talebi, danışmanın onay/ret/iptali, görüşme notu
- Danışmanın açıklamalı ve son tarihli görev ataması, öğrencinin durum güncellemesi
- Dosya teslimi (versiyonlu), danışmanın onayı veya düzeltme isteği, önceki teslim ve geri bildirimlerin korunması
- Öğrenci yalnızca kendi grubunu, danışman yalnızca kendi gruplarını görür

## Kurulum
1. SQL Server'da `OgrenciDanismanDB` veritabanını oluşturun, `database/` altındaki scriptleri çalıştırın.
2. `appsettings.json` içindeki bağlantı dizesini kendi sunucunuza göre düzenleyin.
3. Visual Studio ile açıp çalıştırın.

Deneme hesapları (şifre: 123456): danışman `ahmet.yilmaz@maltepe.edu.tr`, öğrenci `sumeyra.bilgili@st.maltepe.edu.tr`.

## Belgeler (`docs/`)
Analiz kararları, test planı ve senaryoları, izlenebilirlik matrisi, diyagramlar (draw.io), LLM kullanım notu.
