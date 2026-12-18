using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PontosFarol : MonoBehaviour
{
    private static int pontos;
    private static int pontosInicio;
    private static string cenaAtual;
    private static TMP_Text texto;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Limpar()
    {
        pontos = pontosInicio = 0;
        cenaAtual = null;
        texto = null;
        SceneManager.sceneLoaded -= AoCarregar;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Registrar() => SceneManager.sceneLoaded += AoCarregar;

    private static void AoCarregar(Scene cena, LoadSceneMode modo)
    {
        if (!cena.name.StartsWith("Fase0")) return;
        if (cena.name == "Fase01_Praia") pontos = pontosInicio = 0;
        else if (cenaAtual == cena.name) pontos = pontosInicio;
        else pontosInicio = pontos;
        cenaAtual = cena.name;
        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null) return;
        TextMeshProUGUI label = InterfaceFarol.Texto(canvas.transform, "Pontos: " + pontos, 22,
            new Color(1f, .86f, .52f));
        label.gameObject.name = "Pontuacao";
        InterfaceFarol.Caixa(label.rectTransform, new Vector2(.5f, 1), new Vector2(0, -88), new Vector2(250, 36));
        texto = label;
    }

    public static void Adicionar(int quantidade)
    {
        pontos += quantidade;
        if (texto != null) texto.text = "Pontos: " + pontos;
    }
}
