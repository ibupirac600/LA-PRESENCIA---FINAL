using UnityEngine;

public class Fusible : MonoBehaviour, IInteractuable
{
    public string TextoInteraccion => "[E] Recoger fusible";

    public void Interactuar(GameObject jugador)
    {
        Inventario.Instancia.AgregarFusible();
        Destroy(gameObject);
    }
}