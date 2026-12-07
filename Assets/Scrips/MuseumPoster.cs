using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Va en la raíz del prefab del póster. Toma una ficha AnimalInfo
/// y rellena todos los textos e imágenes. Se actualiza también en el editor.
/// </summary>
public class MuseumPoster : MonoBehaviour
{
    [SerializeField] AnimalInfo info;

    [Header("Textos")]
    [SerializeField] TMP_Text nombreComun;
    [SerializeField] TMP_Text nombreCientifico;
    [SerializeField] TMP_Text habitat;
    [SerializeField] TMP_Text dieta;
    [SerializeField] TMP_Text tamano;
    [SerializeField] TMP_Text estado;
    [SerializeField] TMP_Text descripcion;
    [SerializeField] TMP_Text datoCurioso;
    [SerializeField] TMP_Text creditos;

    [Header("Imágenes")]
    [SerializeField] Image fotoPrincipal;
    [SerializeField] Image[] fotosSecundarias;

    [Header("Elementos que toman el color de acento (franja, iconos, línea)")]
    [SerializeField] Graphic[] elementosAcento;

    void Start() => Aplicar();

    public void SetInfo(AnimalInfo nueva)
    {
        info = nueva;
        Aplicar();
    }

#if UNITY_EDITOR
    // Vista previa en el editor al cambiar la ficha en el Inspector
    void OnValidate()
    {
        UnityEditor.EditorApplication.delayCall += () => { if (this != null) Aplicar(); };
    }
#endif

    [ContextMenu("Aplicar ficha")]
    public void Aplicar()
    {
        if (info == null) return;

        SetTexto(nombreComun, info.nombreComun);
        SetTexto(nombreCientifico, info.nombreCientifico);
        SetTexto(habitat, info.habitat);
        SetTexto(dieta, info.dieta);
        SetTexto(tamano, info.tamano);
        SetTexto(estado, info.EstadoTexto());
        SetTexto(descripcion, info.descripcion);
        SetTexto(datoCurioso, info.datoCurioso);
        SetTexto(creditos, info.creditosFotos);

        SetFoto(fotoPrincipal, info.fotoPrincipal);

        // Rellena las fotos secundarias y oculta los huecos que sobren
        for (int i = 0; i < fotosSecundarias.Length; i++)
        {
            Sprite s = (info.fotosSecundarias != null && i < info.fotosSecundarias.Length)
                ? info.fotosSecundarias[i] : null;
            SetFoto(fotosSecundarias[i], s);
        }

        foreach (var g in elementosAcento)
            if (g != null) g.color = info.colorAcento;

        // Pasa el sonido de la ficha a la zona de proximidad
        var proximidad = GetComponentInChildren<PosterProximity>(true);
        if (proximidad != null)
            proximidad.ConfigurarSonido(info.sonido, info.volumenSonido);
    }

    static void SetTexto(TMP_Text t, string valor)
    {
        if (t == null) return;
        bool vacio = string.IsNullOrWhiteSpace(valor);
        t.gameObject.SetActive(!vacio);
        if (!vacio) t.text = valor;
    }

    static void SetFoto(Image img, Sprite s)
    {
        if (img == null) return;
        img.gameObject.SetActive(s != null);
        img.sprite = s;
        img.preserveAspect = true; // nunca deformar la foto
    }
}
