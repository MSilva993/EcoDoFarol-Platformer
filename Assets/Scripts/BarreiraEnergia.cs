using UnityEngine;

public class BarreiraEnergia : MonoBehaviour
{
    [SerializeField] private float ligada = 1.8f;
    [SerializeField] private float desligada = 1.7f;
    [SerializeField] private float fase = 0.5f;
    private SpriteRenderer desenho;
    private Collider2D area;
    private float tempo;

    private void Awake()
    {
        desenho = GetComponent<SpriteRenderer>();
        area = GetComponent<Collider2D>();
        tempo = fase;
        Atualizar();
    }

    private void Update()
    {
        tempo += Time.deltaTime;
        Atualizar();
    }

    private void Atualizar()
    {
        float ciclo = Mathf.Repeat(tempo, ligada + desligada);
        bool ativa = ciclo < ligada;
        area.enabled = ativa;
        float brilho = ativa ? 0.83f + 0.17f * Mathf.Sin(Time.time * 18f) :
            ciclo > ligada + desligada - 0.45f ? 0.4f : 0.15f;
        desenho.color = new Color(1f, 1f, 1f, brilho);
    }

    private void OnTriggerEnter2D(Collider2D outro)
    {
        if (outro.CompareTag("Player"))
        {
            AudioFarol.Tocar(EfeitoFarol.Energia);
            outro.GetComponent<PlayerHealth>()?.PerderVida(false);
        }
    }
}
