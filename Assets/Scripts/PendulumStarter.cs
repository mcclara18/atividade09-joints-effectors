using UnityEngine;

/// <summary>
/// Aplica um leve impulso inicial (e mantém o movimento suave em demonstrações de pêndulo/mola)
/// para que o exemplo fique imediatamente visível ao clicar em Play.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class PendulumStarter : MonoBehaviour
{
    public Vector2 initialImpulse = new Vector2(4.5f, 0f);
    public bool keepAlive = true;
    public float minSpeedThreshold = 0.35f;
    public float nudgeForce = 2.5f;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        rb.AddForce(initialImpulse, ForceMode2D.Impulse);
    }

    private void FixedUpdate()
    {
        if (!keepAlive) return;

#if UNITY_6000_0_OR_NEWER
        float speed = rb.linearVelocity.magnitude;
#else
        float speed = rb.velocity.magnitude;
#endif
        if (speed < minSpeedThreshold)
        {
            Vector2 dir = initialImpulse.sqrMagnitude > 0.001f ? initialImpulse.normalized : Vector2.right;
            rb.AddForce(dir * nudgeForce, ForceMode2D.Force);
        }
    }
}
