// Assets/Scenes/Hafta9_Uygulama_Ders/Scripts/PlayerMove.cs
// Oyuncu: Input System'deki Player/Move eylemiyle (WASD / sol çubuk) dünya eksenlerinde yürür.
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMove : MonoBehaviour
{
    public float speed = 5f;          // m/sn (koyunlar 3 m/sn: oyuncu sürüyü yakalayabilsin)
    public float turnSpeed = 10f;     // t = 1 − e^(−k·Δt)
    public float gravity = -20f;

    CharacterController cc;
    InputAction move;
    float verticalSpeed;

    void Awake()
    {
        cc = GetComponent<CharacterController>();
        move = InputSystem.actions.FindAction("Player/Move");
    }

    void Update()
    {
        float dt = Time.deltaTime;
        Vector2 input = move != null ? move.ReadValue<Vector2>() : Vector2.zero;
        Vector3 dir = Vector3.ClampMagnitude(new Vector3(input.x, 0f, input.y), 1f);

        if (dir.sqrMagnitude > 0.001f)
        {
            float t = 1f - Mathf.Exp(-turnSpeed * dt);
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), t);
        }

        if (cc.isGrounded && verticalSpeed < 0f) verticalSpeed = -2f;   // zemine bastır
        verticalSpeed += gravity * dt;
        cc.Move((dir * speed + Vector3.up * verticalSpeed) * dt);
    }
}
