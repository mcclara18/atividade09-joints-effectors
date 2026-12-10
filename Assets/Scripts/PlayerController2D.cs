using UnityEngine;

/// <summary>
/// Controlador 2D simples para interagir com todos os Joints 2D e Effectors 2D da cena.
/// Preserva forças externas (esteira, vento, ímã) quando o jogador não está se movendo.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController2D : MonoBehaviour
{
    [Header("Movimentação")]
    public float moveSpeed = 7.5f;
    public float acceleration = 45f;
    public float groundDeceleration = 30f;
    public float jumpForce = 11.5f;

    [Header("Interação (Soltar Caixas)")]
    public Sprite crateSprite;
    public Vector3 spawnOffset = new Vector3(0f, 1.3f, 0f);

    private Rigidbody2D rb;
    private float moveInput;
    private bool jumpRequested;
    private bool isGrounded;
    private int externalEffectorContacts;
    private float coyoteTimer;

    private const float CoyoteDuration = 0.12f;

    private Vector2 Velocity
    {
        get
        {
#if UNITY_6000_0_OR_NEWER
            return rb.linearVelocity;
#else
            return rb.velocity;
#endif
        }
        set
        {
#if UNITY_6000_0_OR_NEWER
            rb.linearVelocity = value;
#else
            rb.velocity = value;
#endif
        }
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        moveInput = Input.GetAxisRaw("Horizontal");

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
        {
            jumpRequested = true;
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            SpawnTestCrate();
        }

        if (isGrounded)
            coyoteTimer = CoyoteDuration;
        else
            coyoteTimer -= Time.deltaTime;
    }

    private void FixedUpdate()
    {
        Vector2 vel = Velocity;

        if (Mathf.Abs(moveInput) > 0.01f)
        {
            float targetSpeed = moveInput * moveSpeed;
            float speedDiff = targetSpeed - vel.x;
            float forceX = speedDiff * acceleration * 0.25f;
            rb.AddForce(new Vector2(forceX, 0f), ForceMode2D.Force);
        }
        else if (isGrounded && externalEffectorContacts <= 0)
        {
            // Desacelera suavemente no chão normal, sem travar esteiras ou campos de força
            vel.x = Mathf.MoveTowards(vel.x, 0f, groundDeceleration * Time.fixedDeltaTime);
            Velocity = vel;
        }

        if (jumpRequested)
        {
            jumpRequested = false;
            if (coyoteTimer > 0f || externalEffectorContacts > 0)
            {
                Vector2 v = Velocity;
                v.y = 0f;
                Velocity = v;
                rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
                coyoteTimer = 0f;
                isGrounded = false;
            }
        }

        // Reseta isGrounded a cada passo físico; OnCollisionStay2D atualiza quando há apoio abaixo
        isGrounded = false;
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y > 0.45f)
            {
                isGrounded = true;
                break;
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.GetComponent<SurfaceEffector2D>() != null)
            externalEffectorContacts++;
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.GetComponent<SurfaceEffector2D>() != null)
            externalEffectorContacts = Mathf.Max(0, externalEffectorContacts - 1);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent<AreaEffector2D>() != null || other.GetComponent<PointEffector2D>() != null)
            externalEffectorContacts++;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<AreaEffector2D>() != null || other.GetComponent<PointEffector2D>() != null)
            externalEffectorContacts = Mathf.Max(0, externalEffectorContacts - 1);
    }

    public void TeleportTo(Vector3 targetPos)
    {
        transform.position = targetPos;
        Velocity = Vector2.zero;
        rb.angularVelocity = 0f;
        externalEffectorContacts = 0;
    }

    public void SpawnTestCrate()
    {
        GameObject crate = new GameObject("CaixaTeste");
        crate.transform.position = transform.position + spawnOffset;
        crate.transform.localScale = new Vector3(0.65f, 0.65f, 1f);

        SpriteRenderer sr = crate.AddComponent<SpriteRenderer>();
        sr.sprite = crateSprite != null ? crateSprite : GetComponent<SpriteRenderer>()?.sprite;
        sr.color = new Color(0.96f, 0.76f, 0.28f, 1f);
        sr.sortingOrder = 5;

        crate.AddComponent<BoxCollider2D>();
        Rigidbody2D crateRb = crate.AddComponent<Rigidbody2D>();
        crateRb.mass = 0.7f;
#if UNITY_6000_0_OR_NEWER
        crateRb.linearDamping = 0.2f;
#else
        crateRb.drag = 0.2f;
#endif
        Destroy(crate, 20f);
    }
}
