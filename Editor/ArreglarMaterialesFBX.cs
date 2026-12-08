// Va en: Assets/Editor/ArreglarMaterialesFBX.cs   (la carpeta DEBE llamarse "Editor")
//
// Obliga a que TODOS los modelos importados (.fbx, .obj, .glb...) creen sus materiales
// con el shader "Universal Render Pipeline/Lit" y con su color/textura original.
// Al guardar este archivo, Unity reimporta los modelos automáticamente.
using UnityEditor;
using UnityEditor.AssetImporters;
using UnityEngine;

public class ArreglarMaterialesFBX : AssetPostprocessor
{
    // Si cambias este número, Unity vuelve a reimportar todos los modelos.
    public override uint GetVersion() { return 3; }

    // Se ejecuta después del procesador de URP, para tener la última palabra.
    public override int GetPostprocessOrder() { return 1000; }

    void OnPreprocessMaterialDescription(MaterialDescription description, Material material, AnimationClip[] clips)
    {
        var lit = Shader.Find("Universal Render Pipeline/Lit");
        if (lit == null) return;

        material.shader = lit;
        material.SetFloat("_Metallic", 0f);
        material.SetFloat("_Smoothness", 0.25f);

        bool linear = PlayerSettings.colorSpace == ColorSpace.Linear;

        // Textura de color (por ejemplo "colormap" de Kenney o la textura del ajolote)
        TexturePropertyDescription tex;
        if (description.TryGetProperty("DiffuseColor", out tex) && tex.texture != null)
        {
            material.SetTexture("_BaseMap", tex.texture);
            material.SetTextureScale("_BaseMap", tex.scale);
            material.SetTextureOffset("_BaseMap", tex.offset);
            material.SetColor("_BaseColor", Color.white);
            return;
        }

        // Color sólido (la mayoría de los materiales del Nature Kit: hojas, madera, piedra...)
        Vector4 c;
        if (description.TryGetProperty("DiffuseColor", out c))
        {
            float factor;
            if (!description.TryGetProperty("DiffuseFactor", out factor)) factor = 1f;

            Color color = new Color(c.x * factor, c.y * factor, c.z * factor, 1f);
            if (linear) color = color.gamma;
            material.SetColor("_BaseColor", color);
        }
    }
}
