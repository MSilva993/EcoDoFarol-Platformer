using TMPro;
using UnityEngine;

public class CrystalCounter : MonoBehaviour
{
    [SerializeField] private TMP_Text textoContador;
    [SerializeField] private GameObject portal;
    [SerializeField] private int cristaisParaAbrir = 3;
    private int cristais;
    public int Quantidade => cristais;
    public int Meta => cristaisParaAbrir;
    public bool PortalLiberado => cristais >= cristaisParaAbrir;

    private void Awake()
    {
        if (portal != null) portal.SetActive(false);
        InterfaceFarol.PrepararContador(textoContador);
        AtualizarTexto();
    }

    public void ColetarCristal()
    {
        cristais++;
        AudioFarol.Tocar(cristais == cristaisParaAbrir ? EfeitoFarol.Portal : EfeitoFarol.Cristal);
        AtualizarTexto();
        if (portal != null && PortalLiberado) portal.SetActive(true);
        if (cristais == 4)
        {
            BauVida bau = FindFirstObjectByType<BauVida>();
            if (bau != null) bau.Revelar();
            else FindFirstObjectByType<PlayerHealth>()?.GanharVida();
        }
    }

    private void AtualizarTexto()
    {
        if (textoContador != null) textoContador.text = "Cristais:  " + cristais;
    }

    public void MostrarMensagem(string mensagem)
    {
        if (textoContador != null) textoContador.text = mensagem;
    }
}
