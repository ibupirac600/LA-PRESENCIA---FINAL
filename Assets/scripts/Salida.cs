using UnityEngine;

public class Salida : MonoBehaviour, IInteractuable
{
    public string TextoInteraccion
    {
        get
        {
            GameManager gm = GameManager.Instancia;
            if (gm.PuedeEscapar)
                return "[E] Escapar";
            return "Sin energía (" + gm.GeneradoresActivos + " / " + gm.GeneradoresNecesarios + ")";
        }
    }

    public void Interactuar(GameObject jugador)
    {
        GameManager.Instancia.Escapar();
    }
}