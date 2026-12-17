// Assets/Scenes/Hafta9_Uygulama_Ders/Scripts/Vehicle.cs
using UnityEngine;

// Buckland'ın araç modeli: kuvvet -> ivme -> hız -> konum
// Kuvveti karar katmanı ayarlar; araç her fizik adımında uygular
[DefaultExecutionOrder(100)]
public class Vehicle : MonoBehaviour
{
    [Header("Araç özellikleri")]
    public float mass = 0.25f;
    public float maxSpeed = 5f;
    public float maxForce = 10f;
    [Tooltip("Oyun başladığında aracın hızı (m/sn)")]
    public Vector3 startVelocity = Vector3.zero;

    public Vector3 Velocity { get; private set; }

    // Karar katmanı her fizik adımında bu kuvveti ayarlar
    public Vector3 Force { get; set; }

    CharacterController cc;   // varsa duvarlardan geçmeden hareket ederiz

    void Awake()
    {
        cc = GetComponent<CharacterController>();
        Velocity = new Vector3(startVelocity.x, 0f, startVelocity.z);
    }

    void FixedUpdate()
    {
        float dt = Time.fixedDeltaTime;
        Vector3 force = new Vector3(Force.x, 0f, Force.z);                         // hareket XZ düzleminde
        force = Vector3.ClampMagnitude(force, maxForce);                            // 1. kuvveti sınırla
        Vector3 acceleration = force / mass;                                        // 2. a = F / m
        Velocity = Vector3.ClampMagnitude(Velocity + acceleration * dt, maxSpeed);  // 3. hız
        if (cc != null) cc.Move(Velocity * dt);                                     // 4. konum: duvara çarpar, kayar
        else transform.position += Velocity * dt;                                   //    çarpıştırıcı yoksa doğrudan
        if (Velocity.sqrMagnitude > 0.0001f)                                        // hız 0,01'den büyükse
            transform.forward = Velocity.normalized;                                // yön = hızın yönü
    }
}
