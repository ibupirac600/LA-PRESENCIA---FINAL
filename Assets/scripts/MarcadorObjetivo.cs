using UnityEngine;

public class MarcadorObjetivo : MonoBehaviour
{
    // Prefab del punto rojo, distancia para descubrirlo y altura del punto sobre el objeto
    [SerializeField] private RectTransform prefabMarcador;
    [SerializeField] private float distanciaDeteccion = 25f;
    [SerializeField] private float alturaMarcador = 2f;

    // Si está tildado, aparece al verlo (generadores). Si no, espera a que alguien llame a Revelar() (salida)
    [SerializeField] private bool descubrirAlVerlo = true;

    private Camera camara;
    private RectTransform marcador;
    private bool descubierto;

    // Guarda la cámara del jugador
    void Start()
    {
        camara = Camera.main;
    }

    void Update()
    {
        // Mientras no fue descubierto, revisa si el jugador lo está viendo
        if (!descubierto)
        {
            if (descubrirAlVerlo && LoEstoyViendo()) Descubrir();
            return;
        }

        // Convierte la posición del objeto en un píxel de la pantalla
        Vector3 enPantalla = camara.WorldToScreenPoint(transform.position + Vector3.up * alturaMarcador);
        bool estaAdelante = enPantalla.z > 0f;

        // Muestra el punto solo si el objeto está delante de la cámara y lo mueve a ese píxel
        marcador.gameObject.SetActive(estaAdelante);
        if (estaAdelante) marcador.position = enPantalla;
    }

    // Devuelve true si el objeto está en pantalla, cerca y sin nada que lo tape
    bool LoEstoyViendo()
    {
        Vector3 punto = transform.position + Vector3.up;
        Vector3 enVista = camara.WorldToViewportPoint(punto);

        if (enVista.z <= 0f) return false;
        if (enVista.x < 0f || enVista.x > 1f || enVista.y < 0f || enVista.y > 1f) return false;
        if (Vector3.Distance(camara.transform.position, punto) > distanciaDeteccion) return false;

        if (Physics.Linecast(camara.transform.position, punto, out RaycastHit golpe, ~0, QueryTriggerInteraction.Ignore))
            if (!golpe.transform.IsChildOf(transform)) return false;

        return true;
    }

    // Marca el objeto como descubierto y crea el punto rojo en el Canvas
    void Descubrir()
    {
        descubierto = true;
        marcador = Instantiate(prefabMarcador, ContenedorMarcadores.Instancia);
    }

    // Hace aparecer el punto sin necesidad de verlo (la usa el GameManager para la salida)
    public void Revelar()
    {
        if (!descubierto) Descubrir();
    }

    // Borra el punto rojo y apaga este script
    public void Quitar()
    {
        if (marcador != null) Destroy(marcador.gameObject);
        enabled = false;
    }
}
