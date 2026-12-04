# İş Takip — Test Senaryosu

Sürüm: 1.0 · Tarih: 04.12.2026
Kapsam: tüm katmanlar, tüm ekranlar, tüm butonlar ve giriş alanları.
Amaç: veri ekleme / silme / güncelleme akışlarını ve dispose yaşam döngüsünü doğrulamak.

---

## 0. Ortam ve önkoşullar

| Madde | Beklenen |
|---|---|
| Sağlayıcı | `.env` → `ISTAKIP_DB_PROVIDER` (SqlServer veya Sqlite) |
| Bağlantı | `.env` → `ISTAKIP_DB_SERVER` / `_NAME` / `_USER` / `_PASSWORD` |
| Veritabanı | Var olan DB veya sıfırdan kurulum |
| Log | `%LOCALAPPDATA%\IsTakip\Logs\istakip-YYYYMMDD.log` açık |
| Hesaplar | `Admin` / `ISTAKIP_ADMIN_PASSWORD` · `Administrator` / `ISTAKIP_ADMINISTRATOR_PASSWORD` |

**Test öncesi:** Log dosyasını not al ve test başlangıç saatini yaz. Test sonunda aynı dosyada `[ERR]` satırı **olmamalı** (beklenen doğrulama hataları hariç).

**Test verisi:** Test sırasında oluşturduğun kayıtların adlarında `TEST-` öneki kullan (örn. `TEST-Musteri`, `TEST-Kategori`). Böylece temizlik kolay olur.

---

## 1. Mimari kural: kim, ne zaman dispose eder

Bu sürümde değişen en kritik nokta. Test ederken bu kurala aykırı davranış arıyoruz.

| Katman | Kural |
|---|---|
| **Form** | Kendi `Dispose`'unu WinForms yönetir. Formda servis dispose kodu **yoktur**. |
| **Servis** (`GelirService`, `GiderService`, `UserService`, `ParametreService`, `LisansKontrol`, `DashboardService`) | `IDisposable` **değildir**. Her metot kendi `DbContext`'ini `using` ile açar/kapatır. Form ömrü boyunca tek örnek tutulabilir. |
| **DbContext** | Yalnızca servis metodunun içinde yaşar; metot bitince kapanır. |
| **DilService / SistemKontrolService / Yedekleme** | Statik veya kısa ömürlü; her çağrıda kendi context'i. |

**Aranan hata sınıfları (test boyunca hiç görünmemeli):**

- `Cannot access a disposed context instance`
- `Object name: 'IsTakipDbContext'`
- `Geçersiz işlem. Bağlantı kapalı.`
- `The connection is closed`

---

## 2. Katman testleri (arayüzden bağımsız)

Arayüzü açmadan yapılabilecek kontroller. Hata olursa kaynağı katman olarak daraltır.

| # | Kontrol | Yöntem | Beklenen |
|---|---|---|---|
| 2.1 | Bağlantı yapılandırması | Sistem Kontrol → Sağlayıcı Yapılandırması | Hedef `.env` bilgisini gösterir, parola görünmez |
| 2.2 | Bağlantı açılışı | Sistem Kontrol → Veritabanı Bağlantısı | `Bağlantı kuruldu (N ms)` |
| 2.3 | Şema | Sistem Kontrol → Tablolar | Eksik tablo yok |
| 2.4 | Lisans | Sistem Kontrol → Lisans Durumu | Geçerli / kalan gün |
| 2.5 | Log yazımı | Açılış → log dosyası | `Uygulama başlatılıyor` satırı var |
| 2.6 | Yedek durumu | Sistem Kontrol → Haftalık Yedekler | Son yedek zamanı veya uyarı |
| 2.7 | Bootstrap şifre eşleşmesi | Açılış → log | `Admin şifresi .env değeriyle eşleşiyor` |

---

## 3. Giriş ekranı — `Form1`

| # | Adım | Girdi | Beklenen |
|---|---|---|---|
| 3.1 | Boş kullanıcı adıyla giriş | `txtKullaniciAdi` boş → Giriş | `Lütfen kullanıcı adını seçiniz.` |
| 3.2 | Boş şifreyle giriş | kullanıcı dolu, `txtNum` boş | `Lütfen Şifre giriniz.` |
| 3.3 | Yanlış şifre (3 kez) | `txtNum` = `yanlis` | 1: `Kalan deneme: 2`, 2: `1`, 3: `Çok fazla hatalı deneme` + buton pasif |
| 3.4 | Şifre göster/gizle | `btnTogglePassword` | Karakterler görünür ↔ maskeli |
| 3.5 | Doğru giriş (Admin) | `.env` şifresi | Ana ekran açılır, log: `Giriş yapan kullanıcı: Admin | Rol: Admin` |
| 3.6 | Doğru giriş (Administrator) | `.env` şifresi | Lisans 365 gün güncellenir |
| 3.7 | Çıkış | `btnCikis` / kullanıcı menüsü | Giriş ekranı döner, oturum temizlenir |
| 3.8 | **Yeniden giriş** | 3.7 sonrası tekrar giriş | **Başarılı** — dispose hatası YOK |

