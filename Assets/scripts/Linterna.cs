using UnityEngine;
using UnityEngine.UI;

public class Linterna : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Light luz;
    [SerializeField] private Image barraBateria;

    [Header("Batería")]
    [SerializeField] private float bateriaMaxima = 100f;
    [SerializeField] private float consumoPorSegundo = 2f;

    [Header("Sonido")]
    [SerializeField] private AudioSource fuente;
    [SerializeField] private AudioClip sonidoClic;

    [Header("Detección")]
    [SerializeField] private LayerMask capasObstaculo = ~0;

    private float bateriaActual;
    private bool encendida = false;

    public bool Encendida => encendida;
    public float BateriaActual => bateriaActual;

    void Start()
    {
        bateriaActual = bateriaMaxima;
        luz.enabled = false;
        ActualizarUI();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F)) Alternar();

        if (encendida)
        {
            bateriaActual -= consumoPorSegundo * Time.deltaTime;
            if (bateriaActual <= 0f)
            {
                bateriaActual = 0f;
                Apagar();
            }
            ActualizarUI();
        }
    }

    void Alternar()
    {
        if (encendida) Apagar();
        else if (bateriaActual > 0f) Encender();
    }

    void Encender()
    {
        encendida = true;
        luz.enabled = true;
        if (fuente != null) fuente.PlayOneShot(sonidoClic);
    }

    void Apagar()
    {
        encendida = false;
        luz.enabled = false;
        if (fuente != null) fuente.PlayOneShot(sonidoClic);
    }

    public void Recargar(float cantidad)
    {
        bateriaActual = Mathf.Min(bateriaActual + cantidad, bateriaMaxima);
        ActualizarUI();
    }

    public bool Ilumina(Vector3 punto, Transform objetivo = null)
    {
        if (!encendida) return false;

        Vector3 origen = luz.transform.position;
        Vector3 haciaPunto = punto - origen;
        float distancia = haciaPunto.magnitude;

        if (distancia > luz.range) return false;

        float angulo = Vector3.Angle(luz.transform.forward, haciaPunto);
        if (angulo > luz.spotAngle / 2f) return false;

        RaycastHit[] golpes = Physics.RaycastAll(origen, haciaPunto.normalized, distancia, capasObstaculo, QueryTriggerInteraction.Ignore);
        foreach (RaycastHit golpe in golpes)
        {
            if (objetivo != null && golpe.transform.IsChildOf(objetivo)) continue;
            if (golpe.transform.IsChildOf(transform.root)) continue;
            return false;
        }

        return true;
    }

    void ActualizarUI()
    {
        barraBateria.fillAmount = bateriaActual / bateriaMaxima;
    }
}