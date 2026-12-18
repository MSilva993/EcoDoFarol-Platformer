using TMPro;
using UnityEngine;
using UnityEngine.UI;

public static class InterfaceFarol
{
    private static TMP_FontAsset fonte;
    public static TMP_FontAsset Fonte
    {
        get
        {
            if (fonte == null)
            {
                Font origem = Resources.Load<Font>("UI/Exo2-Bold");
                if (origem != null)
                {
                    fonte = TMP_FontAsset.CreateFontAsset(origem);
                    fonte.name = "Exo 2 Farol";
                }
            }
            return fonte;
        }
    }

    public static RectTransform Imagem(Transform pai, string nome, Color cor)
    {
        GameObject obj = new GameObject(nome, typeof(RectTransform), typeof(Image));
        RectTransform r = (RectTransform)obj.transform;
        r.SetParent(pai, false);
        Image imagem = obj.GetComponent<Image>();
        imagem.color = cor;
        imagem.raycastTarget = false;
        return r;
    }

    public static void Caixa(RectTransform r, Vector2 ancora, Vector2 pos, Vector2 tamanho)
    {
        r.anchorMin = r.anchorMax = ancora;
        r.pivot = new Vector2(.5f, .5f);
        r.anchoredPosition = pos;
        r.sizeDelta = tamanho;
    }

    public static TextMeshProUGUI Texto(Transform pai, string mensagem, float tamanho, Color cor)
    {
        GameObject obj = new GameObject("Texto", typeof(RectTransform), typeof(TextMeshProUGUI));
        obj.transform.SetParent(pai, false);
        TextMeshProUGUI t = obj.GetComponent<TextMeshProUGUI>();
        if (Fonte != null) t.font = Fonte;
        t.text = mensagem;
        t.fontSize = tamanho;
        t.color = cor;
        t.alignment = TextAlignmentOptions.Center;
        t.raycastTarget = false;
        return t;
    }

    public static void PrepararContador(TMP_Text texto)
    {
        if (texto == null || texto.canvas == null) return;
        Transform canvas = texto.canvas.transform;
        RectTransform fundo = Imagem(canvas, "MolduraCristais", new Color(.88f, .67f, .30f, .95f));
        Caixa(fundo, new Vector2(.5f, 1), new Vector2(0, -42), new Vector2(306, 54));
        RectTransform interno = Imagem(fundo, "Fundo", new Color(.075f, .065f, .15f, .96f));
        interno.anchorMin = Vector2.zero;
        interno.anchorMax = Vector2.one;
        interno.offsetMin = new Vector2(2, 2);
        interno.offsetMax = new Vector2(-2, -2);
        texto.transform.SetParent(canvas, false);
        Caixa(texto.rectTransform, new Vector2(.5f, 1), new Vector2(0, -42), new Vector2(294, 48));
        texto.transform.SetAsLastSibling();
        if (Fonte != null) texto.font = Fonte;
        texto.fontSize = 30;
        texto.color = new Color(1, .86f, .52f);
        texto.alignment = TextAlignmentOptions.Center;
        texto.enableAutoSizing = true;
        texto.fontSizeMin = 18;
        texto.fontSizeMax = 30;
        texto.raycastTarget = false;
    }
}
