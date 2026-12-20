using System.Collections;
using UnityEngine;

public class Generador : MonoBehaviour, IInteractuable
{
    // Estados posibles del generador
    private enum EstadoGenerador { Apagado, ConFusible, EnMinijuego, Encendido }

    // Luz, sonido, colores y daño, editables desde el Inspector
    [SerializeField] private Light luzAviso;
    [SerializeField] private AudioSource zumbido;
    [SerializeField] private float intervaloParpadeo = 0.5f;
    [SerializeField] private Color colorApagado = Color.red;
    [SerializeField] private Color colorConFusible = Color.yellow;
    [SerializeField] private Color colorEncendido = Color.green;
    [SerializeField] private int danioPorFallo = 5;

    private EstadoGenerador estado = EstadoGenerador.Apagado;

    // Permite que otros scripts pregunten si ya está encendido
    public bool Encendido => estado == EstadoGenerador.Encendido;
    private Minijuego minijuego;
    private Cordura cordura;

    // Texto que muestra el Interactor según el estado
    public string TextoInteraccion
    {
        get
        {
            switch (estado)
            {
                case EstadoGenerador.ConFusible:
                    return "[E] Encender generador";
                case EstadoGenerador.EnMinijuego:
                    return "";
                case EstadoGenerador.Encendido:
                    return "Generador encendido";
                default:
                    if (Inventario.Instancia.Fusibles > 0)
                        return "[E] Colocar fusible";
                    return "Necesitás un fusible";
            }
        }
    }

    // Busca el minijuego (aunque esté desactivado) y la cordura, y arranca el parpadeo
    void Start()
    {
        minijuego = FindAnyObjectByType<Minijuego>(FindObjectsInactive.Include);
        cordura = FindAnyObjectByType<Cordura>();
        luzAviso.color = colorApagado;
        StartCoroutine(Parpadear());
    }

    // Tecla E: coloca el fusible o abre el minijuego según el estado
    public void Interactuar(GameObject jugador)
    {
        switch (estado)
        {
            case EstadoGenerador.Apagado:
                if (Inventario.Instancia.UsarFusible())
                {
                    estado = EstadoGenerador.ConFusible;
                    luzAviso.color = colorConFusible;
                }
                break;
            case EstadoGenerador.ConFusible:
                EmpezarMinijuego();
                break;
        }
    }

    // Se suscribe a los avisos del minijuego y lo abre
    void EmpezarMinijuego()
    {
        estado = EstadoGenerador.EnMinijuego;
        minijuego.Completado += AlCompletar;
        minijuego.Fallado += AlFallar;
        minijuego.Cancelado += AlCancelar;
        minijuego.Abrir();
    }

    // Enciende el generador y lo registra en el GameManager
    void AlCompletar()
    {
        DejarDeEscuchar();
        estado = EstadoGenerador.Encendido;
        luzAviso.enabled = true;
        luzAviso.color = colorEncendido;
        if (zumbido != null) zumbido.pitch = 1.4f;
        GameManager.Instancia.RegistrarGenerador();
        if (TryGetComponent(out MarcadorObjetivo marcador)) marcador.Quitar();
    }

    // Quita cordura y anuncia el fallo a los enemigos
    void AlFallar()
    {
        cordura.RecibirDanio(danioPorFallo);
        EventosJuego.FallarMinijuego(transform.position);
    }

    // Vuelve al estado con fusible para poder reintentar
    void AlCancelar()
    {
        DejarDeEscuchar();
        estado = EstadoGenerador.ConFusible;
    }

    // Se desuscribe de los avisos del minijuego
    void DejarDeEscuchar()
    {
        minijuego.Completado -= AlCompletar;
        minijuego.Fallado -= AlFallar;
        minijuego.Cancelado -= AlCancelar;
    }

    // Se desuscribe si el generador se destruye
    void OnDestroy()
    {
        if (minijuego != null) DejarDeEscuchar();
    }

    // Prende y apaga la luz hasta que el generador se encienda
    IEnumerator Parpadear()
    {
        while (estado != EstadoGenerador.Encendido)
        {
            luzAviso.enabled = !luzAviso.enabled;
            yield return new WaitForSeconds(intervaloParpadeo);
        }
    }
}
