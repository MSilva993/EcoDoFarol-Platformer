using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TempoFase : MonoBehaviour
{
    private const float Duracao = 30f;
    private float restante = Duracao;
    private bool ativo = true;
    private bool pausandoIntroducao;
    private float escalaAnterior;
    private PlayerMovement movimento;
    private bool movimentoAtivo;
    private TMP_Text texto;
    private PlayerHealth jogador;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Iniciar()
    {
        SceneManager.sceneLoaded -= AoCarregar;
        SceneManager.sceneLoaded += AoCarregar;
        CriarContador();
    }

    private static void AoCarregar(Scene cena, LoadSceneMode modo) => CriarContador();

    private static void CriarContador()
    {
        if (!SceneManager.GetActiveScene().name.StartsWith("Fase0")) return;
        if (FindFirstObjectByType<TempoFase>() != null) return;
        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null) return;
        RectTransform moldura = InterfaceFarol.Imagem(canvas.transform, "MolduraTempo", new Color(.88f, .67f, .30f, .95f));
        moldura.anchorMin = moldura.anchorMax = new Vector2(1, 1);
        moldura.pivot = new Vector2(1, 1);
        moldura.anchoredPosition = new Vector2(-16, -15);
        moldura.sizeDelta = new Vector2(178, 54);
        RectTransform fundo = InterfaceFarol.Imagem(moldura, "Fundo", new Color(.075f, .065f, .15f, .96f));
        fundo.anchorMin = Vector2.zero;
        fundo.anchorMax = Vector2.one;
        fundo.offsetMin = new Vector2(2, 2);
        fundo.offsetMax = new Vector2(-2, -2);
        TextMeshProUGUI label = InterfaceFarol.Texto(canvas.transform, "Tempo: 30", 30, Color.white);
        RectTransform rect = label.rectTransform;
        rect.anchorMin = rect.anchorMax = new Vector2(1, 1);
        rect.pivot = new Vector2(1, 1);
        rect.anchoredPosition = new Vector2(-20, -18);
        rect.sizeDelta = new Vector2(170, 48);
        label.alignment = TextAlignmentOptions.Center;
        TempoFase contador = label.gameObject.AddComponent<TempoFase>();
        contador.texto = label;
        contador.jogador = FindFirstObjectByType<PlayerHealth>();
        if (SceneManager.GetActiveScene().name == "Fase01_Praia")
            contador.StartCoroutine(contador.Apresentar(canvas));
    }

    private IEnumerator Apresentar(Canvas canvas)
    {
        escalaAnterior = Time.timeScale;
        pausandoIntroducao = true;
        Time.timeScale = 0;
        movimento = FindFirstObjectByType<PlayerMovement>();
        if (movimento != null)
        {
            movimentoAtivo = movimento.enabled;
            movimento.enabled = false;
        }

        RectTransform tela = InterfaceFarol.Imagem(canvas.transform, "Apresentacao", new Color(.035f, .045f, .10f, .82f));
        tela.anchorMin = Vector2.zero;
        tela.anchorMax = Vector2.one;
        tela.offsetMin = tela.offsetMax = Vector2.zero;
        RectTransform moldura = InterfaceFarol.Imagem(tela, "Cartao", new Color(.88f, .66f, .29f, 1));
        float largura = Mathf.Min(660, canvas.pixelRect.width / canvas.scaleFactor - 36);
        InterfaceFarol.Caixa(moldura, new Vector2(.5f, .5f), Vector2.zero, new Vector2(largura, 280));
        RectTransform fundo = InterfaceFarol.Imagem(moldura, "Fundo", new Color(.075f, .065f, .15f, 1));
        fundo.anchorMin = Vector2.zero;
        fundo.anchorMax = Vector2.one;
        fundo.offsetMin = new Vector2(2, 2);
        fundo.offsetMax = new Vector2(-2, -2);
        TextMeshProUGUI titulo = InterfaceFarol.Texto(fundo, "DIÁRIO DO EXPLORADOR", 25, new Color(1, .81f, .42f));
        InterfaceFarol.Caixa(titulo.rectTransform, new Vector2(.5f, .5f), new Vector2(0, 98), new Vector2(largura - 32, 40));
        TextMeshProUGUI fala = InterfaceFarol.Texto(fundo,
            "Em cada fase, 3 cristais abrem o portal. Com 4, posso ganhar uma vida no baú. Se tocar num inimigo, perco uma vida! Tenho 30 segundos para chegar à saída e reativar o Farol.",
            25, Color.white);
        InterfaceFarol.Caixa(fala.rectTransform, new Vector2(.5f, .5f), new Vector2(0, 3), new Vector2(largura - 52, 140));
        fala.enableAutoSizing = true;
        fala.fontSizeMin = 18;
        fala.fontSizeMax = 25;
        TextMeshProUGUI inicio = InterfaceFarol.Texto(fundo, "", 19, new Color(.71f, .84f, 1));
        InterfaceFarol.Caixa(inicio.rectTransform, new Vector2(.5f, .5f), new Vector2(0, -105), new Vector2(largura - 32, 34));
        inicio.text = "Pressione Enter para começar";
        while (!Input.GetKeyDown(KeyCode.Return) && !Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            yield return null;
        }
        Destroy(tela.gameObject);
        Restaurar();
    }

    private void Restaurar()
    {
        if (!pausandoIntroducao) return;
        Time.timeScale = escalaAnterior;
        if (movimento != null) movimento.enabled = movimentoAtivo;
        pausandoIntroducao = false;
    }

    private void OnDestroy() => Restaurar();

    private void Update()
    {
        if (!ativo || pausandoIntroducao || (jogador != null && jogador.SemVidas)) return;
        restante = Mathf.Max(0, restante - Time.deltaTime);
        if (texto != null)
        {
            texto.text = "Tempo: " + Mathf.CeilToInt(restante);
            texto.color = restante <= 10 ? new Color(1f, .4f, .3f) : Color.white;
        }
        if (restante <= 0)
        {
            ativo = false;
            StartCoroutine(Reiniciar());
        }
    }

    private IEnumerator Reiniciar()
    {
        if (texto != null) texto.text = "Tempo esgotado!";
        yield return new WaitForSeconds(.8f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void Concluir() => ativo = false;
}
