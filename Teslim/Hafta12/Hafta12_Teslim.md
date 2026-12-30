# Hafta 12 – Sürüye Kurt Girdi: Teslim

## Adım 2: durum diyagramı ve geçiş tablosu

```mermaid
stateDiagram-v2
    [*] --> Dolaş
    Dolaş --> Kaç: oyuncu < 4 m (önce bu)
    Dolaş --> Avlan: kurt aç ve en yakın koyun < 7 m
    Avlan --> Kaç: oyuncu < 4 m (önce bu)
    Avlan --> Dolaş: en yakın koyun > 7 m
    Avlan --> Dolaş: koyunu yakaladı (8 sn tok)
    Kaç --> Dolaş: oyuncu > 7 m
```

| Şu anki durum | Koşul | Yeni durum |
|---|---|---|
| Dolaş | Oyuncu 4 m'den yakın | Kaç |
| Dolaş | Kurt aç ve en yakın koyun 7 m'den yakın | Avlan |
| Avlan | Oyuncu 4 m'den yakın | Kaç |
| Avlan | En yakın koyun 7 m'den uzak | Dolaş |
| Kaç | Oyuncu 7 m'den uzak | Dolaş |
| Avlan | Koyunu yakaladı (kodda hazır) | Dolaş |

## Adım 5: ağırlık deneyi

Kurt'un 60 saniyede yediği koyun sayısı (Rest Time = 3, oyuncu köşede).

| Deneme | Değişen ayar | Tahmin | 1. ölçüm | 2. ölçüm | Ortalama |
|---|---|---|---|---|---|
| A | Yok (varsayılan) | Standart, karşılaştırma için | 13 | 14 | 13,5 |
| B | Cohesion Weight = 3 | A ile aynı | 11 | 10 | 10,5 |
| C | Wolf Panic Distance = 8 | A'dan çok daha az | 11 | 11 | 11,0 |
| D | Separation Weight = 0 | A ile aynı | 7 | 4 | 5,5 |

Tahminler ölçümler alındıktan sonra yazıldı. Ölçümler, sahneyi hızlandırılmış çalıştıran bir betikle alındı. Aynı betikle 12 tekrarın ortalaması: A 13,3 · B 12,3 · C 10,9 · D 6,3.

**1. Hangi ayar sonucu en çok değiştirdi, tahmin tuttu mu?** Separation Weight = 0; yenen koyun sayısı yarıdan aza indi. Tahminimiz tutmadı. En büyük farkı C'de bekliyorduk: kurt 7 m'den avlanıyor, koyun ise 8 m'den kaçmaya başlıyor. C gerçekten azalttı ama az, çünkü kurt (4 m/sn) koyundan (3 m/sn) hızlı ve alan sınırlı. Koyun erken kaçsa da kurt arayı kapatıp 7 m'nin içine giriyor. D'nin etkisiz olacağını düşünmüştük, en büyük fark orada çıktı. B'nin etkisi ise küçük: 12 tekrarda fark yaklaşık 1 koyun. Koyunlar sokulunca kurdun sürekli hedef değiştirip yavaşlayacağını da düşündük. Hedefine kilitlenen bir kurtla karşılaştırdık: hedef değiştirme biraz artıyor ama yenen koyun sayısı değişmiyor (B'de 12,1 ve 12,2).

**2. En iyi ayarda sürü nasıl görünüyor, gerçek oyunda kullanır mıydık?** Koyunlar iç içe geçip birkaç noktada toplanıyor (en yakın komşu ortalama 0,03 m; varsayılanda 2,3 m). Kurt 7 m içinde koyun bulamadığı için sürenin yaklaşık %40'ında aç dolaşıyor. Gerçek oyunda kullanmazdık: 30 koyun birkaç koyun gibi görünüyor. Kurdun az yemesi de sürünün iyi savunmasından değil, koyunların üst üste binmesinden geliyor.

**3. Aynı ayarın iki ölçümü neden farklı çıkabilir?** Koyunların doğduğu yer ve yön ile kurdun dolaşması (Wander) rastgele. Küçük bir başlangıç farkı, kurdun hangi koyunla ne zaman karşılaştığını değiştiriyor.

## "Düşünün" soruları

- **Döngü neden sondan başa?** `RemoveAt(i)` sonraki elemanları bir geri kaydırır. Baştan sona gidilseydi, silinen koyunun hemen ardındaki koyun o karede atlanırdı.
- **Korkma ve rahatlama ikisi de 4 m olsaydı?** Oyuncu sınırda dururken kurt sürekli Kaç ile Dolaş arasında gidip gelir, titrerdi. Aradaki 3 m bunu önler.
- **Hem koyun hem oyuncu yakınsa?** Önce Kaç kontrol edilmeli. Yoksa kurt önce ava başlar, ancak sonraki adımda kaçar.
- **Kurttan kaçış en sona konsaydı?** Kalabalığın ortasındaki koyunda bütçeyi ayrılma, hizalanma ve birleşme harcardı. Kaçışa az kuvvet kalır ya da hiç kalmaz, koyun kurda rağmen sürüyle giderdi.
- **Sınır neden 10'dan fazla?** 30 − 20 = 10. Kurt 11. koyunu yediğinde geriye en çok 19 koyun kalır ve 20 hedefine ulaşılamaz.
