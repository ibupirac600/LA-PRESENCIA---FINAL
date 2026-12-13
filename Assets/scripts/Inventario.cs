using System;
using UnityEngine;

public class Inventario : MonoBehaviour
{
    public static Inventario Instancia { get; private set; }

    public event Action<int> FusiblesCambio;

    public int Fusibles { get; private set; }

    void Awake()
    {
        Instancia = this;
    }

    public void AgregarFusible()
    {
        Fusibles++;
        FusiblesCambio?.Invoke(Fusibles);
    }

    public bool UsarFusible()
    {
        if (Fusibles <= 0) return false;

        Fusibles--;
        FusiblesCambio?.Invoke(Fusibles);
        return true;
    }
}