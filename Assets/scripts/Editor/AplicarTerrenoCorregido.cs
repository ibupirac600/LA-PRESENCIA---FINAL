using System.IO;
using UnityEditor;
using UnityEngine;

public static class AplicarTerrenoCorregido
{
    private const string CarpetaDatos = "Herramientas";

    [MenuItem("La Presencia/Aplicar terreno corregido")]
    private static void Aplicar()
    {
        Terrain terreno = Object.FindAnyObjectByType<Terrain>();
        if (terreno == null)
        {
            EditorUtility.DisplayDialog("Terreno", "No hay ningún Terrain en la escena abierta.", "OK");
            return;
        }

        string rutaAlturas = Path.Combine(CarpetaDatos, "terreno_corregido.bytes");
        string rutaArboles = Path.Combine(CarpetaDatos, "arboles_corregidos.bytes");
        if (!File.Exists(rutaAlturas) || !File.Exists(rutaArboles))
        {
            EditorUtility.DisplayDialog("Terreno", "Faltan los archivos en la carpeta Herramientas del proyecto.", "OK");
            return;
        }

        TerrainData datos = terreno.terrainData;
        Undo.RegisterCompleteObjectUndo(datos, "Aplicar terreno corregido");

        using (BinaryReader lector = new BinaryReader(File.OpenRead(rutaAlturas)))
        {
            int resolucion = lector.ReadInt32();
            if (resolucion != datos.heightmapResolution)
            {
                EditorUtility.DisplayDialog("Terreno", "La resolución del terreno no coincide.", "OK");
                return;
            }

            float[,] alturas = new float[resolucion, resolucion];
            for (int z = 0; z < resolucion; z++)
                for (int x = 0; x < resolucion; x++)
                    alturas[z, x] = lector.ReadSingle();

            datos.SetHeights(0, 0, alturas);
        }

        using (BinaryReader lector = new BinaryReader(File.OpenRead(rutaArboles)))
        {
            int cantidad = lector.ReadInt32();
            TreeInstance[] arboles = new TreeInstance[cantidad];

            for (int i = 0; i < cantidad; i++)
            {
                TreeInstance arbol = new TreeInstance();
                arbol.position = new Vector3(lector.ReadSingle(), lector.ReadSingle(), lector.ReadSingle());
                arbol.widthScale = lector.ReadSingle();
                arbol.heightScale = lector.ReadSingle();
                arbol.rotation = lector.ReadSingle();
                arbol.color = new Color32(lector.ReadByte(), lector.ReadByte(), lector.ReadByte(), lector.ReadByte());
                arbol.lightmapColor = new Color32(lector.ReadByte(), lector.ReadByte(), lector.ReadByte(), lector.ReadByte());
                arbol.prototypeIndex = lector.ReadInt32();
                arboles[i] = arbol;
            }

            datos.SetTreeInstances(arboles, true);
        }

        TerrainCollider colisionador = terreno.GetComponent<TerrainCollider>();
        if (colisionador != null)
        {
            colisionador.enabled = false;
            colisionador.enabled = true;
        }

        EditorUtility.SetDirty(datos);
        AssetDatabase.SaveAssets();
        EditorUtility.DisplayDialog("Terreno", "Terreno y árboles actualizados.", "OK");
    }
}
