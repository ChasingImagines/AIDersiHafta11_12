// Assets/Scenes/Hafta11_Uygulama_Ders/Scripts/FlockBehaviors.cs
using System.Collections.Generic;
using UnityEngine;

// Grup davranışları: her metot komşu listesine bakıp bir steering kuvveti döndürür
public static class FlockBehaviors
{
    // Ayrılma: her komşudan uzağa it; yakın komşu daha güçlü iter (5.1)
    public static Vector3 Separation(Vehicle v, List<Vehicle> neighbors)
    {
        Vector3 force = Vector3.zero;
        foreach (Vehicle n in neighbors)
        {
            Vector3 away = v.transform.position - n.transform.position;
            away.y = 0f;
            float distance = away.magnitude;
            if (distance > 0.001f) force += away.normalized / distance;
        }
        return force;
    }

    // Hizalanma: komşuların ortalama yönü - kendi yönüm (5.2)
    public static Vector3 Alignment(Vehicle v, List<Vehicle> neighbors)
    {
        if (neighbors.Count == 0) return Vector3.zero;
        Vector3 average = Vector3.zero;
        foreach (Vehicle n in neighbors) average += n.transform.forward;
        average /= neighbors.Count;
        return average - v.transform.forward;
    }

    // Birleşme: komşuların merkezine Seek, boyu 1'e indirilir (5.3)
    public static Vector3 Cohesion(Vehicle v, List<Vehicle> neighbors)
    {
        if (neighbors.Count == 0) return Vector3.zero;
        Vector3 center = Vector3.zero;
        foreach (Vehicle n in neighbors) center += n.transform.position;
        center /= neighbors.Count;
        return SteeringBehaviors.Seek(v, center).normalized;
    }

    // Öncelikli birleştirme (3.2): kuvvet bütçeden harcanır,
    // sığmayan kuvvetin boyu kalan bütçeye indirilir
    public static void Accumulate(ref Vector3 total, ref float budget, Vector3 force)
    {
        if (budget <= 0f) return;                 // bütçe bitti: bu davranış atlanır
        float size = force.magnitude;
        if (size > budget)
        {
            force = force.normalized * budget;
            size = budget;
        }
        total += force;
        budget -= size;
    }
}
