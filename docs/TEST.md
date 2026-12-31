# Doğrulama ve saha kabulü

## 3.1 için kaydedilen sonuçlar

31 Aralık 2026 · Çevrimdışı Windows Server 2022 Standard Evaluation x64 · .NET Framework 4.8 · tr-TR · yerel yönetici

Tek sanal makinede ayrı dizinler eski ve yeni bilgisayarları temsil etti. Uygulama, terminal ve özel bileşenler için örnek dosyalar kullanıldı. Gerçek çalışan verisi kullanılmadı.

| Deneme | Sonuç |
| --- | --- |
| 26.775.552 baytlık yapay dosya | 34/34 geçti |
| 77.824 baytlık yapay dosyayla ek deneme | Aynı 34 kontrol geçti |
| Ayrı uygulama senaryosu | 16 kontrol geçti. Kaynak seçimi ve yedekleme dahil bazı adımlar program içinden çağrıldı. |
| Jet 4.0 ile oluşturulan Access dosyası | İki örnek satır taşındı. Kaynak ve hedefin SHA-256 değerleri eşleşti. |
| Kurulum sihirbazı | Aynı yedeğin makine dosyaları korunarak kullanıcı kurulumu tekrarlandı. Windows dosya karşılaştırması ve Jet sorguları başarılıydı. |
| Geçersiz OCX ve 15 eksik bileşen | Beklenen uyarı alındı. Geçerli üretici bileşenlerinin kaydı doğrulanmadı. |

İlk kontrol derlenen EXE’yi yükler. Diğer 33 kontrol kaynak kodun test derlemesinde geçici dosyalarla çalışır. Boş veya kilitli veritabanı, değişmiş dosya, geçersiz yol, çakışan hedef ve arşivleme senaryolarını kapsar. Jet denemesi, gerçek ürün şemasından bağımsız bir örnek tablo kullandı.

3.0 sürümü Windows’ta başlangıçta hata verdi. 3.1 sürümünde beş String.Split çağrısı düzeltildi. Test oturumu bir kez beklenmedik biçimde yeniden başladı. Nedeni belirlenemedi. Yarım kalan kontroller baştan çalıştırıldı. Emülasyonda bazı pencereler geçici olarak yanıt vermedi ve bir yönetici penceresi arkada kaldı.

Bu sonuçlar 3.1 kaynaklarına aittir. Bu depo için eklenen derleme komutu ile GitHub Actions iş akışının sonuçlarını ayrıca kontrol edin. İş akışı dosya testlerini çalıştırır. Jet, kullanıcı arayüzü ve cihaz testlerini tekrarlamaz.

## Saha kontrol listesi

- [ ] Eski uygulamanın tam yedeği ayrı bir ortamda saklanıyor. Son hareket ve kapalı ayın raporu hazır.
- [ ] Temiz Windows 11 x64 bilgisayarda normal kullanıcı hesabı ve ayrı yönetici onayı denendi. Veriler doğru profile geldi.
- [ ] Satıcı lisansı, gerekli OCX ve DLL sürümleri ve uygulamanın yeniden açılması doğrulandı.
- [ ] Personel adedi, tarih aralığı, puantaj ve Excel çıktısı karşılaştırıldı.
- [ ] Eski bilgisayarın aktarımı durduruldu. Cihazdan aktarım sonrası silme kapalı. Bağlantı ve cihaz saati okundu.
- [ ] Yetkili deneme kartıyla bir giriş ve bir çıkış yapıldı. Saat, tarih, yön ve kayıt adedi eşleşti. Çıkış yapılmamış bir kaydın çıkış alanı boş kaldı.
- [ ] Kayıtlar yinelenmedi.

Uyuşmazlık halinde aktarımı durdurun. Doğrulama tamamlanana kadar eski sistemi ve özel yedeği saklayın. Gerçek test sonuçlarını şirket içinde tutun.
