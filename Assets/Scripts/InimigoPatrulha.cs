using System.Collections;
using UnityEngine;

public class InimigoPatrulha : MonoBehaviour
{
    [SerializeField] private float distancia = 0.55f;
    [SerializeField] private float velocidade = 1.5f;
    [SerializeField] private float impulso = 8f;
    private Rigidbody2D corpo;
    private Collider2D area;
    private Vector2 origem;
    private float tempo;
    private bool derrotado;
    private Animator animador;

    private void Awake()
    {
        area = GetComponent<Collider2D>();
        area.isTrigger = true;
        corpo = gameObject.AddComponent<Rigidbody2D>();
        corpo.bodyType = RigidbodyType2D.Kinematic;
        corpo.interpolation = RigidbodyInterpolation2D.Interpolate;
        origem = corpo.position;
        animador = GetComponent<Animator>();
        if (animador == null) animador = gameObject.AddComponent<Animator>();
        RuntimeAnimatorController controlador = Resources.Load<RuntimeAnimatorController>("AnimacoesFarol/Slime");
        if (controlador != null)
        {
            animador.runtimeAnimatorController = controlador;
            animador.Play("Walk", 0, 0f);
        }
    }

    private void FixedUpdate()
    {
        if (derrotado) return;
        tempo += Time.fixedDeltaTime;
        corpo.MovePosition(origem + Vector2.right * (distancia * Mathf.Sin(tempo * velocidade)));
    }

    private IEnumerator Desaparecer()
    {
        if (animador != null && animador.runtimeAnimatorController != null)
            animador.Play("Death", 0, 0f);
        yield return new WaitForSeconds(.5f);
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D outro) => Interagir(outro);
    private void OnTriggerStay2D(Collider2D outro) => Interagir(outro);

    private void Interagir(Collider2D outro)
    {
        if (derrotado || !outro.CompareTag("Player")) return;
        PlayerHealth vida = outro.GetComponent<PlayerHealth>();
        Rigidbody2D jogador = outro.attachedRigidbody;
        if (vida == null || jogador == null || vida.SemVidas) return;
        bool pisou = jogador.linearVelocity.y < -0.5f &&
                     outro.bounds.min.y >= area.bounds.center.y;
        if (pisou)
        {
            derrotado = true;
            area.enabled = false;
            jogador.linearVelocity = new Vector2(jogador.linearVelocity.x, impulso);
            AudioFarol.Tocar(EfeitoFarol.Inimigo);
            PontosFarol.Adicionar(200);
            EfeitoVisualFarol.Explodir(transform.position, new Color(.55f, 1f, .45f), 12);
            StartCoroutine(Desaparecer());
        }
        else
        {
            vida.PerderVida();
        }
    }
}
