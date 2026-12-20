using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Minijuego : MonoBehaviour
{
    // Referencias a los elementos del panel
    [SerializeField] private RectTransform aguja;
    [SerializeField] private Image zonaVerde;
    [SerializeField] private TMP_Text textoAciertos;

    // Valores iniciales, editables desde el Inspector
    [Header("Configuración")]
    [SerializeField] private float velocidadInicial = 140f;
    [SerializeField] private float tamanioInicial = 54f;
    [SerializeField] private int aciertosNecesarios = 3;
    [SerializeField] private float achique = 0.75f;
    [SerializeField] private float aceleracion = 1.3f;

    // Avisos que reciben los scripts suscriptos (el generador)
    // Parlante y sonidos de acierto y error
    [Header("Sonido")]
    [SerializeField] private AudioSource fuente;
    [SerializeField] private AudioClip sonidoAcierto;
    [SerializeField] private AudioClip sonidoError;

    public event System.Action Completado;
    public event System.Action Fallado;
    public event System.Action Cancelado;

    // Estado actual de la partida del minijuego
    private float angulo;
    private float inicioZona;
    private float velocidad;
    private float tamanioZona;
    private int aciertos;
    private float tiempoApertura;

    // Muestra el panel y bloquea al jugador
    public void Abrir()
    {
        gameObject.SetActive(true);
        GameManager.Instancia.BloquearJugador(true);
    }

    // Oculta el panel y libera al jugador
    void Cerrar()
    {
        gameObject.SetActive(false);
        GameManager.Instancia.BloquearJugador(false);
    }

    // Se ejecuta cada vez que el panel se activa
    void OnEnable()
    {
        tiempoApertura = Time.time;
        Reiniciar();
    }

    void Update()
    {
        // No hace nada si el juego está en pausa
        if (GameManager.Instancia.Estado != EstadoJuego.Jugando) return;

        // Gira la aguja y mantiene el ángulo entre 0 y 360
        angulo = (angulo + velocidad * Time.deltaTime) % 360f;
        aguja.localEulerAngles = new Vector3(0f, 0f, -angulo);

        // Ignora las teclas durante los primeros 0,2 segundos
        if (Time.time - tiempoApertura < 0.2f) return;

        // E: comprueba si la aguja está en la zona verde
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (EstaEnZona())
                Acertar();
            else
                Fallar();
        }

        // Q: sale del minijuego sin encender el generador
        if (Input.GetKeyDown(KeyCode.Q))
        {
            Cerrar();
            Cancelado?.Invoke();
        }
    }

    // Suma un acierto; al llegar al máximo cierra y avisa, si no achica la zona y acelera
    void Acertar()
    {
        aciertos++;
        ActualizarTexto();
        if (fuente != null) fuente.PlayOneShot(sonidoAcierto);

        if (aciertos >= aciertosNecesarios)
        {
            Cerrar();
            Completado?.Invoke();
            return;
        }

        tamanioZona *= achique;
        velocidad *= aceleracion;
        NuevaZona();
    }

    // Avisa el fallo y vuelve todo al principio
    void Fallar()
    {
        if (fuente != null) fuente.PlayOneShot(sonidoError);
        Fallado?.Invoke();
        Reiniciar();
    }

    // Restaura aciertos, velocidad, tamaño y posición de la zona
    void Reiniciar()
    {
        angulo = 0f;
        aciertos = 0;
        velocidad = velocidadInicial;
        tamanioZona = tamanioInicial;
        NuevaZona();
        ActualizarTexto();
    }

    // Muestra los aciertos en pantalla
    void ActualizarTexto()
    {
        textoAciertos.text = "Aciertos: " + aciertos + " / " + aciertosNecesarios;
    }

    // Coloca la zona verde en un ángulo al azar con el tamaño actual
    void NuevaZona()
    {
        inicioZona = Random.Range(0f, 360f);
        zonaVerde.fillAmount = tamanioZona / 360f;
        zonaVerde.rectTransform.localEulerAngles = new Vector3(0f, 0f, -inicioZona);
    }

    // Devuelve true si la aguja está dentro de la zona verde
    bool EstaEnZona()
    {
        float distancia = (angulo - inicioZona + 360f) % 360f;
        return distancia <= tamanioZona;
    }
}
