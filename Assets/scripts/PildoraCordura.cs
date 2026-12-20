using UnityEngine;

// Objeto del piso que devuelve cordura
public class PildoraCordura : MonoBehaviour, IInteractuable
{
    [SerializeField] private float cantidad = 15f;

    public string TextoInteraccion => "[E] Tomar píldora";

    // Cura al jugador y desaparece
    public void Interactuar(GameObject jugador)
    {
        Cordura cordura = FindAnyObjectByType<Cordura>();
        if (cordura == null) return;

        cordura.Curar(cantidad);
        if (GameManager.Instancia != null) GameManager.Instancia.SumarPuntosPorObjeto();
        Destroy(gameObject);
    }
}
