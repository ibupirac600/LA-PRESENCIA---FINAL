using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

public static class RestaurarTexturas
{
    private static readonly Regex PalabrasColor = new Regex(@"(albedo|basecolor|base_color|diffuse|_dif|_d$|color|_col$)", RegexOptions.IgnoreCase);
    private static readonly Regex PalabrasQuitar = new Regex(@"(^m_|^mat_|diffuse|_dif$|_mat$| mat$)", RegexOptions.IgnoreCase);

    // Busca materiales URP Lit sin textura de color y les asigna la textura que les corresponde por nombre
    [MenuItem("La Presencia/Restaurar texturas de materiales")]
    private static void Restaurar()
    {
        Shader lit = Shader.Find("Universal Render Pipeline/Lit");
        List<(Material material, Texture2D textura)> asignaciones = new List<(Material, Texture2D)>();
        List<string> sinResolver = new List<string>();

        foreach (string guid in AssetDatabase.FindAssets("t:Material", new[] { "Assets" }))
        {
            string ruta = AssetDatabase.GUIDToAssetPath(guid);
            Material material = AssetDatabase.LoadAssetAtPath<Material>(ruta);
            if (material == null || material.shader != lit) continue;
            if (material.GetTexture("_BaseMap") != null) continue;

            string[] partes = ruta.Split('/');
            if (partes.Length < 3) continue;
            string carpetaPaquete = partes[0] + "/" + partes[1];
            if (carpetaPaquete == "Assets/materiales" || carpetaPaquete == "Assets/prefabs" || carpetaPaquete == "Assets/UI") continue;

            Texture2D textura = BuscarTextura(material.name, carpetaPaquete);
            if (textura != null) asignaciones.Add((material, textura));
            else sinResolver.Add(ruta);
        }

        if (asignaciones.Count == 0)
        {
            EditorUtility.DisplayDialog("Texturas", "No hay materiales para restaurar.", "OK");
            return;
        }

        Debug.Log("Texturas a restaurar (" + asignaciones.Count + "):\n" +
                  string.Join("\n", asignaciones.Select(a => a.material.name + "  <-  " + AssetDatabase.GetAssetPath(a.textura))) +
                  (sinResolver.Count > 0 ? "\n\nSin textura encontrada (revisar a mano si se ven blancos):\n" + string.Join("\n", sinResolver) : ""));

        if (!EditorUtility.DisplayDialog("Texturas", "Se encontraron " + asignaciones.Count + " materiales sin su textura de color.\nLa lista está en la Console.\n\n¿Restaurarlas?", "Sí, restaurar", "Cancelar"))
            return;

        Undo.RecordObjects(asignaciones.Select(a => (Object)a.material).ToArray(), "Restaurar texturas");
        foreach (var (material, textura) in asignaciones)
        {
            material.SetTexture("_BaseMap", textura);
            material.SetTexture("_MainTex", textura);
            material.SetColor("_BaseColor", Color.white);
            EditorUtility.SetDirty(material);
        }

        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Texturas", "Listo: " + asignaciones.Count + " materiales restaurados.", "OK");
    }

    // Elige, dentro del mismo paquete, la textura de color cuyo nombre o carpeta coincide con el material
    private static Texture2D BuscarTextura(string nombreMaterial, string carpetaPaquete)
    {
        string nucleo = Normalizar(PalabrasQuitar.Replace(nombreMaterial, ""));
        if (nucleo.Length < 3) return null;

        Texture2D mejor = null;
        int mejorPuntaje = int.MaxValue;

        foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { carpetaPaquete }))
        {
            string ruta = AssetDatabase.GUIDToAssetPath(guid);
            string nombre = Path.GetFileNameWithoutExtension(ruta);
            string nombreNorm = Normalizar(nombre);
            string rutaNorm = Normalizar(ruta.Substring(carpetaPaquete.Length));

            bool exacto = nombreNorm == Normalizar(nombreMaterial);
            bool esColor = PalabrasColor.IsMatch(nombre) && !Regex.IsMatch(nombre, "(normal|_n$|nrm|metallic|rough|height|occlusion|_ao|emission|mask)", RegexOptions.IgnoreCase);
            if (!exacto && (!esColor || !rutaNorm.Contains(nucleo))) continue;

            string completo = Normalizar(nombreMaterial);
            int puntaje;
            if (exacto) puntaje = 0;
            else if (nombreNorm.StartsWith(completo)) puntaje = 50 + nombreNorm.Length - completo.Length;
            else if (nombreNorm.StartsWith(nucleo)) puntaje = 100 + nombreNorm.Length - nucleo.Length;
            else puntaje = 1000 + nombreNorm.Replace(nucleo, "").Length;
            if (puntaje < mejorPuntaje)
            {
                mejorPuntaje = puntaje;
                mejor = AssetDatabase.LoadAssetAtPath<Texture2D>(ruta);
            }
        }
        return mejor;
    }

    // Deja solo letras y números en minúscula
    private static string Normalizar(string texto)
    {
        return Regex.Replace(texto.ToLowerInvariant(), "[^a-z0-9]", "");
    }
}
