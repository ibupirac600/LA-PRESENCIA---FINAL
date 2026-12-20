using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Arma automáticamente la interfaz del menú principal: paneles, botones, slider, récord y fundido
public static class ArmarMenuPrincipal
{
    private static readonly Color ColorHueso = new Color(0.843f, 0.804f, 0.765f);
    private static readonly Color ColorRojo = new Color(0.69f, 0.06f, 0.06f);
    private static readonly Color ColorRojoOscuro = new Color(0.38f, 0f, 0f);
    private static readonly Color ColorGris = new Color(0.55f, 0.55f, 0.58f);

    private const string TextoComoJugar =
        "<b>OBJETIVO</b>\n" +
        "Encendé los 3 generadores y escapá antes de perder la cordura.\n" +
        "Cada generador necesita un fusible y superar el minijuego.\n\n" +
        "<b>CONTROLES</b>\n" +
        "WASD  -  Moverse\n" +
        "Shift  -  Correr\n" +
        "Mouse  -  Mirar\n" +
        "F  -  Linterna (ilumina a la Sombra para destruirla)\n" +
        "Clic izquierdo  -  Disparar\n" +
        "E  -  Interactuar / acertar en el minijuego\n" +
        "Q  -  Salir del minijuego\n" +
        "Esc  -  Pausa";

    [MenuItem("La Presencia/Armar menú principal")]
    private static void Armar()
    {
        Canvas canvas = Object.FindAnyObjectByType<Canvas>();
        if (SceneManager.GetActiveScene().name != "MenuPrincipal" || canvas == null)
        {
            EditorUtility.DisplayDialog("Menú", "Abrí la escena MenuPrincipal (tiene que tener un Canvas) y volvé a intentar.", "OK");
            return;
        }

        Undo.IncrementCurrentGroup();
        int grupo = Undo.GetCurrentGroup();
        Transform raiz = canvas.transform;

        ConfigurarCanvas(canvas);

        // Rescata el título antes de borrar paneles viejos (por si se corre dos veces)
        TextMeshProUGUI titulo = BuscarHijo(raiz, "TITULO")?.GetComponent<TextMeshProUGUI>();
        if (titulo != null) Undo.SetTransformParent(titulo.transform, raiz, "Menu");

        foreach (string nombre in new[] { "FONDO", "BOTONjugar", "BOTONsalir", "Oscurecer", "PanelPrincipal", "PanelComoJugar", "PanelOpciones", "FundidoNegro" })
        {
            Transform viejo = raiz.Find(nombre);
            if (viejo != null) Undo.DestroyObjectImmediate(viejo.gameObject);
        }

        if (titulo == null) titulo = CrearTexto("TITULO", raiz, "LA PRESENCIA", 130, ColorHueso, null);
        TMP_FontAsset fuente = titulo.font != null ? titulo.font : TMP_Settings.defaultFontAsset;
        Material materialSimple = MaterialTextoSimple(fuente);

        // Velo oscuro detrás de todo para que se lean las letras sobre el mapa
        Image velo = CrearImagen("Oscurecer", raiz, new Color(0f, 0f, 0f, 0.35f));
        Estirar(velo.rectTransform);
        velo.raycastTarget = false;

        MenuPrincipal menu = BuscarOCrearMenu();

        // ---------- Panel principal ----------
        RectTransform principal = CrearPanel("PanelPrincipal", raiz);

        Undo.SetTransformParent(titulo.transform, principal, "Menu");
        Undo.RecordObject(titulo, "Menu");
        Undo.RecordObject(titulo.rectTransform, "Menu");
        Ubicar(titulo.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -230f), new Vector2(1600f, 220f));
        titulo.fontSize = 130;
        titulo.alignment = TextAlignmentOptions.Center;
        titulo.textWrappingMode = TextWrappingModes.NoWrap;
        titulo.characterSpacing = 8f;
        titulo.raycastTarget = false;
        if (titulo.GetComponent<TituloParpadeo>() == null) Undo.AddComponent<TituloParpadeo>(titulo.gameObject);

