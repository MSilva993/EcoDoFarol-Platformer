using System.Collections;
using UnityEngine;

public class BauVida : MonoBehaviour
{
    [SerializeField] private Sprite[] abertura;
    [SerializeField] private Sprite coracao;
    private SpriteRenderer desenho;
    private Collider2D area;
    private Vector3 escala;
    private bool revelado;
    private bool aberto;

    private void Awake()
    {
        desenho = GetComponent<SpriteRenderer>();
        area = GetComponent<Collider2D>();
        escala = transform.localScale;
        desenho.enabled = false;
        area.enabled = false;
    }

    public void Revelar()
    {
        if (revelado) return;
        revelado = true;
        StartCoroutine(Aparecer());
    }

    private IEnumerator Aparecer()
    {
        desenho.enabled = true;
        float tempo = 0f;
        while (tempo < 0.35f)
        {
            tempo += Time.deltaTime;
            float t = Mathf.Clamp01(tempo / 0.35f);
            float tamanho = Mathf.Lerp(0.1f, 1f, t) + 0.18f * Mathf.Sin(t * Mathf.PI);
            transform.localScale = escala * tamanho;
            yield return null;
        }
        transform.localScale = escala;
        area.enabled = true;
    }

    private void OnTriggerEnter2D(Collider2D outro)
    {
        if (!revelado || aberto || !outro.CompareTag("Player")) return;
        PlayerHealth vida = outro.GetComponent<PlayerHealth>();
        if (vida == null || vida.SemVidas) return;
        aberto = true;
        area.enabled = false;
        StartCoroutine(Abrir(vida));
    }

    private IEnumerator Abrir(PlayerHealth vida)
    {
        if (abertura != null)
        {
            foreach (Sprite quadro in abertura)
            {
                if (quadro != null) desenho.sprite = quadro;
                yield return new WaitForSeconds(0.09f);
            }
        }
        GameObject premio = new GameObject("CoracaoDoBau");
        SpriteRenderer imagem = premio.AddComponent<SpriteRenderer>();
        imagem.sprite = coracao;
        imagem.sortingOrder = 20;
        premio.transform.localScale = Vector3.one * 1.8f;
        Vector3 inicio = transform.position + Vector3.up * 0.35f;
        float tempo = 0f;
        while (tempo < 1f && vida != null && !vida.SemVidas)
        {
            tempo += Time.deltaTime;
            float t = Mathf.Clamp01(tempo);
            premio.transform.position = Vector3.Lerp(inicio, vida.transform.position, t)
                + Vector3.up * (1.1f * Mathf.Sin(t * Mathf.PI));
            yield return null;
        }
        if (vida != null && !vida.SemVidas) vida.GanharVida();
        Destroy(premio);
    }
}
