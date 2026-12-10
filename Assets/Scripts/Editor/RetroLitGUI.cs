using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

// Inspector of the "DeadMansChest/Retro Lit" materials (editor only, it must stay in an "Editor" folder).
// It keeps blending, depth writing and render queue in line with "Surface Type" and "Alpha Clip",
// like URP's Lit shader does: when you change them, and every time Unity loads the material
// (so materials converted from URP Lit get fixed by themselves).
public class RetroLitGUI : ShaderGUI
{
    public override void OnGUI(MaterialEditor materialEditor, MaterialProperty[] properties)
    {
        EditorGUI.BeginChangeCheck();

        // Draws all the properties as usual
        base.OnGUI(materialEditor, properties);

        if (EditorGUI.EndChangeCheck())
        {
            foreach (Object target in materialEditor.targets)
                ApplySurface((Material)target);
        }
    }

    // Called by Unity when the material is loaded or changed
    public override void ValidateMaterial(Material material)
    {
        ApplySurface(material);
    }

    // When a material switches to this shader (e.g. from URP Lit), it keeps its transparency settings
    public override void AssignNewShaderToMaterial(Material material, Shader oldShader, Shader newShader)
    {
        base.AssignNewShaderToMaterial(material, oldShader, newShader);
        ApplySurface(material);
    }

    private static void ApplySurface(Material material)
    {
        bool transparent = material.GetFloat("_Surface") > 0.5f;
        bool alphaClip = material.IsKeywordEnabled("_ALPHATEST_ON");

        if (transparent)
        {
            // See-through: blends with what is behind, doesn't hide the objects behind it
            material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            material.SetFloat("_ZWrite", 0f);
            material.SetOverrideTag("RenderType", "Transparent");
            material.renderQueue = (int)RenderQueue.Transparent;
        }
        else
        {
            // Opaque (optionally with Alpha Clip holes)
            material.SetFloat("_SrcBlend", (float)BlendMode.One);
            material.SetFloat("_DstBlend", (float)BlendMode.Zero);
            material.SetFloat("_ZWrite", 1f);
            material.SetOverrideTag("RenderType", alphaClip ? "TransparentCutout" : "Opaque");
            material.renderQueue = alphaClip ? (int)RenderQueue.AlphaTest : (int)RenderQueue.Geometry;
        }
    }
}
