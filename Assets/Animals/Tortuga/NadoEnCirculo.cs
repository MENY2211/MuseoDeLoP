using UnityEngine;

// Hace que un animal nade en círculo dentro del acuario (o gire en su lugar).
// Funciona con cualquier modelo: FBX, GLB (glTFast), etc.
//
// Uso:
// 1. Crea un objeto vacío al CENTRO del acuario (ej. "Tortuga") y mete el modelo como hijo.
// 2. Pon este script en el objeto vacío y asigna el modelo en "Modelo".
// 3. Si la tortuga nada de lado o de espaldas, cambia "Correccion Rotacion" (prueba Y = 90, -90 o 180).
public class NadoEnCirculo : MonoBehaviour
{
    [Header("Modelo")]
    public Transform modelo;

    [Header("Recorrido")]
    [Tooltip("Radio del círculo en metros. 0 = gira en su lugar")]
    public float radio = 0.5f;
    [Tooltip("Grados por segundo (20 = una vuelta cada 18 segundos)")]
    public float velocidad = 20f;
    public bool sentidoHorario = false;

    [Header("Movimiento natural")]
    public float alturaOnda = 0.08f;      // sube y baja mientras nada
    public float velocidadOnda = 0.6f;
    [Tooltip("Cuánto se inclina al dar la vuelta, como un avión")]
    public float inclinacion = 12f;

    [Header("Ajuste del modelo")]
    [Tooltip("Si el animal no mira hacia donde nada, ajusta aquí (normalmente Y = 90, -90 o 180)")]
    public Vector3 correccionRotacion = Vector3.zero;

    private float angulo;

    void Start()
    {
        if (modelo == null && transform.childCount > 0) modelo = transform.GetChild(0);
        if (modelo == null) { Debug.LogError("NadoEnCirculo: asigna el modelo"); enabled = false; }
    }

    void Update()
    {
        float dir = sentidoHorario ? -1f : 1f;
        angulo += velocidad * dir * Time.deltaTime;
        float rad = angulo * Mathf.Deg2Rad;

        // Posición en el círculo + subir y bajar suave
        float y = Mathf.Sin(Time.time * velocidadOnda) * alturaOnda;
        modelo.localPosition = new Vector3(Mathf.Cos(rad) * radio, y, Mathf.Sin(rad) * radio);

        // Mirar hacia donde avanza
        Vector3 haciaDonde = new Vector3(-Mathf.Sin(rad), 0f, Mathf.Cos(rad)) * dir;
        Quaternion mirar = Quaternion.LookRotation(haciaDonde, Vector3.up);

        // Inclinación al girar y cabeceo al subir/bajar
        float cabeceo = -Mathf.Cos(Time.time * velocidadOnda) * 8f;
        Quaternion inclinar = Quaternion.Euler(cabeceo, 0f, -inclinacion * dir);

        modelo.localRotation = mirar * inclinar * Quaternion.Euler(correccionRotacion);
    }
}
