using UnityEngine;

public static class Suelo
{
    // Devuelve el punto del piso debajo de una posición: el terreno o el piso de un edificio
    public static Vector3 Apoyar(Vector3 posicion)
    {
        float desde = posicion.y;

        Terrain terreno = Terrain.activeTerrain;
        if (terreno != null)
            desde = Mathf.Max(desde, terreno.SampleHeight(posicion) + terreno.transform.position.y);

        Vector3 origen = new Vector3(posicion.x, desde + 2f, posicion.z);
        if (Physics.Raycast(origen, Vector3.down, out RaycastHit golpe, 20f, ~0, QueryTriggerInteraction.Ignore))
            return golpe.point;

        return new Vector3(posicion.x, desde, posicion.z);
    }
}
