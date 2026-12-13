using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class ApoyarEstructuras
{
    private static readonly string[] Excluidos =
    {
        "Terrain", "Environment", "navmesh", "Puntos", "Spawner", "UI_", "GameManager",
        "MainCamera", "PlayerFollowCamera", "PlayerCapsule", "Directional", "Canvas",
        "EventSystem", "Global", "agua", "Salida", "house_roof", "stove", "junk_window",
        "Grass Patch"
    };

    [MenuItem("La Presencia/Apoyar estructuras en el piso")]
    private static void Apoyar()
    {
        Terrain terreno = Object.FindAnyObjectByType<Terrain>();
        if (terreno == null)
        {
            EditorUtility.DisplayDialog("Estructuras", "No hay Terrain en la escena.", "OK");
            return;
        }

        StringBuilder reporte = new StringBuilder();
        List<string> desnivelados = new List<string>();
        int movidos = 0;

        foreach (GameObject raiz in SceneManager.GetActiveScene().GetRootGameObjects())
        {
            if (Excluidos.Any(e => raiz.name.StartsWith(e))) continue;

            Renderer[] renderers = raiz.GetComponentsInChildren<Renderer>()
                .Where(r => r.enabled && !(r is ParticleSystemRenderer)).ToArray();
            if (renderers.Length == 0) continue;

            Bounds limites = renderers[0].bounds;
            foreach (Renderer r in renderers) limites.Encapsulate(r.bounds);

            List<float> alturas = new List<float>();
            for (float x = limites.min.x; x <= limites.max.x; x += 0.5f)
                for (float z = limites.min.z; z <= limites.max.z; z += 0.5f)
                    alturas.Add(terreno.SampleHeight(new Vector3(x, 0f, z)) + terreno.transform.position.y);
            alturas.Sort();

            float ancho = Mathf.Max(limites.size.x, limites.size.z);
            bool grande = ancho > 6f;
            float piso = grande ? alturas[Mathf.FloorToInt(alturas.Count * 0.15f)] : alturas[0];
            float hundido = grande ? 0.05f : (raiz.name.Contains("Rock") ? 0.2f : 0.1f);

            float objetivo = piso - hundido;
            float diferencia = objetivo - limites.min.y;
            if (Mathf.Abs(diferencia) < 0.02f) continue;

            Undo.RecordObject(raiz.transform, "Apoyar estructuras");
            raiz.transform.position += Vector3.up * diferencia;
            movidos++;
            reporte.AppendLine(raiz.name + ": " + diferencia.ToString("+0.00;-0.00") + " m");

            float desnivel = alturas[alturas.Count - 1] - alturas[0];
            if (grande && desnivel > 1f)
                desnivelados.Add(raiz.name + " (" + desnivel.ToString("0.0") + " m)");
        }

        Debug.Log("Estructuras movidas: " + movidos + "\n" + reporte);

        string mensaje = "Estructuras acomodadas: " + movidos + ".\nEl detalle está en la Console.";
        if (desnivelados.Count > 0)
            mensaje += "\n\nEstas quedan sobre terreno muy desparejo; conviene aplanar el piso debajo con Set Height:\n" + string.Join("\n", desnivelados);

        EditorUtility.DisplayDialog("Estructuras", mensaje, "OK");
    }
}
