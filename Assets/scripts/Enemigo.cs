using System;
using UnityEngine;
using UnityEngine.AI;

// Los 4 modos posibles del zombie
public enum EstadoEnemigo { Deambular, Perseguir, Atacar, Muerto }

[RequireComponent(typeof(NavMeshAgent))]
public class Enemigo : MonoBehaviour, IRecibeDanio
{
    // Aviso para otros scripts cuando muere, con los puntos que vale
    public static event Action<int> EnemigoMuerto;

    [Header("Vida y daño")]
    [SerializeField] private int vida = 1;
    [SerializeField] private int danioAlJugador = 8;
    [SerializeField] private float tiempoEntreAtaques = 1.2f;
    [SerializeField] private float tiempoAntesDeDesaparecer = 3f;
    [SerializeField] private int puntos = 500;

    [Header("Distancias")]
    [SerializeField] private float distanciaDeteccion = 12f;
    [SerializeField] private float distanciaOlvido = 20f;
    [SerializeField] private float distanciaAtaque = 1.6f;

    [Header("Deambular")]
    [SerializeField] private float radioDeambular = 8f;
    [SerializeField] private float esperaEntrePuntos = 2f;

    // Tamaño (Scale) con el que el zombie mide como una persona normal
    [Header("Animación")]
    [SerializeField] private float escalaNormal = 0.5f;

    [Header("Sonido")]
    [SerializeField] private AudioSource fuente;
    [SerializeField] private AudioClip[] gruñidos;
    [SerializeField] private float esperaMinimaGruñido = 4f;
    [SerializeField] private float esperaMaximaGruñido = 9f;

    [Header("Al morir")]
    [SerializeField] private GameObject[] posiblesObjetos;
    [SerializeField, Range(0f, 1f)] private float probabilidadSoltar = 0.6f;

    public EstadoEnemigo Estado { get; private set; }

    private NavMeshAgent agente;
    private Animator animator;
    private Transform jugador;
    private IRecibeDanio vidaJugador;
    private Vector3 origen;
    private float proximoAtaque;
    private float proximoDeambular;
    private float proximoGruñido;

    // Guarda sus componentes
    void Awake()
    {
        agente = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();
        if (fuente == null) fuente = GetComponent<AudioSource>();
    }

    // Busca al jugador y recuerda dónde nació (el centro de su zona)
    void Start()
    {
        GameObject objetoJugador = GameObject.FindGameObjectWithTag("Player");
        if (objetoJugador != null)
        {
            jugador = objetoJugador.transform;
            vidaJugador = objetoJugador.GetComponent<IRecibeDanio>();
        }

        origen = transform.position;
        CambiarEstado(EstadoEnemigo.Deambular);
        proximoGruñido = Time.time + UnityEngine.Random.Range(esperaMinimaGruñido, esperaMaximaGruñido);

        // Ajusta la animación de caminar a la velocidad y el tamaño de este zombie
        float pasoNormal = 1f * transform.localScale.y / escalaNormal;
        animator.SetFloat("MultiplicadorPaso", agente.speed / pasoNormal);
    }

    void Update()
    {
        if (Estado == EstadoEnemigo.Muerto || jugador == null) return;

        // Gruñe cada tanto, aunque no esté persiguiendo
        if (Time.time >= proximoGruñido) Gruñir();

        float distancia = Vector3.Distance(transform.position, jugador.position);

        // Ejecuta solo el código del estado actual
        switch (Estado)
        {
            case EstadoEnemigo.Deambular:
                Deambular(distancia);
                break;
            case EstadoEnemigo.Perseguir:
                Perseguir(distancia);
                break;
            case EstadoEnemigo.Atacar:
                Atacar(distancia);
                break;
        }

        // Le pasa al Animator qué tan rápido se mueve (Idle o Walk)
        animator.SetFloat("Velocidad", agente.velocity.magnitude);
    }

    // Camina a puntos al azar cerca de su origen; si el jugador se acerca, lo persigue
    void Deambular(float distancia)
    {
        if (distancia <= distanciaDeteccion)
        {
            CambiarEstado(EstadoEnemigo.Perseguir);
            return;
        }

        bool llego = !agente.pathPending && agente.remainingDistance <= agente.stoppingDistance;
        if (llego && Time.time >= proximoDeambular)
        {
            agente.SetDestination(PuntoAlAzar());
            proximoDeambular = Time.time + esperaEntrePuntos;
        }
    }

