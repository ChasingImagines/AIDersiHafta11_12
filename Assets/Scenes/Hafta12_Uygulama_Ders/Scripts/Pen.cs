// Assets/Scenes/Hafta12_Uygulama_Ders/Scripts/Pen.cs
using UnityEngine;

// Ağıl: kapısı açıkken içine giren koyunu sayar ve durdurur
public class Pen : MonoBehaviour
{
    public FlockManager flock;
    public float radius = 3f;            // ağılın yarıçapı
    public float gateDistance = 8f;      // oyuncu bundan yakınsa kapı açık

    [Header("Play modunda izleyin")]
    public int saved;

    void Update()
    {
        if (Distance(flock.player.position) > gateDistance) return;       // kapı kapalı

        // Listeden eleman sildiğimiz için sondan başa doğru geziyoruz
        for (int i = flock.Sheep.Count - 1; i >= 0; i--)
        {
            Vehicle sheep = flock.Sheep[i];

            bool inside = Distance(sheep.transform.position) < radius;

            if (inside)
            {
                saved++;
                flock.Sheep.RemoveAt(i);                         // artık sürüde değil
                sheep.GetComponent<FlockAgent>().enabled = false;
                sheep.enabled = false;                          // Vehicle durur
            }
        }
    }

    // Ağılın merkezine XZ düzleminde uzaklık
    float Distance(Vector3 point)
    {
        Vector3 d = point - transform.position;
        d.y = 0f;
        return d.magnitude;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