> 3.8 bu turun ana regresyon testidir. Eskiden burada `disposed context` alınıyordu.

---

## 4. Gelir ekranı — `FormGelİr`

| # | Adım | Girdi | Beklenen |
|---|---|---|---|
| 4.1 | Liste açılışı | Ekran aç | Grid dolar, sayfa bilgisi `1 / N` |
| 4.2 | Özet kartları (Admin/Staff) | Ekran aç | Toplam / Nakit / Kart tutarları dolu |
| 4.3 | Özet kartları (Employe) | Employe girişi | Kartlar gizli/boş, yalnız kendi kayıtları |
| 4.4 | Sayfalama | `btnSonrakiSayfa` / `btnOncekiSayfa` | Sayfa değişir, ilk/son sayfada buton pasif |
| 4.5 | Kayıt penceresi | `gelirKaydet` | `GelirKaydi` modal açılır |
| 4.6 | Düzenle | Satırdaki `colDuzenle` | Form kayıtla dolu açılır, Kaydet yerine Güncelle |
| 4.7 | Silme onayı | `colSil` | Onay sorulur; "Hayır" → değişiklik yok |
| 4.8 | Silme | `colSil` → "Evet" | Satır gider, liste ve özet tazelenir, log: `Gelir silindi` |
| 4.9 | **Silme sonrası kayıt ekleme** | 4.8 sonrası Kayıt | **Başarılı** — bağlantı hatası YOK |

### Gelir kayıt formu — `GelirKaydi`

| # | Alan | Girdi | Beklenen |
|---|---|---|---|
| 4.10 | `comboGelirTuru` | seçimsiz | `Lütfen gelir türünü seçiniz.` |
| 4.11 | `txtYapilanIslem` | boş | `Yapılan işlemi giriniz.` |
| 4.12 | `comboOdemeTipi` | seçimsiz | `Lütfen ödeme yöntemini seçiniz.` |
| 4.13 | `txtMüsteriAdi` | boş | `Müşteri adını giriniz.` |
| 4.14 | `txtTutar` | `abc` | `Geçerli bir tutar giriniz.` |
| 4.15 | `txtMusteriTelefon` | `abc` | `Geçerli bir müşteri telefon numarası giriniz.` |
| 4.16 | Mutlu yol | tür + işlem + ödeme + ad + `1000` + `5551112233` | `Gelir kaydı başarıyla eklendi.` |
| 4.17 | Yeni müşteri | yeni ad+telefon | `MusteriBilgileri` satırı oluşur |
| 4.18 | Mevcut müşteri | aynı ad+telefon | Yeni müşteri açılmaz, mevcut kullanılır |
| 4.19 | `txtMusteriAdres` + `txtMüsteriHakkinda` | dolu | `MusteriHakkinda` kaydı eklenir |
| 4.20 | Kapat | `kryptonButton1` | Form kapanır, liste tazelenir |
| 4.21 | Güncelle | satır düzenle → tutar `2000` | `Gelir kaydı başarıyla güncellendi.` |
| 4.22 | Güncellemede sahip korunur | Admin, çalışan kaydını düzenler | `UserId` değişmez (SQL ile doğrula) |
| 4.23 | Çift tıklama | Kaydet'e hızlı iki tık | Tek kayıt oluşur |

> 4.9 ve 4.23 bu turun regresyon testleridir.

### Doğrulama sorguları

```sql
-- 4.16 / 4.17
SELECT TOP 5 * FROM Gelirler ORDER BY GelirId DESC;
SELECT * FROM MusteriBilgileri WHERE MusteriAdi LIKE 'TEST-%';

-- 4.22 (UserId değişmemeli)
SELECT GelirId, UserId, Tutar FROM Gelirler WHERE GelirId = <test_id>;
```

---

## 5. Gider ekranı — `FormGilder`

