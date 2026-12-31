# Güvenli kullanım ve bildirim

Yalnızca yönettiğiniz, kaynağını bildiğiniz kurulumlardan yedek alın. Kod ve SHA-256 kontrolü dosya bütünlüğünü karşılaştırır. Yedekleri şifrelemez veya dosyaların kime ait olduğunu kanıtlamaz. Başkasından gelen yedeği yönetici izniyle kurmayın.

Yönetici adımı seçili OCX ve DLL dosyalarını sistem genelinde kaydedebilir. Kaynağı belirsiz bileşenleri kullanmayın. Kurum güvenlik kontrolleri derlemeyi veya çalıştırmayı engellerse yetkili BT ekibine başvurun.

## Depo ve hata bildirimleri

- Gerçek yedekleri projenin dışında, şifreli ve erişimi sınırlı bir konumda saklayın.
- Personel veya biyometri verisi, kart numarası, cihaz adresi, lisans kodu, yedek kodu, kurulum dosyası, ham günlük ve özel ekran görüntüsü yüklemeyin.
- Normal bir hatayı kurgu verilerle yeniden üretip yalnızca gerekli adımları yazın.
- Hassas bir güvenlik sorunu için varsa özel güvenlik bildirimi kanalını kullanın. Böyle bir kanal yoksa yalnızca özel irtibat yöntemi isteyin.
- Git ile göndermeden önce `git diff --cached --name-only` ve `git diff --cached` çıktılarını inceleyin. İzin listesi daha önce izlemeye alınmış dosyaları veya bir belgenin içine yapıştırılmış verileri korumaz.
