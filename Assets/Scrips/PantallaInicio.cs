using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using TMPro;

// Pantalla de inicio solemne del museo (estilo memorial).
// Fondo negro con viñeta, título en letra con serifa, línea dorada y textos que aparecen uno por uno.
//
// Uso:
// 1. Crea un objeto vacío "PantallaInicio" y ponle este script.
// 2. (Recomendado) Crea un Font Asset de TextMeshPro con una letra con serifa
//    (por ejemplo Cormorant Garamond o EB Garamond) y arrástralo a "Fuente Serifa".
public class PantallaInicio : MonoBehaviour
{
    [Header("Textos")]
    public string encabezado = "UN SANTUARIO DIGITAL";
    public string titulo = "MUSEO DE LO PERDIDO";
    public string frase = "Algunas especies solo existirán en la memoria";
    public string textoBoton = "ENTRAR";
    public string instrucciones = "W A S D para caminar  ·  mouse para mirar";

    [Header("Fuentes")]
    [Tooltip("Font Asset con serifa para el título, la frase y el botón (ej. Cormorant Garamond)")]
    public TMP_FontAsset fuenteSerifa;
    [Tooltip("Font Asset sin serifa para el encabezado y las instrucciones. Vacío = la de TextMeshPro")]
    public TMP_FontAsset fuenteSans;

    [Header("Jugador")]
    [Tooltip("El script de movimiento del jugador. Si lo dejas vacío, busca Script_Moves automáticamente.")]
    public MonoBehaviour controlJugador;

    [Header("Sonido (opcional)")]
    public AudioClip sonidoAmbiente;
    [Range(0f, 1f)] public float volumen = 0.5f;

    [Header("Tiempos (segundos)")]
    public float silencioInicial = 1.5f;
    public float fundidoTextos = 2.5f;
    public float oscuridadAlEntrar = 1.2f;
    public float fundidoSalida = 3.5f;

    [Header("Colores")]
    public Color centroFondo = new Color(0.11f, 0.11f, 0.12f, 1f);
    public Color bordeFondo = new Color(0.015f, 0.015f, 0.015f, 1f);
    public Color colorTitulo = new Color(0.93f, 0.91f, 0.85f, 1f);
    public Color colorFrase = new Color(0.72f, 0.71f, 0.68f, 1f);
    public Color colorEncabezado = new Color(0.56f, 0.57f, 0.58f, 1f);
    public Color colorDorado = new Color(0.69f, 0.55f, 0.34f, 1f);

    private CanvasGroup grupoTodo, gEncabezado, gTitulo, gFrase, gBoton, gInstrucciones;
    private RectTransform tituloRT;
    private AudioSource audioFuente;
    private bool entrando = false;
    private bool botonVisible = false;

    void Awake()
    {
        if (controlJugador == null) controlJugador = FindFirstObjectByType<Script_Moves>();
        if (controlJugador != null) controlJugador.enabled = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        CrearEventSystem();
        CrearInterfaz();

        if (sonidoAmbiente != null)
        {
            audioFuente = gameObject.AddComponent<AudioSource>();
            audioFuente.clip = sonidoAmbiente;
            audioFuente.loop = true;
            audioFuente.spatialBlend = 0f;
            audioFuente.volume = 0f;
            audioFuente.Play();
        }
    }

    IEnumerator Start()
    {
        if (audioFuente != null) StartCoroutine(FundidoVolumen(0f, volumen, silencioInicial + 4f));

        yield return new WaitForSecondsRealtime(silencioInicial);

        StartCoroutine(Fundido(gEncabezado, 0f, 1f, fundidoTextos));
        yield return new WaitForSecondsRealtime(1f);

        StartCoroutine(EscalaLenta(tituloRT, 0.97f, 1f, fundidoTextos + 2f));
        yield return Fundido(gTitulo, 0f, 1f, fundidoTextos + 1f);

        yield return new WaitForSecondsRealtime(0.8f);
        yield return Fundido(gFrase, 0f, 1f, fundidoTextos);

        yield return new WaitForSecondsRealtime(1.2f);
        StartCoroutine(Fundido(gInstrucciones, 0f, 1f, fundidoTextos));
        yield return Fundido(gBoton, 0f, 1f, fundidoTextos);
        botonVisible = true;
    }

    void Update()
    {
        if (botonVisible && !entrando)
            gBoton.alpha = 0.5f + 0.5f * (0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 1.4f));

