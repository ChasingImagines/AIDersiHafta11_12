// Assets/Scenes/Hafta11_Uygulama_Ders/Scripts/FlockManager.cs
using System.Collections.Generic;
using UnityEngine;

// Sürüyü oluşturur, koyunların listesini tutar ve komşu arar
public class FlockManager : MonoBehaviour
{
    public GameObject sheepPrefab;
    public int count = 20;
    public float spawnRadius = 8f;     // koyunlar bu çemberin içinde doğar
    public float areaRadius = 12f;     // bu çemberin dışına çıkan koyun geri döner
    public Transform player;
    public Transform wolf;   // boş kalabilir: 11. hafta sahnesinde kurt yok

    List<Vehicle> sheep = new List<Vehicle>();
    public List<Vehicle> Sheep => sheep;   // diğer betikler listeye buradan ulaşır

    void Start()
    {
        for (int i = 0; i < count; i++)
        {
            Vector2 p = Random.insideUnitCircle * spawnRadius;
            Vector3 position = transform.position + new Vector3(p.x, 0.3f, p.y);
            Quaternion rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);  // rastgele yön
            GameObject s = Instantiate(sheepPrefab, position, rotation, transform);
            sheep.Add(s.GetComponent<Vehicle>());
        }
    }

    // Komşuları bul: herkesin herkese uzaklığına bakar (4.1)
    public void FindNeighbors(Vehicle me, float radius, List<Vehicle> result)
    {
        result.Clear();
        foreach (Vehicle other in sheep)
        {
            if (other == me) continue;
            Vector3 d = other.transform.position - me.transform.position;
            d.y = 0f;
            if (d.magnitude < radius) result.Add(other);
        }
    }

    // Scene görünümünde alanı yeşil çemberle göster
    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, areaRadius);
    }
}
