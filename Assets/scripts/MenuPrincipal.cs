using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Maneja el menú principal: paneles, récord, volumen y el fundido al empezar
public class MenuPrincipal : MonoBehaviour
{
    [Header("Escenas")]
    [SerializeField] private string escenaJuego = "nvl1";

    [Header("Paneles")]
    [SerializeField] private GameObject panelPrincipal;
    [SerializeField] private GameObject panelComoJugar;
    [SerializeField] private GameObject panelOpciones;

    [Header("Récord y opciones")]
    [SerializeField] private TMP_Text textoRecord;
    [SerializeField] private Slider sliderVolumen;

    [Header("Fundido a negro")]
    [SerializeField] private CanvasGroup fundidoNegro;
    [SerializeField] private float duracionFundido = 1.2f;

    private bool cargando;

    // Deja el tiempo y el mouse normales, carga lo guardado y aparece desde negro
    void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        MostrarSolo(panelPrincipal);

        float volumen = PlayerPrefs.GetFloat(ClavesGuardado.Volumen, 1f);
        AudioListener.volume = volumen;
        if (sliderVolumen != null)
        {
            sliderVolumen.SetValueWithoutNotify(volumen);
            sliderVolumen.onValueChanged.AddListener(CambiarVolumen);
        }

        MostrarRecord();

        if (fundidoNegro != null)
            StartCoroutine(Fundir(1f, 0f));
    }

    // Botón JUGAR: funde a negro y después carga el nivel
    public void Jugar()
    {
        if (cargando) return;
        cargando = true;
        StartCoroutine(FundirYCargar());
    }

    public void AbrirComoJugar()
    {
        MostrarSolo(panelComoJugar);
    }

    public void AbrirOpciones()
    {
        MostrarSolo(panelOpciones);
    }

    // Botón VOLVER de los paneles secundarios
    public void Volver()
    {
        MostrarSolo(panelPrincipal);
    }

    public void Salir()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    // Lo llama el slider: aplica el volumen y lo guarda
    public void CambiarVolumen(float valor)
    {
        AudioListener.volume = valor;
        PlayerPrefs.SetFloat(ClavesGuardado.Volumen, valor);
        PlayerPrefs.Save();
    }

    // Botón de opciones para borrar el récord guardado
    public void BorrarRecord()
    {
        PlayerPrefs.DeleteKey(ClavesGuardado.MejorPuntaje);
        PlayerPrefs.DeleteKey(ClavesGuardado.MejorTiempo);
        PlayerPrefs.Save();
        MostrarRecord();
    }

    // Lee el récord de PlayerPrefs y lo escribe en pantalla
    void MostrarRecord()
    {
        if (textoRecord == null) return;

        int puntaje = PlayerPrefs.GetInt(ClavesGuardado.MejorPuntaje, 0);
        if (puntaje <= 0)
        {
            textoRecord.text = "Récord: ---";
            return;
        }

        string texto = "Récord: " + puntaje + " pts";
        if (PlayerPrefs.HasKey(ClavesGuardado.MejorTiempo))
        {
            float tiempo = PlayerPrefs.GetFloat(ClavesGuardado.MejorTiempo);
            texto += "   |   Mejor escape: " + Mathf.FloorToInt(tiempo / 60f).ToString("00") + ":" + Mathf.FloorToInt(tiempo % 60f).ToString("00");
        }
        textoRecord.text = texto;
    }

    // Activa un panel y apaga los demás
    void MostrarSolo(GameObject panel)
    {
        if (panelPrincipal != null) panelPrincipal.SetActive(panel == panelPrincipal);
        if (panelComoJugar != null) panelComoJugar.SetActive(panel == panelComoJugar);
        if (panelOpciones != null) panelOpciones.SetActive(panel == panelOpciones);
    }

    IEnumerator FundirYCargar()
    {
        if (fundidoNegro != null)
            yield return Fundir(0f, 1f);
        SceneManager.LoadScene(escenaJuego);
    }

    // Cambia de a poco la transparencia del panel negro, y bloquea clics mientras se ve
    IEnumerator Fundir(float desde, float hasta)
    {
        fundidoNegro.blocksRaycasts = true;
        float t = 0f;
        while (t < duracionFundido)
        {
            t += Time.unscaledDeltaTime;
            fundidoNegro.alpha = Mathf.Lerp(desde, hasta, t / duracionFundido);
            yield return null;
        }
        fundidoNegro.alpha = hasta;
        fundidoNegro.blocksRaycasts = hasta > 0.5f;
    }
}
