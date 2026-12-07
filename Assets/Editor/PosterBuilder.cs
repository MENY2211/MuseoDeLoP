using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Herramientas del museo. IMPORTANTE: este archivo va en Assets/Editor
///
/// En la Hierarchy, clic derecho sobre la sala (ej. "Room - Condor") → Museo →
///   · Póster de animal → atril con la ficha, panel de detalle y sonido
/// </summary>
public static class PosterBuilder
{
    static readonly Color ColorFondo  = new Color32(0xED, 0xE6, 0xDA, 0xFF);
    static readonly Color ColorTexto  = new Color32(0x22, 0x22, 0x22, 0xFF);
    static readonly Color ColorGris   = new Color32(0x66, 0x66, 0x66, 0xFF);
    static readonly Color ColorAcento = new Color32(0xB5, 0x56, 0x2B, 0xFF);
    static readonly Color ColorMarco  = new Color32(0x2A, 0x2A, 0x2A, 0xFF);

    // ═════════════════════════ PÓSTER (ATRIL) ═════════════════════════

    [MenuItem("GameObject/Museo/Póster de animal", false, 10)]
    static void CrearPoster(MenuCommand cmd)
    {
        var padre = cmd.context as GameObject;
        string nombreAnimal = NombreAnimal(padre);

        var root = new GameObject("Poster_" + nombreAnimal);
        Undo.RegisterCreatedObjectUndo(root, "Crear póster de animal");
        ColocarBajo(root, padre, new Vector3(0f, 0f, -1.5f));

        // Atril 3D
        Material matMarco = MaterialMarco();
        Cubo("Soporte", root.transform, new Vector3(0f, 0.55f, 0.05f), new Vector3(0.08f, 1.1f, 0.08f), matMarco);

        var cuerpo = new GameObject("Cuerpo").transform;
        cuerpo.SetParent(root.transform, false);
        cuerpo.localPosition = new Vector3(0f, 1.25f, 0f);
        cuerpo.localRotation = Quaternion.Euler(20f, 0f, 0f);

        Cubo("Marco", cuerpo, new Vector3(0f, 0f, 0.016f), new Vector3(0.76f, 1.11f, 0.03f), matMarco);

        var canvasRT = CrearCanvas(cuerpo, new Vector2(1000f, 1500f), 0.0007f);

        // Póster
        var fondo = Imagen("Fondo", canvasRT, ColorFondo);
        Estirar(fondo.rectTransform);

        var franja = Imagen("FranjaAcento", canvasRT, ColorAcento);
        Arriba(franja.rectTransform, 0f, 1000f, 16f);

        var fotoPrincipal = Imagen("FotoPrincipal", canvasRT, Color.white);
        Arriba(fotoPrincipal.rectTransform, -60f, 880f, 586f);

        var nombreComun = Texto("NombreComun", canvasRT, "Nombre común", 80f, FontStyles.Bold, ColorTexto);
        Arriba(nombreComun.rectTransform, -676f, 880f, 100f);
        AutoSize(nombreComun, 50f, 80f);

        var nombreCientifico = Texto("NombreCientifico", canvasRT, "Nombre científico", 42f, FontStyles.Italic, ColorGris);
        Arriba(nombreCientifico.rectTransform, -776f, 880f, 56f);

        var datos = UI("DatosRapidos", canvasRT);
        Arriba(datos, -856f, 880f, 100f);
        var grid = datos.gameObject.AddComponent<GridLayoutGroup>();
        grid.cellSize = new Vector2(430f, 45f);
        grid.spacing = new Vector2(20f, 10f);
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = 2;

        var habitat = DatoRapido("Habitat", datos, "Hábitat");
        var dieta   = DatoRapido("Dieta",   datos, "Dieta");
        var tamano  = DatoRapido("Tamano",  datos, "Tamaño");
        var estado  = DatoRapido("Estado",  datos, "Estado");

        var descripcion = Texto("Descripcion", canvasRT, "Descripción del animal...", 32f, FontStyles.Normal, ColorTexto);
        Arriba(descripcion.rectTransform, -980f, 880f, 420f);
        AutoSize(descripcion, 24f, 32f);

        var creditos = Texto("Creditos", canvasRT, "Fotos: ...", 18f, FontStyles.Normal, ColorGris);
        Abajo(creditos.rectTransform, 30f, 880f, 40f);
        AutoSize(creditos, 12f, 18f);

        // Panel de detalle (a la derecha)
        var panel = UI("PanelDetalle", canvasRT);
        panel.anchorMin = panel.anchorMax = new Vector2(1f, 0.5f);
        panel.pivot = new Vector2(0f, 0.5f);
        panel.anchoredPosition = new Vector2(40f, 0f);
        panel.sizeDelta = new Vector2(600f, 1100f);
        var grupo = panel.gameObject.AddComponent<CanvasGroup>();

        var fondoPanel = Imagen("FondoPanel", panel, ColorFondo);
        Estirar(fondoPanel.rectTransform);

        var foto1 = Imagen("FotoSecundaria1", panel, Color.white);
        Arriba(foto1.rectTransform, -40f, 520f, 346f);

        var foto2 = Imagen("FotoSecundaria2", panel, Color.white);
        Arriba(foto2.rectTransform, -406f, 520f, 346f);

        var datoCurioso = Texto("DatoCurioso", panel, "Dato curioso...", 28f, FontStyles.Italic, ColorTexto);
        Arriba(datoCurioso.rectTransform, -772f, 520f, 280f);
        AutoSize(datoCurioso, 20f, 28f);

        // Zona de proximidad + sonido 3D
        var zona = new GameObject("ZonaDetalle");
        zona.transform.SetParent(root.transform, false);
        zona.transform.localPosition = new Vector3(0f, 1f, -1f);
        var box = zona.AddComponent<BoxCollider>();
        box.isTrigger = true;
        box.size = new Vector3(2f, 2f, 2f);

        var audio = zona.AddComponent<AudioSource>();
        audio.playOnAwake = false;
        audio.loop = false;
        audio.spatialBlend = 1f;
        audio.rolloffMode = AudioRolloffMode.Linear;
        audio.minDistance = 1f;
        audio.maxDistance = 12f;

        var prox = zona.AddComponent<PosterProximity>();
        var soProx = new SerializedObject(prox);
        Ref(soProx, "panelDetalle", grupo);
        soProx.ApplyModifiedPropertiesWithoutUndo();

        // Conectar MuseumPoster
        var poster = root.AddComponent<MuseumPoster>();
        var so = new SerializedObject(poster);
        Ref(so, "nombreComun", nombreComun);
        Ref(so, "nombreCientifico", nombreCientifico);
        Ref(so, "habitat", habitat);
        Ref(so, "dieta", dieta);
        Ref(so, "tamano", tamano);
        Ref(so, "estado", estado);
        Ref(so, "descripcion", descripcion);
        Ref(so, "datoCurioso", datoCurioso);
        Ref(so, "creditos", creditos);
        Ref(so, "fotoPrincipal", fotoPrincipal);

        var fotos = so.FindProperty("fotosSecundarias");
        fotos.arraySize = 2;
        fotos.GetArrayElementAtIndex(0).objectReferenceValue = foto1;
        fotos.GetArrayElementAtIndex(1).objectReferenceValue = foto2;

        var acentos = so.FindProperty("elementosAcento");
        acentos.arraySize = 1;
        acentos.GetArrayElementAtIndex(0).objectReferenceValue = franja;

        AsignarFicha(so, nombreAnimal, root);
        so.ApplyModifiedPropertiesWithoutUndo();
        poster.Aplicar();

        Selection.activeGameObject = root;
        Debug.Log($"[Museo] Póster creado: {root.name}", root);
    }