        var teclado = Keyboard.current;
        if (!entrando && teclado != null &&
            (teclado.enterKey.wasPressedThisFrame || teclado.spaceKey.wasPressedThisFrame))
        {
            Entrar();
        }
    }

    public void Entrar()
    {
        if (entrando) return;
        entrando = true;
        StopAllCoroutines();
        StartCoroutine(Salir());
    }

    IEnumerator Salir()
    {
        grupoTodo.interactable = false;
        grupoTodo.blocksRaycasts = false;

        float t = 0f, dur = 1.8f;
        float a1 = gEncabezado.alpha, a2 = gTitulo.alpha, a3 = gFrase.alpha, a4 = gBoton.alpha, a5 = gInstrucciones.alpha;
        while (t < dur)
        {
            t += Time.unscaledDeltaTime;
            float k = 1f - Mathf.SmoothStep(0f, 1f, t / dur);
            gEncabezado.alpha = a1 * k; gTitulo.alpha = a2 * k; gFrase.alpha = a3 * k;
            gBoton.alpha = a4 * k; gInstrucciones.alpha = a5 * k;
            yield return null;
        }

        if (audioFuente != null) StartCoroutine(FundidoVolumen(audioFuente.volume, 0f, oscuridadAlEntrar + fundidoSalida));
        yield return new WaitForSecondsRealtime(oscuridadAlEntrar);

        if (controlJugador != null) controlJugador.enabled = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        yield return Fundido(grupoTodo, 1f, 0f, fundidoSalida);
        Destroy(grupoTodo.gameObject);
        if (audioFuente != null) Destroy(audioFuente, 0.1f);
    }

    // ---------- Animaciones ----------

    IEnumerator Fundido(CanvasGroup grupo, float desde, float hasta, float duracion)
    {
        float t = 0f;
        grupo.alpha = desde;
        while (t < duracion)
        {
            t += Time.unscaledDeltaTime;
            grupo.alpha = Mathf.Lerp(desde, hasta, Mathf.SmoothStep(0f, 1f, t / duracion));
            yield return null;
        }
        grupo.alpha = hasta;
    }

    IEnumerator EscalaLenta(RectTransform rt, float desde, float hasta, float duracion)
    {
        float t = 0f;
        while (t < duracion)
        {
            t += Time.unscaledDeltaTime;
            float s = Mathf.Lerp(desde, hasta, Mathf.SmoothStep(0f, 1f, t / duracion));
            rt.localScale = new Vector3(s, s, 1f);
            yield return null;
        }
        rt.localScale = Vector3.one * hasta;
    }

    IEnumerator FundidoVolumen(float desde, float hasta, float duracion)
    {
        float t = 0f;
        while (t < duracion && audioFuente != null)
        {
            t += Time.unscaledDeltaTime;
            audioFuente.volume = Mathf.Lerp(desde, hasta, t / duracion);
            yield return null;
        }
        if (audioFuente != null) audioFuente.volume = hasta;
    }

    // ---------- Texturas generadas por código ----------

    // Fondo: gris muy oscuro al centro que se vuelve negro hacia las orillas (viñeta)
    Sprite CrearVineta()
    {
        int w = 256, h = 160;
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                float dx = (x - w * 0.5f) / (w * 0.5f);
                float dy = (y - h * 0.48f) / (h * 0.5f);
                float d = Mathf.Sqrt(dx * dx * 0.9f + dy * dy * 1.1f);
                float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(d * 0.95f));
                tex.SetPixel(x, y, Color.Lerp(centroFondo, bordeFondo, k));
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f));
    }

    // Línea dorada que se desvanece en las puntas
    Sprite CrearLineaDorada()
    {
        int w = 256;
        var tex = new Texture2D(w, 1, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;
        for (int x = 0; x < w; x++)
        {
            float a = Mathf.Pow(Mathf.Sin(Mathf.PI * x / (w - 1)), 1.6f);
            tex.SetPixel(x, 0, new Color(colorDorado.r, colorDorado.g, colorDorado.b, a));
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, 1), new Vector2(0.5f, 0.5f));
    }

    // ---------- Construcción de la interfaz ----------

    void CrearEventSystem()
    {
        if (FindFirstObjectByType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
    }

    void CrearInterfaz()
    {
        var canvasGO = new GameObject("PantallaInicio_Canvas",
            typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(CanvasGroup));
        var canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        var escala = canvasGO.GetComponent<CanvasScaler>();
        escala.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escala.referenceResolution = new Vector2(1920, 1080);
        escala.matchWidthOrHeight = 0.5f;

        grupoTodo = canvasGO.GetComponent<CanvasGroup>();

        // Fondo con viñeta
        var fondo = CrearUI("Fondo", canvasGO.transform);
        Estirar(fondo);
        var img = fondo.gameObject.AddComponent<Image>();
        img.sprite = CrearVineta();
        img.color = Color.white;

        // Encabezado: sin serifa, pequeño y muy espaciado
        gEncabezado = Grupo("Encabezado", canvasGO.transform);
        var enc = CrearTexto(gEncabezado.transform, encabezado, 24, FontStyles.Normal, colorEncabezado,
            new Vector2(0, 175), new Vector2(1400, 40), fuenteSans);
        enc.characterSpacing = 35;

        // Título: con serifa, grande, sin negritas
        gTitulo = Grupo("Titulo", canvasGO.transform);
        var tit = CrearTexto(gTitulo.transform, titulo, 104, FontStyles.Normal, colorTitulo,
            new Vector2(0, 85), new Vector2(1800, 140), fuenteSerifa);
        tit.characterSpacing = 4;
        tituloRT = tit.rectTransform;

        // Línea dorada que se desvanece en las puntas
        var linea = CrearUI("LineaDorada", gTitulo.transform);
        linea.anchoredPosition = new Vector2(0, -5);
        linea.sizeDelta = new Vector2(430, 2);
        var lineaImg = linea.gameObject.AddComponent<Image>();
        lineaImg.sprite = CrearLineaDorada();
        lineaImg.color = Color.white;

        // Frase: con serifa, sin cursiva
        gFrase = Grupo("Frase", canvasGO.transform);
        CrearTexto(gFrase.transform, frase, 40, FontStyles.Normal, colorFrase,
            new Vector2(0, -85), new Vector2(1500, 60), fuenteSerifa);

        // Botón discreto
        gBoton = Grupo("Boton", canvasGO.transform);
        var botonRT = CrearUI("BotonEntrar", gBoton.transform);
        botonRT.anchoredPosition = new Vector2(0, -250);
        botonRT.sizeDelta = new Vector2(300, 70);
        var area = botonRT.gameObject.AddComponent<Image>();
        area.color = new Color(0, 0, 0, 0);
        var txtBoton = CrearTexto(botonRT, textoBoton, 26, FontStyles.Normal, colorTitulo,
            Vector2.zero, new Vector2(300, 70), fuenteSans);
        txtBoton.characterSpacing = 30;
        var subrayado = CrearUI("Subrayado", botonRT);
        subrayado.anchoredPosition = new Vector2(0, -26);
        subrayado.sizeDelta = new Vector2(110, 2);
        var subImg = subrayado.gameObject.AddComponent<Image>();
        subImg.sprite = CrearLineaDorada();
        subImg.color = Color.white;

        var boton = botonRT.gameObject.AddComponent<Button>();
        boton.targetGraphic = txtBoton;
        var colores = boton.colors;
        colores.normalColor = new Color(1f, 1f, 1f, 0.8f);
        colores.highlightedColor = new Color(colorDorado.r * 1.3f, colorDorado.g * 1.3f, colorDorado.b * 1.3f, 1f);
        colores.pressedColor = colorDorado;
        colores.fadeDuration = 0.4f;
        boton.colors = colores;
        boton.onClick.AddListener(Entrar);

        // Instrucciones muy tenues
        gInstrucciones = Grupo("Instrucciones", canvasGO.transform);
        var ins = CrearTexto(gInstrucciones.transform, instrucciones, 20, FontStyles.Normal,
            new Color(colorEncabezado.r, colorEncabezado.g, colorEncabezado.b, 0.6f),
            new Vector2(0, -440), new Vector2(1400, 40), fuenteSans);
        ins.characterSpacing = 8;
    }

    CanvasGroup Grupo(string nombre, Transform padre)
    {
        var rt = CrearUI(nombre, padre);
        Estirar(rt);
        var g = rt.gameObject.AddComponent<CanvasGroup>();
        g.alpha = 0f;
        return g;
    }

    RectTransform CrearUI(string nombre, Transform padre)
    {
        var go = new GameObject(nombre, typeof(RectTransform));
        var rt = go.GetComponent<RectTransform>();
        rt.SetParent(padre, false);
        return rt;
    }

    void Estirar(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    TextMeshProUGUI CrearTexto(Transform padre, string contenido, float tamano, FontStyles estilo,
                               Color color, Vector2 posicion, Vector2 medida, TMP_FontAsset fuente)
    {
        var rt = CrearUI("Texto", padre);
        rt.anchoredPosition = posicion;
        rt.sizeDelta = medida;
        var texto = rt.gameObject.AddComponent<TextMeshProUGUI>();
        if (fuente != null) texto.font = fuente;
        texto.text = contenido;
        texto.fontSize = tamano;
        texto.fontStyle = estilo;
        texto.color = color;
        texto.alignment = TextAlignmentOptions.Center;
        texto.raycastTarget = false;
        return texto;
    }
}