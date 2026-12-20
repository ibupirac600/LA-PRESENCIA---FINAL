using UnityEngine;

// Reproduce pasos de caminar o correr según la velocidad del jugador
[RequireComponent(typeof(AudioSource))]
public class PasosJugador : MonoBehaviour
{
    [SerializeField] private AudioClip sonidoCaminar;
    [SerializeField] private AudioClip sonidoCorrer;
    [SerializeField] private float velocidadParaCorrer = 6.5f;
    [SerializeField] private float velocidadMinima = 0.5f;

    private CharacterController controlador;
    private AudioSource fuente;

    // Guarda los componentes y prepara el parlante en loop
    void Awake()
    {
        controlador = GetComponent<CharacterController>();
        fuente = GetComponent<AudioSource>();
        fuente.loop = true;
        fuente.playOnAwake = false;
    }

    // Si se mueve, suena caminar o correr; si está quieto, se pausa
    void Update()
    {
        if (controlador == null) return;

        Vector3 velocidad = controlador.velocity;
        velocidad.y = 0f;
        float rapidez = velocidad.magnitude;

        if (rapidez < velocidadMinima || Time.timeScale == 0f)
        {
            if (fuente.isPlaying) fuente.Pause();
            return;
        }

        AudioClip elegido = rapidez >= velocidadParaCorrer ? sonidoCorrer : sonidoCaminar;
        if (fuente.clip != elegido)
        {
            fuente.clip = elegido;
            fuente.Play();
        }
        else if (!fuente.isPlaying)
        {
            fuente.UnPause();
        }
    }
}
