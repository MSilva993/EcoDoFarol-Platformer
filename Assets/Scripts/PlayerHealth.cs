using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private TMP_Text textoVidas;
    [SerializeField] private int vidasIniciais = 3;
    [SerializeField] private int vidasMaximas = 4;
    [SerializeField] private GameObject[] coracoes;
    private static int? vidasProximaCena;
    private int vidas;
    public bool SemVidas => vidas <= 0;
    private Vector3 posicaoInicial;
    private Rigidbody2D rb;
    private PlayerMovement movimento;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        movimento = GetComponent<PlayerMovement>();
        posicaoInicial = transform.position;
        vidas = Mathf.Clamp(vidasProximaCena ?? vidasIniciais, 1, vidasMaximas);
        vidasProximaCena = null;
        PrepararCoracoes();
        AtualizarTexto();
    }

    private void PrepararCoracoes()
    {
        if (vidasMaximas != 4 || coracoes == null || coracoes.Length != 3 ||
            coracoes[1] == null || coracoes[2] == null) return;
        RectTransform segundo = coracoes[1].GetComponent<RectTransform>();
        RectTransform terceiro = coracoes[2].GetComponent<RectTransform>();
        if (segundo == null || terceiro == null) return;
        GameObject quarto = Instantiate(coracoes[2], coracoes[2].transform.parent);
        quarto.name = "Coracao_04";
        ((RectTransform)quarto.transform).anchoredPosition =
            terceiro.anchoredPosition + (terceiro.anchoredPosition - segundo.anchoredPosition);
        System.Array.Resize(ref coracoes, 4);
        coracoes[3] = quarto;
    }

    public void PrepararProximaFase() => vidasProximaCena = vidas;

    private void Update()
    {
        if (vidas > 0 && transform.position.y < -5f) PerderVida();
        if (vidas <= 0 && Input.GetKeyDown(KeyCode.R))
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void PerderVida(bool tocarSom = true)
    {
        if (vidas <= 0) return;
        vidas--;
        if (tocarSom) AudioFarol.Tocar(EfeitoFarol.Dano);
        AtualizarTexto();
        if (vidas <= 0)
        {
            if (textoVidas != null) textoVidas.text = "Fim de jogo! Aperte R";
            if (movimento != null) movimento.enabled = false;
            rb.linearVelocity = Vector2.zero;
            return;
        }
        rb.linearVelocity = Vector2.zero;
        rb.position = posicaoInicial;
    }

    public void GanharVida()
    {
        if (vidas <= 0 || vidas >= vidasMaximas) return;
        vidas++;
        AudioFarol.Tocar(EfeitoFarol.Vida);
        AtualizarTexto();
    }

    private void AtualizarTexto()
    {
        bool usarCoracoes = coracoes != null && coracoes.Length > 0;
        if (usarCoracoes)
            for (int i = 0; i < coracoes.Length; i++)
                if (coracoes[i] != null) coracoes[i].SetActive(i < vidas);
        if (textoVidas != null)
            textoVidas.text = usarCoracoes ? string.Empty : "Vidas: " + vidas;
    }
}
