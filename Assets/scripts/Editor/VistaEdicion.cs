using UnityEditor;

public static class VistaEdicion
{
    [MenuItem("La Presencia/Alternar oscuridad en vista Scene")]
    static void Alternar()
    {
        SceneView vista = SceneView.lastActiveSceneView;
        if (vista == null) return;

        bool estabaOscuro = vista.sceneLighting;

        vista.sceneLighting = !estabaOscuro;
        vista.sceneViewState.showFog = !estabaOscuro;
        vista.Repaint();
    }
}
