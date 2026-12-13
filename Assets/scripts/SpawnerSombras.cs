using System.Collections;
using UnityEngine;

public class SpawnerSombras : MonoBehaviour
{
    // Prefab de la Sombra y segundos entre apariciones
    [SerializeField] private Sombra prefabSombra;
    [SerializeField] private float intervalo = 90f;

    // Se suscribe al aviso de minijuego fallado
    void OnEnable()
    {
        EventosJuego.MinijuegoFallado += AlFallarMinijuego;
    }

    // Se desuscribe al desactivarse
    void OnDisable()
    {
        EventosJuego.MinijuegoFallado -= AlFallarMinijuego;
    }

    // Arranca el ciclo de apariciones
    void Start()
    {
        StartCoroutine(Ciclo());
    }

    // Tecla T de prueba (solo en el editor)
    void Update()
    {
#if UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.T))
            Atacar();
#endif
    }

    // Cada intervalo hace aparecer la Sombra si no hay una activa
    IEnumerator Ciclo()
    {
        while (true)
        {
            yield return new WaitForSeconds(intervalo);
            if (BuscarSombraActiva() == null)
                Atacar();
        }
    }

    // Al fallar el minijuego, la Sombra ataca
    void AlFallarMinijuego(Vector3 posicionJugador)
    {
        Atacar();
    }

    // Hace reaparecer la Sombra activa o crea una nueva
    void Atacar()
    {
        Sombra sombra = BuscarSombraActiva();

        if (sombra != null)
            sombra.Reaparecer();
        else
            Instantiate(prefabSombra, transform);
    }

    // Devuelve la Sombra viva, si hay una
    Sombra BuscarSombraActiva()
    {
        foreach (Transform hijo in transform)
        {
            Sombra sombra = hijo.GetComponent<Sombra>();
            if (sombra != null && sombra.Activa)
                return sombra;
        }
        return null;
    }
}
