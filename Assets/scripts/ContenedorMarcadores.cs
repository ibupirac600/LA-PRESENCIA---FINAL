using UnityEngine;

public class ContenedorMarcadores : MonoBehaviour
{
    // Acceso global al lugar del Canvas donde se crean los marcadores
    public static RectTransform Instancia { get; private set; }

    // Se registra como contenedor al iniciar la escena
    void Awake()
    {
        Instancia = (RectTransform)transform;
    }
}
