using UnityEngine;

public class Pila : MonoBehaviour, IInteractuable
{
    [SerializeField] private float cantidadBateria = 30f;

    public string TextoInteraccion => "[E] Recoger pila";

    public void Interactuar(GameObject jugador)
    {
        Linterna linterna = jugador.GetComponent<Linterna>();
        if (linterna == null) return;   

        linterna.Recargar(cantidadBateria);
        if (GameManager.Instancia != null) GameManager.Instancia.SumarPuntosPorObjeto();
        Destroy(gameObject);           
    }
}
