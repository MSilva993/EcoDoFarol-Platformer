using UnityEngine;

public class EfeitoVisualFarol : MonoBehaviour
{
    private static Sprite estrela;
    private SpriteRenderer desenho;
    private Vector2 velocidade;
    private float vida;
    private float duracao;
    private Color cor;

    private static Sprite Estrela()
    {
        if (estrela != null) return estrela;
        Texture2D textura = new Texture2D(9, 9, TextureFormat.RGBA32, false);
        textura.filterMode = FilterMode.Point;
        for (int y = 0; y < 9; y++)
            for (int x = 0; x < 9; x++)
            {
                int dx = Mathf.Abs(x - 4), dy = Mathf.Abs(y - 4);
                bool cheio = dx + dy <= 2 || (dx == 0 && dy <= 4) || (dy == 0 && dx <= 4);
                textura.SetPixel(x, y, cheio ? Color.white : Color.clear);
            }
        textura.Apply();
        estrela = Sprite.Create(textura, new Rect(0, 0, 9, 9), new Vector2(.5f, .5f), 32);
        return estrela;
    }

    public static void Explodir(Vector3 posicao, Color cor, int quantidade)
    {
        for (int i = 0; i < quantidade; i++)
        {
            GameObject obj = new GameObject("Brilho");
            obj.transform.position = posicao;
            EfeitoVisualFarol p = obj.AddComponent<EfeitoVisualFarol>();
            p.Iniciar(cor, i, quantidade);
        }
    }

    private void Iniciar(Color tonalidade, int indice, int total)
    {
        desenho = gameObject.AddComponent<SpriteRenderer>();
        desenho.sprite = Estrela();
        desenho.sortingOrder = 40;
        cor = tonalidade;
        float angulo = (indice * 2f * Mathf.PI / total) + Random.Range(-.18f, .18f);
        velocidade = new Vector2(Mathf.Cos(angulo), Mathf.Sin(angulo)) * Random.Range(1.2f, 2.5f) + Vector2.up;
        duracao = Random.Range(.42f, .65f);
        transform.localScale = Vector3.one * Random.Range(.65f, 1.15f);
    }

    private void Update()
    {
        vida += Time.deltaTime;
        if (vida >= duracao) { Destroy(gameObject); return; }
        velocidade += Vector2.down * (4f * Time.deltaTime);
        transform.position += (Vector3)(velocidade * Time.deltaTime);
        float restante = 1f - vida / duracao;
        desenho.color = new Color(cor.r, cor.g, cor.b, Mathf.Min(1f, restante * 2f));
    }
}
