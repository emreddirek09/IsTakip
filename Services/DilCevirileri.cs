namespace IsTakip.Services;
 
public static class DilCevirileri
{ 
    public static readonly IReadOnlyDictionary<string, string> Ingilizce =
        new Dictionary<string, string>(StringComparer.Ordinal)
        {
            // ---- Menü (simge korunur) ----
            ["⌂ Ana Sayfa"] = "⌂ Home",
            ["₺ Gelir"] = "₺ Income",
            ["− Gider"] = "− Expense",
            ["▥ Rapor"] = "▥ Reports",
            ["💻 Bilgisayarım"] = "💻 My Computer",
            ["☎ İletişim"] = "☎ Contact",
            ["⚙ Ayarlar"] = "⚙ Settings",
            ["🛠 Sistem Kontrol"] = "🛠 System Check",
            ["↪ Çıkış"] = "↪ Exit",

            // ---- Sayfa başlıkları ----
            ["Ana Sayfa"] = "Home",
            ["Genel durum ve günlük özet"] = "Overview and daily summary",
            ["Gelir"] = "Income",
            ["Gelir işlemleri ve satış kayıtları"] = "Income transactions and sales records",
            ["Gider"] = "Expense",
            ["Gider ve masraf işlemleri"] = "Expense and cost transactions",
            ["Raporlar"] = "Reports",
            ["Satış ve ödeme performansı"] = "Sales and payment performance",
            ["Bilgisayarım"] = "My Computer",
            ["Bilgisayar bilgileri ve ayarlar"] = "Computer information and settings",
            ["Ayarlar"] = "Settings",
            ["Sistem ayarları ve yapılandırmalar"] = "System settings and configuration",
            ["İletişim"] = "Contact",
            ["İletişim ve destek bilgileri"] = "Contact and support information",
            ["Hoş geldiniz"] = "Welcome",

            // ---- Giriş ekranı ----
            ["Kullanıcı Adı"] = "Username",
            ["Yardım için yöneticinize başvurun"] = "Contact your administrator for help",
            ["Çıkış"] = "Exit",
            ["Giriş yap"] = "Sign in",
            ["Şifre hatalı. Kalan deneme: 3"] = "Incorrect password. Remaining attempts: 3",
            ["SİL"] = "DEL",
            ["TEMİZLE"] = "CLEAR",
            ["4 haneli"] = "4 digits",
            ["Şifre"] = "Password",
            ["Terminali kullanmak için kullanıcı ve PIN girin."] =
                "Enter your username and PIN to use the terminal.",
            ["Oturum aç"] = "Sign in",
            ["Bağlı"] = "Connected",
            ["✓   Günlük ciro ve gider takibi panelde"] =
                "✓   Daily revenue and expense tracking on the dashboard",
            ["✓   PIN ile hızlı ve güvenli oturum açma"] =
                "✓   Fast and secure sign-in with a PIN",
            ["✓   Tüm kayıtlar tek veritabanında, anlık raporlarla"] =
                "✓   All records in one database with instant reports",
            ["İŞ TAKİP TERMİNALİ"] = "WORK TRACKING TERMINAL",

            // ---- Ayarlar ----
            ["Ekle"] = "Add",
            ["Kullanıcı Role"] = "User Role",
            ["Gelir Türü"] = "Income Type",
            ["Gelir Türleri"] = "Income Types",
            ["Kategori Adı"] = "Category Name",
            ["Kullanıcı Ayarları"] = "User Settings",
            ["Gider Kategori"] = "Expense Category",

            // ---- Ana sayfa kartları ----
            ["Günlük Gider"] = "Daily Expense",
            ["Haftalık Gelir İşlem Adedi"] = "Weekly Income Transactions",
            ["Aylık Gelir İşlem Sayısı"] = "Monthly Income Transactions",
            ["Bugünkü Toplam Gelir"] = "Today's Total Income",
            ["Haftalık Gelir İşlemleri"] = "Weekly Income Transactions",
            ["Haftalık Gider İşlemleri"] = "Weekly Expense Transactions",
            ["Günlük Toplam Kar"] = "Daily Total Profit",
            ["Haftalık Finans Özeti"] = "Weekly Financial Summary",

            // ---- Gelir / Gider listeleri ----
            ["Sonraki"] = "Next",
            ["Önceki"] = "Previous",
            ["İşlem Kaydı"] = "New Record",
            ["Kart Gelir"] = "Card Income",
            ["Nakit Gelir"] = "Cash Income",
            ["Toplam Gelir"] = "Total Income",
            ["Toplam Gider"] = "Total Expense",
            ["Gider Kaydı"] = "New Expense",
            ["Nakit Giderleri"] = "Cash Expenses",
            ["Kart Gider"] = "Card Expense",

            // ---- Rapor ----
            ["Gelir Raporları"] = "Income Reports",
            ["Gider Raporları"] = "Expense Reports",
            ["Temizle"] = "Clear",
            ["Listele"] = "List",
            ["İçerik"] = "Content",
            ["Ödeme Yöntemi"] = "Payment Method",
            ["Gider Türü"] = "Expense Type",
            ["Plaka"] = "Plate",
            ["Yapılan İşlem"] = "Transaction",
            ["Müşteri İsmi"] = "Customer Name",
            ["Tarih"] = "Date",
            ["Müşteri Adı"] = "Customer Name",

            // ---- Sistem Kontrol ----
            ["Sistem Kontrol Merkezi"] = "System Control Center",
            ["Veritabanı, servis ve uygulama sağlığı — canlı kontrol"] =
                "Database, service and application health — live check",
            ["Son kontrol: —"] = "Last check: —",
            ["▶  Kontrolleri Başlat"] = "▶  Run Checks",
            ["⟳  Raporu Yenile"] = "⟳  Refresh Report",
            ["Kontroller bekleniyor..."] = "Waiting for checks...",
            ["Kontrol Detayı"] = "Check Details",
            ["Hata ayıklamak için satırı seçin; ayrıntı burada görünür."] =
                "Select a row to see details here.",

            // ---- Kayıt formları ----
            ["Gelir işleminizin bilgilerini giriniz"] = "Enter your income transaction details",
            ["Yeni Gelir Kaydı"] = "New Income Record",
            ["Müşteri Adres"] = "Customer Address",
            ["Güncelle"] = "Update",
            ["Müşteri Telefon"] = "Customer Phone",
            ["Kaydet"] = "Save",
            ["Müşteri Hakkında"] = "About Customer",
            ["Tutar"] = "Amount",
            ["İptal"] = "Cancel",
            ["Gider işleminizin bilgilerini giriniz"] = "Enter your expense transaction details",
            ["Yeni Gider Kaydı"] = "New Expense Record",
            ["Açıklama"] = "Description",

            // ---- Tablo düğmeleri ve sayfalama ----
            // "Sil" anahtarı giriş ekranındaki "SİL" ile Turkish collation'da aynı
            // kabul edildiğinden ayrı tutulmaz; tablo düğmeleri "Kaldır" kullanır.
            ["Düzenle"] = "Edit",
            ["İşlem"] = "Action",
            ["Sayfa"] = "Page",
            ["Toplam"] = "Total",
            ["kayıt"] = "records",
            ["Kullanıcı"] = "User",
            ["Durum"] = "Status",
            ["Durum Değiştir"] = "Toggle Status",

            // ---- Çalışma zamanında üretilen mesajlar ----
            ["Lütfen kullanıcı adını seçiniz."] = "Please select a username.",
            ["Lütfen Şifre giriniz."] = "Please enter a password.",
            ["Kullanıcı bulunamadı. Yönetici ile iletişime geçiniz."] =
                "User not found. Please contact your administrator.",
            ["Lisans süresi dolmuş. Lütfen sistem yöneticinize başvurun."] =
                "License expired. Please contact your system administrator.",
            ["Lisans bilgisi bulunamadı. Lütfen sistem yöneticinize başvurun."] =
                "License not found. Please contact your system administrator.",
            ["Çok fazla hatalı deneme. Terminal kilitlendi."] =
                "Too many failed attempts. Terminal locked.",
            ["Kullanıcı adı veya Şifre yanlış."] = "Incorrect username or password.",
            ["Kalan deneme"] = "Remaining attempts",
            ["Aktif"] = "Active",
            ["Pasif"] = "Inactive",
            ["Evet"] = "Yes",
            ["Hayır"] = "No",
            ["Bilgi"] = "Information",
            ["Hata"] = "Error",
            ["Tamam"] = "OK",
            ["Ekle"] = "Add",
            ["Gelir Türleri"] = "Income Types",
            ["Gider Kategorileri"] = "Expense Categories",
            ["Kullanıcılar"] = "Users",

            // ---- Giriş ekranı tanıtım metinleri ----
            ["İşinizi tek ekrandan"] = "Manage your business",
            ["yönetin."] = "from one screen.",
            ["Gelir, gider, müşteri ve raporlar. Terminale giriş\r\nyaparak kaldığınız yerden devam edin."] =
                "Income, expenses, customers and reports. Sign in to the terminal\r\nand continue where you left off.",
            ["Oturum Açma"] = "Sign In",
            ["FormRapor"] = "Report",
            ["Nakit"] = "Cash",
            ["Kart"] = "Card",
            ["Toplam hesaplanamadı."] = "Total could not be calculated.",

            // ---- Ayarlar sekmeleri ----
            ["Kullanıcı ve Kategoriler"] = "Users and Categories",
            ["Dil Yönetimi"] = "Language Management",
            ["Çeviri Yönetimi"] = "Translation Management",
            ["Kod"] = "Code",
            ["Ad"] = "Name",
            ["Varsayılan"] = "Default",
            ["Varsayılan Yap"] = "Set Default",
            ["Aktif / Pasif"] = "Active / Inactive",
            ["Yenile"] = "Refresh",
            ["Vazgeç"] = "Cancel",
            ["Yalnızca eksikler"] = "Only missing",
            ["Türkçe Kaynak"] = "Turkish Source",
            ["Türkçe Kaynak (Anahtar)"] = "Turkish Source (Key)",
            ["Son Güncelleme"] = "Last Updated",
            ["Çeviri Detayı"] = "Translation Details",
            ["Yeni Çeviri"] = "New Translation",
            ["Çeviri"] = "Translation",
            ["Ekle"] = "Add",
            ["Kaydet"] = "Save",
            ["İptal"] = "Cancel",
            // "SİL" (giriş tuş takımı) ile Turkish collation'da çakışmaması için
            // yönetim ekranlarındaki silme düğmeleri "Kaldır" anahtarını kullanır.
            ["Kaldır"] = "Remove",

            // ---- Yönetim ekranı açıklamaları ----
            ["Dil ekleyin, kodlarını ve adlarını yönetin"] =
                "Add languages, manage their codes and names",
            ["Tüm arayüz metinlerinin dil karşılıklarını düzenleyin"] =
                "Edit language equivalents of all interface texts",

            // ---- Gelir / Gider kayıt formu doğrulama ve sonuç mesajları ----
            ["Lütfen gelir türünü seçiniz."] = "Please select an income type.",
            ["Lütfen gider türünü seçiniz."] = "Please select an expense type.",
            ["Lütfen ödeme yöntemini seçiniz."] = "Please select a payment method.",
            ["Yapılan işlemi giriniz."] = "Please enter the transaction.",
            ["Müşteri adını giriniz."] = "Please enter the customer name.",
            ["Gider açıklamasını giriniz."] = "Please enter the expense description.",
            ["Geçerli bir tutar giriniz."] = "Please enter a valid amount.",
            ["Geçerli bir müşteri telefon numarası giriniz."] =
                "Please enter a valid customer phone number.",
            ["Gelir kaydı başarıyla eklendi."] = "Income record added successfully.",
            ["Gelir kaydı başarıyla güncellendi."] = "Income record updated successfully.",
            ["Gelir kaydı eklenemedi."] = "Income record could not be added.",
            ["Gelir kaydı güncellenemedi."] = "Income record could not be updated.",
            ["Gelir kaydı eklenirken hata oluştu:"] = "An error occurred while adding the income record:",
            ["Gider kaydı başarıyla eklendi."] = "Expense record added successfully.",
            ["Gider kaydı başarıyla güncellendi."] = "Expense record updated successfully.",
            ["Gider kaydı eklenemedi."] = "Expense record could not be added.",
            ["Gider kaydı güncellenemedi."] = "Expense record could not be updated.",
            ["Gider kaydı sırasında hata oluştu:"] = "An error occurred while saving the expense record:",

            // ---- Ödeme yöntemi yer tutucu (veritabanında Türkçe tutulur) ----
            ["Seçiniz"] = "Select...",

            // =====================================================
            // DİYALOG BAŞLIKLARI (SupportService)
            // =====================================================
            ["Bilgi"] = "Information",
            ["Hata"] = "Error",
            ["Silme Onayı"] = "Delete Confirmation",
            ["Kayıt Silme"] = "Delete Record",
            ["Kaydetme Onayı"] = "Save Confirmation",
            ["Uyarı"] = "Warning",
            ["Onay"] = "Confirmation",
            ["Tamam"] = "OK",
            ["Evet"] = "Yes",
            ["Hayır"] = "No",
            ["Aktif"] = "Active",
            ["Pasif"] = "Inactive",
            ["Başarılı"] = "Successful",
            ["Kritik"] = "Critical",

            // =====================================================
            // LİSANS
            // =====================================================
            ["Lisans bulunamadı."] = "License not found.",
            ["Lisans aktif değil."] = "License is not active.",
            ["Lisans geçerli."] = "License is valid.",
            ["Lisans süresi dolmuş."] = "License has expired.",
            ["Lisans süresi dolmuş. Lütfen lisansınızı yenileyin."] =
                "License has expired. Please renew your license.",
            ["Lisans 365 gün olarak başarıyla güncellendi."] =
                "License updated successfully for 365 days.",
            ["Lisans başarıyla eklendi."] = "License added successfully.",
            ["Lisans kalan süre {0} mevcut."] = "License time remaining: {0}.",
            ["Lisansınız bulunamadı. Lütfen lisansınızı kontrol ediniz."] =
                "Your license was not found. Please check your license.",
            ["Lisans geçerli değil. Gelir silme işlemi gerçekleştirilemez."] =
                "License is not valid. Income cannot be deleted.",
            ["Lisans geçerli değil. Gelir ekleme işlemi gerçekleştirilemez."] =
                "License is not valid. Income cannot be added.",
            ["Lisans geçerli değil. Gelir güncelleme işlemi gerçekleştirilemez."] =
                "License is not valid. Income cannot be updated.",
            ["Lisans geçerli değil. Gider ekleme işlemi gerçekleştirilemez."] =
                "License is not valid. Expense cannot be added.",
            ["Lisans geçerli değil. Gider silme işlemi gerçekleştirilemez."] =
                "License is not valid. Expense cannot be deleted.",
            ["Lisans geçerli değil. Gider güncelleme işlemi gerçekleştirilemez."] =
                "License is not valid. Expense cannot be updated.",

            // =====================================================
            // KULLANICI
            // =====================================================
            ["Kullanıcı adı boş olamaz."] = "Username cannot be empty.",
            ["Şifre boş olamaz."] = "Password cannot be empty.",
            ["Lütfen bir rol seçin."] = "Please select a role.",
            ["Seçilen rol bulunamadı."] = "Selected role was not found.",
            ["Kullanıcı eklendi."] = "User added.",
            ["Kullanıcı bulunamadı."] = "User not found.",
            ["Kullanıcı silindi."] = "User deleted.",
            ["Kullanıcı aktifleştirildi."] = "User activated.",
            ["Kullanıcı pasifleştirildi."] = "User deactivated.",
            ["'{0}' adlı kullanıcı zaten kayıtlı."] = "A user named '{0}' already exists.",
            ["Şifre en az {0} karakter olmalıdır."] = "Password must be at least {0} characters.",
            ["Kullanıcı eklenirken hata oluştu."] = "An error occurred while adding the user.",
            ["Kullanıcılar yüklenirken hata oluştu."] = "An error occurred while loading users.",
            ["Roller yüklenirken hata oluştu."] = "An error occurred while loading roles.",
            ["Kayıtlı rol bulunamadı. Kullanıcı ekleyebilmek için önce rol tanımlanmalıdır."] =
                "No role found. A role must be defined before adding users.",
            ["Açık oturumdaki hesabınız üzerinde bu işlemi yapamazsınız."] =
                "You cannot perform this action on your own signed-in account.",
            ["'{0}' kullanıcısı silinsin mi?"] = "Delete user '{0}'?",
            ["Rolsüz kullanıcı: {0}"] = "Users without role: {0}",
            ["Kullanılmayan rol: {0}"] = "Unused roles: {0}",

            // =====================================================
            // KATEGORİ / GELİR TÜRÜ
            // =====================================================
            ["Gelir türü boş olamaz."] = "Income type cannot be empty.",
            ["Gelir türü eklendi."] = "Income type added.",
            ["Gelir türü bulunamadı."] = "Income type not found.",
            ["Gelir türü silindi."] = "Income type deleted.",
            ["Kategori adı boş olamaz."] = "Category name cannot be empty.",
            ["Gider kategorisi eklendi."] = "Expense category added.",
            ["Gider kategorisi silindi."] = "Expense category deleted.",
            ["Kategori bulunamadı."] = "Category not found.",
            ["Kategori aktifleştirildi."] = "Category activated.",
            ["Kategori pasifleştirildi."] = "Category deactivated.",
            ["'{0}' türü zaten kayıtlı."] = "Type '{0}' already exists.",
            ["'{0}' kategorisi zaten kayıtlı."] = "Category '{0}' already exists.",
            ["Bu kategori gider kayıtlarında kullanıldığı için silinemez. Bunun yerine pasifleştirin."] =
                "This category is used in expense records and cannot be deleted. Deactivate it instead.",
            ["Gelir türleri yüklenirken hata oluştu."] =
                "An error occurred while loading income types.",
            ["Gider kategorileri yüklenirken hata oluştu."] =
                "An error occurred while loading expense categories.",
            ["'{0}' gelir türü silinsin mi?"] = "Delete income type '{0}'?",
            ["'{0}' gider kategorisi silinsin mi?"] = "Delete expense category '{0}'?",

            // =====================================================
            // GELİR / GİDER SERVİS
            // =====================================================
            ["Müşteri bulunamadı"] = "Customer not found",
            ["Müşteri telefonu bulunamadı"] = "Customer phone not found",
            ["Gelir türü bulunamadı"] = "Income type not found",
            ["Kategori bulunamadı"] = "Category not found",
            ["Güncellenecek müşteri kaydı bulunamadı."] = "Customer record to update was not found.",
            ["Güncellenecek gelir kaydı bulunamadı."] = "Income record to update was not found.",
            ["Gelir silme işlemi gerçekleştiremez."] = "You cannot delete income records.",
            ["Gelir güncelleme işlemi gerçekleştiremez."] = "You cannot update income records.",
            ["Gider silme işlemi gerçekleştiremez."] = "You cannot delete expense records.",
            ["Gider güncelleme işlemi gerçekleştiremez."] = "You cannot update expense records.",
            ["Kayıt silindi."] = "Record deleted.",
            ["Gider kategorileri yüklenirken hata oluştu."] = "An error occurred while loading expense categories.",
            ["Kayıt bulunamadı."] = "Record not found.",
            ["Gider kaydı başarıyla silindi."] = "Expense record deleted successfully.",
            ["Gider kaydı silinirken bir hata oluştu."] =
                "An error occurred while deleting the expense record.",
            ["Gider kaydı düzenlenirken bir hata oluştu."] =
                "An error occurred while editing the expense record.",
            ["Gider kaydı işlemi sırasında bir hata oluştu."] =
                "An error occurred during the expense record operation.",
            ["Kayıt işlemi sırasında bir hata oluştu."] =
                "An error occurred during the record operation.",
            ["Bu gelir kaydını silmek istediğinize emin misiniz?"] =
                "Are you sure you want to delete this income record?",
            ["Bu gider kaydını silmek istediğinize emin misiniz?"] =
                "Are you sure you want to delete this expense record?",

            // =====================================================
            // RAPOR
            // =====================================================
            ["Filtre verileri yüklenirken hata oluştu."] =
                "An error occurred while loading filter data.",
            ["Gelir listesi alınırken hata oluştu."] =
                "An error occurred while retrieving the income list.",
            ["Gider listesi alınırken hata oluştu."] =
                "An error occurred while retrieving the expense list.",
            ["Aktarılacak kayıt bulunamadı."] = "No records to export.",
            ["Rapor oluşturuluyor..."] = "Generating report...",
            ["Rapor oluşturuldu:"] = "Report created:",
            ["PDF raporu oluşturuldu:"] = "PDF report created:",
            ["Excel raporu oluşturuldu:"] = "Excel report created:",
            ["PDF raporu oluşturulamadı."] = "PDF report could not be created.",
            ["Excel raporu oluşturulamadı."] = "Excel report could not be created.",
            ["Toplam hesaplanamadı."] = "Total could not be calculated.",
            ["Toplam: —     Nakit: —     Kart: —"] = "Total: —     Cash: —     Card: —",

            // =====================================================
            // ANA SAYFA / DIŞA AKTARMA
            // =====================================================
            ["Uygulama başlatılırken bir hata oluştu."] =
                "An error occurred while starting the application.",
            ["Dil değiştirilemedi."] = "Language could not be changed.",
            ["Bu ekranda kaydedilmemiş bilgiler var.\nDil değiştirilirse ekran yeniden yüklenecek ve girilen bilgiler silinecek.\n\nDevam etmek istiyor musunuz?"] =
                "There is unsaved information on this screen.\nChanging the language will reload the screen and discard what you entered.\n\nDo you want to continue?",
            ["Kaydedilmemiş Veri"] = "Unsaved Data",
            ["Veritabanı, servisler ve uygulama sağlığı"] =
                "Database, services and application health",
            ["Uygulama beklenmeyen bir hatayla sonlandı."] =
                "The application terminated unexpectedly.",
            ["Veritabanı hazırlanamadı. Uygulama başlatılamıyor."] =
                "Database could not be prepared. The application cannot start.",
            ["Başlatma Hatası"] = "Startup Error",
            ["Beklenmeyen Hata"] = "Unexpected Error",

            // =====================================================
            // ORTAK HATA / DOĞRULAMA
            // =====================================================
            ["İşlem sırasında hata oluştu."] = "An error occurred during the operation.",
            ["Giriş sırasında beklenmeyen bir hata oluştu."] =
                "An unexpected error occurred during sign-in.",
            ["Grafikler hazırlanıyor..."] = "Preparing charts...",
            ["Grafikler yüklenirken hata oluştu."] =
                "An error occurred while loading charts.",
            ["Veriler yükleniyor, lütfen bekleyin..."] = "Loading data, please wait...",

            // =====================================================
            // SİSTEM KONTROL
            // =====================================================
            ["Kontrol"] = "Check",
            ["Kategori"] = "Category",
            ["Durum"] = "Status",
            ["Bilgi"] = "Info",
            ["Ayrıntısını görmek için listeden bir kontrol seçin."] =
                "Select a check from the list to see its details.",
            ["Kontroller çalışıyor..."] = "Running checks...",
            ["KONTROL EDİLİYOR"] = "CHECKING",
            ["Kontroller çalıştırılamadı."] = "Checks could not be run.",
            ["KRİTİK"] = "CRITICAL",
            ["DİKKAT"] = "ATTENTION",
            ["SAĞLIKLI"] = "HEALTHY",
            ["Özellik"] = "Property",
            ["Değer"] = "Value",
            ["İşlem sırasında hata oluştu."] = "An error occurred during the operation.",
            ["Başarılı {0}   ·   Uyarı {1}   ·   Hata {2}"] =
                "Successful {0}   ·   Warning {1}   ·   Error {2}",

            // ---- Sistem Kontrol kontrolleri ----
            ["Sağlayıcı Yapılandırması"] = "Provider Configuration",
            ["Veritabanı Bağlantısı"] = "Database Connection",
            ["SQLite Dosyası"] = "SQLite File",
            ["Tablolar"] = "Tables",
            ["Migration Durumu"] = "Migration Status",
            ["Varsayılan Kayıtlar"] = "Default Records",
            ["Gelir Servisi"] = "Income Service",
            ["Gider Servisi"] = "Expense Service",
            ["Kullanıcı / Rol İlişkileri"] = "User / Role Relations",
            ["Lisans Durumu"] = "License Status",
            ["Uygulama / Derleme"] = "Application / Build",
            ["Son Hata Kayıtları"] = "Recent Error Logs",
            ["Günlükler"] = "Logs",
            ["Kontrol çalıştırılamadı."] = "Check could not be run.",
            ["Aktif sağlayıcı: {0}"] = "Active provider: {0}",
            ["Veritabanına bağlanılamadı."] = "Could not connect to the database.",
            ["Bağlantı kuruldu ({0} ms)"] = "Connection established ({0} ms)",
            ["SQLite kullanılmıyor."] = "SQLite is not in use.",
            ["Veritabanı dosyası bulunamadı."] = "Database file not found.",
            ["Dosya okuma/yazma erişimi doğrulandı."] = "File read/write access verified.",
            ["Dosya erişimi başarısız: {0}"] = "File access failed: {0}",
            ["Dosya erişilebilir ({0} KB)"] = "File accessible ({0} KB)",
            ["Dosya erişilebilir ancak dikkat edilmesi gereken durum var."] =
                "File accessible but there is a condition to note.",
            ["Tüm tablolar mevcut ({0})"] = "All tables present ({0})",
            ["Migration tanımı yok; şema EnsureCreated ile oluşturuluyor."] =
                "No migration defined; schema is created with EnsureCreated.",
            ["Tüm migration'lar uygulanmış."] = "All migrations applied.",
            ["Ödeme tipi tanımlı değil."] = "No payment type defined.",
            ["Kullanıcı yok."] = "No users.",
            ["Gelir türü tanımlı değil."] = "No income type defined.",
            ["Gider kategorisi tanımlı değil."] = "No expense category defined.",
            ["Roller ve temel tanımlar tam."] = "Roles and base definitions are complete.",
            ["Çalışıyor · {0} kayıt"] = "Running · {0} records",
            ["{0} kullanıcının rolü yok."] = "{0} user(s) have no role.",
            ["{0} rol hiçbir kullanıcıya atanmamış."] = "{0} role(s) are not assigned to any user.",
            ["{0} kullanıcı, {1} rol tutarlı."] = "{0} users, {1} roles consistent.",
            ["Lisans kaydı bulunamadı."] = "License record not found.",
            ["Lisanslar tablosu boş."] = "Licenses table is empty.",
            ["Lisansın bitmesine {0} gün kaldı."] = "{0} days left until the license expires.",
            ["Lisans geçerli ({0} gün)."] = "License valid ({0} days).",
            ["Henüz günlük dosyası oluşmamış."] = "No log file created yet.",
            ["Son kayıtlarda {0} hata satırı var."] = "There are {0} error lines in recent logs.",
            ["Son kayıtlarda hata yok."] = "No errors in recent logs.",
            ["Assembly dosyası diskte bulunamadı (tek dosya yayını olabilir)."] =
                "Assembly file not found on disk (may be a single-file publish).",
            ["Veri klasörüne yazılamıyor: {0}"] = "Cannot write to the data folder: {0}",
            ["Sürüm {0} · {1}"] = "Version {0} · {1}",

            // =====================================================
            // BİLGİSAYARIM
            // =====================================================
            ["Bilgisayar Adı"] = "Computer Name",
            ["Kullanıcı Adı"] = "User Name",
            ["İşlem Sistemi"] = "Operating System",
            ["Windows Sürümü"] = "Windows Version",
            ["Sistem Türü"] = "System Type",
            ["Son Açılış"] = "Last Boot",
            ["İşlemci"] = "Processor",
            ["Fiziksel Çekirdek"] = "Physical Cores",
            ["Mantıksal İşlemci"] = "Logical Processors",
            ["CPU Kullanımı"] = "CPU Usage",
            ["Maksimum CPU Hızı"] = "Max CPU Speed",
            ["Kullanılan RAM"] = "Used RAM",
            ["Boş RAM"] = "Free RAM",
            ["RAM Kullanımı"] = "RAM Usage",
            ["Üretici"] = "Manufacturer",
            ["Ekran Kartı"] = "Graphics Card",
            ["Ekran Kartı Sürücüsü"] = "Graphics Driver",

            // =====================================================
            // ÇEVİRİ YÖNETİMİ EKRANI
            // =====================================================
            ["Ara: anahtar veya çeviri"] = "Search: key or translation",
            ["{0} kayıt"] = "{0} records",
            ["Anahtar (Türkçe kaynak metin) boş olamaz."] =
                "Key (Turkish source text) cannot be empty.",
            ["'{0}' anahtarı zaten kayıtlı. Düzenlemek için listeden seçin."] =
                "Key '{0}' is already registered. Select it from the list to edit.",
            ["Silmek için listeden bir çeviri seçin."] =
                "Select a translation from the list to delete.",
            ["'{0}' anahtarı ve tüm dil karşılıkları silinsin mi?"] =
                "Delete key '{0}' and all its language equivalents?",
            ["Silmek için listeden bir dil seçin."] =
                "Select a language from the list to delete.",
            ["İşlem için listeden bir dil seçin."] =
                "Select a language from the list to proceed.",
            ["'{0}' ({1}) dili ve tüm çevirileri silinsin mi?"] =
                "Delete language '{0}' ({1}) and all its translations?",
            ["Dil kodu boş olamaz (örn. de-DE)."] = "Language code cannot be empty (e.g. de-DE).",
            ["Dil adı boş olamaz."] = "Language name cannot be empty.",

            // =====================================================
            // DİL SERVİSİ (yönetim)
            // =====================================================
            ["Dil kodu 1-10 karakter olmalı (örn. fr-FR)."] =
                "Language code must be 1-10 characters (e.g. fr-FR).",
            ["Dil kodu bölge içermeli (örn. fr-FR, ja-JP)."] =
                "Language code must include a region (e.g. fr-FR, ja-JP).",
            ["Dil kodu 1-10 karakter olmalı ve bölge içermeli (örn. de-DE)."] =
                "Language code must be 1-10 characters and include a region (e.g. de-DE).",
            ["'{0}' dil kodu zaten tanımlı."] = "Language code '{0}' is already defined.",
            ["'{0}' dil kodu zaten kullanılıyor."] = "Language code '{0}' is already in use.",
            ["Güncellenecek dil bulunamadı."] = "Language to update was not found.",
            ["Dil kaydı bulunamadı."] = "Language record not found.",
            ["Dil güncellendi."] = "Language updated.",
            ["Silinecek dil bulunamadı."] = "Language to delete was not found.",
            ["Varsayılan dil silinemez. Önce başka bir dili varsayılan yapın."] =
                "The default language cannot be deleted. Set another language as default first.",
            ["Kullanımdaki dil silinemez. Önce başka bir dile geçin."] =
                "The language in use cannot be deleted. Switch to another language first.",
            ["Son aktif dil silinemez."] = "The last active language cannot be deleted.",
            ["'{0}' dili ve çevirileri silindi."] = "Language '{0}' and its translations deleted.",
            ["Dil bulunamadı."] = "Language not found.",
            ["Pasif bir dil varsayılan yapılamaz. Önce aktifleştirin."] =
                "An inactive language cannot be the default. Activate it first.",
            ["'{0}' varsayılan dil yapıldı."] = "'{0}' set as the default language.",
            ["Varsayılan dil pasifleştirilemez."] = "The default language cannot be deactivated.",
            ["Kullanımdaki dil pasifleştirilemez. Önce başka bir dile geçin."] =
                "The language in use cannot be deactivated. Switch to another language first.",
            ["Dil aktifleştirildi."] = "Language activated.",
            ["Dil pasifleştirildi."] = "Language deactivated.",
            ["Anahtar metin boş olamaz."] = "Key text cannot be empty.",
            ["Kaydedilecek çeviri yok."] = "No translation to save.",
            ["Çeviri kaydedildi."] = "Translation saved.",
            ["Yeni anahtar metin boş olamaz."] = "New key text cannot be empty.",
            ["Anahtar değişmedi."] = "Key unchanged.",
            ["Güncellenecek anahtar bulunamadı."] = "Key to update was not found.",
            ["'{0}' anahtarı zaten kullanılıyor."] = "Key '{0}' is already in use.",
            ["Anahtar güncellendi."] = "Key updated.",
            ["Silinecek anahtar bulunamadı."] = "Key to delete was not found.",
            ["Çeviri kayıtları silindi."] = "Translation records deleted.",
            ["Silinecek çeviri bulunamadı."] = "Translation to delete was not found.",
            ["Çeviri kaydedilemedi."] = "Translation could not be saved.",
            ["Anahtar güncellenemedi."] = "Key could not be updated.",
            ["Çeviri silinemedi."] = "Translation could not be deleted.",
            ["Dil eklenemedi."] = "Language could not be added.",
            ["Dil güncellenemedi."] = "Language could not be updated.",
            ["Dil silinemedi."] = "Language could not be deleted.",
            ["Varsayılan dil değiştirilemedi."] = "Default language could not be changed.",
            ["Dil durumu değiştirilemedi."] = "Language status could not be changed.",

            // =====================================================
            // DASHBOARD GRAFİK METİNLERİ
            // =====================================================
            ["Günlük Gelir Kalemi"] = "Daily Income Item",
            ["Gider Çizgileri"] = "Expense Lines",
            ["Günlük Gider Kalemi"] = "Daily Expense Item",
            ["Haftalık Net Kâr"] = "Weekly Net Profit",
            ["{0}\nGelir İşlemi: {1}"] = "{0}\nIncome Transactions: {1}",
            ["{0}\nGider İşlemi: {1}"] = "{0}\nExpense Transactions: {1}",
            ["{0}\nİşlem: {1}"] = "{0}\nTransactions: {1}",
            ["{0}\nNet Kâr: {1}"] = "{0}\nNet Profit: {1}",
            ["Net Kâr: {0} ₺    |    Kâr Marjı: %{1}"] =
                "Net Profit: {0} ₺    |    Profit Margin: %{1}",
            // =====================================================
            // RAPOR / DIŞA AKTARMA
            // =====================================================
            ["Gider Açıklaması"] = "Expense Description",
            ["Gider Açıklama"] = "Expense Description",
            ["Gider Kategorisi"] = "Expense Category",
            ["+ Yeni"] = "+ New",
            ["Veriler"] = "Data",
            ["PDF raporu oluşturuldu:\n{0}"] = "PDF report created:\n{0}",
            ["Excel raporu oluşturuldu:\n{0}"] = "Excel report created:\n{0}",
            ["PDF raporu oluşturulamadı."] = "PDF report could not be created.",
            ["Excel raporu oluşturulamadı."] = "Excel report could not be created.",
            ["Rol"] = "Role",
            ["Mesaj"] = "Message",
            ["Değiştir"] = "Change",
            ["Türkçe"] = "Turkish",
            ["Uygulama başlatılırken bir hata oluştu."] =
                "An error occurred while starting the application.",
            ["Giriş sırasında beklenmeyen bir hata oluştu."] =
                "An unexpected error occurred during sign-in.",
            ["Bu ekranda kaydedilmemiş bilgiler var.\nDil değiştirilirse ekran yeniden yüklenecek ve girilen bilgiler silinecek.\n\nDevam etmek istiyor musunuz?"] =
                "There is unsaved information on this screen.\nIf the language is changed, the screen will reload and the entered information will be lost.\n\nDo you want to continue?",
            ["Bu kategori gider kayıtlarında kullanıldığı için silinemez. Bunun yerine pasifleştirin."] =
                "This category cannot be deleted because it is used in expense records. Deactivate it instead.",

            // =====================================================
            // SİSTEM KONTROL DETAYLARI
            // =====================================================
            ["Veritabanı"] = "Database",
            ["Servis"] = "Service",
            ["Uygulama"] = "Application",
            ["evet"] = "yes",
            ["hayır"] = "no",
            ["var"] = "present",
            ["yok"] = "none",
            ["Kontrol çalıştırılamadı: {0}"] = "Check could not be run: {0}",
            ["Sağlayıcı: {0}\nHedef: {1}\nAyar anahtarı: {2}"] =
                "Provider: {0}\nTarget: {1}\nSetting key: {2}",
            ["Hedef: {0}\nSağlayıcı: {1}\nSüre: {2} ms"] =
                "Target: {0}\nProvider: {1}\nDuration: {2} ms",
            ["Hedef: {0}\nSağlayıcı: {1}"] = "Target: {0}\nProvider: {1}",
            ["Beklenen yol: {0}"] = "Expected path: {0}",
            ["WAL dosyası ana dosyadan büyük; yedek alırken .db-wal ve .db-shm dosyalarını da kopyalayın."] =
                "The WAL file is larger than the main file; copy the .db-wal and .db-shm files as well when backing up.",
            ["Dosya: {0}\nBoyut: {1} KB\nSon değişiklik: {2}\nWAL boyutu: {3} KB\nSHM: {4}\n{5}"] =
                "File: {0}\nSize: {1} KB\nLast modified: {2}\nWAL size: {3} KB\nSHM: {4}\n{5}",
            ["Beklenen tablo: {0}\nMevcut tablo: {1}\nEksik: {2}\nModel dışı: {3}"] =
                "Expected tables: {0}\nExisting tables: {1}\nMissing: {2}\nOutside model: {3}",
            ["{0} tablo eksik: {1}"] = "{0} table(s) missing: {1}",
            ["{0} model dışı tablo var: {1}"] = "{0} table(s) outside the model: {1}",
            ["Uygulanmış migration tanımı: {0}\nBekleyen migration: {1}"] =
                "Applied migration definitions: {0}\nPending migrations: {1}",
            ["{0} migration uygulanmamış."] = "{0} migration(s) not applied.",
            ["Eksik rol: {0}"] = "Missing role: {0}",
            ["Roller: {0}\nKullanıcı: {1}\nÖdeme tipi: {2}\nGelir türü: {3}\nGider kategorisi: {4}"] =
                "Roles: {0}\nUsers: {1}\nPayment types: {2}\nIncome types: {3}\nExpense categories: {4}",
            ["Gelir kaydı: {0}\nToplam tutar: {1} ₺"] =
                "Income records: {0}\nTotal amount: {1} ₺",
            ["Gider kaydı: {0}\nToplam tutar: {1} ₺"] =
                "Expense records: {0}\nTotal amount: {1} ₺",
            ["Kullanıcı: {0} (aktif {1})\nRol: {2}\nRol ataması: {3}\nRolsüz kullanıcı: {4}\nKullanılmayan rol: {5}"] =
                "Users: {0} (active {1})\nRoles: {2}\nRole assignments: {3}\nUsers without role: {4}\nUnused roles: {5}",
            ["Lisans anahtarı: {0}\nAktif: {1}\nBitiş: {2}\nKalan gün: {3}\nOluşturma: {4}"] =
                "License key: {0}\nActive: {1}\nExpiry: {2}\nDays remaining: {3}\nCreated: {4}",
            ["Lisans pasif."] = "License is inactive.",
            ["Lisans süresi dolmuş."] = "License has expired.",
            ["Sürüm: {0}\nYapılandırma: {1}\nHedef çerçeve: {2}\nÇalışma ortamı: {3}\nMimari: {4}\nBaşlangıç klasörü: {5}\nExecutive: {6}\nVeri klasörü: {7} (yazılabilir: {8})"] =
                "Version: {0}\nConfiguration: {1}\nTarget framework: {2}\nRuntime: {3}\nArchitecture: {4}\nStartup folder: {5}\nExecutable: {6}\nData folder: {7} (writable: {8})",
            ["\nDerleme zamanı: {0}\nAssembly boyutu: {1} KB"] =
                "\nBuild time: {0}\nAssembly size: {1} KB",
            ["Klasör: {0}"] = "Folder: {0}",
            ["Dosya: {0}\nBoyut: {1} KB\nSon yazma: {2}\nSon 200 satırdaki hata: {3}"] =
                "File: {0}\nSize: {1} KB\nLast write: {2}\nErrors in last 200 lines: {3}",
            ["Son kontrol:"] = "Last check:"
        };
}
