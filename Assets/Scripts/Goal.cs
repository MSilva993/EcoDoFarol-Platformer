using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Goal : MonoBehaviour
{
    [SerializeField] private CrystalCounter contador;
    [SerializeField] private string proximaCena;
    private bool concluido;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (concluido || !other.CompareTag("Player")) return;
        if (SceneManager.GetActiveScene().name == "Fase03_Torre" &&
            other.GetComponent<PlayerMovement>() is PlayerMovement movimentoTorre &&
            !movimentoTorre.SubiuEscada)
        {
            contador.MostrarMensagem("Suba a escada para chegar ao portal!");
            return;
        }
        if (!contador.PortalLiberado)
        {
            contador.MostrarMensagem("Colete " + contador.Meta + " cristais!");
            return;
        }
        if (string.IsNullOrWhiteSpace(proximaCena))
        {
            concluido = true;
            AudioFarol.Tocar(EfeitoFarol.Vitoria);
            FindFirstObjectByType<TempoFase>()?.Concluir();
            PlayerMovement movimento = other.GetComponent<PlayerMovement>();
            if (movimento != null) movimento.enabled = false;
            Rigidbody2D corpo = other.attachedRigidbody;
            if (corpo != null)
            {
                corpo.linearVelocity = Vector2.zero;
                corpo.simulated = false;
            }
            AcenderFarol();
            StartCoroutine(MostrarParabens());
            return;
        }
        other.GetComponent<PlayerHealth>()?.PrepararProximaFase();
        SceneManager.LoadScene(proximaCena);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (SceneManager.GetActiveScene().name == "Fase03_Torre" &&
            other.GetComponent<PlayerMovement>() is PlayerMovement movimento &&
            movimento.SubiuEscada && contador.PortalLiberado)
            OnTriggerEnter2D(other);
    }

    private void AcenderFarol()
    {
        GameObject luz = new GameObject("LuzDoFarol");
        luz.transform.position = transform.position + Vector3.up * 1.15f;
        luz.AddComponent<FeixeFarol>().Iniciar();
    }

    private IEnumerator MostrarParabens()
    {
        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null) yield break;
        TMP_Text modelo = canvas.GetComponentInChildren<TMP_Text>(true);
        GameObject painel = new GameObject("ConclusaoDoFarol", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
        RectTransform rect = (RectTransform)painel.transform;
        rect.SetParent(canvas.transform, false);
        rect.anchorMin = rect.anchorMax = new Vector2(.5f, .5f);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(540, 168);
        Image fundo = painel.GetComponent<Image>();
        fundo.color = new Color(.08f, .065f, .17f, .94f);
        fundo.raycastTarget = false;
        CanvasGroup grupo = painel.GetComponent<CanvasGroup>();
        grupo.alpha = 0;
        grupo.blocksRaycasts = false;
        grupo.interactable = false;
        Linha(painel.transform, 76);
        Linha(painel.transform, -76);
        Texto(painel.transform, modelo, "Parabéns!", 52, 29, new Color(1f, .82f, .38f));
        Texto(painel.transform, modelo, "O Farol foi reativado.", 29, -32, Color.white);
        float t = 0;
        while (t < .55f)
        {
            t += Time.unscaledDeltaTime;
            float progresso = Mathf.Clamp01(t / .55f);
            grupo.alpha = progresso;
            rect.localScale = Vector3.one * Mathf.Lerp(.9f, 1f, progresso);
            yield return null;
        }
        grupo.alpha = 1;
        rect.localScale = Vector3.one;
    }

    private static void Linha(Transform pai, float y)
    {
        GameObject linha = new GameObject("Moldura", typeof(RectTransform), typeof(Image));
        RectTransform r = (RectTransform)linha.transform;
        r.SetParent(pai, false);
        r.anchorMin = r.anchorMax = new Vector2(.5f, .5f);
        r.anchoredPosition = new Vector2(0, y);
        r.sizeDelta = new Vector2(490, 2);
        Image imagem = linha.GetComponent<Image>();
        imagem.color = new Color(1f, .73f, .32f, .8f);
        imagem.raycastTarget = false;
    }

    private static void Texto(Transform pai, TMP_Text modelo, string mensagem, float tamanho, float y, Color cor)
    {
        GameObject objeto = new GameObject("Texto", typeof(RectTransform), typeof(TextMeshProUGUI));
        RectTransform r = (RectTransform)objeto.transform;
        r.SetParent(pai, false);
        r.anchorMin = r.anchorMax = new Vector2(.5f, .5f);
        r.anchoredPosition = new Vector2(0, y);
        r.sizeDelta = new Vector2(510, 65);
        TextMeshProUGUI texto = objeto.GetComponent<TextMeshProUGUI>();
        if (modelo != null) texto.font = modelo.font;
        texto.text = mensagem;
        texto.fontSize = tamanho;
        texto.alignment = TextAlignmentOptions.Center;
        texto.color = cor;
        texto.raycastTarget = false;
    }
}

public class FeixeFarol : MonoBehaviour
{
    private Material materialLuz;
    private Mesh malha;

    public void Iniciar()
    {
        materialLuz = new Material(Shader.Find("Sprites/Default"));
        malha = new Mesh();
        malha.vertices = new Vector3[] {
            new Vector3(-.12f, 0), new Vector3(0, 0), new Vector3(.12f, 0),
            new Vector3(-3.8f, 9), new Vector3(0, 9), new Vector3(3.8f, 9)
        };
        Color borda = new Color(1f, .84f, .43f, 0);
        malha.colors = new Color[] {
            borda, new Color(1f, .92f, .63f, .9f), borda,
            borda, new Color(1f, .83f, .42f, .28f), borda
        };
        malha.triangles = new int[] { 0, 3, 1, 1, 3, 4, 1, 4, 2, 2, 4, 5 };
        malha.RecalculateBounds();
        gameObject.AddComponent<MeshFilter>().sharedMesh = malha;
        MeshRenderer render = gameObject.AddComponent<MeshRenderer>();
        render.sharedMaterial = materialLuz;
        render.sortingOrder = -6;
    }

    private void Update()
    {
        transform.rotation = Quaternion.Euler(0, 0, 68f + 13f * Mathf.Sin(Time.unscaledTime * 1.5f));
    }

    private void OnDestroy()
    {
        if (materialLuz != null) Destroy(materialLuz);
        if (malha != null) Destroy(malha);
    }
}
