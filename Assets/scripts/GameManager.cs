using System.Collections;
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

    // Puntos con los que se arranca, los que da encender un generador y los que se pierden por segundo
    [Header("Puntos")]
    [SerializeField] private int puntosIniciales = 120;
    [SerializeField] private int puntosPorGenerador = 1000;
    [SerializeField] private int puntosPorObjeto = 50;
    [SerializeField] private float puntosPerdidosPorSegundo = 1f;

    // Acumula las fracciones de punto perdidas hasta juntar un punto entero
    private float perdidaAcumulada;

    [Header("Interfaz")]
    [SerializeField] private TMP_Text textoVida;
    [SerializeField] private TMP_Text textoTiempo;
    [SerializeField] private TMP_Text textoGeneradores;
    [SerializeField] private TMP_Text textoPuntos;
    [SerializeField] private TMP_Text textoResultadoVictoria;
    [SerializeField] private TMP_Text textoResultadoDerrota;
    [SerializeField] private GameObject panelPausa;
    [SerializeField] private GameObject panelVictoria;
    [SerializeField] private GameObject panelDerrota;
    [SerializeField] private TMP_Text textoAviso;
    [SerializeField] private MarcadorObjetivo marcadorSalida;

    [Header("Escenas")]
    [SerializeField] private string escenaMenu = "MenuPrincipal";

    public EstadoJuego Estado { get; private set; }
    public float TiempoJugado { get; private set; }
    public int GeneradoresActivos { get; private set; }
    public int Puntos { get; private set; }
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
        Enemigo.EnemigoMuerto += SumarPuntos;
    }

    void OnDisable()
    {
        if (cordura != null)
        {
            cordura.CorduraCambio -= ActualizarVida;
            cordura.JugadorMuerto -= Perder;
        }
        Enemigo.EnemigoMuerto -= SumarPuntos;
    }

    void Start()
    {
        Puntos = puntosIniciales;

        if (cordura != null)
            ActualizarVida(cordura.CorduraActual, cordura.CorduraMaxima);
        ActualizarGeneradores();
        ActualizarPuntos();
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
                PerderPuntosPorTiempo();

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

        // Guarda si ya se podía escapar ANTES de sumar este generador
        bool podiaEscapar = PuedeEscapar;

        GeneradoresActivos = Mathf.Min(GeneradoresActivos + 1, generadoresNecesarios);
        ActualizarGeneradores();
        SumarPuntos(puntosPorGenerador);

        // Si antes no se podía y ahora sí, este fue el último generador
        if (!podiaEscapar && PuedeEscapar)
            HabilitarEscape();
    }

    // Suma puntos y actualiza el HUD (la usan los enemigos, los generadores y la Sombra)
    public void SumarPuntos(int cantidad)
    {
        Puntos += cantidad;
        ActualizarPuntos();
    }

    // Suma los puntos por recoger un objeto (pila, fusible, bala, píldora o pistola)
    public void SumarPuntosPorObjeto()
    {
        SumarPuntos(puntosPorObjeto);
    }

    // Resta puntos con el paso del tiempo (de a uno entero), sin bajar de 0
    void PerderPuntosPorTiempo()
    {
        perdidaAcumulada += puntosPerdidosPorSegundo * Time.deltaTime;
        if (perdidaAcumulada < 1f) return;

        int aRestar = Mathf.FloorToInt(perdidaAcumulada);
        perdidaAcumulada -= aRestar;
        Puntos = Mathf.Max(0, Puntos - aRestar);
        ActualizarPuntos();
    }

    // Escribe los puntos en el HUD
    void ActualizarPuntos()
    {
        if (textoPuntos == null) return;
        textoPuntos.text = "Puntos: " + Puntos;
    }

    // Muestra el aviso y revela el punto azul de la salida
    void HabilitarEscape()
    {
        if (marcadorSalida != null) marcadorSalida.Revelar();
        if (textoAviso != null) StartCoroutine(MostrarAviso("Los generadores están encendidos. ¡ESCAPÁ!", 5f));
    }

    // Escribe el mensaje, espera unos segundos y lo borra
    IEnumerator MostrarAviso(string mensaje, float duracion)
    {
        textoAviso.text = mensaje;
        yield return new WaitForSeconds(duracion);
        textoAviso.text = "";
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
        {
            CambiarEstado(EstadoJuego.Victoria);
            TerminarPartida(true);
        }
    }

    void Perder()
    {
        if (Estado == EstadoJuego.Jugando)
        {
            CambiarEstado(EstadoJuego.Derrota);
            TerminarPartida(false);
        }
    }

    // Compara con lo guardado, guarda si se superó y muestra el resultado en el panel
    void TerminarPartida(bool gano)
    {
        int recordAnterior = PlayerPrefs.GetInt(ClavesGuardado.MejorPuntaje, 0);
        bool nuevoRecord = Puntos > recordAnterior;
        if (nuevoRecord)
            PlayerPrefs.SetInt(ClavesGuardado.MejorPuntaje, Puntos);

        bool nuevoTiempo = false;
        if (gano)
        {
            float mejorTiempo = PlayerPrefs.GetFloat(ClavesGuardado.MejorTiempo, float.MaxValue);
            if (TiempoJugado < mejorTiempo)
            {
                PlayerPrefs.SetFloat(ClavesGuardado.MejorTiempo, TiempoJugado);
                nuevoTiempo = true;
            }
        }

        PlayerPrefs.Save();

        TMP_Text texto = gano ? textoResultadoVictoria : textoResultadoDerrota;
        if (texto == null) return;

        string resultado = "Puntos: " + Puntos + "\nRécord: " + Mathf.Max(Puntos, recordAnterior);
        if (gano) resultado += "\nTiempo: " + FormatoTiempo(TiempoJugado);
        if (nuevoRecord) resultado += "\n<color=#FFD21F>¡NUEVO RÉCORD!</color>";
        else if (nuevoTiempo) resultado += "\n<color=#FFD21F>¡MEJOR TIEMPO!</color>";

        texto.text = resultado;
    }

    // Convierte segundos en "mm:ss"
    string FormatoTiempo(float segundos)
    {
        return Mathf.FloorToInt(segundos / 60f).ToString("00") + ":" + Mathf.FloorToInt(segundos % 60f).ToString("00");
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