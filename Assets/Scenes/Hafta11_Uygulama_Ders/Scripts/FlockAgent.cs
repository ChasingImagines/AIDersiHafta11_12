// Assets/Scenes/Hafta11_Uygulama_Ders/Scripts/FlockAgent.cs
using System.Collections.Generic;
using UnityEngine;

// Bir koyunun karar katmanı: davranışları öncelik sırasıyla birleştirir (3.2)
[RequireComponent(typeof(Vehicle))]
public class FlockAgent : MonoBehaviour
{
    [Header("Ağırlıklar")]
    public float separationWeight = 2f;
    public float alignmentWeight = 1f;
    public float cohesionWeight = 1f;

    [Header("Algı")]
    public float panicDistance = 5f;   // oyuncu bundan yakınsa kaç
    public float wolfPanicDistance = 4f;   // kurt bundan yakınsa kaç
    public float fleeWeight = 1f;
    public float neighborRadius = 3f;

    [Header("Play modunda izleyin")]
    public int neighborCount;

    Vehicle vehicle;
    FlockManager manager;
    List<Vehicle> neighbors = new List<Vehicle>();

    void Start()
    {
        vehicle = GetComponent<Vehicle>();
        manager = GetComponentInParent<FlockManager>();   // koyunlar Suru'nun altında doğar
    }

    // Vehicle kuvveti kendi FixedUpdate'inde uygular; biz ondan önce kuvveti veririz
    void FixedUpdate()
    {
        manager.FindNeighbors(vehicle, neighborRadius, neighbors);
        neighborCount = neighbors.Count;

        Vector3 total = Vector3.zero;
        float budget = vehicle.maxForce;
        Vector3 center = manager.transform.position;

        // 1. Alanın dışındaysa merkeze dön
        Vector3 toCenter = center - transform.position;
        toCenter.y = 0f;
        if (toCenter.magnitude > manager.areaRadius)
            FlockBehaviors.Accumulate(ref total, ref budget, SteeringBehaviors.Seek(vehicle, center));

        // Oyuncudan kaç (Flee, panik mesafesinin dışında sıfır döndürür)
        FlockBehaviors.Accumulate(ref total, ref budget,
            SteeringBehaviors.Flee(vehicle, manager.player.position, panicDistance) * fleeWeight);

        // Kurttan kaç: sürü kurallarından önce gelir, bütçeden önce o harcar
        if (manager.wolf != null)
        {
            FlockBehaviors.Accumulate(ref total, ref budget,
                SteeringBehaviors.Flee(vehicle, manager.wolf.position, wolfPanicDistance) * fleeWeight);
        }

        // 2-4. Sürü kuralları
        FlockBehaviors.Accumulate(ref total, ref budget,
            FlockBehaviors.Separation(vehicle, neighbors) * separationWeight);
        FlockBehaviors.Accumulate(ref total, ref budget,
            FlockBehaviors.Alignment(vehicle, neighbors) * alignmentWeight);
        FlockBehaviors.Accumulate(ref total, ref budget,
            FlockBehaviors.Cohesion(vehicle, neighbors) * cohesionWeight);

        vehicle.Force = total;
    }
}
