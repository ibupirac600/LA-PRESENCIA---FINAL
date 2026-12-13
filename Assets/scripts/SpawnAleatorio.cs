using UnityEngine;

public class SpawnAleatorio : MonoBehaviour
{
    [SerializeField] private GameObject prefab;
    [SerializeField] private Transform[] puntos;
    [SerializeField] private int cantidad = 4;
    [SerializeField] private float alturaSobrePiso = 0f;

    void Start()
    {
        Mezclar(puntos);

        int total = Mathf.Min(cantidad, puntos.Length);
        for (int i = 0; i < total; i++)
        {
            Vector3 posicion = Suelo.Apoyar(puntos[i].position) + Vector3.up * alturaSobrePiso;
            Quaternion rotacion = puntos[i].rotation * prefab.transform.rotation;
            Instantiate(prefab, posicion, rotacion, transform);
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
