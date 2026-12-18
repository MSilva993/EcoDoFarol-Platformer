using UnityEngine;

public class Collectible : MonoBehaviour
{
    [SerializeField] private CrystalCounter contador;
    [SerializeField] private bool concedeVida;
    [SerializeField] private BauVida bauParaRevelar;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (concedeVida) other.GetComponent<PlayerHealth>()?.GanharVida();
        else if (contador != null)
        {
            contador.ColetarCristal();
            PontosFarol.Adicionar(100);
            EfeitoVisualFarol.Explodir(transform.position, new Color(.35f, .9f, 1f), 10);
        }
        Destroy(gameObject);
    }
}
