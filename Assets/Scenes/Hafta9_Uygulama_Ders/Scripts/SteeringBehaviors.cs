// Assets/Scenes/Hafta9_Uygulama_Ders/Scripts/SteeringBehaviors.cs
using UnityEngine;

// Her metot bir steering kuvveti döndürür: istenen hız - mevcut hız
public static class SteeringBehaviors
{
    // Y bileşenini sıfırlar: tüm hesaplar XZ düzleminde
    static Vector3 Flat(Vector3 a)
    {
        return new Vector3(a.x, 0f, a.z);
    }

    public static Vector3 Seek(Vehicle v, Vector3 target)
    {
        Vector3 desired = Flat(target - v.transform.position).normalized * v.maxSpeed;
        return desired - v.Velocity;
    }

    public static Vector3 Flee(Vehicle v, Vector3 threat, float panicDistance)
    {
        Vector3 away = Flat(v.transform.position - threat);
        if (away.magnitude > panicDistance) return Vector3.zero;   // tehdit uzakta
        Vector3 desired = away.normalized * v.maxSpeed;
        return desired - v.Velocity;
    }

    public static Vector3 Arrive(Vehicle v, Vector3 target, float slowingRadius)
    {
        Vector3 toTarget = Flat(target - v.transform.position);
        float distance = toTarget.magnitude;
        if (distance < 0.01f) return -v.Velocity;                  // vardık: frenle
        float speed = v.maxSpeed * Mathf.Min(distance / slowingRadius, 1f);
        Vector3 desired = toTarget / distance * speed;
        return desired - v.Velocity;
    }

    public static Vector3 Pursuit(Vehicle v, Vector3 targetPos, Vector3 targetVel)
    {
        Vector3 toTarget = Flat(targetPos - v.transform.position);
        // Hedef önümüzde ve bize doğru geliyorsa tahmine gerek yok
        bool ahead = Vector3.Dot(toTarget, v.transform.forward) > 0f;
        bool facing = Vector3.Dot(v.transform.forward, targetVel.normalized) < -0.95f;
        if (ahead && facing) return Seek(v, targetPos);
        float lookAhead = toTarget.magnitude / (v.maxSpeed + targetVel.magnitude);
        return Seek(v, targetPos + targetVel * lookAhead);
    }

    public static Vector3 Evade(Vehicle v, Vector3 threatPos, Vector3 threatVel, float panicDistance)
    {
        Vector3 toThreat = Flat(threatPos - v.transform.position);
        float lookAhead = toThreat.magnitude / (v.maxSpeed + threatVel.magnitude);
        return Flee(v, threatPos + threatVel * lookAhead, panicDistance);
    }

    // wanderTarget: çember üzerindeki nokta, ajanın yerel uzayında.
    // ref ile alınır, çünkü bir sonraki karede kaldığı yerden devam etmeli.
    public static Vector3 Wander(Vehicle v, ref Vector3 wanderTarget,
                                 float radius, float distance, float jitter)
    {
        float step = jitter * Time.fixedDeltaTime;
        wanderTarget += new Vector3(Random.Range(-1f, 1f) * step, 0f,
                                    Random.Range(-1f, 1f) * step);
        wanderTarget = wanderTarget.normalized * radius;           // çembere geri çek
        Vector3 local = wanderTarget + Vector3.forward * distance; // çemberi öne taşı
        Vector3 world = v.transform.position + v.transform.rotation * local;
        return Flat(world - v.transform.position);
    }
}