    // ═════════════════════════ AYUDANTES ═════════════════════════

    // "Room - Condor" → "Condor"
    static string NombreAnimal(GameObject padre)
    {
        if (padre == null) return "Animal";
        string n = padre.name.Replace("Room -", "").Replace("Room", "").Trim();
        return string.IsNullOrEmpty(n) ? "Animal" : n;
    }

    static void ColocarBajo(GameObject root, GameObject padre, Vector3 desplazamiento)
    {
        if (padre == null) return;
        root.transform.SetParent(padre.transform, false);
        Vector3 s = padre.transform.lossyScale; // compensa escalas distintas de 1
        root.transform.localScale = new Vector3(Inv(s.x), Inv(s.y), Inv(s.z));
        root.transform.position = padre.transform.position + desplazamiento;
    }

    static float Inv(float v) => Mathf.Approximately(v, 0f) ? 1f : 1f / v;

    static void AsignarFicha(SerializedObject so, string nombreAnimal, Object contexto)
    {
        AnimalInfo ficha = BuscarFicha(nombreAnimal);
        if (ficha != null)
            so.FindProperty("info").objectReferenceValue = ficha;
        else
            Debug.LogWarning($"[Museo] No encontré una ficha con \"{nombreAnimal}\" en el nombre. " +
                             "Arrástrala a mano al campo Info.", contexto);
    }

