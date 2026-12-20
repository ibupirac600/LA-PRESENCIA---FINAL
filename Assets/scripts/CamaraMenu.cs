using UnityEngine;

// Hace girar la cámara del menú en círculo alrededor de un punto del mapa
public class CamaraMenu : MonoBehaviour
{
    [SerializeField] private Transform centro;
    [SerializeField] private float radio = 25f;
    [SerializeField] private float altura = 8f;
    [SerializeField] private float velocidad = 4f;
    [SerializeField] private float alturaMirada = 2f;

    [Header("Balanceo suave")]
    [SerializeField] private float balanceo = 0.5f;
    [SerializeField] private float velocidadBalanceo = 0.4f;

    private float angulo;

    // Empieza en un ángulo al azar para que el menú no se vea siempre igual
    void Start()
    {
        angulo = Random.Range(0f, 360f);
    }

    // Avanza el ángulo, calcula la posición sobre el círculo y mira al centro
    void LateUpdate()
    {
        angulo += velocidad * Time.deltaTime;
        float radianes = angulo * Mathf.Deg2Rad;

        Vector3 puntoCentral = PuntoCentral();
        float subeYBaja = Mathf.Sin(Time.time * velocidadBalanceo) * balanceo;

        Vector3 desplazamiento = new Vector3(Mathf.Cos(radianes) * radio, altura + subeYBaja, Mathf.Sin(radianes) * radio);
        transform.position = puntoCentral + desplazamiento;
        transform.LookAt(puntoCentral + Vector3.up * alturaMirada);
    }

    // Devuelve la posición del centro, o el origen si no se asignó
    Vector3 PuntoCentral()
    {
        return centro != null ? centro.position : Vector3.zero;
    }

    // Dibuja el recorrido en la vista Scene para poder ubicarlo
    void OnDrawGizmosSelected()
    {
        Vector3 puntoCentral = PuntoCentral();
        Gizmos.color = Color.red;
        Vector3 anterior = puntoCentral + new Vector3(radio, altura, 0f);
        for (int i = 1; i <= 48; i++)
        {
            float a = i / 48f * Mathf.PI * 2f;
            Vector3 siguiente = puntoCentral + new Vector3(Mathf.Cos(a) * radio, altura, Mathf.Sin(a) * radio);
            Gizmos.DrawLine(anterior, siguiente);
            anterior = siguiente;
        }
        Gizmos.DrawWireSphere(puntoCentral + Vector3.up * alturaMirada, 0.5f);
    }
}
