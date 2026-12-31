# PDKS Taşıma Yardımcısı

**3.1 · Ön sürüm**  |  Windows x64  |  C# · .NET Framework 4.8

Sentez Personel Giriş Çıkış V1.1 ve Terminal Bilgi Aktar V2.0 kurulumlarını başka bir bilgisayara taşımaya yardımcı olan bağımsız bir Windows aracı. Program klasörü ile kullanıcı profili farklı veritabanları içeriyorsa ikisini de gösterir. Hangi kopyanın kullanılacağına kullanıcı karar verir.

> **Önce ayrı bir tam yedek alın.** Taşıma yedeği şifrelenmez. Yalnızca kendi güvenilir kurulumunuzdan alınmış bir yedeği kullanın. Personel kayıtlarını, yedekleri ve cihaz ayarlarını GitHub’a yüklemeyin.

![Sanal Windows testinden ana ekran](docs/ana-ekran.png)

## Neleri taşır?

- Program klasöründeki ve geçerli hesabın VirtualStore alanındaki bilinen dosyaları toplar. İki Database.mdb varsa yedekte ikisini de saklar.
- Dosyaların SHA-256 özetlerini doğrular. Yedek listesinde yer alan eksik veya değiştirilmiş bir dosya gördüğünde işlemi durdurur.
- Terminal ayarlarında kullanıcı profiline öncelik verir. Daha önce okunmuş hareketlerin yeniden içe alınmasını önlemek için `timerecords.txt` dosyasını yalnızca arşivler.
- Yeni bilgisayarda bilinen bileşenleri denetler. Seçilen 32 bit bileşenleri kaydetmek için ayrı yönetici onayı ister.

Bu depo üreticinin resmî dağıtımı değildir. Üretici programı, OCX, DLL, lisans kodu, personel veritabanı ve cihaz kayıtları içermez. Araç lisans etkinleştirmez, fiziksel terminale bağlanmaz ve canlı hareketleri içe aktarmaz. Özel raporlar, ağ veritabanları ve farklı sürümler için kapsamı [kılavuzdan](Kilavuz.txt) kontrol edin.

## Derleme ve test

Windows x64 ve .NET Framework 4.8 bulunan bir bilgisayarda arşivi temiz, yazılabilir bir klasöre çıkarın. Proje kökünde `Derle-ve-Test-Et.cmd` dosyasını açın. Komut İstemi üzerinden gözetimsiz çalıştırmak için şu komutu kullanın.

```bat
Derle-ve-Test-Et.cmd --ci
```

Çıktıda `34 checks passed.` ve ardından `OK` görmelisiniz. Başarısız derlemeden kalan dosyaları kullanmayın. Derleme programı otomatik başlatmaz. `build` dizinindeki `PDKS-Tasima.exe` ile `Kilavuz.txt` dosyalarını birlikte tutun.

## İlk taşıma

1. **Eski PC** — Son hareketi ve kapanmış bir ayın puantajını kaydedin. Sentez, Access ve Terminal Bilgi Aktar’ı kapatın. Aracı günlük Windows hesabınızla açın.
2. **Yedek al** — Kullanılan veritabanı yolunu doğrulayın. Yedeği proje klasörünün dışında, şifreli bir diske alın. 12 haneli kodu ayrı saklayın.
3. **Yedeği doğrula** — Yeni PC’de günlük kullanıcı hesabıyla `Tasima.snt` dosyasını açın. Eski bilgisayarda aldığınız kodla karşılaştırın.
4. **Yeni PC’ye kur** — Temiz bir hedefte bileşenleri inceleyin. Yönetici penceresi görünmüyorsa Alt+Tab ile kontrol edin. Uyarı çıktıysa dosyalar kurulmuş olsa bile canlı kullanıma geçmeyin.
5. **Kurulumu denetle** — [Saha kontrol listesini](docs/TEST.md) tamamlayın. İki bilgisayardan aynı anda hareket aktarmayın.

## Test kapsamı ve katkı

3.1 kaynakları Windows Server 2022 x64 üzerinde örnek verilerle sınandı. Windows 11, lisanslı üretici bileşenleri ve fiziksel terminal için saha doğrulaması bekleniyor.

Kod değişikliklerinde dosya testlerini çalıştırın. Sorun bildirirken yalnızca yapay örnekler ve anonimleştirilmiş hata metni kullanın. [Güvenli bildirim rehberi](SECURITY.md)

## Lisans

Taşıma yardımcısının kaynak kodu ve belgeleri [MIT lisansıyla](LICENSE) sunulur. Üçüncü taraf uygulamaları, cihaz yazılımları ve üreticinin bileşenleri bu lisansın kapsamı dışındadır.
