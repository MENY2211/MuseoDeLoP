using UnityEngine;
using System.Collections;
using System.Collections.Generic;

// Ajolote en acuario:
// - Flota suavemente y se balancea como si nadara (sin girar como trompo).
// - Cada cierto tiempo se DESVANECE unos segundos y vuelve a aparecer,
//   como un recuerdo que se está perdiendo.
//
// Uso:
// 1. Pon este script en el objeto padre del ajolote (por ejemplo "Animals").
// 2. Asigna el modelo (el hijo Sketchfab_...) en "Modelo".
// 3. Los materiales del ajolote deben ser URP Lit o Simple Lit (con su textura rosa).
public class AjoloteAcuario : MonoBehaviour
{
    [Header("Modelo")]
    public Transform modelo;

    [Header("Nado")]
    public float alturaFlotar = 0.05f;
    public float velocidadFlotar = 0.8f;
    public float balanceo = 12f;            // grados que gira a cada lado
    public float velocidadBalanceo = 0.4f;

    [Header("Desvanecerse")]
    public float tiempoVisible = 8f;        // segundos completamente visible
    public float tiempoDesvanecer = 2.5f;   // segundos que tarda en desvanecerse
    public float tiempoDesvanecido = 2f;    // segundos que se queda casi invisible
    [Range(0f, 1f)] public float transparenciaMinima = 0.12f;

    [Header("Extras opcionales")]
    public AudioSource sonidoDesvanecer;    // un "susurro" o eco al desvanecerse
    public ParticleSystem particulas;       // partículas que salen al desvanecerse

    private readonly List<Material> materiales = new List<Material>();
    private readonly List<Color> coloresOriginales = new List<Color>();
    private Vector3 posicionInicial;
    private Quaternion rotacionInicial;

    void Start()
    {
        if (modelo == null && transform.childCount > 0) modelo = transform.GetChild(0);
        if (modelo == null) { Debug.LogError("AjoloteAcuario: asigna el modelo"); enabled = false; return; }

        posicionInicial = modelo.localPosition;
        rotacionInicial = modelo.localRotation;

        // Copias de los materiales solo para este ajolote (no cambia los archivos del proyecto)
        foreach (var r in modelo.GetComponentsInChildren<Renderer>())
        {
            foreach (var m in r.materials)
            {
                materiales.Add(m);
                coloresOriginales.Add(m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor") : Color.white);
            }
        }

        StartCoroutine(CicloDesvanecer());
    }

    void Update()
    {
        float t = Time.time;
        modelo.localPosition = posicionInicial + Vector3.up * Mathf.Sin(t * velocidadFlotar) * alturaFlotar;
        float giro = Mathf.Sin(t * velocidadBalanceo) * balanceo;
        float cabeceo = Mathf.Sin(t * velocidadBalanceo * 1.7f) * (balanceo * 0.25f);
        modelo.localRotation = rotacionInicial * Quaternion.Euler(cabeceo, giro, 0f);
    }

    IEnumerator CicloDesvanecer()
    {
        while (true)
        {
            yield return new WaitForSeconds(tiempoVisible);

            HacerTransparente(true);
            if (sonidoDesvanecer != null) sonidoDesvanecer.Play();
            if (particulas != null) particulas.Play();

            yield return Fundido(1f, transparenciaMinima, tiempoDesvanecer);
            yield return new WaitForSeconds(tiempoDesvanecido);
            yield return Fundido(transparenciaMinima, 1f, tiempoDesvanecer);

            HacerTransparente(false);
        }
    }

    IEnumerator Fundido(float desde, float hasta, float duracion)
    {
        float t = 0f;
        while (t < duracion)
        {
            t += Time.deltaTime;
            float a = Mathf.Lerp(desde, hasta, Mathf.SmoothStep(0f, 1f, t / duracion));
            PonerAlpha(a);
            yield return null;
        }
        PonerAlpha(hasta);
    }

    void PonerAlpha(float a)
    {
        for (int i = 0; i < materiales.Count; i++)
        {
            if (!materiales[i].HasProperty("_BaseColor")) continue;
            Color c = coloresOriginales[i];
            c.a = coloresOriginales[i].a * a;
            materiales[i].SetColor("_BaseColor", c);
        }
    }

    // Cambia los materiales URP entre Opaco y Transparente.
    // Solo es transparente mientras se desvanece; así no hay problemas con el vidrio.
    void HacerTransparente(bool transparente)
    {
        foreach (var m in materiales)
        {
            if (!m.HasProperty("_Surface")) continue;

            if (transparente)
            {
                m.SetFloat("_Surface", 1f);
                m.SetFloat("_Blend", 0f);
                m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
                m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                if (m.HasProperty("_SrcBlendAlpha")) m.SetFloat("_SrcBlendAlpha", (float)UnityEngine.Rendering.BlendMode.One);
                if (m.HasProperty("_DstBlendAlpha")) m.SetFloat("_DstBlendAlpha", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                m.SetFloat("_ZWrite", 0f);
                m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent + 10;
            }
            else
            {
                m.SetFloat("_Surface", 0f);
                m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.One);
                m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.Zero);
                if (m.HasProperty("_SrcBlendAlpha")) m.SetFloat("_SrcBlendAlpha", (float)UnityEngine.Rendering.BlendMode.One);
                if (m.HasProperty("_DstBlendAlpha")) m.SetFloat("_DstBlendAlpha", (float)UnityEngine.Rendering.BlendMode.Zero);
                m.SetFloat("_ZWrite", 1f);
                m.DisableKeyword("_SURFACE_TYPE_TRANSPARENT");
                m.renderQueue = -1; // vuelve a la cola normal del shader
            }
        }
    }
}