    static AnimalInfo BuscarFicha(string nombreAnimal)
    {
        foreach (string guid in AssetDatabase.FindAssets("t:AnimalInfo"))
        {
            string ruta = AssetDatabase.GUIDToAssetPath(guid);
            string archivo = System.IO.Path.GetFileNameWithoutExtension(ruta);
            if (archivo.ToLower().Contains(nombreAnimal.ToLower()))
                return AssetDatabase.LoadAssetAtPath<AnimalInfo>(ruta);
        }
        return null;
    }

    static Material MaterialMarco()
    {
        const string carpeta = "Assets/Prefabs";
        const string ruta = carpeta + "/Mat_PosterMarco.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        if (mat != null) return mat;

        if (!AssetDatabase.IsValidFolder(carpeta))
            AssetDatabase.CreateFolder("Assets", "Prefabs");

        var temp = GameObject.CreatePrimitive(PrimitiveType.Cube);
        mat = new Material(temp.GetComponent<Renderer>().sharedMaterial);
        Object.DestroyImmediate(temp);
        mat.color = ColorMarco;
        AssetDatabase.CreateAsset(mat, ruta);
        return mat;
    }

    static GameObject Cubo(string nombre, Transform padre, Vector3 pos, Vector3 escala, Material mat)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = nombre;
        go.transform.SetParent(padre, false);
        go.transform.localPosition = pos;
        go.transform.localRotation = Quaternion.identity;
        go.transform.localScale = escala;
        go.GetComponent<Renderer>().sharedMaterial = mat;
        return go;
    }

    static RectTransform CrearCanvas(Transform padre, Vector2 tamano, float escala)
    {
        var go = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas),
                                typeof(CanvasScaler), typeof(GraphicRaycaster));
        go.layer = LayerMask.NameToLayer("UI");
        var rt = (RectTransform)go.transform;
        rt.SetParent(padre, false);
        var canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = Camera.main;
        rt.sizeDelta = tamano;
        rt.localPosition = Vector3.zero;
        rt.localRotation = Quaternion.identity;
        rt.localScale = Vector3.one * escala;
        return rt;
    }

    static RectTransform UI(string nombre, Transform padre)
    {
        var go = new GameObject(nombre, typeof(RectTransform));
        go.layer = LayerMask.NameToLayer("UI");
        var rt = (RectTransform)go.transform;
        rt.SetParent(padre, false);
        return rt;
    }

    static Image Imagen(string nombre, Transform padre, Color color)
    {
        var img = UI(nombre, padre).gameObject.AddComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
        return img;
    }

    static TextMeshProUGUI Texto(string nombre, Transform padre, string ejemplo, float tamano, FontStyles estilo, Color color)
    {
        var t = UI(nombre, padre).gameObject.AddComponent<TextMeshProUGUI>();
        t.text = ejemplo;
        t.fontSize = tamano;
        t.fontStyle = estilo;
        t.color = color;
        t.alignment = TextAlignmentOptions.TopLeft;
        t.raycastTarget = false;
        return t;
    }

    static TextMeshProUGUI DatoRapido(string nombre, Transform padre, string ejemplo)
    {
        var t = Texto(nombre, padre, ejemplo, 26f, FontStyles.Normal, ColorTexto);
        t.alignment = TextAlignmentOptions.MidlineLeft;
        AutoSize(t, 16f, 26f);
        return t;
    }

    static void AutoSize(TextMeshProUGUI t, float min, float max)
    {
        t.enableAutoSizing = true;
        t.fontSizeMin = min;
        t.fontSizeMax = max;
    }

    static void Arriba(RectTransform rt, float y, float ancho, float alto)
    {
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(0f, y);
        rt.sizeDelta = new Vector2(ancho, alto);
    }

    static void Abajo(RectTransform rt, float y, float ancho, float alto)
    {
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0f);
        rt.pivot = new Vector2(0.5f, 0f);
        rt.anchoredPosition = new Vector2(0f, y);
        rt.sizeDelta = new Vector2(ancho, alto);
    }

    static void Estirar(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    static void Ref(SerializedObject so, string campo, Object valor)
    {
        so.FindProperty(campo).objectReferenceValue = valor;
    }
}
