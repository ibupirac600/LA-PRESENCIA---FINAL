using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum EstadoJuego { Jugando, Pausa, Victoria, Derrota }

public class GameManager : MonoBehaviour
{
    public static GameManager Instancia { get; private set; }

    [Header("Jugador")]
    [SerializeField] private Cordura cordura;
    [SerializeField] private Behaviour[] controlesJugador;

    // Recuerda si el minijuego bloqueó al jugador, para no liberarlo al salir de la pausa
    private bool jugadorBloqueado;

    [Header("Objetivo")]
    [SerializeField] private int generadoresNecesarios = 3;

    [Header("Interfaz")]
    [SerializeField] private TMP_Text textoVida;
    [SerializeField] private TMP_Text textoTiempo;
    [SerializeField] private TMP_Text textoGeneradores;
    [SerializeField] private GameObject panelPausa;
    [SerializeField] private GameObject panelVictoria;
    [SerializeField] private GameObject panelDerrota;

    [Header("Escenas")]
    [SerializeField] private string escenaMenu = "MenuPrincipal";

    public EstadoJuego Estado { get; private set; }
    public float TiempoJugado { get; private set; }
    public int GeneradoresActivos { get; private set; }
    public bool PuedeEscapar => GeneradoresActivos >= generadoresNecesarios;
    public int GeneradoresNecesarios => generadoresNecesarios;

    void Awake()
    {
        Instancia = this;
    }

    void OnEnable()
    {
        if (cordura != null)
        {
            cordura.CorduraCambio += ActualizarVida;
            cordura.JugadorMuerto += Perder;
        }
    }

    void OnDisable()
    {
        if (cordura != null)
        {
            cordura.CorduraCambio -= ActualizarVida;
            cordura.JugadorMuerto -= Perder;
        }
    }

    void Start()
    {
        if (cordura != null)
            ActualizarVida(cordura.CorduraActual, cordura.CorduraMaxima);
        ActualizarGeneradores();
        ActualizarTiempo();

        CambiarEstado(EstadoJuego.Jugando);
    }

    void Update()
    {
        switch (Estado)
        {
            case EstadoJuego.Jugando:
                TiempoJugado += Time.deltaTime;
                ActualizarTiempo();

                if (Input.GetKeyDown(KeyCode.Escape))
                    CambiarEstado(EstadoJuego.Pausa);

#if UNITY_EDITOR
                if (Input.GetKeyDown(KeyCode.G)) RegistrarGenerador();
                if (Input.GetKeyDown(KeyCode.V)) Escapar();
#endif
                break;

            case EstadoJuego.Pausa:
                if (Input.GetKeyDown(KeyCode.Escape))
                    CambiarEstado(EstadoJuego.Jugando);
                break;
        }
    }

    void CambiarEstado(EstadoJuego nuevo)
    {
        Estado = nuevo;
        bool jugando = (nuevo == EstadoJuego.Jugando);

        MostrarPanel(panelPausa, nuevo == EstadoJuego.Pausa);
        MostrarPanel(panelVictoria, nuevo == EstadoJuego.Victoria);
        MostrarPanel(panelDerrota, nuevo == EstadoJuego.Derrota);

        Time.timeScale = jugando ? 1f : 0f;

        foreach (Behaviour control in controlesJugador)
        {
            if (control != null) control.enabled = jugando && !jugadorBloqueado;
        }

        Cursor.lockState = jugando ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !jugando;
    }

    void MostrarPanel(GameObject panel, bool visible)
    {
        if (panel != null) panel.SetActive(visible);
    }

    public void RegistrarGenerador()
    {
        if (Estado != EstadoJuego.Jugando) return;
        GeneradoresActivos = Mathf.Min(GeneradoresActivos + 1, generadoresNecesarios);
        ActualizarGeneradores();
    }

    // Activa o desactiva los controles del jugador (movimiento, linterna, interacción y arma)
    public void BloquearJugador(bool bloquear)
    {
        jugadorBloqueado = bloquear;
        foreach (Behaviour control in controlesJugador)
            if (control != null) control.enabled = !bloquear;
    }

    public void Escapar()
    {
        if (Estado == EstadoJuego.Jugando && PuedeEscapar)
            CambiarEstado(EstadoJuego.Victoria);
    }

    void Perder()
    {
        if (Estado == EstadoJuego.Jugando)
            CambiarEstado(EstadoJuego.Derrota);
    }

    public void Reanudar()
    {
        CambiarEstado(EstadoJuego.Jugando);
    }

    public void Reiniciar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void IrAlMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(escenaMenu);
    }

    void ActualizarVida(float actual, float maxima)
    {
        if (textoVida == null) return;
        textoVida.text = "Cordura: " + Mathf.CeilToInt(actual) + "%";
    }

    void ActualizarTiempo()
    {
        if (textoTiempo == null) return;
        int minutos = Mathf.FloorToInt(TiempoJugado / 60f);
        int segundos = Mathf.FloorToInt(TiempoJugado % 60f);
        textoTiempo.text = minutos.ToString("00") + ":" + segundos.ToString("00");
    }

    void ActualizarGeneradores()
    {
        if (textoGeneradores == null) return;
        textoGeneradores.text = "Generadores: " + GeneradoresActivos + " / " + generadoresNecesarios;
    }
}