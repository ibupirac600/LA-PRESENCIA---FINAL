using UnityEngine;

public class SpawnGeneradores : MonoBehaviour
{
    [SerializeField] private Generador prefabGenerador;
    [SerializeField] private Transform[] puntos;
    [SerializeField] private int cantidad = 3;

    void Start()
    {
        Mezclar(puntos);

        int total = Mathf.Min(cantidad, puntos.Length);
        for (int i = 0; i < total; i++)
        {
            Instantiate(prefabGenerador, Suelo.Apoyar(puntos[i].position), puntos[i].rotation);
        }
    }

    void Mezclar(Transform[] lista)
    {
        for (int i = lista.Length - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (lista[i], lista[j]) = (lista[j], lista[i]);
        }
    }
}