using UnityEngine;

// Coloca luces LED pequeñas en círculo alrededor de la base de la cápsula.
// Uso:
// 1. Pon este script en el objeto "Base" de la cápsula.
// 2. Asigna el material "LED" (emisivo cian) en el Inspector.
// 3. Clic en los tres puntos del componente (⋮) → "Construir LEDs".
//    Se crean en la escena sin dar Play. Si quieres cambiar algo, ajusta y vuelve a construir.
public class AnilloLEDs : MonoBehaviour
{
    public Material materialLED;
    public int cantidad = 12;
    public float radio = 0.85f;                                  // distancia desde el centro
    public float altura = 0.05f;                                 // altura sobre el centro de la base
    public Vector3 tamañoLED = new Vector3(0.12f, 0.04f, 0.06f);

    [ContextMenu("Construir LEDs")]
    void Construir()
    {
        Borrar();
        var contenedor = new GameObject("LEDs").transform;
        contenedor.SetParent(transform, false);

        for (int i = 0; i < cantidad; i++)
        {
            float angulo = i * Mathf.PI * 2f / cantidad;
            var led = GameObject.CreatePrimitive(PrimitiveType.Cube);
            led.name = "LED_" + i;
            DestroyImmediate(led.GetComponent<Collider>());
            led.transform.SetParent(contenedor, false);

            // Posición en el mundo para que no se deforme con la escala de la base
            Vector3 centro = transform.position + Vector3.up * altura;
            led.transform.position = centro + new Vector3(Mathf.Cos(angulo), 0f, Mathf.Sin(angulo)) * radio;
            led.transform.rotation = Quaternion.LookRotation(led.transform.position - centro);
            led.transform.localScale = Vector3.one;
            Vector3 s = transform.lossyScale;
            led.transform.localScale = new Vector3(tamañoLED.x / s.x, tamañoLED.y / s.y, tamañoLED.z / s.z);

            if (materialLED != null) led.GetComponent<Renderer>().sharedMaterial = materialLED;
        }
    }

    [ContextMenu("Borrar LEDs")]
    void Borrar()
    {
        var viejo = transform.Find("LEDs");
        if (viejo != null) DestroyImmediate(viejo.gameObject);
    }
}