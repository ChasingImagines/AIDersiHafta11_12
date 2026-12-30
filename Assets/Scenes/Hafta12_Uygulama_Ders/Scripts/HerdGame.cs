// Assets/Scenes/Hafta12_Uygulama_Ders/Scripts/HerdGame.cs
using UnityEngine;

// Oyunun kuralları: süre, kazanma, kaybetme
public class HerdGame : MonoBehaviour
{
    public Pen pen;
    public Wolf wolf;
    public int goal = 20;           // ağıla girmesi gereken koyun
    public float timeLeft = 120f;   // saniye

    string message = "";

    void Update()
    {
        if (message != "") return;         // oyun bitti
        timeLeft -= Time.deltaTime;

        bool won = pen.saved >= goal;
        bool lost = timeLeft <= 0f || wolf.eaten > 10;   // süre bitti ya da kurt sınırı aştı

        if (won) Finish("Kazandın!");
        else if (lost) Finish("Kaybettin!");
    }

    void Finish(string text)
    {
        message = text;
        Time.timeScale = 0f;        // sahneyi dondur
    }

    void OnGUI()
    {
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 24;
        string info = "Ağıl: " + pen.saved + " / " + goal
                    + "   Kurt: " + wolf.eaten
                    + "   Süre: " + Mathf.CeilToInt(Mathf.Max(timeLeft, 0f));
        GUI.Label(new Rect(20, 20, 700, 40), info, style);
        GUI.Label(new Rect(20, 60, 700, 40), message, style);
    }
}
