using System;          
using UnityEngine;

public class Cordura : MonoBehaviour, IRecibeDanio
{
    
    public event Action<float, float> CorduraCambio;   
    public event Action JugadorMuerto;

    [SerializeField] private float corduraMaxima = 100f;

    public float CorduraActual { get; private set; }
    public float CorduraMaxima => corduraMaxima;
    public bool EstaMuerto => CorduraActual <= 0f;

    void Awake()
    {
        CorduraActual = corduraMaxima;
    }

    // Daño de golpe
    public void RecibirDanio(int cantidad)
    {
        CambiarCordura(-cantidad);
    }

    // Daño continuo
    public void Drenar(float cantidadPorSegundo)
    {
        CambiarCordura(-cantidadPorSegundo * Time.deltaTime);
    }

    // Curación
    public void Curar(float cantidad)
    {
        CambiarCordura(cantidad);
    }

    
    private void CambiarCordura(float diferencia)
    {
        if (EstaMuerto) return;   

        CorduraActual = Mathf.Clamp(CorduraActual + diferencia, 0f, corduraMaxima);
        CorduraCambio?.Invoke(CorduraActual, corduraMaxima);

        if (EstaMuerto)
        {
            JugadorMuerto?.Invoke();
        }
    }
}