using UnityEngine;

public class PistolaRecogible : MonoBehaviour, IInteractuable
{
    private ArmaJugador arma;

    // Busca el arma del jugador
    void Start()
    {
        arma = FindAnyObjectByType<ArmaJugador>();
    }

    // Texto según si ya tenemos el arma o no
    public string TextoInteraccion => arma != null && arma.TieneArma ? "[E] Agarrar bala" : "[E] Agarrar pistola";

    // Le da la pistola (o la bala) al jugador y desaparece del piso
    public void Interactuar(GameObject jugador)
    {
        arma.RecogerPistola();
        if (GameManager.Instancia != null) GameManager.Instancia.SumarPuntosPorObjeto();
        Destroy(gameObject);
    }
}