    // Va hacia el jugador; si lo alcanza ataca, si se aleja mucho lo olvida
    void Perseguir(float distancia)
    {
        if (distancia <= distanciaAtaque)
        {
            CambiarEstado(EstadoEnemigo.Atacar);
            return;
        }
        if (distancia > distanciaOlvido)
        {
            CambiarEstado(EstadoEnemigo.Deambular);
            return;
        }

        agente.SetDestination(jugador.position);
    }

    // Quieto, mirando al jugador, le pega cada cierto tiempo; si se aleja, lo vuelve a perseguir
    void Atacar(float distancia)
    {
        if (distancia > distanciaAtaque + 0.5f)
        {
            CambiarEstado(EstadoEnemigo.Perseguir);
            return;
        }

        MirarAlJugador();

        if (Time.time >= proximoAtaque)
        {
            animator.SetTrigger("Atacar");
            Gruñir();
            if (vidaJugador != null) vidaJugador.RecibirDanio(danioAlJugador);
            proximoAtaque = Time.time + tiempoEntreAtaques;
        }
    }

    // Hace un gruñido al azar de la lista y programa el próximo
    void Gruñir()
    {
        proximoGruñido = Time.time + UnityEngine.Random.Range(esperaMinimaGruñido, esperaMaximaGruñido);
        if (fuente == null || gruñidos == null || gruñidos.Length == 0) return;
        fuente.PlayOneShot(gruñidos[UnityEngine.Random.Range(0, gruñidos.Length)]);
    }

    // Cambia de estado y frena o suelta al agente según corresponda
    void CambiarEstado(EstadoEnemigo nuevo)
    {
        Estado = nuevo;
        if (agente.enabled)
            agente.isStopped = (nuevo == EstadoEnemigo.Atacar || nuevo == EstadoEnemigo.Muerto);
    }

    // Elige un punto caminable al azar dentro del radio de deambular
    Vector3 PuntoAlAzar()
    {
        Vector2 alAzar = UnityEngine.Random.insideUnitCircle * radioDeambular;
        Vector3 punto = origen + new Vector3(alAzar.x, 0f, alAzar.y);

        if (NavMesh.SamplePosition(punto, out NavMeshHit golpe, radioDeambular, NavMesh.AllAreas))
            return golpe.position;
        return origen;
    }

    // Gira solo en horizontal para mirar al jugador
    void MirarAlJugador()
    {
        Vector3 direccion = jugador.position - transform.position;
        direccion.y = 0f;
        if (direccion.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direccion), 8f * Time.deltaTime);
    }

    // Lo llama la bala: resta vida; si sobrevive, se enoja y persigue
    public void RecibirDanio(int cantidad)
    {
        if (Estado == EstadoEnemigo.Muerto) return;

        vida -= cantidad;
        if (vida <= 0)
        {
            Morir();
            return;
        }

        animator.SetTrigger("Danio");
        if (Estado == EstadoEnemigo.Deambular) CambiarEstado(EstadoEnemigo.Perseguir);
    }

    // Se apaga todo, se reproduce la muerte y desaparece después de unos segundos
    void Morir()
    {
        CambiarEstado(EstadoEnemigo.Muerto);
        agente.enabled = false;

        foreach (Collider c in GetComponentsInChildren<Collider>())
            c.enabled = false;

        animator.SetTrigger("Muerte");
        EnemigoMuerto?.Invoke(puntos);
        SoltarObjeto();
        Destroy(gameObject, tiempoAntesDeDesaparecer);
    }

    // Tira un dado; si sale, crea uno de los objetos posibles en el piso
    void SoltarObjeto()
    {
        if (posiblesObjetos == null || posiblesObjetos.Length == 0) return;
        if (UnityEngine.Random.value > probabilidadSoltar) return;

        int indice = UnityEngine.Random.Range(0, posiblesObjetos.Length);
        Vector3 posicion = Suelo.Apoyar(transform.position) + Vector3.up * 0.3f;
        Instantiate(posiblesObjetos[indice], posicion, Quaternion.identity);
    }

    // Dibuja las distancias en la vista Scene para poder ajustarlas
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, distanciaDeteccion);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, distanciaAtaque);
        Gizmos.color = Color.gray;
        Gizmos.DrawWireSphere(transform.position, distanciaOlvido);
    }
}
