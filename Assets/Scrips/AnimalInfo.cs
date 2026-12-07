using UnityEngine;

// Estado de conservación según la Lista Roja de la UICN
public enum EstadoConservacion
{
    PreocupacionMenor,      // LC
    CasiAmenazado,          // NT
    Vulnerable,             // VU
    EnPeligro,              // EN
    EnPeligroCritico,       // CR
    ExtintoEnEstadoSalvaje, // EW
    Extinto                 // EX
}

/// <summary>
/// Ficha de datos de un animal. Se crea una por animal:
/// clic derecho en Project > Create > Museo > Ficha de Animal
/// </summary>
[CreateAssetMenu(fileName = "NuevoAnimal", menuName = "Museo/Ficha de Animal")]
public class AnimalInfo : ScriptableObject
{
    [Header("Identidad")]
    public string nombreComun;
    public string nombreCientifico;

    [Header("Datos rápidos")]
    public string habitat;
    public string dieta;
    public string tamano;
    public EstadoConservacion estado;

    [Header("Texto (mantenlo corto: ~60-80 palabras)")]
    [TextArea(4, 10)] public string descripcion;
    [TextArea(2, 4)] public string datoCurioso;

    [Header("Fotos reales")]
    public Sprite fotoPrincipal;
    public Sprite[] fotosSecundarias;
    [Tooltip("Ej: Foto: Juan Pérez / Wikimedia Commons, CC BY-SA 4.0")]
    public string creditosFotos;

    [Header("Sonido (suena al acercarse al póster)")]
    public AudioClip sonido;
    [Range(0f, 1f)] public float volumenSonido = 0.8f;

    [Header("Diapositivas para los muros (en orden)")]
    public Sprite[] diapositivas;

    [Header("Estilo")]
    [Tooltip("Color de la sala o del bioma (selva, desierto, océano...)")]
    public Color colorAcento = new Color(0.20f, 0.45f, 0.38f);

    public string EstadoTexto()
    {
        switch (estado)
        {
            case EstadoConservacion.PreocupacionMenor:      return "Preocupación menor (LC)";
            case EstadoConservacion.CasiAmenazado:          return "Casi amenazado (NT)";
            case EstadoConservacion.Vulnerable:             return "Vulnerable (VU)";
            case EstadoConservacion.EnPeligro:              return "En peligro (EN)";
            case EstadoConservacion.EnPeligroCritico:       return "En peligro crítico (CR)";
            case EstadoConservacion.ExtintoEnEstadoSalvaje: return "Extinto en estado salvaje (EW)";
            default:                                        return "Extinto (EX)";
        }
    }
}
