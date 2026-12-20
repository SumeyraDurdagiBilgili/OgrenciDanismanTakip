# Analiz Kararları: İş Kuralları ve Netleştirilen Belirsiz Noktalar
(Jira: ODTS-9 Sistemin amacı ve kapsamı, ODTS-10 İşlevsel olmayan gereksinimler, ODTS-11 İş kuralları, ODTS-12 Belirsiz noktalar)

## Amaç ve kapsam (ODTS-9)
Sistem, öğrenci grupları ile danışman öğretim üyeleri arasındaki görüşme planlama, görev takibi, teslim ve geri bildirim
süreçlerini tek ortamda toplar. İki rol vardır: Öğrenci ve Danışman. Kapsam dışı: yönetici ekranı, e-posta bildirimi, ders kayıt entegrasyonu.

## İş kuralları (ODTS-11)
| No | Kural |
|---|---|
| İK-1 | Bir proje grubu en fazla 2 öğrenciden oluşur. |
| İK-2 | Bir öğrenci aynı anda yalnızca bir grupta olabilir. |
| İK-3 | Her grubun bir sorumlu danışmanı vardır; grup kurulurken seçilir. |
| İK-4 | Danışman yalnızca kendi gruplarını, öğrenci yalnızca kendi grubunu görür ve yönetir. |
| İK-5 | Randevu talebi yalnızca grubun danışmanının boş saatleri için oluşturulabilir. |
| İK-6 | Beklemede veya onaylı randevusu olan saat başka gruba gösterilmez. |
| İK-7 | Randevuyu yalnızca ilgili danışman onaylar, reddeder veya iptal eder. Onayda saat dolu olur, iptalde tekrar boşalır. |
| İK-8 | Görevin son teslim tarihi atama anında geçmiş olamaz. |
| İK-9 | Her dosya yüklemesi yeni bir versiyon oluşturur; önceki teslimler ve geri bildirimler silinmez. |
| İK-10 | Danışman teslimi onaylar veya açıklama yazarak düzeltme ister. Düzeltme isteğinde açıklama zorunludur. |

## Belirsiz noktalar ve verilen kararlar (ODTS-12)
| Soru | Karar |
|---|---|
| Geç teslim nasıl ele alınacak? | Engellenmez. Teslim "geç teslim" olarak işaretlenir (GecTeslimMi) ve danışman bunu görür. |
| Onaylanmış teslim değiştirilebilir mi? | Hayır. Onaylanan görevde yeni dosya yüklenemez. |
| Görüşme talebi nasıl onaylanır? | Danışman onaylar, reddeder veya iptal eder. Onayda öğrenci durumu görür. |
| Danışman-grup eşleştirmesi kim tarafından yapılır? | Öğrenci grup kurarken danışmanı seçer (yönetici ekranı kapsam dışı). |
| Aynı saate iki grup talep ederse? | İlk talep alınır, saat diğer gruba gösterilmez |
| Bildirimler? | Bu sürümde yok, ileri çalışma olarak bırakıldı. |

## İşlevsel olmayan gereksinimler (ODTS-10)
- **Güvenlik:** Giriş zorunlu, rol bazlı erişim, her sorguda grup/danışman kimliği ile filtreleme. Bilinen sınır: örnek verideki şifreler düz metin.
- **Veri bütünlüğü:** Grup üye sınırı, saat çakışması ve onaylı teslim kuralları uygulama katmanında denetlenir.
- **Kullanılabilirlik:** Tek sayfada tablo ve formlar, Bootstrap ile duyarlı görünüm.
- **Test edilebilirlik:** Her gereksinim bir test senaryosuyla eşlenir (bkz. TEST_PLANI.md).
