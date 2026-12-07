using System.Collections;
using UnityEngine;

/// <summary>
/// Cuando el jugador se acerca al póster:
///  - muestra con un fundido el panel de detalle
///  - reproduce el sonido del animal (el que pusiste en su ficha)
/// Va en un objeto con un BoxCollider "Is Trigger" delante del póster.
/// El jugador necesita el tag "Player" y un CharacterController o Rigidbody.
/// </summary>
[RequireComponent(typeof(Collider))]
public class PosterProximity : MonoBehaviour
{
    [Header("Panel de detalle")]
    [SerializeField] CanvasGroup panelDetalle;
    [SerializeField] float velocidadFundido = 4f;

    [Header("Sonido")]
    [Tooltip("Segundos que deben pasar antes de que el sonido vuelva a sonar")]
    [SerializeField] float esperaEntreSonidos = 8f;
    [Tooltip("Baja el volumen y detiene el sonido cuando el jugador se aleja")]
    [SerializeField] bool detenerAlAlejarse = true;

    [Header("Jugador")]
    [SerializeField] string tagJugador = "Player";

    AudioSource fuente;
    AudioClip clip;
    float volumen = 1f;
    float objetivo;
    float ultimoSonido = -999f;

    void Reset() => GetComponent<Collider>().isTrigger = true;

    void Awake()
    {
        fuente = GetComponent<AudioSource>();
        if (fuente == null)
        {
            // Si no hay AudioSource, se crea uno con ajustes de sonido 3D
            fuente = gameObject.AddComponent<AudioSource>();
            fuente.playOnAwake = false;
            fuente.loop = false;
            fuente.spatialBlend = 1f;
            fuente.rolloffMode = AudioRolloffMode.Linear;
            fuente.minDistance = 1f;
            fuente.maxDistance = 12f;
        }
        AplicarClip();
    }

    void Start()
    {
        if (panelDetalle != null)
        {
            panelDetalle.alpha = 0f;
            panelDetalle.interactable = false;
            panelDetalle.blocksRaycasts = false;
        }
    }

    /// <summary>Lo llama MuseumPoster con los datos de la ficha.</summary>
    public void ConfigurarSonido(AudioClip nuevoClip, float nuevoVolumen)
    {
        clip = nuevoClip;
        volumen = nuevoVolumen;
        AplicarClip();
    }

    void AplicarClip()
    {
        if (fuente == null) return;
        fuente.clip = clip;
        fuente.volume = volumen;
    }

    void OnTriggerEnter(Collider otro)
    {
        if (!otro.CompareTag(tagJugador)) return;
        objetivo = 1f;

        if (fuente == null || fuente.clip == null) return;
        StopAllCoroutines();
        fuente.volume = volumen;
        if (Time.time - ultimoSonido >= esperaEntreSonidos)
        {
            fuente.Play();
            ultimoSonido = Time.time;
        }
    }

    void OnTriggerExit(Collider otro)
    {
        if (!otro.CompareTag(tagJugador)) return;
        objetivo = 0f;

        if (detenerAlAlejarse && fuente != null && fuente.isPlaying)
            StartCoroutine(BajarVolumen(1f));
    }

    IEnumerator BajarVolumen(float duracion)
    {
        float inicio = fuente.volume;
        for (float t = 0f; t < duracion; t += Time.deltaTime)
        {
            fuente.volume = Mathf.Lerp(inicio, 0f, t / duracion);
            yield return null;
        }
        fuente.Stop();
        fuente.volume = volumen;
    }

    void Update()
    {
        if (panelDetalle == null) return;
        panelDetalle.alpha = Mathf.MoveTowards(panelDetalle.alpha, objetivo, velocidadFundido * Time.deltaTime);
        bool visible = panelDetalle.alpha > 0.95f;
        panelDetalle.interactable = visible;
        panelDetalle.blocksRaycasts = visible;
    }
}
