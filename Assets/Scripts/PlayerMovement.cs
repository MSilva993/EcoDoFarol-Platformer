using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float runSpeed = 9f;
    [SerializeField] private float jumpForce = 10f;

    private Rigidbody2D rb;
    private float horizontalInput;
    private float verticalInput;
    private readonly HashSet<Collider2D> apoios = new HashSet<Collider2D>();
    private bool isGrounded => apoios.Count > 0;
    private PhysicsMaterial2D materialJogador;
    private bool jumpRequested;
    private bool runRequested;
    private bool touchingLadder;
    private bool isClimbing;
    private float normalGravity;
    private Collider2D escadaAtual;
    private Collider2D plataformaEscada;
    private Collider2D corpoColisor;
    private bool saindoDaEscada;
    private Vector2 destinoEscada;
    public bool SubiuEscada { get; private set; }
    public bool NoChao => isGrounded;
    public bool EstaEscalando => isClimbing || saindoDaEscada;
    public bool Correndo => runRequested;
    public float Direcao => horizontalInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        normalGravity = rb.gravityScale;
        corpoColisor = GetComponent<Collider2D>();
        if (GetComponent<AnimacaoJogador>() == null) gameObject.AddComponent<AnimacaoJogador>();
        // Evita que o atrito segure o jogador nas laterais das plataformas.
        materialJogador = new PhysicsMaterial2D("Jogador sem atrito")
        {
            friction = 0f,
            bounciness = 0f
        };
        GetComponent<Collider2D>().sharedMaterial = materialJogador;
    }

    private void Update()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");
        runRequested = Input.GetKey(KeyCode.LeftShift);

        if (touchingLadder && Mathf.Abs(verticalInput) > 0.01f)
        {
            isClimbing = true;
        }

        if (Input.GetButtonDown("Jump") && (isGrounded || isClimbing))
        {
            jumpRequested = true;
            isClimbing = false;
        }
    }

    private void FixedUpdate()
    {
        float currentSpeed = runRequested ? runSpeed : moveSpeed;

        if (saindoDaEscada)
        {
            rb.gravityScale = 0;
            Vector2 pos = Vector2.MoveTowards(rb.position, destinoEscada, moveSpeed * Time.fixedDeltaTime);
            rb.MovePosition(pos);
            if (Vector2.Distance(pos, destinoEscada) < 0.01f)
            {
                saindoDaEscada = false;
                isClimbing = false;
                touchingLadder = false;
                escadaAtual = null;
                SubiuEscada = true;
                rb.gravityScale = normalGravity;
            }
            return;
        }

        if (isClimbing && verticalInput > 0 && plataformaEscada != null &&
            corpoColisor.bounds.min.y >= plataformaEscada.bounds.max.y + 0.02f)
        {
            Bounds plataforma = plataformaEscada.bounds;
            Bounds corpo = corpoColisor.bounds;
            float lado = escadaAtual != null && escadaAtual.bounds.center.x > plataforma.center.x ? 1f : -1f;
            float centroX = lado > 0 ? plataforma.max.x - corpo.extents.x - 0.08f
                                     : plataforma.min.x + corpo.extents.x + 0.08f;
            destinoEscada = rb.position + new Vector2(
                centroX - corpo.center.x, plataforma.max.y + 0.04f - corpo.min.y);
            saindoDaEscada = true;
            rb.linearVelocity = Vector2.zero;
            return;
        }

        if (isClimbing)
        {
            rb.gravityScale = 0f;
            rb.linearVelocity = new Vector2(
                horizontalInput * currentSpeed,
                verticalInput * moveSpeed
            );
            return;
        }

        rb.gravityScale = normalGravity;
        rb.linearVelocity = new Vector2(
            horizontalInput * currentSpeed,
            rb.linearVelocity.y
        );

        if (jumpRequested)
        {
            AudioFarol.Tocar(EfeitoFarol.Pulo);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpRequested = false;
            apoios.Clear();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision) => AtualizarApoio(collision);
    private void OnCollisionStay2D(Collision2D collision) => AtualizarApoio(collision);

    private void AtualizarApoio(Collision2D collision)
    {
        Collider2D superficie = collision.collider;
        if (!superficie.CompareTag("Ground")) return;
        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y > 0.55f)
            {
                apoios.Add(superficie);
                return;
            }
        }
        apoios.Remove(superficie);
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        apoios.Remove(collision.collider);
    }

    private void OnDestroy()
    {
        if (materialJogador != null) Destroy(materialJogador);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ladder"))
        {
            touchingLadder = true;
            escadaAtual = other;
            if (other.name == "Escada_Torre")
            {
                GameObject patamar = GameObject.Find("Patamar_Portal_Torre");
                plataformaEscada = patamar != null ? patamar.GetComponent<Collider2D>() : null;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Ladder"))
        {
            if (saindoDaEscada) return;
            touchingLadder = false;
            escadaAtual = null;
            plataformaEscada = null;
            isClimbing = false;
            rb.gravityScale = normalGravity;
        }
    }
}