using UnityEngine;

[DefaultExecutionOrder(-100)]
public class PlataformaMovel : MonoBehaviour
{
    [SerializeField] private float amplitude = 0.55f;
    [SerializeField] private float velocidade = 1.4f;
    [SerializeField] private float fase;
    [SerializeField] private bool vertical;
    [SerializeField] private Transform[] acompanhantes;

    private Rigidbody2D corpo;
    private Collider2D superficie;
    private Rigidbody2D passageiro;
    private Collider2D colisorPassageiro;
    private Vector2 origem;
    private float tempo;

    private void Awake()
    {
        corpo = gameObject.AddComponent<Rigidbody2D>();
        corpo.bodyType = RigidbodyType2D.Kinematic;
        corpo.interpolation = RigidbodyInterpolation2D.Interpolate;
        superficie = GetComponent<Collider2D>();
        origem = corpo.position;
        foreach (Transform item in acompanhantes)
            if (item != null)
                item.SetParent(transform, true);
    }

    private void FixedUpdate()
    {
        tempo += Time.fixedDeltaTime;
        float deslocamento = amplitude * (Mathf.Sin(tempo * velocidade + fase) - Mathf.Sin(fase));
        Vector2 destino = origem + (vertical ? Vector2.up : Vector2.right) * deslocamento;
        Vector2 delta = destino - corpo.position;
        if (passageiro != null && colisorPassageiro != null &&
            colisorPassageiro.bounds.min.y >= superficie.bounds.max.y - 0.18f)
            passageiro.position += delta;
        corpo.MovePosition(destino);
    }

    private void OnCollisionStay2D(Collision2D colisao)
    {
        if (colisao.collider.CompareTag("Player") &&
            colisao.collider.bounds.min.y >= superficie.bounds.max.y - 0.18f)
        {
            passageiro = colisao.rigidbody;
            colisorPassageiro = colisao.collider;
        }
    }

    private void OnCollisionExit2D(Collision2D colisao)
    {
        if (colisao.collider == colisorPassageiro)
        {
            passageiro = null;
            colisorPassageiro = null;
        }
    }
}
