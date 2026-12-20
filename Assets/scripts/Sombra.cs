using System.Collections;
using UnityEngine;

public class Sombra : MonoBehaviour
{
    // Estados de la Sombra
    private enum Estado { Apareciendo, Atacando, Desvaneciendo }

    // Distancia delante de la cámara y qué tan rápido sigue la mirada
    [Header("Posición")]
    [SerializeField] private float distanciaDelante = 2.5f;
    [SerializeField] private float seguimiento = 3f;

    // Daño por segundo y tiempo máximo antes de irse sola
    [Header("Ataque")]
    [SerializeField] private float drenajePorSegundo = 4f;
    [SerializeField] private float duracionMaxima = 12f;

    // Segundos de luz necesarios y altura del pecho del fantasma
    [Header("Luz")]
    [SerializeField] private float tiempoParaMorir = 1f;
    [SerializeField] private float alturaCentro = 0.6f;

    // Puntos que da eliminarla con la linterna
    [Header("Puntos")]
    [SerializeField] private int puntosAlMorir = 300;

    // Sonido y duración de las animaciones
    [Header("Efectos")]
    [SerializeField] private AudioClip grito;
    [SerializeField] private float duracionAparicion = 0.15f;
    [SerializeField] private float duracionDesvanecer = 0.6f;

    private Estado estado;
    private Transform camara;
    private Cordura cordura;
    private Linterna linterna;
    private Vector3 escalaOriginal;
    private float tiempoIluminada;
    private float tiempoVivo;

    // Indica si la Sombra todavía no se está desvaneciendo
    public bool Activa => estado != Estado.Desvaneciendo;

    // Busca cámara, cordura y linterna, y aparece delante del jugador
    void Start()
    {
        camara = Camera.main.transform;
        cordura = FindAnyObjectByType<Cordura>();
        linterna = FindAnyObjectByType<Linterna>();
        escalaOriginal = transform.localScale;
        transform.position = PuntoDelante();
        StartCoroutine(Aparecer());
    }

    void Update()
    {
        if (estado == Estado.Desvaneciendo) return;

        SeguirMirada();

        if (estado != Estado.Atacando) return;

        cordura.Drenar(drenajePorSegundo);
        RevisarLuz();

        tiempoVivo += Time.deltaTime;
        if (tiempoVivo >= duracionMaxima)
            StartCoroutine(Desvanecer());
    }

    // Vuelve a aparecer de golpe delante del jugador (al fallar el minijuego)
    public void Reaparecer()
    {
        if (!Activa) return;

        StopAllCoroutines();
        tiempoVivo = 0f;
        tiempoIluminada = 0f;
        transform.position = PuntoDelante();
        StartCoroutine(Aparecer());
    }

    // Calcula el punto frente a la cámara, con el pecho a la altura de los ojos
    Vector3 PuntoDelante()
    {
        Vector3 adelante = camara.forward;
        adelante.y = 0f;
        adelante.Normalize();
        return camara.position + adelante * distanciaDelante - Vector3.up * alturaCentro;
    }

    // Se desliza hacia el frente del jugador y lo mira
    void SeguirMirada()
    {
        transform.position = Vector3.Lerp(transform.position, PuntoDelante(), seguimiento * Time.deltaTime);

        Vector3 haciaJugador = camara.position - transform.position;
        haciaJugador.y = 0f;
        if (haciaJugador.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.LookRotation(haciaJugador);
    }

    // Cuenta el tiempo iluminada, la achica y la elimina al llegar al límite
    void RevisarLuz()
    {
        Vector3 centro = transform.position + Vector3.up * alturaCentro;

        if (linterna != null && linterna.Ilumina(centro, transform))
        {
            tiempoIluminada += Time.deltaTime;
            transform.localScale = Vector3.Lerp(escalaOriginal, escalaOriginal * 0.4f, tiempoIluminada / tiempoParaMorir);

            if (tiempoIluminada >= tiempoParaMorir)
            {
                if (GameManager.Instancia != null) GameManager.Instancia.SumarPuntos(puntosAlMorir);
                StartCoroutine(Desvanecer());
            }
        }
        else
        {
            tiempoIluminada = 0f;
            transform.localScale = escalaOriginal;
        }
    }

    // Grita y crece de golpe; después empieza a atacar
    IEnumerator Aparecer()
    {
        estado = Estado.Apareciendo;
        if (grito != null) AudioSource.PlayClipAtPoint(grito, camara.position);

        float t = 0f;
        while (t < duracionAparicion)
        {
            t += Time.deltaTime;
            transform.localScale = Vector3.Lerp(Vector3.zero, escalaOriginal, t / duracionAparicion);
            yield return null;
        }

        transform.localScale = escalaOriginal;
        estado = Estado.Atacando;
    }

    // Se encoge hasta desaparecer y se destruye
    IEnumerator Desvanecer()
    {
        estado = Estado.Desvaneciendo;
        Vector3 escalaInicial = transform.localScale;
        float t = 0f;

        while (t < duracionDesvanecer)
        {
            t += Time.deltaTime;
            transform.localScale = Vector3.Lerp(escalaInicial, Vector3.zero, t / duracionDesvanecer);
            yield return null;
        }

        Destroy(gameObject);
    }
}
