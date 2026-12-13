using System;
using UnityEngine;

public static class EventosJuego
{
    public static event Action<Vector3> MinijuegoFallado;

    public static void FallarMinijuego(Vector3 posicionJugador)
    {
        MinijuegoFallado?.Invoke(posicionJugador);
    }
}
