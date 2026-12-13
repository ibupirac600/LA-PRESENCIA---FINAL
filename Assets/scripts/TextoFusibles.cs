using TMPro;
using UnityEngine;

public class TextoFusibles : MonoBehaviour
{
    [SerializeField] private TMP_Text texto;

    void Start()
    {
        Inventario.Instancia.FusiblesCambio += Actualizar;
        Actualizar(Inventario.Instancia.Fusibles);
    }

    void OnDestroy()
    {
        if (Inventario.Instancia != null)
            Inventario.Instancia.FusiblesCambio -= Actualizar;
    }

    void Actualizar(int cantidad)
    {
        texto.text = "Fusibles: " + cantidad;
    }
}