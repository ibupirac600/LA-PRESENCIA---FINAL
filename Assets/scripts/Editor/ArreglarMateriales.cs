using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class ArreglarMateriales
{
    // Busca materiales con shaders que no reciben la luz 3D (2D, Sprite o Unlit) y los pasa a URP Lit
    [MenuItem("La Presencia/Arreglar materiales con brillo propio")]
    private static void Arreglar()
    {
        Shader lit = Shader.Find("Universal Render Pipeline/Lit");
        List<Material> afectados = new List<Material>();
        List<string> detalle = new List<string>();

        foreach (string guid in AssetDatabase.FindAssets("t:Material", new[] { "Assets" }))
        {
            string ruta = AssetDatabase.GUIDToAssetPath(guid);
            if (ruta.StartsWith("Assets/UI") || ruta.StartsWith("Assets/TextMesh Pro")) continue;

            Material material = AssetDatabase.LoadAssetAtPath<Material>(ruta);
            if (material == null || material.shader == null) continue;

            string nombreShader = material.shader.name;
            bool noRecibeLuz = nombreShader.Contains("2D") || nombreShader.Contains("Sprite") || nombreShader.Contains("Unlit");
            if (!noRecibeLuz) continue;

            afectados.Add(material);
            detalle.Add(ruta + "  (" + nombreShader + ")");
        }

        if (afectados.Count == 0)
        {
            EditorUtility.DisplayDialog("Materiales", "No se encontraron materiales con brillo propio.", "OK");
            return;
        }

        Debug.Log("Materiales que no reciben luz (" + afectados.Count + "):\n" + string.Join("\n", detalle));

        if (!EditorUtility.DisplayDialog("Materiales", "Se encontraron " + afectados.Count + " materiales que no reciben la luz de la escena.\nLa lista está en la Console.\n\n¿Pasarlos a URP Lit?", "Sí, arreglar", "Cancelar"))
            return;

        Undo.RecordObjects(afectados.ToArray(), "Arreglar materiales");

        foreach (Material material in afectados)
        {
            material.shader = lit;

            Texture principal = material.GetTexture("_MainTex");
            if (principal != null) material.SetTexture("_BaseMap", principal);
            material.SetColor("_BaseColor", material.GetColor("_Color"));

            if (material.GetTexture("_BumpMap") != null) material.EnableKeyword("_NORMALMAP");
            if (material.GetTexture("_MetallicGlossMap") != null) material.EnableKeyword("_METALLICSPECGLOSSMAP");

            material.SetFloat("_Smoothness", Mathf.Min(material.GetFloat("_Glossiness"), 0.3f));
            material.SetFloat("_EnvironmentReflections", 0f);
            material.EnableKeyword("_ENVIRONMENTREFLECTIONS_OFF");

            EditorUtility.SetDirty(material);
        }

        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Materiales", "Listo: " + afectados.Count + " materiales pasados a URP Lit.", "OK");
    }
}
