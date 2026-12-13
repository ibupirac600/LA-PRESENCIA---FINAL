using System.Collections;
using UnityEngine;

public class Diana : MonoBehaviour, IRecibeDanio
{
    // Disparos que aguanta antes de romperse
    [SerializeField] private int vida = 1;

    private Renderer render;

    // Guarda el Renderer para poder cambiarle el color
    void Start()
    {
        render = GetComponent<Renderer>();
    }

    // Resta vida, parpadea en rojo y se destruye si llega a cero
    public void RecibirDanio(int cantidad)
    {
        vida -= cantidad;
        StartCoroutine(Parpadear());

        if (vida <= 0)
            Destroy(gameObject, 0.2f);
    }

    // Se pone roja un instante y vuelve a su color
    IEnumerator Parpadear()
    {
        Color original = render.material.color;
        render.material.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        render.material.color = original;
    }
}
