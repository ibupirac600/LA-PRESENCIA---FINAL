using UnityEngine;

public interface IInteractuable
{
    
    string TextoInteraccion { get; }

  
    void Interactuar(GameObject jugador);
}