        TextMeshProUGUI subtitulo = CrearTexto("Subtitulo", principal, "<i>No estás solo.</i>", 36, ColorRojo, fuente, materialSimple);
        Ubicar(subtitulo.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -360f), new Vector2(800f, 60f));

        Button jugar = CrearBoton("BotonJugar", principal, "JUGAR", new Vector2(0f, -40f), fuente, materialSimple);
        Button comoJugar = CrearBoton("BotonComoJugar", principal, "CÓMO JUGAR", new Vector2(0f, -125f), fuente, materialSimple);
        Button opciones = CrearBoton("BotonOpciones", principal, "OPCIONES", new Vector2(0f, -210f), fuente, materialSimple);
        Button salir = CrearBoton("BotonSalir", principal, "SALIR", new Vector2(0f, -295f), fuente, materialSimple);

        TextMeshProUGUI record = CrearTexto("TextoRecord", principal, "Récord: ---", 30, ColorGris, fuente, materialSimple);
        Ubicar(record.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 70f), new Vector2(1000f, 50f));

        // ---------- Panel cómo jugar ----------
        RectTransform panelComo = CrearPanel("PanelComoJugar", raiz);
        TextMeshProUGUI tituloComo = CrearTexto("Titulo", panelComo, "CÓMO JUGAR", 72, ColorHueso, fuente, materialSimple);
        Ubicar(tituloComo.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -130f), new Vector2(1000f, 100f));
        TextMeshProUGUI cuerpo = CrearTexto("Texto", panelComo, TextoComoJugar, 34, ColorHueso, fuente, materialSimple);
        cuerpo.alignment = TextAlignmentOptions.Left;
        cuerpo.lineSpacing = 10f;
        Ubicar(cuerpo.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 0f), new Vector2(1100f, 600f));
        Button volverComo = CrearBoton("BotonVolver", panelComo, "VOLVER", Vector2.zero, fuente, materialSimple);
        Ubicar((RectTransform)volverComo.transform, new Vector2(0.5f, 0f), new Vector2(0f, 110f), new Vector2(420f, 70f));

        // ---------- Panel opciones ----------
        RectTransform panelOpc = CrearPanel("PanelOpciones", raiz);
        TextMeshProUGUI tituloOpc = CrearTexto("Titulo", panelOpc, "OPCIONES", 72, ColorHueso, fuente, materialSimple);
        Ubicar(tituloOpc.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -130f), new Vector2(1000f, 100f));
        TextMeshProUGUI etiquetaVol = CrearTexto("TextoVolumen", panelOpc, "Volumen", 40, ColorHueso, fuente, materialSimple);
        Ubicar(etiquetaVol.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 110f), new Vector2(600f, 60f));
        Slider slider = CrearSlider(panelOpc);
        Button borrar = CrearBoton("BotonBorrarRecord", panelOpc, "BORRAR RÉCORD", new Vector2(0f, -100f), fuente, materialSimple);
        Button volverOpc = CrearBoton("BotonVolver", panelOpc, "VOLVER", Vector2.zero, fuente, materialSimple);
        Ubicar((RectTransform)volverOpc.transform, new Vector2(0.5f, 0f), new Vector2(0f, 110f), new Vector2(420f, 70f));

        // ---------- Fundido a negro (siempre el último, para tapar todo) ----------
        Image negro = CrearImagen("FundidoNegro", raiz, Color.black);
        Estirar(negro.rectTransform);
        CanvasGroup grupoNegro = Undo.AddComponent<CanvasGroup>(negro.gameObject);
        grupoNegro.alpha = 0f;
        grupoNegro.blocksRaycasts = false;
        grupoNegro.interactable = false;

        panelComo.gameObject.SetActive(false);
        panelOpc.gameObject.SetActive(false);

        // ---------- Botones -> funciones del MenuPrincipal ----------
        Conectar(jugar, menu.Jugar);
        Conectar(comoJugar, menu.AbrirComoJugar);
        Conectar(opciones, menu.AbrirOpciones);
        Conectar(salir, menu.Salir);
        Conectar(volverComo, menu.Volver);
        Conectar(volverOpc, menu.Volver);
        Conectar(borrar, menu.BorrarRecord);

        // ---------- Casilleros del MenuPrincipal ----------
        SerializedObject so = new SerializedObject(menu);
        so.FindProperty("panelPrincipal").objectReferenceValue = principal.gameObject;
        so.FindProperty("panelComoJugar").objectReferenceValue = panelComo.gameObject;
        so.FindProperty("panelOpciones").objectReferenceValue = panelOpc.gameObject;
        so.FindProperty("textoRecord").objectReferenceValue = record;
        so.FindProperty("sliderVolumen").objectReferenceValue = slider;
        so.FindProperty("fundidoNegro").objectReferenceValue = grupoNegro;
        so.ApplyModifiedProperties();

        Undo.CollapseUndoOperations(grupo);
        EditorSceneManagerMarcar();
        Selection.activeGameObject = principal.gameObject;
        EditorUtility.DisplayDialog("Menú", "Menú armado. Guardá la escena (Ctrl+S) y dale Play.", "OK");
    }

    // El Canvas se escala según la pantalla (base 1920x1080) para verse igual en cualquier resolución
    static void ConfigurarCanvas(Canvas canvas)
    {
        CanvasScaler escalador = canvas.GetComponent<CanvasScaler>();
        if (escalador == null) return;
        Undo.RecordObject(escalador, "Menu");
        escalador.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escalador.referenceResolution = new Vector2(1920f, 1080f);
        escalador.matchWidthOrHeight = 0.5f;
    }

    // Busca el objeto con MenuPrincipal o lo crea
    static MenuPrincipal BuscarOCrearMenu()
    {
        MenuPrincipal menu = Object.FindAnyObjectByType<MenuPrincipal>(FindObjectsInactive.Include);
        if (menu != null) return menu;
        GameObject go = new GameObject("Menu");
        Undo.RegisterCreatedObjectUndo(go, "Menu");
        return Undo.AddComponent<MenuPrincipal>(go);
    }

    // Copia del material de la fuente sin el brillo rojo, con una sombra negra para leer mejor
    static Material MaterialTextoSimple(TMP_FontAsset fuente)
    {
        const string ruta = "Assets/Fuentes/Texto_Menu.mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (mat == null)
        {
            mat = new Material(fuente.material);
            AssetDatabase.CreateAsset(mat, ruta);
        }
        mat.CopyPropertiesFromMaterial(fuente.material);
        mat.shaderKeywords = fuente.material.shaderKeywords;
        mat.SetFloat("_OutlineWidth", 0f);
        mat.SetFloat("_FaceDilate", 0f);
        mat.EnableKeyword("UNDERLAY_ON");
        mat.DisableKeyword("UNDERLAY_INNER");
        mat.SetColor("_UnderlayColor", new Color(0f, 0f, 0f, 0.9f));
        mat.SetFloat("_UnderlayOffsetX", 0.6f);
        mat.SetFloat("_UnderlayOffsetY", -0.6f);
        mat.SetFloat("_UnderlayDilate", 0.2f);
        mat.SetFloat("_UnderlaySoftness", 0.4f);
        EditorUtility.SetDirty(mat);
        AssetDatabase.SaveAssets();
        return mat;
    }

    // Botón sin fondo: el texto se pone rojo al pasar el mouse
    static Button CrearBoton(string nombre, Transform padre, string texto, Vector2 posicion, TMP_FontAsset fuente, Material material)
    {
        Image fondo = CrearImagen(nombre, padre, new Color(0f, 0f, 0f, 0f));
        Ubicar(fondo.rectTransform, new Vector2(0.5f, 0.5f), posicion, new Vector2(420f, 70f));

        TextMeshProUGUI etiqueta = CrearTexto("Texto", fondo.transform, texto, 46, Color.white, fuente, material);
        Estirar(etiqueta.rectTransform);
        etiqueta.characterSpacing = 4f;

        Button boton = Undo.AddComponent<Button>(fondo.gameObject);
        boton.targetGraphic = etiqueta;
        ColorBlock colores = boton.colors;
        colores.normalColor = ColorHueso;
        colores.highlightedColor = ColorRojo;
        colores.pressedColor = ColorRojoOscuro;
        colores.selectedColor = ColorHueso;
        colores.fadeDuration = 0.15f;
        boton.colors = colores;
        return boton;
    }

    // Slider de volumen con los colores del menú
    static Slider CrearSlider(Transform padre)
    {
        DefaultControls.Resources recursos = new DefaultControls.Resources
        {
            standard = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd"),
            background = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd"),
            knob = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd")
        };
        GameObject go = DefaultControls.CreateSlider(recursos);
        Undo.RegisterCreatedObjectUndo(go, "Menu");
        go.name = "SliderVolumen";
        go.transform.SetParent(padre, false);
        PonerCapaUI(go);
        Ubicar((RectTransform)go.transform, new Vector2(0.5f, 0.5f), new Vector2(0f, 40f), new Vector2(600f, 30f));

        Slider slider = go.GetComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = 1f;

        go.transform.Find("Background").GetComponent<Image>().color = new Color(0.12f, 0.12f, 0.14f, 0.9f);
        go.transform.Find("Fill Area/Fill").GetComponent<Image>().color = ColorRojo;
        go.transform.Find("Handle Slide Area/Handle").GetComponent<Image>().color = ColorHueso;
        return slider;
    }

    // Engancha una función al clic del botón, igual que hacerlo con el "+" del Inspector
    static void Conectar(Button boton, UnityAction accion)
    {
        UnityEventTools.AddPersistentListener(boton.onClick, accion);
    }

    static RectTransform CrearPanel(string nombre, Transform padre)
    {
        GameObject go = CrearObjetoUI(nombre, padre);
        RectTransform rt = (RectTransform)go.transform;
        Estirar(rt);
        return rt;
    }

    static Image CrearImagen(string nombre, Transform padre, Color color)
    {
        GameObject go = CrearObjetoUI(nombre, padre);
        Image imagen = go.AddComponent<Image>();
        imagen.color = color;
        return imagen;
    }

    static TextMeshProUGUI CrearTexto(string nombre, Transform padre, string contenido, float tamanio, Color color, TMP_FontAsset fuente, Material material = null)
    {
        GameObject go = CrearObjetoUI(nombre, padre);
        TextMeshProUGUI texto = go.AddComponent<TextMeshProUGUI>();
        if (fuente != null) texto.font = fuente;
        if (material != null) texto.fontSharedMaterial = material;
        texto.text = contenido;
        texto.fontSize = tamanio;
        texto.color = color;
        texto.alignment = TextAlignmentOptions.Center;
        texto.textWrappingMode = TextWrappingModes.Normal;
        texto.raycastTarget = false;
        return texto;
    }

    static GameObject CrearObjetoUI(string nombre, Transform padre)
    {
        GameObject go = new GameObject(nombre, typeof(RectTransform));
        Undo.RegisterCreatedObjectUndo(go, "Menu");
        go.transform.SetParent(padre, false);
        PonerCapaUI(go);
        return go;
    }

    static void PonerCapaUI(GameObject go)
    {
        foreach (Transform t in go.GetComponentsInChildren<Transform>(true))
            t.gameObject.layer = LayerMask.NameToLayer("UI");
    }

    // Ancla en un punto de la pantalla, con posición y tamaño fijos
    static void Ubicar(RectTransform rt, Vector2 ancla, Vector2 posicion, Vector2 tamanio)
    {
        rt.anchorMin = ancla;
        rt.anchorMax = ancla;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = posicion;
        rt.sizeDelta = tamanio;
    }

    // Ocupa toda la pantalla
    static void Estirar(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = Vector2.zero;
    }

    static Transform BuscarHijo(Transform padre, string nombre)
    {
        foreach (Transform t in padre.GetComponentsInChildren<Transform>(true))
            if (t.name == nombre) return t;
        return null;
    }

    static void EditorSceneManagerMarcar()
    {
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
    }
}