| # | Adım | Girdi | Beklenen |
|---|---|---|---|
| 5.1 | Açılış | Ekran aç | Grid dolar |
| 5.2 | Özet kartları | Admin/Staff | Toplam / Nakit / Kart / Günlük |
| 5.3 | Sayfalama | `btnOncekiSayfa` / `btnSonrakiSayfa` | Çalışır |
| 5.4 | Kayıt | `gelirKaydet` (gider butonu) | `GiderKaydi` açılır |
| 5.5 | Düzenle | `colDuzenle` | Form dolu açılır |
| 5.6 | Sil | `colSil` → Evet | `Gider kaydı başarıyla silindi.`, log: `Gider silindi` |
| 5.7 | **Silme sonrası ekleme** | 5.6 sonrası Kayıt | Başarılı |

### Gider kayıt formu — `GiderKaydi`

| # | Alan | Girdi | Beklenen |
|---|---|---|---|
| 5.8 | `comboGiderTuru` | seçimsiz | `Lütfen gider türünü seçiniz.` |
| 5.9 | `comboOdemeTipi` | seçimsiz | `Lütfen ödeme yöntemini seçiniz.` |
| 5.10 | `txtGiderAciklama` | boş | `Gider açıklamasını giriniz.` |
| 5.11 | `txtTutar` | `abc` | `Geçerli bir tutar giriniz.` |
| 5.12 | Mutlu yol | kategori + ödeme + açıklama + `250` | `Gider kaydı başarıyla eklendi.` |
| 5.13 | Güncelle | satır düzenle → `300` | `Gider kaydı başarıyla güncellendi.` |
| 5.14 | **Güncellemede sahip korunur** | Admin, çalışan kaydını düzenler | `UserId` değişmez |

```sql
-- 5.14
SELECT GiderId, UserId, Miktar FROM Giderler WHERE GiderId = <test_id>;
```

---

## 6. Rapor ekranı — `FormRapor`

| # | Adım | Beklenen |
|---|---|---|
| 6.1 | Açılış | Gelir sekmesi, grid dolu, özet satırı `Toplam / Nakit / Kart` |
| 6.2 | `btnGelirRapor` / `btnGiderRapor` | Panel değişir, grid yeniden kurulur |
| 6.3 | `txtMusteri`, `txtPlaka`, `txtYapilanIslem` | Filtre uygulanır |
| 6.4 | `comboGelirTuru`, `comboOdemeTuru` | Filtre uygulanır, seçim temizlenebilir |
| 6.5 | `btnListele` | Filtreye göre liste |
| 6.6 | `btnFiltreTemizle` | Alanlar temizlenir, tam liste |
| 6.7 | `btnOncekiSayfa` / `btnSonrakiSayfa` | Sayfa değişir |
| 6.8 | Gelir → Gider geçişi (`txtGiderIcerik`, `comboGiderTuru`, `comboGiderOdemeYontemi`) | Gider filtreleri çalışır |
| 6.9 | `btnToPdf` | PDF `Downloads` altına yazılır, log: `PDF raporu oluşturuldu` |
| 6.10 | `btnExcel` | XLSX `Downloads` altına yazılır, log: `Excel raporu oluşturuldu` |
| 6.11 | Boş sonuçta dışa aktar | `Aktarılacak kayıt bulunamadı.` |
| 6.12 | Filtre + dışa aktar | PDF/Excel'de özet kartları filtreye uygun |

---

## 7. Kontrol paneli — `FormDashboard`

| # | Adım | Beklenen |
|---|---|---|
| 7.1 | Açılış | 4 özet kartı + 4 grafik yüklenir |
| 7.2 | `lblGunlukGelir`, `lblAylikOrtalamaGelir`, `lblHaftalikGelir`, `lblGunlukGider` | Sayısal değer, `₺` |
| 7.3 | Gelir / gider / net kâr / finans grafikleri | Veri varsa noktalar görünür, yoksa boş |
| 7.4 | Tooltip | Grafik üstünde gün + değer |
| 7.5 | **Gelir ekle sonrası dön** | Sayılar güncel değerleri gösterir |

---

## 8. Ayarlar — `FormAyarlar`

### 8.1 Kullanıcı yönetimi

