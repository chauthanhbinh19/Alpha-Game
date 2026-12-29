// VfxGlow.cs - gắn vào Main Camera. Glow cho Built-in, không cần Post Processing.
using UnityEngine;

[ExecuteAlways, RequireComponent(typeof(Camera))]
public class VfxGlow : MonoBehaviour
{
    [Range(0, 2)] public float threshold = 0.85f; // tăng nếu bàn cờ cũng bị sáng
    [Range(0, 3)] public float strength = 0.9f;
    public Shader shader;
    private Material material;

    private void Reset() => shader = Shader.Find("Hidden/GameVfx/Glow");

    private void OnRenderImage(RenderTexture src, RenderTexture dst)
    {
        if (shader == null) shader = Shader.Find("Hidden/GameVfx/Glow");
        if (shader == null) { Graphics.Blit(src, dst); return; }
        if (material == null) material = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
        material.SetFloat("_Threshold", threshold);
        material.SetFloat("_Strength", strength);

        var levels = new RenderTexture[5];
        RenderTexture last = src;
        for (int i = 0; i < levels.Length; i++)
        {
            levels[i] = RenderTexture.GetTemporary(Mathf.Max(1, src.width >> (i + 1)), Mathf.Max(1, src.height >> (i + 1)),
                                                   0, RenderTextureFormat.DefaultHDR);
            Graphics.Blit(last, levels[i], material, i == 0 ? 0 : 1);
            last = levels[i];
        }
        for (int i = levels.Length - 2; i >= 0; i--) Graphics.Blit(levels[i + 1], levels[i], material, 2);
        material.SetTexture("_Bloom", levels[0]);
        Graphics.Blit(src, dst, material, 3);
        foreach (var level in levels) RenderTexture.ReleaseTemporary(level);
    }
}
