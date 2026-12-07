// Colocar en: Assets/Editor/ReserializarMetas.cs
// Uso: menú  Tools > Reserializar .meta de Assets
// Vuelve a guardar los .meta de todo lo que está en Assets/ con el formato actual
// de Unity. Arregla los avisos "contains a ... object at version X, below the
// supported minimum (Y). Open and re-save the file to upgrade."
// No modifica los assets en sí (modelos, texturas, etc.), solo sus .meta.
// Haz un respaldo o commit antes de usarlo.

using System.Linq;
using UnityEditor;
using UnityEngine;

public static class ReserializarMetas
{
    [MenuItem("Tools/Reserializar .meta de Assets")]
    private static void ReserializarTodo()
    {
        string[] rutas = AssetDatabase.GetAllAssetPaths()
            .Where(p => p.StartsWith("Assets/"))
            .ToArray();

        if (!EditorUtility.DisplayDialog(
                "Reserializar .meta",
                $"Se volverán a guardar los .meta de {rutas.Length} archivos en Assets/.\n\n¿Continuar?",
                "Sí", "Cancelar"))
            return;

        AssetDatabase.ForceReserializeAssets(rutas, ForceReserializeAssetsOptions.ReserializeMetadata);
        AssetDatabase.Refresh();
        Debug.Log($"[ReserializarMetas] Listo: {rutas.Length} archivos .meta actualizados.");
    }
}
