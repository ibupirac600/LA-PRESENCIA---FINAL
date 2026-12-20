using System.Collections;
using UnityEngine;

// La Presencia: observa desde lejos, drena cordura y se acerca con cada generador encendido
public class LaPresencia : MonoBehaviour
{
    // Valores por etapa: la posición del array es la cantidad de generadores encendidos
    [Header("Etapas (0, 1, 2, 3 generadores)")]
    [SerializeField] private float[] distancias = { 45f, 32f, 20f, 10f };
    [SerializeField] private float[] drenajes = { 0.1f, 0.2f, 0.4f, 0.8f };

    // Cada cuánto intenta cambiar de lugar, y qué tan cerca puede quedar antes de alejarse
    [Header("Movimiento")]
    [SerializeField] private float intervaloReubicacion = 6f;
    [SerializeField] private float margenCercania = 0.5f;

    // Lo que hace al fallar el minijuego
    [Header("Al fallar el minijuego")]
    [SerializeField] private float distanciaAcecho = 6f;
    [SerializeField] private float multiplicadorDrenaje = 5f;
    [SerializeField] private float duracionAcecho = 5f;

    // Sonido al teletransportarse (suena en el lugar donde aparece)
    [Header("Sonido")]
    [SerializeField] private AudioClip sonidoTeleport;

    private Transform jugador;
    private Camera camara;
    private Cordura cordura;
    private float proximaReubicacion;
    private bool acechando;

    // Busca al jugador, la cámara y la cordura, y se ubica por primera vez
    void Start()
    {
        GameObject objetoJugador = GameObject.FindGameObjectWithTag("Player");
        if (objetoJugador != null) jugador = objetoJugador.transform;
        camara = Camera.main;
        cordura = FindAnyObjectByType<Cordura>();

        if (jugador != null) Reubicar(DistanciaActual());
    }

    // Escucha el aviso de minijuego fallado
    void OnEnable()
    {
        EventosJuego.MinijuegoFallado += AlFallarMinijuego;
    }

    void OnDisable()
    {
        EventosJuego.MinijuegoFallado -= AlFallarMinijuego;
    }

    void Update()
    {
        if (jugador == null) return;

        MirarAlJugador();

        // Drena cordura todo el tiempo (más fuerte si está acechando)
        float drenaje = DrenajeActual();
        if (acechando) drenaje *= multiplicadorDrenaje;
        if (cordura != null) cordura.Drenar(drenaje);

        if (acechando) return;

        // Si el jugador se le acercó mucho, se aleja (aunque la esté mirando)
        float distancia = Vector3.Distance(transform.position, jugador.position);
        if (distancia < DistanciaActual() * margenCercania)
        {
            Reubicar(DistanciaActual());
            return;
        }

        // Cada tanto cambia de lugar, pero solo si no la están mirando
        if (Time.time >= proximaReubicacion && !EstaEnPantalla())
            Reubicar(DistanciaActual());
    }

    // Distancia de la etapa actual según los generadores encendidos
    float DistanciaActual()
    {
        return distancias[Etapa(distancias.Length)];
    }

    // Drenaje de la etapa actual según los generadores encendidos
    float DrenajeActual()
    {
        return drenajes[Etapa(drenajes.Length)];
    }

    // Convierte la cantidad de generadores en una posición válida del array
    int Etapa(int largo)
    {
        int generadores = GameManager.Instancia != null ? GameManager.Instancia.GeneradoresActivos : 0;
        return Mathf.Clamp(generadores, 0, largo - 1);
    }

    // Se teletransporta a un punto al azar alrededor del jugador, a cierta distancia
    void Reubicar(float distancia)
    {
        Vector2 direccion = Random.insideUnitCircle.normalized;
        Vector3 punto = jugador.position + new Vector3(direccion.x, 0f, direccion.y) * distancia;
        transform.position = Suelo.Apoyar(punto);
        proximaReubicacion = Time.time + intervaloReubicacion;
        if (sonidoTeleport != null) AudioSource.PlayClipAtPoint(sonidoTeleport, transform.position);
    }

    // Gira solo en horizontal para mirar siempre al jugador
    void MirarAlJugador()
    {
        Vector3 haciaJugador = jugador.position - transform.position;
        haciaJugador.y = 0f;
        if (haciaJugador.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.LookRotation(haciaJugador);
    }

    // Devuelve true si la Presencia aparece en la pantalla del jugador
    bool EstaEnPantalla()
    {
        Vector3 enVista = camara.WorldToViewportPoint(transform.position + Vector3.up);
        return enVista.z > 0f && enVista.x > 0f && enVista.x < 1f && enVista.y > 0f && enVista.y < 1f;
    }

    // Al fallar el minijuego: sabe dónde estás y aparece cerca por unos segundos
    void AlFallarMinijuego(Vector3 posicionJugador)
    {
        if (jugador == null) return;
        StopAllCoroutines();
        StartCoroutine(Acechar());
    }

    // Se queda cerca del jugador un rato y después vuelve a su distancia normal
    IEnumerator Acechar()
    {
        acechando = true;
        Reubicar(distanciaAcecho);
        yield return new WaitForSeconds(duracionAcecho);
        acechando = false;
        Reubicar(DistanciaActual());
    }
}
