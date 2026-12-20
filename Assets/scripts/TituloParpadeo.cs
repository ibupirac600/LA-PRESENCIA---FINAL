using System.Collections;
using TMPro;
using UnityEngine;

// Hace que el título parpadee y tiemble cada tanto, como una luz que falla
[RequireComponent(typeof(TMP_Text))]
public class TituloParpadeo : MonoBehaviour
{
    [SerializeField] private float esperaMinima = 2f;
    [SerializeField] private float esperaMaxima = 6f;
    [SerializeField] private int parpadeosMinimos = 2;
    [SerializeField] private int parpadeosMaximos = 5;
    [SerializeField] private float temblor = 4f;

    private TMP_Text texto;
    private RectTransform rect;
    private Vector2 posicionOriginal;

    // Guarda el texto y su posición inicial
    void Awake()
    {
        texto = GetComponent<TMP_Text>();
        rect = GetComponent<RectTransform>();
        posicionOriginal = rect.anchoredPosition;
    }

    void OnEnable()
    {
        StartCoroutine(Parpadear());
    }

    // Deja el título normal si se desactiva a mitad de un parpadeo
    void OnDisable()
    {
        texto.alpha = 1f;
        rect.anchoredPosition = posicionOriginal;
    }

    // Espera un rato al azar y después hace una ráfaga de parpadeos, para siempre
    IEnumerator Parpadear()
    {
        while (true)
        {
            yield return new WaitForSecondsRealtime(Random.Range(esperaMinima, esperaMaxima));

            int cantidad = Random.Range(parpadeosMinimos, parpadeosMaximos + 1);
            for (int i = 0; i < cantidad; i++)
            {
                texto.alpha = Random.Range(0.1f, 0.5f);
                rect.anchoredPosition = posicionOriginal + Random.insideUnitCircle * temblor;
                yield return new WaitForSecondsRealtime(Random.Range(0.03f, 0.1f));

                texto.alpha = 1f;
                rect.anchoredPosition = posicionOriginal;
                yield return new WaitForSecondsRealtime(Random.Range(0.05f, 0.15f));
            }
        }
    }
}
