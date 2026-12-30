// Assets/Scenes/Hafta12_Uygulama_Ders/Scripts/Wolf.cs
using UnityEngine;

public enum WolfState { Wander, Hunt, Flee }           // Dolaş, Avlan, Kaç

[RequireComponent(typeof(Vehicle))]
public class Wolf : MonoBehaviour
{
    public FlockManager flock;

    [Header("Geçiş mesafeleri (m)")]
    public float huntDistance = 7f;
    public float fearDistance = 4f;
    public float safeDistance = 7f;
    public float catchDistance = 0.8f;

    [Header("Tokluk süresi (sn)")]
    public float restTime = 8f;

    [Header("Play modunda izleyin")]
    public WolfState state = WolfState.Wander;
    public int eaten;

    Vehicle vehicle;
    Vehicle target;                               // en yakın koyun
    Vector3 wanderTarget = Vector3.forward;
    float hungryTime;                             // kurt bu andan sonra aç

    void Start()
    {
        vehicle = GetComponent<Vehicle>();
        hungryTime = Time.time + restTime;
    }

    void FixedUpdate()
    {
        // Algı
        target = NearestSheep();
        float sheepDistance = target != null ? Distance(target.transform.position) : Mathf.Infinity;
        float playerDistance = Distance(flock.player.position);
        bool hungry = Time.time >= hungryTime;

        // Karar, hareket, yakalama
        ChooseState(playerDistance, sheepDistance, hungry);
        vehicle.Force = ComputeForce();
        if (state == WolfState.Hunt && sheepDistance < catchDistance) Eat();
    }

    // Karar katmanı: geçiş tablonuz
    void ChooseState(float playerDistance, float sheepDistance, bool hungry)
    {
        switch (state)
        {
            case WolfState.Wander:
                // Önce korku: aynı anda koyun da yakınsa kurt avlanmaz, kaçar
                if (playerDistance < fearDistance) SetState(WolfState.Flee);
                else if (hungry && sheepDistance < huntDistance) SetState(WolfState.Hunt);
                break;

            case WolfState.Hunt:
                if (playerDistance < fearDistance) SetState(WolfState.Flee);
                else if (sheepDistance > huntDistance) SetState(WolfState.Wander);   // vazgeç
                break;

            case WolfState.Flee:
                if (playerDistance > safeDistance) SetState(WolfState.Wander);       // rahatla
                break;
        }
    }

    // Hareket katmanı: her durumun steering kuvveti
    Vector3 ComputeForce()
    {
        // Alanın dışındaysa her durumda önce içeri dön
        Vector3 center = flock.transform.position;
        if (Distance(center) > flock.areaRadius)
            return SteeringBehaviors.Seek(vehicle, center);

        switch (state)
        {
            case WolfState.Hunt:
                return SteeringBehaviors.Pursuit(vehicle, target.transform.position, target.Velocity);

            case WolfState.Flee:
                // safeDistance: kurt rahatlayana kadar (7 m) kaçış kuvveti sıfırlanmasın
                return SteeringBehaviors.Flee(vehicle, flock.player.position, safeDistance);

            default:
                return SteeringBehaviors.Wander(vehicle, ref wanderTarget, 1.2f, 2f, 40f);
        }
    }

    void SetState(WolfState next)
    {
        Debug.Log("Kurt: " + state + " -> " + next);
        state = next;
    }

    void Eat()
    {
        flock.Sheep.Remove(target);
        Destroy(target.gameObject);
        eaten++;
        hungryTime = Time.time + restTime;   // bir süre tok
        SetState(WolfState.Wander);
    }

    Vehicle NearestSheep()
    {
        Vehicle best = null;
        float bestDistance = Mathf.Infinity;
        foreach (Vehicle sheep in flock.Sheep)
        {
            float d = Distance(sheep.transform.position);
            if (d < bestDistance) { bestDistance = d; best = sheep; }
        }
        return best;
    }

    // Kurda XZ düzleminde uzaklık
    float Distance(Vector3 point)
    {
        Vector3 d = point - transform.position;
        d.y = 0f;
        return d.magnitude;
    }
}
