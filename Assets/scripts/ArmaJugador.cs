using System.Collections;
using TMPro;
using UnityEngine;

public class ArmaJugador : MonoBehaviour
{
    // Referencias: pistola de la mano, punto de salida, prefab de la bala y texto del HUD
    [SerializeField] private GameObject pistolaEnMano;
    [SerializeField] private Transform puntoDisparo;
    [SerializeField] private Rigidbody prefabBala;
    [SerializeField] private TMP_Text textoBalas;

    // Velocidad de la bala, segundos de recarga y alcance de la mira
    [SerializeField] private float velocidadBala = 60f;
    [SerializeField] private float tiempoRecarga = 1.5f;
    [SerializeField] private float alcance = 100f;

    // Parlante y sonido del disparo
    [Header("Sonido")]
    [SerializeField] private AudioSource fuente;
    [SerializeField] private AudioClip sonidoDisparo;

    // Si está tildado, el jugador empieza la partida con la pistola en la mano
    [SerializeField] private bool empezarConArma = true;

    // Estado del arma
    private bool tieneArma;
    private bool cargada;
    private bool recargando;
    private int balasReserva;

    // Cuerpo del jugador, para que la bala no lo choque
    private Collider cuerpoJugador;

    // Permite que otros scripts pregunten si ya tenemos el arma
    public bool TieneArma => tieneArma;

    // Busca el cuerpo del jugador, esconde la pistola y oculta el texto
    void Start()
    {
        cuerpoJugador = FindAnyObjectByType<CharacterController>();
        pistolaEnMano.SetActive(false);
        ActualizarTexto();

        if (empezarConArma) RecogerPistola();
    }

    // Clic izquierdo: dispara si tenemos el arma y está cargada
    void Update()
    {
        if (tieneArma && cargada && Input.GetMouseButtonDown(0))
            Disparar();
    }

    // La primera pistola da el arma; las siguientes suman una bala
    public void RecogerPistola()
    {
        if (!tieneArma)
        {
            tieneArma = true;
            cargada = true;
            pistolaEnMano.SetActive(true);
            ActualizarTexto();
        }
        else
        {
            AgregarBalas(1);
        }
    }

    // Suma balas de reserva y recarga si el arma está vacía
    public void AgregarBalas(int cantidad)
    {
        balasReserva += cantidad;
        if (tieneArma && !cargada && !recargando)
            StartCoroutine(Recargar());
        ActualizarTexto();
    }

    // Crea la bala, la lanza hacia donde mira la cámara y empieza a recargar
    void Disparar()
    {
        cargada = false;
        if (fuente != null) fuente.PlayOneShot(sonidoDisparo);

        Vector3 objetivo = transform.position + transform.forward * alcance;
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit golpe, alcance, ~0, QueryTriggerInteraction.Ignore))
            objetivo = golpe.point;

        Vector3 direccion = (objetivo - puntoDisparo.position).normalized;

        Rigidbody bala = Instantiate(prefabBala, puntoDisparo.position, Quaternion.LookRotation(direccion));
        bala.linearVelocity = direccion * velocidadBala;

        if (cuerpoJugador != null)
            Physics.IgnoreCollision(bala.GetComponent<Collider>(), cuerpoJugador);

        if (balasReserva > 0)
            StartCoroutine(Recargar());

        ActualizarTexto();
    }

    // Espera el tiempo de recarga y pasa una bala de la reserva al arma
    IEnumerator Recargar()
    {
        recargando = true;
        ActualizarTexto();

        yield return new WaitForSeconds(tiempoRecarga);

        balasReserva--;
        cargada = true;
        recargando = false;
        ActualizarTexto();
    }

    // Muestra las balas solo si tenemos el arma
    void ActualizarTexto()
    {
        textoBalas.enabled = tieneArma;
        if (!tieneArma) return;

        if (recargando)
            textoBalas.text = "Recargando...";
        else
            textoBalas.text = "Balas: " + ((cargada ? 1 : 0) + balasReserva);
    }
}
