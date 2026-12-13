using TMPro;
using UnityEngine;

public class Interactor : MonoBehaviour
{
    [SerializeField] private float distancia = 3f;
    [SerializeField] private LayerMask capas = ~0;
    [SerializeField] private TMP_Text textoInteraccion;

    private IInteractuable objetivo;

    void Update()
    {
        BuscarObjetivo();

        // INPUT: solo interactúa si hay algo y se apretó E
        if (objetivo != null && Input.GetKeyDown(KeyCode.E))
        {
            objetivo.Interactuar(gameObject);
        }
    }

    void BuscarObjetivo()
    {
        objetivo = null;


        Ray rayo = new Ray(transform.position, transform.forward);

        if (Physics.Raycast(rayo, out RaycastHit impacto, distancia, capas))
        {

            objetivo = impacto.collider.GetComponentInParent<IInteractuable>();
        }

        ActualizarTexto();
    }

    void ActualizarTexto()
    {
        if (objetivo != null)
        {
            textoInteraccion.text = objetivo.TextoInteraccion;
            textoInteraccion.enabled = true;
        }
        else
        {
            textoInteraccion.enabled = false;
        }
    }


    // Oculta el texto de interacción cuando el script se apaga (por ejemplo, durante el minijuego)
    void OnDisable()
    {
        if (textoInteraccion != null) textoInteraccion.enabled = false;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawRay(transform.position, transform.forward * distancia);
    }
}