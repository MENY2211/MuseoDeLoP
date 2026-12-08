using System.Collections;
using UnityEngine;

// Al entrar a la zona de una sala empieza su sonido (o el de su hábitat) con un fundido suave.
// Al salir, el sonido se desvanece.
//
// Detecta al jugador por la posición de la cámara principal (Main Camera),
// así que NO necesita Tag "Player" ni que el collider sea trigger.
//
// Uso:
// 1. Crea un objeto vacío en la sala (ej. "Sonido_Ajolote").
// 2. Agrégale un Box Collider y ajusta su tamaño para que cubra la sala
//    (marca "Is Trigger" para que no sea una pared invisible).
//    Si no pones collider, usa el "Radio" alrededor del objeto.
// 3. Pon este script y arrastra el audio.
public class SonidoEspecie : MonoBehaviour
{
    [Tooltip("Sonido del animal o de su hábitat (agua, selva, mar...)")]
    public AudioClip sonido;
    [Range(0f, 1f)] public float volumen = 0.6f;
    [Tooltip("0 = se oye igual en toda la zona (recomendado). 1 = más fuerte cerca del objeto")]
    [Range(0f, 1f)] public float sonido3D = 0f;
    [Tooltip("Segundos que tarda en subir el volumen al entrar")]
    public float fundidoEntrada = 4f;
    [Tooltip("Segundos que tarda en apagarse al salir")]
    public float fundidoSalida = 3f;
    [Tooltip("Solo se usa si el objeto NO tiene collider: distancia en metros para que suene")]
    public float radio = 5f;

    private AudioSource fuente;
    private Collider zona;
    private Coroutine anim;
    private bool dentro = false;

    void Start()
    {
        if (sonido == null) { Debug.LogWarning("SonidoEspecie: falta asignar el audio en " + name); enabled = false; return; }

        zona = GetComponent<Collider>();

        fuente = gameObject.AddComponent<AudioSource>();
        fuente.clip = sonido;
        fuente.loop = true;
        fuente.playOnAwake = false;
        fuente.spatialBlend = sonido3D;
        fuente.volume = 0f;
    }

    void Update()
    {
        var cam = Camera.main;
        if (cam == null) return;

        Vector3 p = cam.transform.position;
        bool ahora = zona != null ? zona.bounds.Contains(p)
                                  : Vector3.Distance(p, transform.position) <= radio;

        if (ahora && !dentro)
        {
            dentro = true;
            if (!fuente.isPlaying) fuente.Play();
            Cambiar(volumen);
        }
        else if (!ahora && dentro)
        {
            dentro = false;
            Cambiar(0f);
        }
    }

    void Cambiar(float hasta)
    {
        if (anim != null) StopCoroutine(anim);
        anim = StartCoroutine(Fundido(hasta));
    }

    IEnumerator Fundido(float hasta)
    {
        float desde = fuente.volume, t = 0f;
        float duracion = hasta > desde ? fundidoEntrada : fundidoSalida;
        while (t < duracion)
        {
            t += Time.deltaTime;
            // Curva suave: empieza y termina despacio, y sube como lo percibe el oído
            float k = Mathf.SmoothStep(0f, 1f, t / duracion);
            k = hasta > desde ? k * k : 1f - (1f - k) * (1f - k);
            fuente.volume = Mathf.Lerp(desde, hasta, k);
            yield return null;
        }
        fuente.volume = hasta;
        if (hasta <= 0f) fuente.Stop();
    }

    // Dibuja la zona en la vista Scene para verla fácil
    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0.3f, 0.8f, 0.9f, 0.4f);
        var c = GetComponent<Collider>();
        if (c != null) Gizmos.DrawWireCube(c.bounds.center, c.bounds.size);
        else Gizmos.DrawWireSphere(transform.position, radio);
    }
}