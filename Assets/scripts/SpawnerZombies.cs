using UnityEngine;
using UnityEngine.AI;

// Crea zombies alrededor de un generador apagado cuando el jugador se acerca
public class SpawnerZombies : MonoBehaviour
{
    [Header("Qué aparece")]
    [SerializeField] private Enemigo[] tiposDeZombie;
    [SerializeField] private int cantidad = 3;

    [Header("Distancias")]
    [SerializeField] private float distanciaActivacion = 30f;
    [SerializeField] private float radioAparicion = 12f;
    [SerializeField] private float distanciaMinimaAlJugador = 8f;

    private Generador generador;
    private Transform jugador;
    private bool yaAparecieron;

    // Guarda el generador de este objeto y busca al jugador
    void Start()
    {
        generador = GetComponent<Generador>();
        GameObject objetoJugador = GameObject.FindGameObjectWithTag("Player");
        if (objetoJugador != null) jugador = objetoJugador.transform;
    }

    // Si el generador sigue apagado y el jugador se acercó, crea los zombies una sola vez
    void Update()
    {
        if (yaAparecieron || jugador == null || tiposDeZombie.Length == 0) return;
        if (generador != null && generador.Encendido) return;

        if (Vector3.Distance(transform.position, jugador.position) <= distanciaActivacion)
            Aparecer();
    }

    // Crea la cantidad de zombies, cada uno de un tipo al azar
    void Aparecer()
    {
        yaAparecieron = true;

        for (int i = 0; i < cantidad; i++)
        {
            if (!BuscarPunto(out Vector3 punto)) continue;

            Enemigo tipo = tiposDeZombie[Random.Range(0, tiposDeZombie.Length)];
            Quaternion giro = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            Instantiate(tipo, punto, giro);
        }
    }

    // Prueba hasta 10 puntos al azar: tiene que ser caminable y estar lejos del jugador
    bool BuscarPunto(out Vector3 punto)
    {
        for (int intento = 0; intento < 10; intento++)
        {
            Vector2 alAzar = Random.insideUnitCircle * radioAparicion;
            Vector3 candidato = transform.position + new Vector3(alAzar.x, 0f, alAzar.y);

            if (!NavMesh.SamplePosition(candidato, out NavMeshHit golpe, 3f, NavMesh.AllAreas)) continue;
            if (Vector3.Distance(golpe.position, jugador.position) < distanciaMinimaAlJugador) continue;

            punto = golpe.position;
            return true;
        }

        punto = Vector3.zero;
        return false;
    }

    // Dibuja el radio de activación (amarillo) y de aparición (rojo)
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, distanciaActivacion);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radioAparicion);
    }
}
