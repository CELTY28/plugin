# MakasPlugin — AssettoServer plugin (ilk sürüm)

Kurulum:
1. Bu klasörü AssettoServer projesi ile yan yana tutuyorsanız (AssettoServer repo kökünde) Solution'a ekleyin ve derleyin.
   - Alternatif: kendi başına derleyip publish edin.
2. Derleme:
   - dotnet build -c Release
   - ya da publish: dotnet publish -c Release -r win-x64 (veya linux-x64) /p:PublishSingleFile=false
3. Publish/Çıktıyı plugin klasörüne yerleştirme:
   - Out yoluna göre: <AssettoServerBase>/plugins/MakasPlugin/ içine tüm DLL ve bağımlılıkları kopyalayın.
   - Veya AssettoServer repo içinden Debug çıktı yolu: AssettoServer/bin/Debug/net9.0/plugins/MakasPlugin/
4. config.yaml dosyasını aynı plugin klasörüne koyun (yukarıdaki örneği kullanın).
5. Sunucuyu yeniden başlatın.
6. Test:
   - Oyun içinden /makasskor ve /makasleaderboard komutlarını deneyin.
   - HTTP endpoint: GET http://<server>:<httpport>/makas/leaderboard

Notlar:
- Bu ilk sürüm basit bir heuristic kullanır. Hatalar veya yanlış pozitifler gözlemlerseniz parametreleri (mesafe, cooldown) ayarlayabilirsiniz.
- Geliştirme: daha kesin tespit için spline bazlı pozisyon, yön ve lane-analizi eklenebilir.
