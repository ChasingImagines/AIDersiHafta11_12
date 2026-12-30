# AIDersiHafta11_12

Yapay zeka dersi (Hafta 11-12) için Unity projesi.

## Ortam
- Unity: **6000.3.29f1** (Unity 6.3), render pipeline: **URP 17.3** (PC + Mobile renderer)
- Input: **Input System 1.20** (`Assets/InputSystem_Actions.inputactions`) — eski `Input.GetKey` API'si yerine bunu kullan
- AI Navigation 2.0 (NavMesh), Test Framework 1.6 kurulu
- Platform: Linux (CachyOS). Editör: `/usr/local/bin/unity-editor`, Hub editörleri `~/Unity/Hub/Editor/`
- Serialization: Force Text (sahne/prefab dosyaları YAML, git ile diff alınabilir)

## Ders bağlamı
- Ders: Dijital Oyunlarda Yapay Zeka (2026-2027 Güz). Ders materyalleri: `~/Masaüstü/Oyunlarda Yapay Zeka/` (PDF/DOCX/MD notlar, Obsidian kasası)
- Hafta 11: Sürü davranışı (ayrılma / hizalanma / birleşme) + öncelikli ağırlıklı toplam (`FlockBehaviors.Accumulate`). 30 koyunluk, oyuncudan kaçan sürü. Dönem projesi Görev 4'ün (Sürü) temeli.
- Hafta 12: "Sürüye Kurt Girdi" uygulaması (Pen / Wolf durum makinesi / HerdGame). Hafta 11 sürüsünün üstüne kurulu; cevaplar `Teslim/Hafta12/`.
- GOAP (Görev 5 – Hırsız temeli): materyal henüz gelmedi.
- Kod, ders notundaki dosya yollarını ve isimlerini birebir izler (`Assets/Scenes/HaftaN_Uygulama_Ders/...`). Aynı sınıf adını iki yerde tanımlama (derleme hatası).

## Klasör yapısı
- `Assets/Scenes/Hafta9_Uygulama_Ders/Scripts/` — `Vehicle.cs`, `SteeringBehaviors.cs` (9. hafta notundan), `PlayerMove.cs`. Sonraki haftalar bunları **aynen** kullanır.
- `Assets/Scenes/Hafta11_Uygulama_Ders/` + `Hafta11_Uygulama_Ders.unity` — hocanın verdiği 11. hafta sahnesi (`12-Hafta.zip`). `Scripts/` FlockAgent/FlockBehaviors/FlockManager, `Editor/Hafta11SceneBuilder.cs` (menü: Hafta 11 > Sahneyi Kur; Hafta9 sahnesi gerektirir, bu projede yok).
- `Assets/Scripts/` — C# scriptleri
- `Assets/Scenes/` — sahneler (`SampleScene.unity`)
- `Assets/Settings/` — URP asset'leri, volume profilleri
- `Library/`, `Temp/`, `Logs/`, `UserSettings/` — Unity üretir, okuma/düzenleme yapma

## Kurallar
- Yeni bir asset/script eklerken `.meta` dosyasını elle oluşturma; Unity üretir. Bir asset taşınır/silinirse `.meta`'sı da birlikte taşınmalı/silinmeli.
- `.unity` / `.prefab` YAML dosyalarını elle düzenlemekten kaçın; mümkünse Unity CLI veya editör üzerinden değiştir.
- `*.csproj` / `*.slnx` dosyaları otomatik üretilir, düzenleme.
- Script isimleri sınıf adıyla birebir aynı olmalı (MonoBehaviour gereği).
- Kod yorumları ve commit mesajları Türkçe olabilir.

## Unity CLI (batch mode)
Editör açıkken aynı proje batch mode'da açılamaz — önce editörü kapat.

```bash
# Derleme kontrolü / import
unity-editor -batchmode -quit -projectPath . -logFile -

# Bir editör metodunu çalıştır (Assets/Editor altında static metod)
unity-editor -batchmode -quit -projectPath . -executeMethod SinifAdi.MetodAdi -logFile -

# Testler
unity-editor -batchmode -projectPath . -runTests -testPlatform EditMode -testResults ./Logs/test-results.xml -logFile -
```

## graphify
Gerekirse `/graphify` ile kod tabanının bilgi grafiği çıkarılabilir; çıktı `graphify-out/` klasörüne yazılır.
