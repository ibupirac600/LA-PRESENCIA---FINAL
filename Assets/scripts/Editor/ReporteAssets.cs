using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

public static class ReporteAssets
{
    private const string RutaReporte = "Herramientas/reporte_assets.txt";
    private const string RutaLista = "Herramientas/assets_sin_usar.txt";

    private static readonly string[] CarpetasProtegidas =
    {
        "Assets/scripts",
        "Assets/prefabs",
        "Assets/Scenes",
        "Assets/Settings",
        "Assets/Starter Assets",
        "Assets/TextMesh Pro",
        "Assets/UI",
        "Assets/audio",
        "Assets/Dark Big Ghosts LITE",
        "Assets/Demon Horror Creature with Weapon",
        "Assets/mixamo"
    };

    [MenuItem("La Presencia/Limpieza/1. Generar reporte de assets sin usar")]
    private static void GenerarReporte()
    {
        List<string> raices = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToList();
        raices.AddRange(AssetDatabase.FindAssets("", CarpetasProtegidas.Where(AssetDatabase.IsValidFolder).ToArray()).Select(AssetDatabase.GUIDToAssetPath));
        raices.Add("Assets/InputSystem_Actions.inputactions");

        HashSet<string> usados = new HashSet<string>(AssetDatabase.GetDependencies(raices.Distinct().ToArray(), true));

        string[] todos = AssetDatabase.GetAllAssetPaths()
            .Where(p => p.StartsWith("Assets/") && !AssetDatabase.IsValidFolder(p))
            .ToArray();

        Dictionary<string, long[]> porCarpeta = new Dictionary<string, long[]>();
        List<string> sinUsar = new List<string>();

        foreach (string ruta in todos)
        {
            string[] partes = ruta.Split('/');
            string carpeta = partes.Length > 2 ? partes[0] + "/" + partes[1] : "Assets (archivos sueltos)";
            long tamanio = File.Exists(ruta) ? new FileInfo(ruta).Length : 0;

            if (!porCarpeta.ContainsKey(carpeta)) porCarpeta[carpeta] = new long[4];

            bool protegido = ruta.Contains("/Editor/") || ruta.Contains("/Resources/") || ruta.EndsWith(".cs") || ruta.EndsWith(".asmdef");
            if (usados.Contains(ruta) || protegido)
            {
                porCarpeta[carpeta][0]++;
                porCarpeta[carpeta][1] += tamanio;
            }
            else
            {
                porCarpeta[carpeta][2]++;
                porCarpeta[carpeta][3] += tamanio;
                sinUsar.Add(ruta);
            }
        }

        StringBuilder reporte = new StringBuilder();
        reporte.AppendLine("carpeta\tusados\tMB_usados\tsin_usar\tMB_sin_usar");
        foreach (var par in porCarpeta.OrderByDescending(p => p.Value[3]))
            reporte.AppendLine(par.Key + "\t" + par.Value[0] + "\t" + (par.Value[1] / 1048576f).ToString("0.0") + "\t" + par.Value[2] + "\t" + (par.Value[3] / 1048576f).ToString("0.0"));

        Directory.CreateDirectory("Herramientas");
        File.WriteAllText(RutaReporte, reporte.ToString());
        File.WriteAllLines(RutaLista, sinUsar.Select(r => r + "\t" + (File.Exists(r) ? new FileInfo(r).Length : 0)));

        EditorUtility.DisplayDialog("Limpieza", "Reporte generado en la carpeta Herramientas.\nAssets sin usar: " + sinUsar.Count, "OK");
    }

    [MenuItem("La Presencia/Limpieza/2. Mover a la papelera los assets sin usar")]
    private static void MoverAPapelera()
    {
        string rutaAprobada = "Herramientas/borrar.txt";
        if (!File.Exists(rutaAprobada))
        {
            EditorUtility.DisplayDialog("Limpieza", "Falta el archivo Herramientas/borrar.txt con la lista aprobada.", "OK");
            return;
        }

        string[] rutas = File.ReadAllLines(rutaAprobada).Select(l => l.Trim()).Where(l => l.Length > 0 && (File.Exists(l) || Directory.Exists(l))).ToArray();

        if (!EditorUtility.DisplayDialog("Limpieza", "Se van a mover " + rutas.Length + " elementos a la Papelera de reciclaje de Windows.\nSe pueden recuperar desde ahí.\n\n¿Continuar?", "Sí, mover", "Cancelar"))
            return;

        List<string> fallidos = new List<string>();
        AssetDatabase.MoveAssetsToTrash(rutas, fallidos);
        AssetDatabase.Refresh();

        EditorUtility.DisplayDialog("Limpieza", "Listo. Movidos: " + (rutas.Length - fallidos.Count) + "\nFallidos: " + fallidos.Count, "OK");
    }
}
