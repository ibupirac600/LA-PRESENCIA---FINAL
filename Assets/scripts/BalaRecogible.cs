using UnityEngine;

// Objeto del piso que suma balas a la pistola
public class BalaRecogible : MonoBehaviour, IInteractuable
{
    [SerializeField] private int cantidad = 1;

    public string TextoInteraccion => "[E] Recoger bala";

    // Suma las balas y desaparece
    public void Interactuar(GameObject jugador)
    {
        ArmaJugador arma = FindAnyObjectByType<ArmaJugador>();
        if (arma == null) return;

        arma.AgregarBalas(cantidad);
        if (GameManager.Instancia != null) GameManager.Instancia.SumarPuntosPorObjeto();
        Destroy(gameObject);
    }
}
