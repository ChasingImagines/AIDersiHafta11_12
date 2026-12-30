// Assets/Scenes/Hafta11_Uygulama_Ders/Lab/LabKisayol.cs
// Laboratuvar (ders notu 9.1) için yardımcı: Play sırasında 1-8 tuşları denemeyi seçer,
// tüm koyunların ağırlıklarını birlikte ayarlar ve ekranda ölçümleri gösterir.
// Sahneye eklemeye gerek yok: sahnede FlockManager varsa kendiliğinden oluşur.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class LabKisayol : MonoBehaviour
{
    struct Deneme
    {
        public string ad; public float ayrilma, hizalanma, birlesme, yaricap;
        public Deneme(string ad, float a, float h, float b, float r) { this.ad = ad; ayrilma = a; hizalanma = h; birlesme = b; yaricap = r; }
    }

    static readonly Deneme[] denemeler =
    {
        new Deneme("A1", 2, 1, 1, 3),
        new Deneme("A2", 2, 0, 0, 3),
        new Deneme("A3", 0, 0, 1, 3),
        new Deneme("A4", 0, 1, 1, 3),
        new Deneme("A5", 6, 1, 1, 3),
        new Deneme("A6", 2, 1, 3, 3),
        new Deneme("A7", 2, 1, 1, 1.5f),
        new Deneme("A8", 2, 1, 1, 6),
    };

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Olustur()
    {
        // Yalnızca 11. hafta sahnesinde: 12. haftada HerdGame yazılarının üstüne biniyor
        if (SceneManager.GetActiveScene().name != "Hafta11_Uygulama_Ders") return;
        if (Object.FindAnyObjectByType<FlockManager>() == null) return;
        new GameObject("LabKisayol").AddComponent<LabKisayol>();
    }

    int secili = 0;
    float sure, olcumZamani, fps;
    float enYakinOrt; int grupSayisi;
    readonly List<FlockAgent> koyunlar = new List<FlockAgent>();

    void Update()
    {
        var kb = Keyboard.current;
        if (kb != null)
        {
            Key[] tuslar = { Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4, Key.Digit5, Key.Digit6, Key.Digit7, Key.Digit8 };
            for (int i = 0; i < tuslar.Length; i++)
                if (kb[tuslar[i]].wasPressedThisFrame) Uygula(i);
        }

        sure += Time.unscaledDeltaTime;
        fps = Mathf.Lerp(fps, 1f / Mathf.Max(Time.unscaledDeltaTime, 0.0001f), 0.05f);
        if (Time.time >= olcumZamani) { Olc(); olcumZamani = Time.time + 0.5f; }
    }

    void Uygula(int i)
    {
        secili = i;
        sure = 0f;
        Deneme d = denemeler[i];
        foreach (FlockAgent a in Object.FindObjectsByType<FlockAgent>(FindObjectsSortMode.None))
        {
            a.separationWeight = d.ayrilma;
            a.alignmentWeight = d.hizalanma;
            a.cohesionWeight = d.birlesme;
            a.neighborRadius = d.yaricap;
        }
    }

    // Ders notu 6. bölümdeki iki ölçüm: ortalama en yakın komşu uzaklığı ve grup sayısı
    void Olc()
    {
        koyunlar.Clear();
        koyunlar.AddRange(Object.FindObjectsByType<FlockAgent>(FindObjectsSortMode.None));
        int n = koyunlar.Count;
        if (n == 0) return;
        float r = koyunlar[0].neighborRadius;

        int[] kok = new int[n];
        for (int i = 0; i < n; i++) kok[i] = i;
        float toplam = 0f;
        for (int i = 0; i < n; i++)
        {
            float enYakin = float.MaxValue;
            for (int j = 0; j < n; j++)
            {
                if (i == j) continue;
                Vector3 d = koyunlar[i].transform.position - koyunlar[j].transform.position;
                d.y = 0f;
                float m = d.magnitude;
                if (m < enYakin) enYakin = m;
                if (m < r) kok[Bul(kok, i)] = Bul(kok, j);   // komşular aynı gruba
            }
            if (n > 1) toplam += enYakin;
        }
        enYakinOrt = n > 1 ? toplam / n : 0f;
        var gruplar = new HashSet<int>();
        for (int i = 0; i < n; i++) gruplar.Add(Bul(kok, i));
        grupSayisi = gruplar.Count;
    }

    static int Bul(int[] kok, int i)
    {
        while (kok[i] != i) { kok[i] = kok[kok[i]]; i = kok[i]; }
        return i;
    }

    void OnGUI()
    {
        Deneme d = denemeler[secili];
        var stil = new GUIStyle(GUI.skin.box) { fontSize = 18, alignment = TextAnchor.UpperLeft, richText = true };
        string metin =
            $"<b>Deneme {d.ad}</b>   (değiştirmek için 1-8 tuşları)\n" +
            $"Ayrılma {d.ayrilma}  /  Hizalanma {d.hizalanma}  /  Birleşme {d.birlesme}  /  Komşu yarıçapı {d.yaricap} m\n" +
            $"Süre: {sure:0} sn   {(sure >= 20f ? "<color=yellow>20 sn doldu, gözlemini yaz</color>" : "")}\n" +
            $"Grup sayısı: {grupSayisi}   En yakın komşu ort.: {enYakinOrt:0.0} m   FPS: {fps:0}\n" +
            "1:A1  2:A2  3:A3  4:A4  5:A5  6:A6  7:A7  8:A8";
        GUI.Box(new Rect(10, 10, 720, 140), metin, stil);
    }
}
