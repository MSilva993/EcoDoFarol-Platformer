using UnityEngine;

[RequireComponent(typeof(PlayerMovement), typeof(Animator))]
public class AnimacaoJogador : MonoBehaviour
{
    private PlayerMovement movimento;
    private Rigidbody2D corpo;
    private SpriteRenderer desenho;
    private Animator animador;
    private string estadoAtual;

    private void Awake()
    {
        movimento = GetComponent<PlayerMovement>();
        corpo = GetComponent<Rigidbody2D>();
        desenho = GetComponent<SpriteRenderer>();
        animador = GetComponent<Animator>();
        RuntimeAnimatorController controlador = Resources.Load<RuntimeAnimatorController>("AnimacoesFarol/Jogador");
        if (controlador != null) animador.runtimeAnimatorController = controlador;
    }

    private void LateUpdate()
    {
        if (movimento.Direcao != 0) desenho.flipX = movimento.Direcao < 0;
        string estado = movimento.EstaEscalando ? "Climb" :
            !movimento.NoChao ? (corpo.linearVelocity.y > 0.1f ? "Jump" : "Fall") :
            Mathf.Abs(movimento.Direcao) > 0.01f ? "Run" : "Idle";
        animador.speed = estado == "Run" && !movimento.Correndo ? 0.68f : 1f;
        if (estado == estadoAtual || animador.runtimeAnimatorController == null) return;
        estadoAtual = estado;
        animador.Play(estado, 0, 0f);
    }
}
