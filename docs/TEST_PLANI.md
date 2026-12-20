# Test Planı, Senaryolar ve İzlenebilirlik Matrisi

## 1. Kapsam ve yaklaşım
- Test edilen: giriş ve yetki, grup, randevu, görev, teslim ve geri bildirim akışları.
- Yöntem: elle fonksiyonel test (sistem testi) + veritabanı kayıtlarının SSMS ile doğrulanması. Birim/entegrasyon testi bu sürümde yazılmadı.
- Ortam: Windows, Visual Studio, SQL Server (localhost), Chrome.
- Veri: `OgrenciDanismanDB` örnek verisi (1 danışman, 4 öğrenci, 2 grup).
- Çıkış ölçütü: öncelikli senaryoların hepsi geçti, açık yüksek öncelikli hata yok.


## 2. Test senaryoları
Sonuç sütunu test çalıştırıldıktan sonra doldurulacak (Geçti / Kaldı + hata numarası).

| No | Senaryo | Ön koşul | Adımlar | Beklenen sonuç | Jira | Sonuç |
|---|---|---|---|---|---|---|
| TC-01 | Geçerli girişle giriş yapma | Hesaplar mevcut | Danışman e-postası ve 123456 ile giriş yap | Danışman ana sayfası açılır | ODTS-1 | |
| TC-02 | Hatalı şifre | - | Doğru e-posta, yanlış şifre | "E-posta veya şifre hatalı" mesajı | ODTS-1 | |
| TC-03 | Rol yetkisi | Öğrenci olarak giriş yapılmış | Adres satırına /Advisor yaz | Erişim reddedilir, giriş sayfasına yönlenir | ODTS-32 | |
| TC-04 | Grup oluşturma (2 kişi) | Can Demir ile giriş, grupsuz | Grup adı, proje, danışman gir, arkadaş numarası boş bırak veya mevcut grupsuz öğrenci | Grup oluşur, öğrenci Lider olur | ODTS-26 | |
| TC-05 | Gruptaki öğrenciyi ekleme engeli | Sümeyra grupta | Yeni grup kurarken Sümeyra'nın numarasını arkadaş olarak gir | "Zaten başka bir grupta" hatası | ODTS-26 | |
| TC-06 | Danışman müsait saat ekleme | Danışman girişi | Tarih ve saat gir | Saat listede "Boş" görünür | ODTS-2 | |
| TC-07 | Geçersiz saat aralığı | Danışman girişi | Bitiş saatini başlangıçtan önce gir | Hata mesajı, kayıt eklenmez | ODTS-2 | |
| TC-08 | Randevu talebi | Grup üyesi girişi, boş saat var | Saat seç, konu yaz, gönder | Talep "Beklemede" görünür | ODTS-3 | |
| TC-09 | Dolu saate talep | Bir saat için bekleyen talep var | Başka grupla aynı saate bak | Saat listede görünmez | ODTS-3 | |
| TC-10 | Randevu onayı | Bekleyen talep | Danışman "Onayla" | Durum "Onaylandi", saat "Dolu" | ODTS-4 | |
| TC-11 | Randevu reddi | Bekleyen talep | Danışman "Reddet" | Durum "Reddedildi" | ODTS-4 | |
| TC-12 | Görüşme notu | Onaylı randevu | Not yaz, kaydet; öğrenciyle girip görüntüle | Not iki tarafta da görünür | ODTS-5 | |
| TC-13 | Görev atama | Danışman girişi | Grup, başlık, açıklama, gelecek tarih gir | Görev öğrenci listesinde görünür | ODTS-29 | |
| TC-14 | Geçmiş tarihli görev | Danışman girişi | Geçmiş tarih gir | "Geçmişte olamaz" hatası | ODTS-29 | |
| TC-15 | Görev durumu güncelleme | Atanmış görev | Öğrenci "Üzerinde çalışıyorum" | Durum "DevamEdiyor", danışman listesinde de değişir | ODTS-30 | |
| TC-16 | Dosya teslimi | Atanmış görev | Dosya seç, yükle | Versiyon 1 oluşur, durum "TeslimEdildi" | ODTS-6 | |
| TC-17 | Geç teslim | Son tarihi geçmiş görev | Dosya yükle | Teslim "Geç: Evet" işaretlenir | ODTS-6 | |
| TC-18 | Düzeltme isteği | Beklemede teslim | Danışman yorumla "Düzeltme iste" | Teslim "DuzeltmeIstendi", öğrenci yorumu görür | ODTS-7 | |
| TC-19 | Yeni versiyon ve geçmiş | Düzeltme istenmiş görev | Öğrenci yeni dosya yükler | v2 oluşur, v1 ve geri bildirimi listede kalır | ODTS-7 | |
| TC-20 | Onaylanan teslim değişmez | Onaylı teslim | Öğrenci yeniden yüklemeyi dener | Yükleme alanı görünmez / hata verir | ODTS-7 | |
| TC-21 | Veri izolasyonu | İki grup var | Danışman sadece kendi gruplarını görür | Başka danışmanın grubu listede yok | ODTS-32 | |

## 3. İzlenebilirlik matrisi (gereksinim → test)
| Jira | Gereksinim | Testler |
|---|---|---|
| ODTS-1 | Kullanıcı girişi ve rol | TC-01, TC-02 |
| ODTS-32 | Yetkilendirme, veri izolasyonu | TC-03, TC-21 |
| ODTS-26 | Grup (en fazla 2 kişi) | TC-04, TC-05 |
| ODTS-2 | Danışman müsait saati | TC-06, TC-07 |
| ODTS-3 | Randevu talebi | TC-08, TC-09 |
| ODTS-4 | Randevu onay/red | TC-10, TC-11 |
| ODTS-5 | Görüşme notu | TC-12 |
| ODTS-29 | Görev atama | TC-13, TC-14 |
| ODTS-30 | Görev durumu | TC-15 |
| ODTS-6 | Teslim yükleme | TC-16, TC-17 |
| ODTS-7 | Değerlendirme ve geçmiş | TC-18, TC-19, TC-20 |
| ODTS-8 | Bildirim | Kapsam dışı |
| ODTS-28 | Danışman-grup eşleştirme | TC-04 (grup kurarken danışman seçimi) |
