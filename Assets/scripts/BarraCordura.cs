using UnityEngine;
using UnityEngine.UI;

public class BarraCordura : MonoBehaviour
{
    [SerializeField] private Cordura cordura;
    [SerializeField] private Image relleno;

    void OnEnable()
    {
        cordura.CorduraCambio += Actualizar;  
    }

    void OnDisable()
    {
        cordura.CorduraCambio -= Actualizar;   
    }

    void Start()
    {
        Actualizar(cordura.CorduraActual, cordura.CorduraMaxima);   
    }

    void Actualizar(float actual, float maxima)
    {
        relleno.fillAmount = actual / maxima;
    }
}