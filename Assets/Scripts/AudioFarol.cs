using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum EfeitoFarol { Pulo, Cristal, Dano, Vida, Portal, Energia, Vitoria, Inimigo }

public class AudioFarol : MonoBehaviour
{
    private static AudioFarol instancia;
    private readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
    private AudioSource musicaAtual, musicaAnterior;
    private AudioSource[] efeitos;
    private int proximoEfeito;
    private Coroutine transicao;
    private float tom = 1;
    private const float VolumeMusica = .38f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Limpar() => instancia = null;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Iniciar()
    {
        if (instancia == null)
        {
            GameObject obj = new GameObject("AudioDoFarol");
            DontDestroyOnLoad(obj);
            instancia = obj.AddComponent<AudioFarol>();
            instancia.Preparar();
        }
        SceneManager.sceneLoaded -= AoCarregar;
        SceneManager.sceneLoaded += AoCarregar;
    }

    private void Preparar()
    {
        musicaAtual = NovaFonte(true);
        musicaAnterior = NovaFonte(true);
        efeitos = new AudioSource[5];
        for (int i = 0; i < efeitos.Length; i++) efeitos[i] = NovaFonte(false);
    }

    private AudioSource NovaFonte(bool loop)
    {
        AudioSource fonte = gameObject.AddComponent<AudioSource>();
        fonte.playOnAwake = false;
        fonte.loop = loop;
        fonte.spatialBlend = 0;
        return fonte;
    }

    private static void AoCarregar(Scene cena, LoadSceneMode modo)
    {
        if (instancia == null) return;
        string faixa = cena.name == "Fase01_Praia" ? "Praia" :
            cena.name == "Fase02_Mata" ? "Mata" :
            cena.name == "Fase03_Torre" ? "Torre" : null;
        instancia.tom = faixa == "Mata" ? 1.03f : faixa == "Torre" ? 1.06f : 1f;
        instancia.MudarMusica(faixa);
    }

    private AudioClip Obter(string caminho)
    {
        if (!clips.TryGetValue(caminho, out AudioClip clip))
        {
            clip = Resources.Load<AudioClip>("AudioFarol/" + caminho);
            clips[caminho] = clip;
        }
        return clip;
    }

    private void MudarMusica(string faixa)
    {
        if (transicao != null) StopCoroutine(transicao);
        AudioSource troca = musicaAnterior;
        musicaAnterior = musicaAtual;
        musicaAtual = troca;
        musicaAtual.Stop();
        musicaAtual.clip = faixa == null ? null : Obter("Musica/" + faixa);
        musicaAtual.volume = 0;
        if (musicaAtual.clip != null) musicaAtual.Play();
        transicao = StartCoroutine(Cruzamento());
    }

    private IEnumerator Cruzamento()
    {
        float anterior = musicaAnterior.volume;
        float t = 0;
        while (t < 1)
        {
            t += Time.unscaledDeltaTime / .7f;
            musicaAtual.volume = Mathf.Clamp01(t) * VolumeMusica;
            musicaAnterior.volume = (1 - Mathf.Clamp01(t)) * anterior;
            yield return null;
        }
        musicaAnterior.Stop();
        transicao = null;
    }

    public static void Tocar(EfeitoFarol efeito)
    {
        if (instancia == null || instancia.efeitos == null) return;
        string nome = efeito switch
        {
            EfeitoFarol.Pulo => "jump",
            EfeitoFarol.Cristal => "gem",
            EfeitoFarol.Dano => "hurt",
            EfeitoFarol.Vida => "magic",
            EfeitoFarol.Portal => "magic",
            EfeitoFarol.Energia => "energia",
            EfeitoFarol.Vitoria => "vitoria",
            _ => "bump"
        };
        AudioClip clip = instancia.Obter("Efeitos/" + nome);
        if (clip == null) return;
        AudioSource fonte = instancia.efeitos[instancia.proximoEfeito];
        instancia.proximoEfeito = (instancia.proximoEfeito + 1) % instancia.efeitos.Length;
        fonte.Stop();
        fonte.pitch = instancia.tom * (efeito == EfeitoFarol.Portal ? .85f : 1f);
        fonte.PlayOneShot(clip, efeito == EfeitoFarol.Vitoria ? .8f : .55f);
    }

    private void OnDestroy()
    {
        if (instancia == this)
        {
            SceneManager.sceneLoaded -= AoCarregar;
            instancia = null;
        }
    }
}