| # | Alan | Girdi | Beklenen |
|---|---|---|---|
| 8.1.1 | `txtKullaniciAdi` | boş | Hata mesajı |
| 8.1.2 | `txtKullaniciSifre` | boş | `Şifre boş olamaz.` |
| 8.1.3 | `txtKullaniciSifre` | 3 karakter | `Şifre en az 4 karakter olmalıdır.` |
| 8.1.4 | `comboKullaniciRole` | seçimsiz | `Lütfen bir rol seçin.` |
| 8.1.5 | `btnKullaniciEkle` | `TEST-Kullanici` / `test1234` / Employe | `Kullanıcı eklendi.`, grid'de görünür |
| 8.1.6 | Aynı ad tekrar | aynı kullanıcı adı | `... adlı kullanıcı zaten kayıtlı.` |
| 8.1.7 | `DataGridViewKullaniciList` → `colDurumDegistir` | tıkla | Aktif ↔ Pasif |
| 8.1.8 | Pasif kullanıcı ile giriş | giriş ekranı | `Kullanıcı bulunamadı` |
| 8.1.9 | `colSil` | tıkla → Evet | `Kullanıcı silindi.` |
| 8.1.10 | **Kullanıcı ekle → çıkış → tekrar giriş** | Admin | Giriş başarılı, dispose hatası YOK |

### 8.2 Gelir türü

| # | Alan | Beklenen |
|---|---|---|
| 8.2.1 | `txtGelirTuruAdi` boş → `btnGelirTuruEkle` | `Gelir türü boş olamaz.` |
| 8.2.2 | `TEST-GelirTuru` ekle | `Gelir türü eklendi.` |
| 8.2.3 | Aynı ad tekrar | `... türü zaten kayıtlı.` |
| 8.2.4 | `DataGridViewGelirTuruList` → `colSil` | Silinir |
| 8.2.5 | Kullanılan türü sil | `... kullanıldığı için silinemez.` |

### 8.3 Gider kategorisi

| # | Alan | Beklenen |
|---|---|---|
| 8.3.1 | `txtGiderKategoriAdi` boş | `Kategori adı boş olamaz.` |
| 8.3.2 | `TEST-GiderKategori` ekle | `Gider kategorisi eklendi.` |
| 8.3.3 | `DataGridViewGiderKategriList` → `colDurumDegistir` | Aktif ↔ Pasif |
| 8.3.4 | `colSil` (kullanılmıyorsa) | Silinir |
| 8.3.5 | Kullanılan kategoriyi sil | `... pasifleştirin.` uyarısı |

### 8.4 Dil sekmesi — `FormDilYonetimi`

| # | Adım | Beklenen |
|---|---|---|
| 8.4.1 | Sekme aç | Dil listesi dolu |
| 8.4.2 | Ekle: `de-DE` / `Deutsch` | Listeye eklenir |
| 8.4.3 | Boş kod | `Dil kodu boş olamaz (örn. de-DE).` |
| 8.4.4 | Boş ad | `Dil adı boş olamaz.` |
| 8.4.5 | Durum değiştir | Aktif ↔ Pasif |
| 8.4.6 | Varsayılan yap | İşaret taşınır |
| 8.4.7 | Sil | Onay → dil ve çevirileri silinir |

### 8.5 Çeviri sekmesi — `FormCeviriYonetimi`

| # | Adım | Beklenen |
|---|---|---|
| 8.5.1 | Aç | Kaynak (Türkçe) + dil sütunları |
| 8.5.2 | Ara / filtre | Satır sayısı güncellenir |
| 8.5.3 | Kaydet | `Ceviri kaydedildi` |
| 8.5.4 | Boş anahtar | `Anahtar (Türkçe kaynak metin) boş olamaz.` |
| 8.5.5 | Aynı anahtar | `... anahtarı zaten kayıtlı.` |
| 8.5.6 | Anahtarı yeniden adlandır | Tüm dillerde güncellenir |
| 8.5.7 | Sil | Onay → tüm dil karşılıkları silinir |

---

## 9. Sistem Kontrol — `FormSistemKontrol`

| # | Adım | Beklenen |
|---|---|---|
| 9.1 | `btnKontrolleriBaslat` | 13 kontrol satırı, durum özeti |
| 9.2 | `btnRaporuYenile` | Yeniden çalışır |
| 9.3 | `btnYedekAl` | Başarılı: `.bak`/`.db` oluşur · Hata: servis hesabı + klasör mesajı |
| 9.4 | Yedek satırı | Son yedek, boyut, sonraki yedek |
| 9.5 | Satır seç | Detay paneli dolar |
| 9.6 | Hata satırı | Kırmızı renk, açıklayıcı mesaj |

---

## 10. Diğer ekranlar

