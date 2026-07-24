## MakasPlugin README updates

Aşağıdaki değişiklikler yapıldı:
- Plugin artık `MakasConfiguration.Enabled` ile tamamen devre dışı bırakılabilir.
- İstemci HUD mesajları (`ClientHudEnabled`) plugin konfigüründen kapatılabilir; ayrıca sunucu genel ayarı `Extra.EnableClientMessages` false ise (ve `RespectServerClientMessagesSetting` true ise) istemcilere HUD mesajı gönderilmeyecektir.

Yapmanız gerekenler (kısa):
1. Sunucunuza dosyaları deploy edin (plugins/MakasPlugin/ dizini).
2. config.yaml içindeki `Enabled` ve `ClientHudEnabled` ayarlarını kontrol edin.
3. Sunucu config'inizde `Extra.EnableClientMessages: true` olmalıdır ki istemci HUD mesajları gönderilebilsin.

Bu değişiklikler sayesinde server admin'leri hem plugin'i devre dışı bırakabilecek hem de istemci HUD davranışını sunucu seviyesinde kontrol edebilecek.