| # | Ekran | Kontrol | Beklenen |
|---|---|---|---|
| 10.1 | Ana kabuk `AnaSayfa` | Menü butonları | Her buton ilgili formu açar |
| 10.2 | Ana kabuk | Aynı menüye 2 kez | Yeni pencere açılmaz, mevcut öne gelir |
| 10.3 | Ana kabuk | `btnHam` | Kenar çubuğu daralır/genişler |
| 10.4 | Ana kabuk | `comboDil` | Arayüz dili değişir, açık form yenilenir |
| 10.5 | Ana kabuk | Kaydedilmemiş formdayken dil değiştir | Onay istenir |
| 10.6 | Ana kabuk | Çıkış | Oturum temizlenir, giriş ekranı |
| 10.7 | `FormBilgisayarım` | Açılış | Sistem bilgileri listelenir |
| 10.8 | `FormIletisim` | Açılış | İletişim bilgileri görünür |
| 10.9 | Rol kısıtları | Employe girişi | Ayarlar / Sistem / Rapor / Dashboard menüde yok |
| 10.10 | Rol kısıtları | Employe, Rapor URL/ekranı | Yalnız kendi kayıtları |

---

## 11. Regresyon: dispose ve bağlantı yaşam döngüsü

Bu bölüm geçmeden sürüm onaylanmaz.

| # | Senaryo | Adımlar | Beklenen |
|---|---|---|---|
| 11.1 | Çıkış → giriş | Admin giriş → çıkış → Admin giriş | Başarılı |
| 11.2 | Kullanıcı ekle → çıkış → giriş | Ayarlar'da kullanıcı ekle → çıkış → giriş | Başarılı |
| 11.3 | Rol değişimi | Admin → çıkış → `TEST-Kullanici` (Employe) giriş | Başarılı, kısıtlı menü |
| 11.4 | Kayıt penceresi iptal sonrası | Kayıt aç → kapat → tekrar aç | Başarılı |
| 11.5 | Silme sonrası ekleme | Gelir sil → hemen ekle | Başarılı |
| 11.6 | Güncelleme sonrası liste | Düzenle → Güncelle → liste | Güncel değer |
| 11.7 | Sekme gezintisi | 5 ekran arasında ileri/geri | Bağlantı hatası yok |
| 11.8 | Dil değişimi sonrası işlem | Dil değiştir → kayıt ekle | Başarılı |
| 11.9 | Uygulama yeniden açılış | Kapat → aç → giriş → ekle | Başarılı |
| 11.10 | Log kontrolü | Test sonrası log | `disposed context` / `Bağlantı kapalı` satırı YOK |

---

## 12. Veri temizliği

```sql
-- Test kayıtları (önce bunlar)
DELETE FROM Gelirler        WHERE YapilanIslem LIKE 'TEST-%';
DELETE FROM Giderler        WHERE GiderAciklama LIKE 'TEST-%';
DELETE FROM MusteriBilgileri WHERE MusteriAdi LIKE 'TEST-%';
DELETE FROM GelirTurleri    WHERE GelirTuruName LIKE 'TEST-%';
DELETE FROM GiderKategorileri WHERE GiderTuru LIKE 'TEST-%';

-- En son kullanıcı (rol atamasıyla birlikte)
DELETE FROM UserRoles WHERE UserId IN (SELECT UserId FROM Users WHERE UserName LIKE 'TEST-%');
DELETE FROM Users     WHERE UserName LIKE 'TEST-%';
```

SQLite kullanıyorsan: `%LOCALAPPDATA%\IsTakip\IsTakip.db` dosyasını yedekleyip silebilirsin (sıfırdan kurulum).

---

## 13. Çıkış kriterleri

- Bölüm 11'in **10/10** maddesi geçti.
- Log'da `[ERR]` satırı yok (bilerek üretilen doğrulama hataları hariç).
- CRUD matrisi tamamlandı:

| Varlık | Ekle | Listele | Güncelle | Sil | Kısıt |
|---|---|---|---|---|---|
| Gelir | ✓ | ✓ | ✓ | ✓ | Employe silemez/güncelleyemez |
| Gider | ✓ | ✓ | ✓ | ✓ | Employe silemez/güncelleyemez |
| Kullanıcı | ✓ | ✓ | durum | ✓ | Admin/Administrator listede yok |
| Gelir türü | ✓ | ✓ | — | ✓ | Kullanımdaysa silinemez |
| Gider kategorisi | ✓ | ✓ | durum | ✓ | Kullanımdaysa silinemez |
| Dil | ✓ | ✓ | ✓ | ✓ | Varsayılan dil korunur |
| Çeviri | ✓ | ✓ | ✓ | ✓ | Anahtar benzersiz |

---

## 14. Hata günlüğü şablonu

| # | Adım | Beklenen | Sonuç | Log satırı |
|---|---|---|---|---|
| | | | ☐ Geçti ☐ Kaldı | |
